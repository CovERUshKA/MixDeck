using static MixDeck.L;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Interop;
using System.Diagnostics;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.IO;

namespace MixDeck;

public partial class MainWindow
{
    void RefreshDevices()
    {
        refreshing=true;
        try
        {
            var microphones=AudioEngine.Devices(true);
            var listeners=AudioEngine.Devices(false);
            MicDevice.ItemsSource=microphones;
            MicDevice.SelectedItem=microphones.FirstOrDefault(x=>MicSetup.GuidOf(x.Id)==MicSetup.Selected)
                ?? microphones.FirstOrDefault(x=>x.Id==prefs.Input) ?? microphones.FirstOrDefault(x=>x.IsDefault) ?? microphones.FirstOrDefault();
            var none=new AudioDevice("",T("NoMonitor"),false);
            MonitorDevice.ItemsSource=new[]{none}.Concat(listeners).ToList();
            MonitorDevice.SelectedItem=OutputDefault(listeners,none);
        }
        catch(Exception ex){Notify(T("NoDevicesError")+" "+ex.Message);}
        finally { refreshing=false; }
        Connect(); ConfigureMonitor();
    }
    AudioDevice OutputDefault(IReadOnlyList<AudioDevice> choices, AudioDevice none)
    {
        var physical=choices.Where(x=>!x.Name.Contains("CABLE",StringComparison.OrdinalIgnoreCase)).ToList();
        return prefs.Output=="" ? none : choices.FirstOrDefault(x=>x.Id==prefs.Output)
              ?? physical.FirstOrDefault(x=>x.IsDefault) ?? physical.FirstOrDefault() ?? none;
    }
    void MicChange(object s,SelectionChangedEventArgs e)
    {
        if(!ready||refreshing)return;
        prefs.Input=Input?.Id;
        Connect();SaveLater();
    }
    void MonitorChange(object s,SelectionChangedEventArgs e)
    {
        if(!ready||refreshing)return;
        prefs.Output=Output?.Id;
        ConfigureMonitor(); UpdateLevels(); SaveLater();
    }
    void ConfigureMonitor()
    {
        if(!ready)return;
        try {engine.Configure(Output?.Id is {Length:>0} id?id:null);}
        catch(Exception ex){ Notify(ex.Message); }
        Monitor.IsEnabled=Output?.Id is {Length:>0};
    }
    void Connect()
    {
        bridge.Enable(false);bridge.Dispose();hasRoute=false;
        try
        {
            if(Input!=null && MicSetup.Configured(MicSetup.GuidOf(Input.Id)))
            {
                bridge.Connect(MicSetup.Data);
                hasRoute=true;
            }
        }
        catch(Exception ex){Notify(T("ConnectFailed")+" "+ex.Message);}
        Send.IsEnabled=hasRoute;
        Send.IsChecked=hasRoute && prefs.Send;
        CheckLabels();
        UpdateLevels();Tick();
    }
    void CheckLabels()
    {
        CheckText.Text=hasRoute?T("CheckSignal"):T("ConnectMic");
        Check.ToolTip=hasRoute?T("CheckHint"):T("ConnectHint");
    }
    void LevelsChanged(object s,RoutedPropertyChangedEventArgs<double> e)
    {
        if(!ready)return;
        UpdateLevels(); SaveLater();
    }
    void ApplyLevels(object s,RoutedEventArgs e)
    {
        prefs.Send=Send.IsChecked==true;
        UpdateLevels();Tick();SaveLater();
    }
    void UpdateLevels()
    {
        if(!ready||probing)return;
        bool send=hasRoute && Send.IsChecked==true;
        Music.IsEnabled=send;
        Voice.IsEnabled=send && Music.Value>0;
        MusicNumber.Text=$"{Music.Value:0}%";
        VoiceNumber.Text=$"{Voice.Value:0}%";
        MonitorNumber.Text=Output?.Id is {Length:>0}?$"{Monitor.Value:0}%":T("Off");
        engine.MonitorGain=(float)Monitor.Value/100;
        bridge.SetLevels((float)Music.Value/100,(float)Voice.Value/100);
        bridge.SetDucking(send && prefs.AutoDuck && Music.Value>0 && Voice.Value>0,prefs.DuckDepth,prefs.DuckThreshold);
        bridge.Enable(send && Music.Value>0);
    }
    void CheckClick(object s,RoutedEventArgs e)
    {
        if(busy)return;
        if(!hasRoute) {SettingsClick(s,e);return;}
        Dialog(T("CheckSignal"), T("ProbeMessage",Input?.Name),
            (T("Cancel"),false,CloseDialog),(T("Check"),true,RunProbe));
    }
    async void RunProbe()
    {
        if(!hasRoute||busy||Input==null)return;
        CloseDialog();
        engine.Pause();bridge.Flush();
        busy=probing=true;
        Page.IsEnabled=false;
        bridge.SetLevels(1,1);
        bridge.SetDucking(false,0,0);
        bridge.Enable(true);
        Tick();
        string result;
        lastTestId=Input.Id;
        lastTestOk=false;
        try
        {
            bool detected=await MicProbe.CheckAsync(Input.Id,bridge.Push,lifetime.Token);
            lastTestOk=detected;
            result=detected ? T("Detected",Input.Name) :
                bridge.Active?T("WeakSignal"):
                T("NoSignal");
        }
        catch(OperationCanceledException){return;}
        catch(Exception ex){result=ex.Message;}
        finally
        {
            busy=probing=false;
            if(!closing){Page.IsEnabled=true;bridge.Flush();UpdateLevels();Tick();}
        }
        if(!closing)Dialog(T("Result"),result,(T("Done"),true,CloseDialog));
    }
    void SettingsClick(object s,RoutedEventArgs e)
    {
        if(busy)return;
        Guid? attached=MicSetup.Selected;
        bool selected=attached!=null && Input!=null && MicSetup.GuidOf(Input.Id)==attached;
        string activeName=MicDevice.Items.Cast<AudioDevice>().FirstOrDefault(d=>MicSetup.GuidOf(d.Id)==attached)?.Name??T("UnavailableName");
        var text=attached!=null ? T("Attached",activeName) :
            T("NotAttached",Input?.Name??T("NoDevices"));
        if(attached!=null && !selected)text+="\n\n"+T("ChangeMic");
        text+="\n\n"+T("SetupInfo");
        var actions=new List<(string,bool,Action)>();
        if(attached!=null)actions.Add((T("Disconnect"),false,()=>Setup(false)));
        actions.Add((T("Refresh"),false,()=>{CloseDialog();RefreshDevices();}));
        if(attached==null && Input!=null)actions.Add((T("Connect"),true,()=>Setup(true)));
        else actions.Add((T("Done"),true,CloseDialog));
        Dialog(T("MicSetupTitle"),text,actions.ToArray());
    }
    async void Setup(bool attach,bool upgrade=false)
    {
        Guid? guid=attach?Input==null?null:MicSetup.GuidOf(Input.Id):MicSetup.Selected;
        if(guid==null || busy)return;
        CloseDialog();
        busy=true;
        lastTestId=null;
        engine.Pause();engine.Configure(null);
        bridge.Enable(false);bridge.Dispose();
        Page.IsEnabled=false;
        try
        {
            // Give an idle mixer time to close. The elevated helper checks again
            // before making any change to the shared effect or its backing file.
            for(int i=0; Mutex.TryOpenExisting(MicBridge.MixerMutex,out var owner); ++i)
            {
                owner.Dispose();
                if(i>=55)throw new InvalidOperationException(T("MixerBusy"));
                await Task.Delay(100);
                if(closing)return;
            }
            var psi=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=true,Verb="runas"};
            psi.ArgumentList.Add(upgrade?"--upgrade":attach?"--link":"--unlink");
            psi.ArgumentList.Add(guid.Value.ToString("D"));
            using var p=Process.Start(psi) ?? throw new Exception(T("SetupFailed"));
            await p.WaitForExitAsync();
            if(p.ExitCode==0)Notify(upgrade?T("Upgraded"):attach?T("Connected"):T("Disconnected"));
        }
        catch(Win32Exception ex) when(ex.NativeErrorCode==1223){ Notify(T("Cancelled")); }
        catch(Exception ex){Notify(ex.Message);}
        finally
        {
            busy=false;
            if(!closing){Page.IsEnabled=true; RefreshDevices();}
        }
    }

    void Dialog(string title,string text,params (string Name,bool Primary,Action Run)[] buttons)
    {
        ++dialogId;
        updatesVisible=false;
        DialogHeading.Text=title;DialogText.Text=text;
        KeyList.Visibility=Visibility.Collapsed;
        KeyList.Children.Clear();
        DialogButtons.Children.Clear();
        foreach(var b in buttons)
        {
            var element=new Button{Content=b.Name,Margin=new Thickness(7,0,0,0)};
            if(b.Primary)element.Style=(Style)FindResource("Primary");
            element.Click+=(_,_)=>b.Run();
            DialogButtons.Children.Add(element);
        }
        Keyboard.ClearFocus();
        Overlay.Visibility=Visibility.Visible;
    }
    void CloseDialog(){++dialogId;updatesVisible=false;Overlay.Visibility=Visibility.Collapsed;FinishEdit();}
    void Dismiss(object s,RoutedEventArgs e)=>CloseDialog();
    void Shortcuts(object s,RoutedEventArgs e)
    {
        string msg=prefs.Keys?T("KeysOn"):T("KeysDisabled");
        Dialog(T("Hotkeys"),msg,
            (prefs.Keys?T("DisableKeys"):T("EnableKeys"),false,()=>{
                prefs.Keys=!prefs.Keys;RegisterKeys();SaveLater();CloseDialog();
            }),(T("Done"),true,CloseDialog));
        KeyList.Visibility=Visibility.Visible;
        void Hint(string key,string action)
        {
            var line=new DockPanel{Margin=new Thickness(0,4,0,4)};
            line.Children.Add(Ink(new TextBlock{Text=key,Width=153,TextWrapping=TextWrapping.Wrap,FontWeight=FontWeights.SemiBold}, "Mint"));
            line.Children.Add(new TextBlock{Text=action,TextWrapping=TextWrapping.Wrap});
            KeyList.Children.Add(line);
        }
        Hint(T("TrackKey"),T("RestartTrack"));
        Hint("Ctrl + Alt + 0",T("StopMusic"));
        KeyList.Children.Add(Ink(new TextBlock{Text=T("InWindow"),Margin=new Thickness(0,14,0,7)}, "Sub"));
        Hint(T("Space"),T("PlayPause"));
        Hint("Esc",T("StopSearch"));
        Hint("Ctrl + O",T("AddFiles"));
        Hint("Ctrl + F",T("Search"));
        Hint(T("Arrows"),T("Seek"));
        KeyList.Children.Add(Ink(new TextBlock{Text=T("KeysHelp"),TextWrapping=TextWrapping.Wrap,FontSize=13,Margin=new Thickness(0,13,0,0)}, "Sub"));
    }
    void KeyInput(object s,KeyEventArgs e)
    {
        if(busy)return;
        if(editingSong!=null){CaptureShortcut(e);return;}
        if(Overlay.Visibility==Visibility.Visible)
        {
            if(e.Key==Key.Escape){CloseDialog();e.Handled=true;}
            else if(!Overlay.IsKeyboardFocusWithin)e.Handled=true;
            return;
        }
        if(ThemeOptions.IsKeyboardFocusWithin && e.Key is Key.Space or Key.Left or Key.Right or Key.Up or Key.Down)return;
        if(MicDevice.IsDropDownOpen||MonitorDevice.IsDropDownOpen||LanguageChoice.IsDropDownOpen)return;
        if(e.Key==Key.Escape && Wave.IsMouseCaptured)return;
        if(e.Key==Key.Escape)
        {
            if(SearchBar.Visibility==Visibility.Visible)HideSearch();else StopClick(null,null);
            e.Handled=true;
        }
        else if(Keyboard.Modifiers==ModifierKeys.Control && e.Key==Key.O){Pick();e.Handled=true;}
        else if(Keyboard.Modifiers==ModifierKeys.Control && e.Key==Key.F && list.Count>0)
        { if(SearchBar.Visibility==Visibility.Collapsed)SearchClick(s,e);else Search.Focus();e.Handled=true; }
        else if(Search.IsKeyboardFocused && e.Key==Key.Enter && Tracks.Items.Count>0)
        {SelectSong((Song)Tracks.Items[0],true);e.Handled=true;}
        else if(!Search.IsKeyboardFocused && e.Key==Key.Space && Keyboard.Modifiers==ModifierKeys.None)
        {if(!e.IsRepeat)TogglePlay();e.Handled=true;}
    }
}

