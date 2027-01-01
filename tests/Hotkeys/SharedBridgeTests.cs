using MixDeck;
using SharedMic;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

// Real pipe and producer code, isolated mutex and fake effect file. No audio devices.
internal static class SharedBridgeTests
{
    [DllImport("kernel32.dll")] private static extern long GetTickCount64();
    private static void Check(bool ok,string name)
    {
        if(!ok)throw new Exception("Mixer: "+name);
    }

    internal static void Run(DirectoryInfo dir)
    {
        string key="MixDeck.Test."+Guid.NewGuid().ToString("N"), mutex=@"Local\"+key;
        using var bridge=new MicBridge();
        using(var file=Create(dir,"legacy.dat",MicBridge.LegacyLength))
        using(var map=Mapping(file))
        using(var data=map.CreateViewAccessor())
        {
            bridge.ConnectLegacy(file.Name,mutex);
            Check(!bridge.SupportsDucking,"legacy protocol");
            bridge.SetDucking(true,70,-38);
            bridge.Enable(true);
            bridge.Push([.3f,.5f],0,2);
            Check(data.ReadSingle(64)==.4f,"legacy stereo to mono");
            bridge.Flush();
            Check(data.ReadSingle(64)==0 && file.Length==65600,"legacy flush");
            bridge.Dispose();
        }

        using var fake=Create(dir,"current.dat",MicBridge.Length);
        using var shared=Mapping(fake);
        using var view=shared.CreateViewAccessor();
        view.Write(24,.431f); view.Write(28,.273f); view.Write(65600,13);
        ThreadPool.SetMinThreads(8,8);
        var host=Task.Run(()=>MixHub.RunTest(fake.Name,key,mutex,750));
        float Last()=>view.ReadSingle(64+4*((view.ReadInt64(8)-1)&16383));
        var track=Enumerable.Repeat(.4f,4800).ToArray();
        var speech=Enumerable.Repeat(.2f,2400).ToArray();
        try
        {
            bridge.ConnectClient(new MixClient(key));
            using var phone=new MixClient(key){Role=MixRole.Voice};
            Check(bridge.SupportsDucking,"current protocol");
            bridge.SetLevels(.5f,.1f);
            bridge.SetDucking(true,75,-20);
            bridge.Enable(true);

            // Repeat until the telemetry interval elapses, allowing for CI scheduling jitter.
            void Expect(string title,bool withVoice,Func<bool> condition)
            {
                for(int i=0;i<60;i++)
                {
                    if(withVoice)phone.Push(speech);
                    bridge.Push(track,0,track.Length);
                    view.Write(40,.81f);
                    view.Write(44,48000);
                    view.Write(65604,1f);
                    view.Write(32,GetTickCount64());
                    view.Write(48,GetTickCount64());
                    Thread.Sleep(30);
                    if(i>=6 && condition())return;
                }
                throw new Exception($"Mixer: {title}. Output {Last()}, duck {bridge.DuckGain}, voice {bridge.VoicePeak}");
            }
            // Speech .2 before the voice fader triggers ducking. Final mix is .02 + .05.
            Expect("voice and music",true,()=>bridge.Active && bridge.Mixing && bridge.VoiceActive &&
                Math.Abs(bridge.VoicePeak-.2f)<.001f && Math.Abs(bridge.DuckGain-.25f)<.001f &&
                Math.Abs(Last()-.07f)<.0002f && view.ReadInt32(65600)==0);
            bridge.Enable(false);
            Expect("music stop preserves voice",true,()=>Math.Abs(Last()-.2f)<.0002f);
            phone.Flush();
            bridge.Enable(true);
            Expect("native duck settings",false,()=>!bridge.VoiceActive && Math.Abs(Last()-.2f)<.0002f &&
                view.ReadInt32(65600)==(75|(20<<8)));
            bridge.SetDucking(false,0,0);
            Expect("probe bypass",false,()=>view.ReadInt32(65600)==0);
            bridge.Flush();
            Check(SpinWait.SpinUntil(()=>view.ReadInt64(8)==0 && view.ReadInt32(65600)==13,2000),"flush and restore");
            Check(view.ReadSingle(64)==0 && fake.Length==65608,"v2 ring erased");
        }
        finally
        {
            bridge.Dispose();
            Check(host.Wait(6500) && host.Result==0,"isolated host shutdown");
        }
        Console.WriteLine("PASS: concurrent voice and music, voice meter, auto duck before fader, independent stop and restoration");
    }
    private static FileStream Create(DirectoryInfo dir,string name,int size)
    {
        var file=new FileStream(Path.Combine(dir.FullName,name),FileMode.CreateNew,FileAccess.ReadWrite,
            FileShare.ReadWrite|FileShare.Delete);
        file.SetLength(size);
        return file;
    }
    private static MemoryMappedFile Mapping(FileStream file)=>MemoryMappedFile.CreateFromFile(file,null,0,
        MemoryMappedFileAccess.ReadWrite,HandleInheritability.None,true);
}
