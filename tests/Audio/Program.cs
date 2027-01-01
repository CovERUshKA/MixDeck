using System.IO;
using System.Reflection;
using MixDeck;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

// All inputs are generated locally. No playback or capture endpoint is opened.
var scratch = Directory.CreateTempSubdirectory("MixDeck-Audio-");
try { TestAudio(scratch.FullName); }
finally { scratch.Delete(recursive: true); }

static void TestAudio(string folder)
{
    int cases = 0;
    void Check(bool ok, string detail)
    {
        if (!ok) throw new Exception(detail);
        cases++;
    }
    void MakeWave(string path, int rate, int channels, int frames, int encoding)
    {
        using var file = new BinaryWriter(File.Create(path));
        short bits = (short)(encoding == 3 ? 32 : 16);
        short align = (short)(channels * bits / 8);
        bool extensible = encoding == 65534;
        file.Write("RIFF"u8);
        file.Write(36 + align * frames + 12 + (extensible ? 24 : 0));
        file.Write("WAVEfmt "u8);
        file.Write(extensible ? 40 : 16);
        file.Write((ushort)encoding);
        file.Write((short)channels);
        file.Write(rate);
        file.Write(rate * align);
        file.Write(align);
        file.Write(bits);
        if (extensible)
        {
            file.Write((short)22);
            file.Write(bits);
            file.Write(3);
            file.Write(new Guid("00000001-0000-0010-8000-00aa00389b71").ToByteArray());
        }
        file.Write("fact"u8);
        file.Write(4);
        file.Write(frames);
        file.Write("data"u8);
        file.Write(frames * align);
        for (int i = 0; i < frames; i++)
        {
            float value = (i / (frames / 4)) * 0.25f;
            for (int c = 0; c < channels; c++)
            {
                float sample = c == channels - 1 ? -value : 0;
                if (bits == 32) file.Write(sample);
                else file.Write((short)(sample * 32768));
            }
        }
    }

    foreach (var (rate, channels, encoding) in new[] { (44100, 1, 1), (48000, 2, 1), (48000, 2, 3), (48000, 2, 65534) })
    {
        string path = Path.Combine(folder, $"test-{rate}-{channels}-{encoding}.wav");
        MakeWave(path, rate, channels, rate, encoding);
        using (var raw = new WaveFileReader(path))
        {
            var fact = raw.Chunks.Single(chunk => chunk.IdentifierAsString == "fact");
            Check(BitConverter.ToUInt32(raw.Chunks.GetData(fact)) == rate, "fact");
        }
        using var reader = TrackAnalysis.OpenReader(path);
        Console.WriteLine($"{Path.GetFileName(path)} {reader.GetType().Name}");
        if (encoding == 65534) Check(reader.GetType().Name == "IndexedReader", "compressed metadata fallback");
        Check(Math.Abs(TrackAnalysis.ReadDuration(path) - 1) < 0.001, "duration");
        float[] peaks = TrackAnalysis.ReadPeaks(path, 4, default);
        for (int i = 0; i < 4; i++) Check(Math.Abs(peaks[i] - (float)i / 3) < 0.001f, "peaks");
        reader.Position = reader.Length / 2;
        Check(reader.Position == reader.Length / 2, "seek");
        if (rate == 44100)
        {
            reader.Position = 0;
            var source = new WdlResamplingSampleProvider(reader.ToSampleProvider().ToStereo(), 48000, WdlResamplerQuality.Linear);
            var block = new float[4096];
            int total = 0, count;
            while ((count = source.Read(block)) > 0) total += count;
            Check(Math.Abs(total - 96000) < 8, "resampled output length");
        }
    }
    string tiny = Path.Combine(folder, "tiny.wav");
    MakeWave(tiny, 48000, 1, 4, 1);
    Check(TrackAnalysis.ReadPeaks(tiny, 8, default).SequenceEqual(new[] { 0f, 0f, 1f / 3, 1f / 3, 2f / 3, 2f / 3, 1f, 1f }), "tiny peaks");
    try { TrackAnalysis.ReadPeaks(tiny, 4, new CancellationToken(true)); throw new Exception("cancel"); }
    catch (OperationCanceledException) { cases++; }

    Type bridge = typeof(AudioEngine).GetNestedType("Bridge", BindingFlags.NonPublic)!;
    var output = (ISampleProvider)Activator.CreateInstance(bridge)!;
    var write = bridge.GetMethod("Write")!.CreateDelegate<Writer>(output);
    float[] dest = Enumerable.Repeat(1f, 964).ToArray();
    Check(output.Read(dest.AsSpan(2, 960)) == 960 && dest.AsSpan(2, 960).ToArray().All(x => x == 0), "unprimed silence");
    Check(dest[1] == 1 && dest[962] == 1, "slice boundaries");
    var src = Enumerable.Range(0, 2880).Select(i => i % 2 == 0 ? -0.5f : 0.75f).ToArray();
    write(src, 0.5f);
    Check(output.Read(dest.AsSpan(2, 960)) == 960 && dest.AsSpan(2, 960).SequenceEqual(src.Take(960).Select(x => x * .5f).ToArray()), "stereo gain");
    Console.WriteLine($"Passed {cases} synthetic WAV, seek, resampling, cancellation and bridge assertions.");
}

delegate void Writer(ReadOnlySpan<float> samples, float gain);
