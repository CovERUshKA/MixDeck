using static MixDeck.L;
using System.Windows;
using System.Diagnostics;
using System.ComponentModel;

namespace MixDeck;

public partial class App : Application
{
    Mutex? single;
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        if(e.Args is ["--link" or "--unlink", var arg] && Guid.TryParse(arg,out Guid device))
        {
            L.Use(Options.Read().Language);
            int rc=0;
            try
            {
                if(e.Args[0]=="--link") MicSetup.Attach(device);
                else if(device==MicSetup.Selected) MicSetup.Detach();
                else throw new InvalidOperationException(T("MicChanged"));
                rc=2;
                RestartAudio();
                if(e.Args[0]=="--unlink") MicSetup.RemoveFilesIfFree();
                rc=0;
            }
            catch(Exception ex)
            {
                MessageBox.Show(rc==2 ? T("Restart")+"\n\n"+ex.Message : ex.Message,
                    "MixDeck",MessageBoxButton.OK,MessageBoxImage.Warning);
                if(rc==0) rc=1;
            }
            Shutdown(rc);
            return;
        }
        single=new Mutex(true,@"Local\MixDeck_Pad_4499E87F",out bool primary);
        if(!primary)
        {
            L.Use(Options.Read().Language);
            MessageBox.Show(T("AlreadyOpen"),"MixDeck");
            Shutdown(); return;
        }
        var window=new MainWindow(e.Args);
        MainWindow=window;
        window.Show();
    }
    private static void RestartAudio()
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
        for(int i=0;i<20;i++)
        {
            Thread.Sleep(500);
            int start=Run("start");
            if(start==0) { Thread.Sleep(2000); return; }
            if(start is not (1056 or 1061)) throw new Win32Exception(start);
        }
        throw new TimeoutException(T("AudioService"));
    }
    protected override void OnExit(ExitEventArgs e)
    {
        single?.Dispose();
        base.OnExit(e);
    }
}
