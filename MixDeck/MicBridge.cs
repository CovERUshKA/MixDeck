using static MixDeck.L;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace MixDeck;

// Producer side of the SPSC audio stream. The meter and timestamps are the only
// values sent back by the audio effect. No voice samples cross this boundary.
internal sealed unsafe class MicBridge : IDisposable
{
    internal const int Length = 64 + 16384 * 4;
    private const int Mask = 16383;
    private readonly object sync = new();
    private MemoryMappedFile? file;
    private MemoryMappedViewAccessor? view;
    private byte* p;
    private long index;
    private float music = .55f, voice = 1;
    private bool enabled;
    [DllImport("kernel32.dll")] private static extern long GetTickCount64();

    internal bool IsOpen { get { lock (sync) return p != null; } }
    internal bool Active => Recent(32);
    internal bool Mixing => Recent(48);
    internal int SampleRate { get { lock(sync) return p == null ? 0 : *(int*)(p+44); } }
    internal float Peak { get { lock(sync) return Active ? Math.Clamp(*(float*)(p+40),0,1) : 0; } }
    private bool Recent(int offset)
    {
        lock (sync)
        {
            if (p == null) return false;
            long time = Volatile.Read(ref *(long*)(p+offset));
            return time != 0 && GetTickCount64() - time is >=0 and < 350;
        }
    }
    internal void Connect(string path)
    {
        lock(sync)
        {
            Dispose();
            try
            {
                var stream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete);
                try
                {
                    if(stream.Length != Length) throw new InvalidDataException(T("Reinstall"));
                    file = MemoryMappedFile.CreateFromFile(stream,null,0,MemoryMappedFileAccess.ReadWrite,HandleInheritability.None,false);
                }
                catch { stream.Dispose(); throw; }
                view = file.CreateViewAccessor(0,Length,MemoryMappedFileAccess.ReadWrite);
                byte* a = null;
                view.SafeMemoryMappedViewHandle.AcquirePointer(ref a);
                p = a;
                Flush();
                SetLevels(music,voice);
            }
            catch { Dispose(); throw; }
        }
    }
    internal void SetLevels(float toMic, float dry)
    {
        lock(sync)
        {
            music = Math.Clamp(toMic,0,1);
            voice = Math.Clamp(dry,0,1);
            if(p == null) return;
            Volatile.Write(ref *(float*)(p+24),music);
            Volatile.Write(ref *(float*)(p+28),voice);
        }
    }
    internal void Enable(bool value)
    {
        lock(sync)
        {
            if(!value) Flush();
            enabled=value;
        }
    }
    internal void Push(float[] source,int offset,int count)
    {
        lock(sync)
        {
            if(!enabled || p == null || count < 2) return;
            var span = source.AsSpan(offset,count);
            long now = GetTickCount64();
            if(index==0) Volatile.Write(ref *(long*)(p+56),now);
            float* ring=(float*)(p+64);
            for (int i=0;i+1<span.Length;i+=2)
            {
                float mono = (span[i]+span[i+1])*.5f;
                ring[(int)(index++ & Mask)] = float.IsFinite(mono) ? Math.Clamp(mono,-1,1) : 0;
            }
            Volatile.Write(ref *(long*)(p+8),index);
            Volatile.Write(ref *(long*)(p+16),now);
            Volatile.Write(ref *(int*)p,0x4D445831);
        }
    }
    internal void Flush()
    {
        lock(sync)
        {
            if(p == null) return;
            Interlocked.Exchange(ref *(int*)p,0);
            Interlocked.Increment(ref *(int*)(p+4));
            Volatile.Write(ref *(long*)(p+8),index=0);
            Volatile.Write(ref *(long*)(p+16),0);
            Volatile.Write(ref *(long*)(p+56),0);
            new Span<byte>(p+64,Length-64).Clear();
        }
    }
    public void Dispose()
    {
        lock(sync)
        {
            Flush();
            if(p != null) view!.SafeMemoryMappedViewHandle.ReleasePointer();
            p=null;
            view?.Dispose(); view=null;
            file?.Dispose(); file=null;
        }
    }
}
