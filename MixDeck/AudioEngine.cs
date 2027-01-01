using static MixDeck.L;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace MixDeck;

internal sealed record AudioDevice(string Id, string Name, bool IsDefault);

/// <summary>48 kHz stereo player. The optional local monitor never clocks the microphone effect.</summary>
internal sealed class AudioEngine : IDisposable
{
    const int Rate = 48000;
    const int TickMs = 10;
    static readonly WaveFormat Stereo = WaveFormat.CreateIeeeFloatWaveFormat(Rate, 2);
    readonly object devices = new();
    readonly object transport = new();
    readonly AutoResetEvent wake = new(false);
    readonly Thread clock;
    readonly float[] block = new float[Rate * 2 * TickMs / 1000];
    WasapiOut? output;
    MMDevice? endpoint;
    volatile Bridge? headphones;
    Track? track;
    bool playing, atEnd;
    volatile bool disposed, loop;
    volatile float monitor = .5f, musicPeak;
    long drainStart;

    public AudioEngine()
    {
        clock = new Thread(Pump) { IsBackground = true, Name = "MixDeck transport", Priority = ThreadPriority.AboveNormal };
        clock.Start();
    }

    /// <summary>Borrowed interleaved stereo buffer, offset and count in floats, prior to monitor gain.</summary>
    public event Action<float[], int, int>? Samples;
    public event Action? Ended;
    public event Action<string>? Faulted;
    public float MonitorGain { get => monitor; set => monitor = float.IsFinite(value) ? Math.Clamp(value, 0, 1) : 0; }
    public bool Loop { get => loop; set => loop = value; }
    public float MusicPeak => musicPeak;
    public bool IsPlaying { get { lock (transport) return playing; } }
    public double Duration { get { lock (transport) return track?.Duration ?? 0; } }
    public double Position { get { lock (transport) return track == null ? 0 : atEnd ? track.Duration : track.Position; } }

    public static IReadOnlyList<AudioDevice> Devices(bool capture)
    {
        var result = new List<AudioDevice>();
        using var e = new MMDeviceEnumerator();
        var flow = capture ? DataFlow.Capture : DataFlow.Render;
        string? defaultId = null;
        try
        {
            using var preferred = e.GetDefaultAudioEndpoint(flow, Role.Multimedia);
            defaultId = preferred.ID;
        }
        catch (COMException) { /* No default endpoint. */ }
        foreach (var endpoint in e.EnumerateAudioEndPoints(flow, DeviceState.Active))
        {
            using (endpoint)
            {
                try
                {
                    var id = endpoint.ID;
                    result.Add(new(id, endpoint.FriendlyName, id == defaultId));
                }
                catch (COMException) { /* Unplugged during enumeration. */ }
            }
        }
        return result;
    }

