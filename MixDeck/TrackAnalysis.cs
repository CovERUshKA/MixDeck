using static MixDeck.L;
using System;
using System.IO;
using System.Threading;
using NAudio.Wave;

namespace MixDeck;

internal static class TrackAnalysis
{
    // Both playback and waveform analysis must agree on sample rate, channels and duration.
    internal static WaveStream OpenReader(string path)
    {
        path = Path.GetFullPath(path);
        if (!File.Exists(path))
            throw new FileNotFoundException(T("FileMissing"), path);

        string extension = Path.GetExtension(path).ToLowerInvariant();
        long frames = 0;
        if (extension == ".wav")
        {
            WaveFileReader? wave = null;
            try
            {
                wave = new WaveFileReader(path);
                var f = wave.WaveFormat;
                bool pcm = f.Encoding == WaveFormatEncoding.Pcm && f.BitsPerSample is 8 or 16 or 24 or 32;
                bool floatingPoint = f.Encoding == WaveFormatEncoding.IeeeFloat && f.BitsPerSample is 32 or 64;
                if ((pcm || floatingPoint) && f.Channels > 0 && f.SampleRate > 0 &&
                    f.BlockAlign == f.Channels * (f.BitsPerSample / 8))
                    return wave;
                foreach (var chunk in wave.Chunks)
                    if (chunk.IdentifierAsString == "fact" && chunk.Length == 4)
                        frames = BitConverter.ToUInt32(wave.Chunks.GetData(chunk));
            }
            catch (Exception ex) when (ex is FormatException or IOException or ArgumentException or InvalidDataException)
            {
                // Try Media Foundation for nonstandard or compressed WAVE files.
            }
            wave?.Dispose();
        }
        else if (extension is ".mp3" or ".aac")
        {
            try
            {
                frames = ReadFrameCount(path, extension);
                // Short MP3s without an index can be scanned by the native ACM reader.
                if (frames == 0 && extension == ".mp3" && new FileInfo(path).Length < 8 * 1024 * 1024)
                    return new Mp3FileReader(path);
            }
            catch (Exception ex) when (ex is IOException or FormatException or ArgumentException or InvalidDataException
                                            or InvalidOperationException or NAudio.MmException)
            {
                // Damaged or missing index. Fall back to the decoder's own estimate.
            }
        }

        return frames > 0 ? new IndexedReader(path, frames) : new MediaFoundationReader(path);
    }

    // Media Foundation can overestimate the length of compressed audio, particularly VBR.
    private sealed class IndexedReader(string path, long frames) : MediaFoundationReader(path)
    {
        private long offset;
        public override long Length => frames * WaveFormat.BlockAlign;

        // The native decoder uses its own duration estimate to convert seeks to byte offsets.
        // Translate only at the seek boundary, keeping the read clock in decoded samples.
        public override long Position
        {
            get => base.Position + offset;
            set
            {
                long native = base.Length > 0 ? (long)(Math.Clamp(value / (double)Length, 0, 1) * base.Length) : value;
                native -= native % WaveFormat.BlockAlign;
                base.Position = native;
                offset = value - native;
            }
        }
    }

    private static long ReadFrameCount(string path, string extension)
    {
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
        Span<byte> header = stackalloc byte[10];
        file.ReadExactly(header);
        // Skip any ID3 artwork without allocating it.
        file.Position = header[..3].SequenceEqual("ID3"u8)
            ? 10 + (header[6] << 21) + (header[7] << 14) + (header[8] << 7) + header[9] : 0;
        if (extension == ".mp3")
        {
            // Limit the search for the Xing/Info header to the start of the stream.
            var bytes = new byte[8192];
            int n = file.Read(bytes);
            using var prefix = new MemoryStream(bytes, 0, n, false);
            var first = Mp3Frame.LoadFromStream(prefix);
            if (first == null) return 0;
            var index = XingHeader.LoadXingHeader(first);
            return (long)(index?.Frames ?? 0) * first.SampleCount;
        }

        // Small raw AAC clips lack a duration index. Count ADTS blocks without decoding.
        if (file.Length > 32 * 1024 * 1024) return 0;
        Span<byte> payload = stackalloc byte[8192];
        long frames = 0;
        while (file.Position < file.Length)
        {
            file.ReadExactly(header[..7]);
            if (header[0] != 0xff || (header[1] & 0xf6) != 0xf0) return 0;
            int size = ((header[3] & 3) << 11) | (header[4] << 3) | (header[5] >> 5);
            if (size <= 7) return 0;
            file.ReadExactly(payload[..(size - 7)]);
            frames += 1024 * ((header[6] & 3) + 1);
        }
        return frames;
    }

    public static double ReadDuration(string path)
    {
        using var reader = OpenReader(path);
        double seconds = reader.TotalTime.TotalSeconds;
        if (seconds <= 0)
            throw new InvalidDataException(T("NoDuration"));
        return seconds;
    }

    public static float[] ReadPeaks(string path, int bars, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bars);
        token.ThrowIfCancellationRequested();
        using var reader = OpenReader(path);
        var source = reader.ToSampleProvider();
        var format = reader.WaveFormat;
        long frames = reader.Length / format.BlockAlign;
        int count = (int)Math.Min(bars, frames);
        if (count <= 0) throw new InvalidDataException(T("NoData"));

        float[] peaks = new float[bars];
        float[] buffer = new float[Math.Max(1, 16384 / format.Channels) * format.Channels];
        bool sampleWindows = reader.CanSeek && reader.TotalTime.TotalMinutes > 20;
        long start = 0;
        float maximum = 0;
        for (int i = 0; i < count; i++)
        {
            token.ThrowIfCancellationRequested();
            long end = (i + 1L) * frames / count;
            long window = end - start;
            if (sampleWindows && window > format.SampleRate / 4)
            {
                // Sample a centered 250 ms excerpt per column on very long recordings.
                window = format.SampleRate / 4;
                reader.Position = (start + (end - start - window) / 2) * format.BlockAlign;
            }
            long remaining = window * format.Channels;
            float peak = 0;
            while (remaining > 0)
            {
                token.ThrowIfCancellationRequested();
                int n = source.Read(buffer.AsSpan(0, (int)Math.Min(remaining, buffer.Length)));
                if (n <= 0) break;
                for (int k = 0; k < n; k++)
                {
                    float amplitude = Math.Abs(buffer[k]);
                    if (amplitude > peak && float.IsFinite(amplitude)) peak = amplitude;
                }
                remaining -= n;
            }
            peaks[i] = peak;
            maximum = Math.Max(maximum, peak);
            start = end;
        }

        // A clip may contain fewer frames than the number of requested columns.
        if (maximum > 0)
            for (int i = bars - 1; i >= 0; i--)
                peaks[i] = peaks[(int)((long)i * count / bars)] / maximum;
        return peaks;
    }
}
