using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using static MixDeck.L;

namespace MixDeck;

public partial class MainWindow
{
    readonly DispatcherTimer updateTimer=new(){Interval=TimeSpan.FromSeconds(15)};
    bool updatesVisible, restartRequested, checkingInBackground;
    CancellationTokenSource? updateRequest;
    UpdateOffer? offered;
    UpdateInstaller? staged;
    Task? pendingWrite;
    bool waitingForDownload;
    string updateState="";
    int percent;
    TextBlock? updateText;
    ProgressBar? updateProgress;
    readonly bool msiInstall=UpdateInstaller.IsMsiInstall(Environment.ProcessPath);
    bool CanUpdate=>UpdateInstaller.Published && !msiInstall && !MicSetup.IsAdmin;

    void StartUpdateSchedule()
    {
        UpdateBadge();
        if(!UpdateInstaller.Published)return;
        updateTimer.Tick+=(_,_)=>{
            updateTimer.Interval=TimeSpan.FromHours(6);
            if(prefs.AutomaticUpdates)
                RequestUpdate(true);
        };
        if(prefs.AutomaticUpdates)updateTimer.Start();
    }
    void UpdateBadge()
    {
        bool available=offered!=null;
        string version=offered?.Version.ToString(3)??"";
        string label=available?T("UpdateFound",version):T("CheckUpdates");
        if (available) UpdatesButton.SetResourceReference(Control.BackgroundProperty, "Mint");
        else UpdatesButton.Background=Brushes.Transparent;
        UpdateIcon.Text=available?"\uE896":"\uE895";
        Ink(UpdateIcon, available ? "OnMint" : "Sub");
        Ink(UpdateCaption, available ? "OnMint" : "Fg");
        UpdateCaption.Text=available?"v"+version:T("CheckUpdates");
        UpdateCaption.FontWeight=available?FontWeights.Bold:FontWeights.SemiBold;
        UpdatesButton.ToolTip=label;
        System.Windows.Automation.AutomationProperties.SetName(UpdatesButton,label);
    }

    void UpdatePreference(bool enable)
    {
        prefs.AutomaticUpdates=enable;
        if(!enable)
        {
            updateTimer.Stop();
            if(checkingInBackground)CancelUpdate();
            if(updateRequest==null && offered==null)updateState="";
        }
        else if(UpdateInstaller.Published)
        {
            updateTimer.Interval=TimeSpan.FromHours(6);
            updateTimer.Start();
            if(staged==null && updateRequest==null)RequestUpdate(true);
        }
        Save();
        ShowUpdates();
    }
    void UpdatesClick(object sender,RoutedEventArgs e)
    {
        if(busy)return;
        ShowUpdates();
        if(offered==null && updateRequest==null)RequestUpdate(false);
    }
    void ShowUpdates()
    {
        if(closing || busy)return;
        var buttons=new List<(string,bool,Action)>
        {
            (T("ReleasePage"),msiInstall && offered!=null,()=>Safe(()=>Process.Start(new ProcessStartInfo(
                "https://github.com/CovERUshKA/MixDeck/releases/latest"){UseShellExecute=true})))
        };
        if(updateRequest!=null)
            buttons.Add((T("Cancel"),false,CancelUpdate));
        else if(staged!=null)
            buttons.Add((T("InstallRestart"),true,()=>{if(Save()){restartRequested=true;Close();}}));
        else if(offered!=null && CanUpdate)
            buttons.Add((T("Download"),true,()=>RequestUpdate(false,offered)));
        else if(UpdateInstaller.Published)
            buttons.Add((T("CheckNow"),true,()=>RequestUpdate(false)));
        string build=UpdateInstaller.Standalone?"MixDeck-Standalone.exe":"MixDeck.exe";
        Dialog(T("Updates"),"MixDeck  "+UpdateInstaller.Current.ToString(3)+"   ·   Windows x64",buttons.ToArray());
        updatesVisible=true;
        KeyList.Visibility=Visibility.Visible;
        ToggleRow(T("AutoUpdates"),prefs.AutomaticUpdates,UpdatePreference);
        Detail(T("UpdateHelp"));
        if(msiInstall)Detail(T("UpdateMsi"),"Violet");
        if(staged!=null && bridge.VoiceActive)Detail(T("MixerBusy"),"Violet");
        if(offered!=null && !msiInstall)Detail($"{build}    ·    {offered.Size/1048576d:0.0} MB");
        updateText=Detail("","Mint",14);
        updateText.Margin=new Thickness(0,16,0,6);
        updateProgress=new ProgressBar { Height=5,Maximum=100,BorderThickness=new Thickness(0) };
        updateProgress.SetResourceReference(Control.ForegroundProperty, "Mint");
        updateProgress.SetResourceReference(Control.BackgroundProperty, "Edge");
        KeyList.Children.Add(updateProgress);
        RenderUpdateState();
    }
    void CancelUpdate()
    {
        updateRequest?.Cancel();
        updateRequest=null;
        checkingInBackground=false;
        updateState=offered==null?"":"UpdateFound";
        UpdateBadge();
        ShowUpdates();
    }
    void RenderUpdateState()
    {
        if(!updatesVisible || updateText==null || updateProgress==null)return;
        bool loading=updateState=="Downloading";
        string version=offered?.Version.ToString(3)??"";
        updateText.Text=!UpdateInstaller.Published ? T("UpdateNormal") :
            msiInstall && offered!=null ? T("UpdateFound",version) :
            !CanUpdate && offered!=null ? T("UpdateFound",version)+" "+T("UpdateNormal") :
            staged!=null ? T("UpdateManual",version) :
            updateState!="" ? T(updateState,version)+(loading?$"   {percent}%":"") :
            !prefs.AutomaticUpdates ? T("UpdateDisabled") : "";
        updateProgress.Visibility=loading?Visibility.Visible:Visibility.Collapsed;
        updateProgress.Value=percent;
    }

