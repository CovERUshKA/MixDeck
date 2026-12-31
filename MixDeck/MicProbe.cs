using static MixDeck.L;
using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace MixDeck;

internal static class MicProbe
{
    // Balanced sequence of two frequencies. Each symbol lasts six 10 ms packets.
    private const string Pattern = "101010011101011101000100";
    private const int Low = 1300, High = 2100, Packets = 6, PacketFrames = 480;

    public static async Task<bool> CheckAsync(string captureId, Action<float[], int, int> push, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(captureId))
            throw new InvalidOperationException(T("SelectMic"));

        try
        {
            // Create and release the shared-mode capture off the WPF dispatcher.
            return await Task.Run(() => Check(captureId, push, token), token).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException || ex.HResult == unchecked((int)0x80070005))
        {
            throw new InvalidOperationException(T("Denied"), ex);
        }
        catch (COMException ex)
        {
            throw new InvalidOperationException(T("OpenMicFailed"), ex);
        }
    }

    private static bool Check(string id, Action<float[], int, int> push, CancellationToken token)
    {
        var clock = Stopwatch.StartNew();
        using var devices = new MMDeviceEnumerator();
        using var endpoint = devices.GetDevice(id);
        if (endpoint.State != DeviceState.Active || endpoint.DataFlow != DataFlow.Capture)
            throw new InvalidOperationException(T("Unavailable"));

        using var capture = new WasapiCapture(endpoint, false, 30) { ShareMode = AudioClientShareMode.Shared };
        var detector = new Detector(capture.WaveFormat.AsStandardWaveFormat());
        var low = Symbol(Low);
        var high = Symbol(High);
        Exception? stopped = null;
        capture.DataAvailable += (_, e) => detector.Feed(e.Buffer, e.BytesRecorded);
        capture.RecordingStopped += (_, e) => Volatile.Write(ref stopped,
            e.Exception ?? new InvalidOperationException(T("LostMic")));

        token.ThrowIfCancellationRequested();
        capture.StartRecording();
        try
        {
            long start = clock.ElapsedMilliseconds + 150;
            int packet = 0;
            while (clock.ElapsedMilliseconds < 2700)
            {
                token.ThrowIfCancellationRequested();
                if (Volatile.Read(ref stopped) is { } error)
                    throw new InvalidOperationException(T("CaptureFailed")+" " + error.Message, error);
                long wait = start + packet * 10 - clock.ElapsedMilliseconds;
                if (wait > 0)
                {
                    token.WaitHandle.WaitOne((int)Math.Min(wait, 10));
                    continue;
                }
                if (packet < Pattern.Length * Packets)
                {
                    var symbol = Pattern[packet / Packets] == '1' ? high : low;
                    push(symbol, (packet % Packets) * PacketFrames * 2, PacketFrames * 2);
                }
                else if (detector.Found || packet >= Pattern.Length * Packets + 55)
                    break;
                packet++;
            }
            token.ThrowIfCancellationRequested();
            return detector.Found;
        }
        finally { capture.StopRecording(); }
    }

    private static float[] Symbol(int frequency)
    {
        int frames = PacketFrames * Packets;
        var samples = new float[frames * 2];
        for (int i = 0; i < frames; i++)
        {
            double envelope = Math.Min(1, Math.Min(i, frames - 1 - i) / 240.0);
            float s = (float)(0.025 * envelope * Math.Sin(Math.Tau * frequency * i / 48000));
            samples[2 * i] = samples[2 * i + 1] = s;
        }
        return samples;
    }

    // Two Goertzel bins, updated as samples arrive. Only the recent relative tone
    // strengths are retained. The microphone audio is never copied or written out.
    private sealed class Detector
    {
        private readonly int stride, bits, frames;
        private readonly bool floating;
        private readonly double low, high;
        private readonly double[] history = new double[Pattern.Length * Packets];
        private double l1, l2, h1, h2;
        private int samples, cursor;
        public volatile bool Found;

        public Detector(WaveFormat format)
        {
            stride = format.BlockAlign;
            bits = format.BitsPerSample;
            floating = format.Encoding == WaveFormatEncoding.IeeeFloat;
            bool pcm = format.Encoding == WaveFormatEncoding.Pcm && bits is 8 or 16 or 24 or 32;
            if ((!pcm && !(floating && bits == 32)) || stride < bits / 8 || format.SampleRate < 8000)
                throw new InvalidOperationException(T("UnsupportedFormat"));
            frames = (int)Math.Round(format.SampleRate / 100.0);
            low = 2 * Math.Cos(Math.Tau * Low / format.SampleRate);
            high = 2 * Math.Cos(Math.Tau * High / format.SampleRate);
        }

        public void Feed(byte[] buffer, int bytes)
        {
            // The effect sends the same test tone to both channels.
            for (int i = 0; i <= bytes - stride && !Found; i += stride)
            {
                var p = buffer.AsSpan(i, stride);
                double x = floating ? BinaryPrimitives.ReadSingleLittleEndian(p) : bits switch
                {
                    8 => (p[0] - 128) / 128.0,
                    16 => BinaryPrimitives.ReadInt16LittleEndian(p) / 32768.0,
                    24 => ((p[2] << 24) | (p[1] << 16) | (p[0] << 8)) / 2147483648.0,
                    _ => BinaryPrimitives.ReadInt32LittleEndian(p) / 2147483648.0
                };
                if (!double.IsFinite(x)) x = 0;
                (l1, l2) = (x + low * l1 - l2, l1);
                (h1, h2) = (x + high * h1 - h2, h1);
                if (++samples < frames) continue;

                double a = l1 * l1 + l2 * l2 - low * l1 * l2;
                double b = h1 * h1 + h2 * h2 - high * h1 * h2;
                double floor = frames * 0.00015;
                history[cursor] = (b - a) / (a + b + floor * floor);
                cursor = (cursor + 1) % history.Length;
                samples = 0;
                l1 = l2 = h1 = h2 = 0;
                Found = Matches();
            }
        }

        private bool Matches()
        {
            // Slide by one packet to absorb unknown capture and effect latencies.
            // Ignore edges to tolerate clock jitter and fades between symbols.
            double score = 0;
            int matches = 0;
            for (int i = 0; i < Pattern.Length; i++)
            {
                double confidence = 0;
                for (int j = 1; j < Packets - 1; j++)
                    confidence += history[(cursor + i * Packets + j) % history.Length];
                confidence *= (Pattern[i] == '1' ? 1 : -1) / (double)(Packets - 2);
                score += confidence;
                if (confidence > 0.1) matches++;
            }
            return score > 0.55 * Pattern.Length && matches >= 19;
        }
    }
}