    public void Configure(string? monitorId)
    {
        lock (devices)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            CloseMonitor();
            if (monitorId == null) return;
            try
            {
                using var e = new MMDeviceEnumerator();
                endpoint = e.GetDevice(monitorId);
                if (endpoint.State != DeviceState.Active || endpoint.DataFlow != DataFlow.Render)
                    throw new InvalidOperationException(T("CheckDevice"));
                var next = new Bridge();
                output = new WasapiOut(endpoint, AudioClientShareMode.Shared, true, 30);
                output.Init(next.ToWaveProvider());
                output.PlaybackStopped += MonitorStopped;
                output.Play();
                headphones = next;
            }
            catch (Exception ex)
            {
                CloseMonitor();
                throw new InvalidOperationException(T("MonitorFailed")+" " + ex.Message, ex);
            }
        }
    }

    void CloseMonitor()
    {
        headphones = null;
        if (output != null)
        {
            output.PlaybackStopped -= MonitorStopped;
            output.Dispose();
            output = null;
        }
        endpoint?.Dispose();
        endpoint = null;
    }

    void MonitorStopped(object? sender, StoppedEventArgs args)
    {
        // WasapiOut.Dispose joins the rendering thread, so run elsewhere.
        _ = Task.Run(() =>
        {
            lock (devices)
            {
                if (output != sender || disposed) return;
                CloseMonitor();
            }
            Faulted?.Invoke(T("MonitorLost")+" " + args.Exception?.Message);
        });
    }

    public void Load(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException(T("FileMissing"), path);
        Track next;
        try { next = new Track(path); }
        catch (Exception ex) { throw new InvalidDataException(T("FileFailed")+" " + ex.Message, ex); }
        Replace(next);
    }

    public void Unload() => Replace(null);

    void Replace(Track? next)
    {
        Track? old;
        lock (transport)
        {
            if (disposed && next != null) { next.Dispose(); throw new ObjectDisposedException(nameof(AudioEngine)); }
            old = track;
            track = next;
            playing = atEnd = false;
            Flush();
        }
        old?.Dispose();
    }

    void Flush()
    {
        musicPeak = 0;
        drainStart = 0;
        headphones?.Clear();
    }

    public void Play()
    {
        lock (transport)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (track == null) throw new InvalidOperationException(T("PickTrack"));
            if (playing) return;
            if (atEnd) track.Seek(0);
            atEnd = false;
            playing = true;
            wake.Set();
        }
    }

    public void Pause()
    {
        lock (transport) { playing = false; Flush(); }
    }

    public void Stop()
    {
        lock (transport)
        {
            playing = atEnd = false;
            Flush();
            track?.Seek(0);
        }
    }

    public void Seek(double seconds)
    {
        lock (transport)
        {
            if (!double.IsFinite(seconds) || track == null) return;
            atEnd = false;
            Flush();
            track.Seek(Math.Clamp(seconds, 0, track.Duration));
        }
    }

    void Tick()
    {
        bool ended = false;
        string? failure = null;
        lock (transport)
        {
            if (!playing || track == null || disposed) return;
            try
            {
                bool eof = track.Read(block, out int n, out var error);
                float peak = musicPeak * .93f;
                for (int i = 0; i < n; i++)
                {
                    if (!float.IsFinite(block[i])) block[i] = 0;
                    peak = Math.Max(peak, Math.Abs(block[i]));
                }
                musicPeak = Math.Min(1, peak);
                if (n > 0) Samples?.Invoke(block, 0, n);
                // Silence during drain also carries short clips through the monitor ring.
                headphones?.Write(block, monitor);
                if (!eof) return;
                if (error != null) throw new InvalidDataException(T("ReadFailed")+" " + error.Message, error);
                if (loop) { track.Seek(0); drainStart = 0; return; }
                if (drainStart == 0) drainStart = Stopwatch.GetTimestamp();
                if (Stopwatch.GetElapsedTime(drainStart).TotalMilliseconds < 100) return;
                ended = atEnd = true;
            }
            catch (Exception ex)
            {
                failure = ex.Message;
                atEnd = true;
            }
            playing = false;
            Flush();
        }
        if (ended) Ended?.Invoke();
        if (failure != null) Faulted?.Invoke(failure);
    }

    // One-shot waits against an absolute performance-counter deadline avoid cumulative
    // drift. A late wake can catch up by one packet, never a burst after system sleep.
    [DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerExW")]
    static extern SafeWaitHandle NewTimer(IntPtr attributes, IntPtr name, uint flags, uint access);

    [DllImport("kernel32.dll")]
    static extern bool SetWaitableTimer(SafeWaitHandle timer, ref long due, int period, IntPtr callback, IntPtr arg, bool resume);

    sealed class ClockTimer : WaitHandle
    {
        public ClockTimer()
        {
            const uint highResolution = 2, timerAccess = 0x00100002;
            SafeWaitHandle = NewTimer(IntPtr.Zero, IntPtr.Zero, highResolution, timerAccess);
        }

        public void Sleep(TimeSpan duration)
        {
            long due = -Math.Max(1L, duration.Ticks);
            if (!SafeWaitHandle.IsInvalid &&
                SetWaitableTimer(SafeWaitHandle, ref due, 0, IntPtr.Zero, IntPtr.Zero, false))
                WaitOne(50);
            else
                Thread.Sleep((int)Math.Max(1, duration.TotalMilliseconds));
        }
    }

    void Pump()
    {
        using var timer = new ClockTimer();
        long step = Stopwatch.Frequency * TickMs / 1000;
        while (!disposed)
        {
            wake.WaitOne();
            long deadline = Stopwatch.GetTimestamp();
            while (!disposed && IsPlaying)
            {
                Tick();
                deadline += step;
                long now = Stopwatch.GetTimestamp();
                if (now > deadline + step) deadline = now + step;
                if (now < deadline) timer.Sleep(Stopwatch.GetElapsedTime(now, deadline));
            }
        }
    }

    public void Dispose()
    {
        lock (devices)
        {
            if (disposed) return;
            disposed = true;
            CloseMonitor();
        }
        Unload();
        wake.Set();
        if (Thread.CurrentThread != clock) clock.Join();
        wake.Dispose();
    }

    // WDL converts the file to 48 kHz on a worker. The render path never waits for
    // disk I/O, and the ring stores about 340 ms regardless of file size.
    sealed class Track : IDisposable
    {
        const int Chunk = 4096;
        readonly float[] ring = new float[Chunk * 8];
        readonly WaveStream reader;
        readonly Thread worker;
        int head, buffered;
        bool closed, eof;
        double? seek;
        Exception? failure;
        long frames;
        public double Duration { get; }
        public double Position => Duration > 0 ? Math.Min(Duration, (double)frames / Rate) : (double)frames / Rate;

        public Track(string path)
        {
            reader = TrackAnalysis.OpenReader(path);
            try
            {
                Duration = reader.TotalTime.TotalSeconds;
                worker = new Thread(Decode) { Name = "MixDeck decoder", IsBackground = true };
                worker.Start();
            }
            catch { reader.Dispose(); throw; }
        }

        public void Seek(double seconds)
        {
            lock (ring)
            {
                frames = (long)(seconds * Rate);
                head = buffered = 0;
                eof = false;
                failure = null;
                seek = seconds;
                Monitor.Pulse(ring);
            }
        }

        public bool Read(Span<float> dest, out int count, out Exception? error)
        {
            lock (ring)
            {
                count = Math.Min(dest.Length, buffered);
                int first = Math.Min(count, ring.Length - head);
                ring.AsSpan(head, first).CopyTo(dest);
                ring.AsSpan(0, count - first).CopyTo(dest[first..]);
                dest[count..].Clear();
                frames += count / 2;
                head = (head + count) % ring.Length;
                buffered -= count;
                if (count != 0) Monitor.Pulse(ring);
                error = failure;
                return buffered == 0 && eof;
            }
        }

        ISampleProvider Source()
        {
            var source = reader.ToSampleProvider();
            if (source.WaveFormat.Channels == 1) source = source.ToStereo();
            else if (source.WaveFormat.Channels > 2) source = new MultiplexingSampleProvider([source], 2);
            // NAudio 3.4 defaults to Sinc64. Preserve MixDeck's existing resampling and latency.
            return source.WaveFormat.SampleRate == Rate ? source
                : new WdlResamplingSampleProvider(source, Rate, WdlResamplerQuality.Linear);
        }

        void Decode()
        {
            using var file = reader;
            var block = new float[Chunk];
            ISampleProvider? source = null;
            while (true)
            {
                double? next;
                lock (ring)
                {
                    while (!closed && (eof || ring.Length - buffered < Chunk)) Monitor.Wait(ring);
                    if (closed) return;
                    next = seek;
                    seek = null;
                }
                try
                {
                    if (next.HasValue)
                    {
                        file.CurrentTime = TimeSpan.FromSeconds(next.Value);
                        source = null; // discard the resampler's previous filter state
                    }
                    source ??= Source();
                    int count = source.Read(block) & ~1;
                    lock (ring)
                    {
                        if (seek.HasValue) continue;
                        if (count == 0) { eof = true; continue; }
                        int tail = (head + buffered) % ring.Length;
                        int first = Math.Min(count, ring.Length - tail);
                        block.AsSpan(0, first).CopyTo(ring.AsSpan(tail));
                        block.AsSpan(first, count - first).CopyTo(ring);
                        buffered += count;
                    }
                }
                catch (Exception ex)
                {
                    lock (ring)
                    {
                        if (seek.HasValue) continue;
                        failure = ex;
                        eof = true;
                    }
                }
            }
        }

        public void Dispose()
        {
            lock (ring) { closed = true; Monitor.Pulse(ring); }
            worker.Join(300);
        }
    }

    // WASAPI and the transport have independent clocks. Smoothly correct a slowly growing
    // queue by changing the read speed by at most 0.2%. Keep hard drops for stalls.
    sealed class Bridge : ISampleProvider
    {
        const int Capacity = 8192;
        const int Mask = Capacity - 1;
        const int Target = Rate * 30 / 1000;
        readonly float[] data = new float[Capacity * 2];
        int head, frames;
        bool primed;
        double phase, drift;
        public WaveFormat WaveFormat => Stereo;

        public void Clear()
        {
            lock (data)
            {
                head = frames = 0;
                primed = false;
                phase = drift = 0;
            }
        }

        public void Write(ReadOnlySpan<float> audio, float gain)
        {
            lock (data)
            {
                if (audio.Length > data.Length) audio = audio[^data.Length..];
                int tail = head + frames;
                for (int i = 0; i < audio.Length; i++)
                {
                    float f = audio[i] * gain;
                    data[(tail * 2 + i) & (data.Length - 1)] = float.IsFinite(f) ? Math.Clamp(f, -1, 1) : 0;
                }
                frames += audio.Length / 2;
                if (frames > Capacity / 2)
                {
                    head = (head + frames - Target) & Mask;
                    frames = Target;
                    phase = drift = 0;
                }
            }
        }

        public int Read(Span<float> dest)
        {
            int count = dest.Length;
            lock (data)
            {
                if (!primed && frames < Math.Max(Target, count / 2 + 96)) { dest.Clear(); return count; }
                primed = true;
                drift += .02 * (frames - Target - drift);
                // Do not change pitch in response to ordinary 10 ms packet jitter.
                double correction = Math.Max(0, Math.Abs(drift) - Rate * .004) / (Rate * 4);
                double speed = 1 + Math.CopySign(Math.Min(correction, .002), drift);
                for (int i = 0; i < count; i += 2)
                {
                    if (frames < 2)
                    {
                        dest[i..].Clear();
                        primed = false;
                        phase = drift = 0;
                        break;
                    }
                    int a = head * 2, b = ((head + 1) & Mask) * 2;
                    dest[i] = data[a] + (float)phase * (data[b] - data[a]);
                    dest[i + 1] = data[a + 1] + (float)phase * (data[b + 1] - data[a + 1]);
                    phase += speed;
                    int advance = (int)phase;
                    phase -= advance;
                    head = (head + advance) & Mask;
                    frames -= advance;
                }
            }
            return count;
        }
    }
}