    async void RequestUpdate(bool automatic,UpdateOffer? chosen=null)
    {
        if(!UpdateInstaller.Published || closing || waitingForDownload || updateRequest!=null || staged!=null ||
            (automatic&&!prefs.AutomaticUpdates) || (chosen!=null && (!CanUpdate || automatic)))return;
        using var request=CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        checkingInBackground=automatic;
        updateRequest=request;
        using var feed=new UpdateFeed();
        updateState="Checking";
        if(updatesVisible)ShowUpdates();
        try
        {
            var offer=chosen??await feed.CheckAsync(UpdateInstaller.Current,UpdateInstaller.Standalone,request.Token);
            request.Token.ThrowIfCancellationRequested();
            offered=offer;
            prefs.LastUpdateCheck=DateTimeOffset.UtcNow;
            SaveLater();
            if(offer==null){updateState="UpToDate";return;}
            // Only a click on Download supplies an offer. Scheduled checks
            // never fetch an executable or interrupt playback.
            if(chosen==null){updateState="UpdateFound";return;}
            var job=new UpdateInstaller(Environment.ProcessPath!);
            updateState="Downloading";percent=0;
            RenderUpdateState();
            var progress=new Progress<double>(p=>{
                if(updateRequest!=request || closing)return;
                percent=(int)Math.Round(p*100);RenderUpdateState();
            });
            pendingWrite=feed.DownloadAsync(offer,job.Staged,progress,request.Token);
            await pendingWrite;
            if(request.IsCancellationRequested){job.Discard();return;}
            staged=job;
            updateState="UpdateManual";
            if(!updatesVisible && Overlay.Visibility!=Visibility.Visible && !busy)
                Notify(T("UpdateManual",offer.Version.ToString(3)));
        }
        catch(Exception ex)
        {
            if(request.IsCancellationRequested)return;
            updateState=ex switch {
                InvalidDataException=>"UpdateInvalid",
                HttpRequestException {StatusCode:HttpStatusCode.NotFound}=>"UpdateEmpty",
                HttpRequestException or OperationCanceledException=>"UpdateOffline",
                _=>"UpdateFailed"
            };
            if(!automatic && ex is InvalidDataException)offered=null;
        }
        finally
        {
            if(request==updateRequest)
            {
                updateRequest=null;
                checkingInBackground=false;
                if(!closing)UpdateBadge();
                if(updatesVisible && !closing)ShowUpdates();
            }
        }
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        if(e.Cancel)return;
        if(waitingForDownload){ e.Cancel=true;return; }
        if(pendingWrite is {IsCompleted:false} writing)
        {
            e.Cancel=true;
            waitingForDownload=true;
            Page.IsEnabled=false;
            updateRequest?.Cancel();
            CloseAfterDownload(writing);
        }
    }

    async void CloseAfterDownload(Task writing)
    {
        try { await writing; } catch(Exception) { /* RequestUpdate handles errors. */ }
        await Dispatcher.Yield(DispatcherPriority.Background);
        waitingForDownload=false;
        if(!closing)Close();
    }
    void FinishUpdates(bool saved)
    {
        updateTimer.Stop();
        if(staged==null || offered==null)return;
        if(!saved || !restartRequested || !CanUpdate)
        {
            staged.Discard();
            return;
        }
        try { staged.Start(offered); }
        catch
        {
            staged.Discard();
            Appearance.Notice(T("UpdateFailed"), prefs.Theme);
        }
    }
}
