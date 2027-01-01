using static MixDeck.L;
using SharedMic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace MixDeck;

// The current APO always has exactly one writer: the session hub. Only a v1
// installation can use the exclusive legacy stream until the user upgrades it.
internal sealed unsafe class MicBridge : IDisposable
{
    internal const int LegacyLength = 64 + 16384 * 4;
    internal const int Length = LegacyLength + 8;
    internal const string MixerMutex = @"Local\MixDeck_Pad_4499E87F";
    private const int Mask = 16383;
    private readonly object sync = new();
    private readonly float[] mono = new float[4800];
    private MixClient? client;
    private Mutex? legacyOwner;
    private MemoryMappedFile? file;
    private MemoryMappedViewAccessor? view;
    private byte* p;
    private long index;
    private float music = .55f, voice = 1;
    private bool enabled;
    [DllImport("kernel32.dll")] private static extern long GetTickCount64();

    internal bool Failed { get { lock(sync) return client?.Error != null; } }
    internal bool SupportsDucking { get { lock(sync) return client != null; } }
    internal bool VoiceActive { get { lock(sync) return client?.VoiceActive == true; } }
    internal float VoicePeak { get { lock(sync) return client?.VoicePeak ?? 0; } }
    internal float DuckGain { get { lock(sync) return client?.DuckGain ?? 1; } }
    internal bool Active { get { lock(sync) return client?.Active ?? Recent(32); } }
    internal bool Mixing { get { lock(sync) return client?.Mixing ?? Recent(48); } }
    internal float Peak
    {
        get
        {
            lock(sync)
            {
                if(client!=null)return client.Peak;
                float level=Recent(32) ? Volatile.Read(ref *(float*)(p+40)) : 0;
                return level is >=0 and <=1 ? level : 0;
            }
        }
    }

    private bool Recent(int offset)
    {
        if(p==null)return false;
        long tick = Volatile.Read(ref *(long*)(p+offset));
        return tick!=0 && GetTickCount64()-tick is >=0 and <350;
    }

    internal void Connect(string path)
    {
        lock(sync)
        {
            Dispose();
            long length=new FileInfo(path).Length;
            if(length==LegacyLength)
            {
                ConnectLegacy(path,MixerMutex);
                return;
            }
            if(length!=Length || MixHub.DeviceName()==null)throw new InvalidDataException(T("Reinstall"));
            try { ConnectClient(new MixClient()); }
            catch(InvalidOperationException ex) { throw new InvalidOperationException(T("MixerBusy"),ex); }
        }
    }

    // Also accepts an isolated pipe for the offline integration tests.
    internal void ConnectClient(MixClient source)
    {
        lock(sync)
        {
            Dispose();
            client=source;
            client.Role=MixRole.MixDeck;
            client.SetLevels(music,voice);
        }
    }

    internal void ConnectLegacy(string path,string mutexName)
    {
        lock(sync)
        {
            Dispose();
            try
            {
                legacyOwner=new Mutex(false,mutexName,out bool first);
                if(!first)throw new InvalidOperationException(T("MixerBusy"));
                var stream=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.ReadWrite|FileShare.Delete);
                try
                {
                    if(stream.Length!=LegacyLength)throw new InvalidDataException(T("Reinstall"));
                    stream.Lock(0,1);
                    file=MemoryMappedFile.CreateFromFile(stream,null,0,MemoryMappedFileAccess.ReadWrite,HandleInheritability.None,false);
                }
                catch { stream.Dispose(); throw; }
                view=file.CreateViewAccessor(0,LegacyLength,MemoryMappedFileAccess.ReadWrite);
                byte* a = null;
                view.SafeMemoryMappedViewHandle.AcquirePointer(ref a);
                p=a;
                Flush();
                SetLevels(music,voice);
            }
            catch { Dispose(); throw; }
        }
    }

    internal void SetLevels(float toMic,float dry)
    {
        lock(sync)
        {
            music=Math.Clamp(toMic,0,1);
            voice=Math.Clamp(dry,0,1);
            client?.SetLevels(music,voice);
            if(p==null)return;
            Volatile.Write(ref *(float*)(p+24),music);
            Volatile.Write(ref *(float*)(p+28),voice);
        }
    }

    internal void SetDucking(bool on,int reduction,int threshold)
    {
        lock(sync)client?.SetDucking(on,reduction,threshold);
    }

    internal void Enable(bool value)
    {
        lock(sync)
        {
            if(enabled && !value)Flush();
            enabled=value;
        }
    }

    internal void Push(float[] source,int offset,int count)
    {
        lock(sync)
        {
            if(!enabled || count<2)return;
            var input=source.AsSpan(offset,count);
            if(client!=null)
            {
                while(input.Length>=2)
                {
                    int n=Math.Min(input.Length/2,mono.Length);
                    for(int i=0;i<n;++i)mono[i]=(input[2*i]+input[2*i+1])*.5f;
                    client.Push(mono.AsSpan(0,n));
                    input=input[(2*n)..];
                }
                return;
            }
            if(p==null)return;
            long now=GetTickCount64();
            if(index==0)Volatile.Write(ref *(long*)(p+56),now);
            float* ring=(float*)(p+64);
            for(int i=0;i+1<input.Length;i+=2)
            {
                float value=(input[i]+input[i+1])*.5f;
                ring[(int)(index++ & Mask)]=float.IsFinite(value)?Math.Clamp(value,-1,1):0;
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
            client?.Flush();
            Array.Clear(mono);
            if(p==null)return;
            Interlocked.Exchange(ref *(int*)p,0);
            Interlocked.Increment(ref *(int*)(p+4));
            Volatile.Write(ref *(long*)(p+8),index=0);
            Volatile.Write(ref *(long*)(p+16),0);
            Volatile.Write(ref *(long*)(p+56),0);
            new Span<byte>(p+64,LegacyLength-64).Clear();
        }
    }

    public void Dispose()
    {
        lock(sync)
        {
            enabled=false;
            Flush();
            client?.Dispose(); client=null;
            if(p!=null)view!.SafeMemoryMappedViewHandle.ReleasePointer();
            p=null;
            view?.Dispose(); view=null;
            file?.Dispose(); file=null;
            legacyOwner?.Dispose(); legacyOwner=null;
        }
    }
}
