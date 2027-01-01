using static MixDeck.L;
using System.Windows;
using System.Diagnostics;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace MixDeck;

public partial class App : Application
{
    Mutex? single;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if(e.Args is ["--mix-hub"])
        {
            // A running hub can keep the portable executable mapped during an update.
            using var running=new Mutex(false,UpdateInstaller.HostMutex);
            Shutdown(SharedMic.MixHub.Run());
            return;
        }
        if(e.Args is ["--self-check"])
        {
            try
            {
                var check = new MainWindow([], new Options());
                check.ApplyTheme("light");
                check.ApplyTheme("dark");
                check.ApplyTheme("system");
                using var module=typeof(App).Assembly.GetManifestResourceStream("MixDeckMic.dll");
                Shutdown(module?.Length>10000 && L.Read("ru").ContainsKey("MixerBusy") ? 0 : 2);
            }
            catch { Shutdown(1); }
            return;
        }
        if(e.Args.FirstOrDefault()==UpdateInstaller.Switch)
        {
            try
            {
                if(MicSetup.IsAdmin)throw new InvalidOperationException();
                UpdateInstaller.Finish(e.Args);
                Shutdown(0);
            }
            catch
            {
                L.Use(Options.Read().Language);
                Appearance.Notice(T("UpdateFailed"));
                Shutdown(1);
            }
            return;
        }
        if(e.Args is ["--link" or "--unlink" or "--upgrade", var arg] && Guid.TryParse(arg,out Guid device))
        {
            L.Use(Options.Read().Language);
            int rc=0;
            try
            {
                using var setup=new Mutex(false,@"Global\MixDeck_VoxLane_Setup_4499E87F",out bool primarySetup);
                using var mixer=new Mutex(false,MicBridge.MixerMutex,out bool idle);
                if(!primarySetup || !idle)throw new InvalidOperationException(T("MixerBusy"));
                bool upgrade=e.Args[0]=="--upgrade";
                if(upgrade) MicSetup.VerifyUpgrade(device);
                else if(e.Args[0]=="--link") MicSetup.Attach(device);
                else if(device==MicSetup.Selected) MicSetup.Detach();
                else throw new InvalidOperationException(T("MicChanged"));
                bool changed=!upgrade;
                try { RestartAudio(upgrade ? ()=>{MicSetup.Upgrade(device);changed=true;} : null); }
                catch { if(changed)rc=2;throw; }
                if(e.Args[0]=="--unlink") MicSetup.RemoveFilesIfFree();
                rc=0;
            }
            catch(Exception ex)
            {
                Appearance.Notice(rc==2 ? T("Restart")+"\n\n"+ex.Message : ex.Message);
                if(rc==0) rc=1;
            }
            Shutdown(rc);
            return;
        }
        // The hub owns the legacy writer mutex. Only the player window is single-instance.
        single=new Mutex(true,@"Local\MixDeck_UI_4499E87F",out bool primary);
        if(!primary)
        {
            L.Use(Options.Read().Language);
            Appearance.Notice(T("AlreadyOpen"));
            Shutdown(); return;
        }
        var window=new MainWindow(e.Args);
        MainWindow=window;
        window.Show();
    }
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern IntPtr OpenSCManager(string? machine,string? database,uint access);
    [DllImport("advapi32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern IntPtr OpenService(IntPtr manager,string service,uint access);
    [DllImport("advapi32.dll",SetLastError=true)]
    static extern bool QueryServiceStatus(IntPtr service,[Out] uint[] status);
    [DllImport("advapi32.dll")]
    static extern bool CloseServiceHandle(IntPtr handle);

    // sc.exe issues a request. Wait for the service to actually release the
    // capture graph before replacing either file or asking Windows to start it.
    private static void WaitForAudio(uint state)
    {
        var manager=OpenSCManager(null,null,1); // SC_MANAGER_CONNECT
        if(manager==IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
        IntPtr service=IntPtr.Zero;
        try
        {
            service=OpenService(manager,"Audiosrv",4); // SERVICE_QUERY_STATUS
            if(service==IntPtr.Zero)throw new Win32Exception(Marshal.GetLastWin32Error());
            var status=new uint[7]; // SERVICE_STATUS
            for(int i=0;i<80;i++)
            {
                if(!QueryServiceStatus(service,status))throw new Win32Exception(Marshal.GetLastWin32Error());
                if(status[1]==state)return;
                Thread.Sleep(125);
            }
            throw new TimeoutException(T("AudioService"));
        }
        finally
        {
            if(service!=IntPtr.Zero)CloseServiceHandle(service);
            CloseServiceHandle(manager);
        }
    }

    private static void RestartAudio(Action? upgrade=null)
    {
        int Run(string action)
        {
            using var p=Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"sc.exe"),action+" Audiosrv")
                {UseShellExecute=false, CreateNoWindow=true})!;
            p.WaitForExit();
            return p.ExitCode;
        }
        int stop=Run("stop");
        if(stop!=0 && stop!=1062) throw new Win32Exception(stop);
        try
        {
            WaitForAudio(1); // SERVICE_STOPPED
            if(upgrade!=null)
                for(int i=0;;i++)
                {
                    Thread.Sleep(400);
                    try { upgrade(); break; }
                    catch(System.IO.IOException ex) when((ex.HResult & 0xffff) is 32 or 33 && i<10) { }
                }
        }
        finally
        {
            bool running=false;
            for(int i=0;i<20;i++)
            {
                Thread.Sleep(500);
                int start=Run("start");
                if(start==0 || (start==1056 && i>=3)) { WaitForAudio(4);Thread.Sleep(1200); running=true;break; }
                if(start is not (1056 or 1061)) throw new Win32Exception(start);
            }
            if(!running)throw new TimeoutException(T("AudioService"));
        }
    }
    protected override void OnExit(ExitEventArgs e)
    {
        single?.Dispose();
        base.OnExit(e);
    }
}
