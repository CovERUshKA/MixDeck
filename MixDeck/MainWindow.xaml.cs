using static MixDeck.L;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace MixDeck;

public partial class MainWindow : Window
{
    readonly AudioEngine engine=new();
    readonly MicBridge bridge=new();
    readonly Options prefs;
    readonly ObservableCollection<Song> list=new();
    readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(50)};
    readonly DispatcherTimer toastTimer=new(){Interval=TimeSpan.FromSeconds(4)};
    readonly DispatcherTimer saveTimer=new(){Interval=TimeSpan.FromMilliseconds(550)};
    readonly CancellationTokenSource lifetime=new();
    readonly SemaphoreSlim readers=new(2);
    readonly string[] initial;
    CancellationTokenSource? scan;
    Song? current;
    bool ready, selecting, closing, busy, probing, refreshing, hasRoute;
    bool? shownPlay;
    static readonly Geometry Tri=Geometry.Parse("M 1 1 L 15 9 L 1 17 Z");
    static readonly Geometry Bars=Geometry.Parse("M 0 0 H 5 V 16 H 0 Z M 9 0 H 14 V 16 H 9 Z");
    static readonly string[] Formats={".mp3",".wav",".flac",".m4a",".aac",".wma"};
    static readonly StringComparer Paths=StringComparer.OrdinalIgnoreCase;
    static TextBlock Ink(TextBlock text, string key)
    {
        text.SetResourceReference(TextBlock.ForegroundProperty, key);
        return text;
    }
    AudioDevice? Input=>MicDevice.SelectedItem as AudioDevice;
    AudioDevice? Output=>MonitorDevice.SelectedItem as AudioDevice;
    public MainWindow(string[] args) : this(args, Options.Read()) { }

    internal MainWindow(string[] args, Options options)
    {
        prefs=options;
        initial=args;
        Appearance.Apply(prefs.Theme);
        var language=L.Use(prefs.Language);
        InitializeComponent();
        ApplyTheme(prefs.Theme);
        Appearance.Watch(this, () => prefs.Theme, () => ApplyTheme("system"));
        SizeChanged += (_, e) => HeaderWidth(e.NewSize.Width);
        LanguageChoice.ItemsSource=L.Languages;
        LanguageChoice.SelectedItem=language;
        var area=SystemParameters.WorkArea;
        Width=Math.Min(Width,area.Width-16);
        Height=Math.Min(Height,area.Height-18);
        HeaderWidth(Width);
        StateChanged+=(_,_)=>{
            Page.Margin=WindowState==WindowState.Maximized?new Thickness(7):new Thickness(0);
            MaxBtn.Content=WindowState==WindowState.Maximized?"\uE923":"\uE922";
        };
        engine.Samples+=bridge.Push;
        engine.Ended+=()=>Dispatcher.InvokeAsync(()=>{if(!closing && !engine.IsPlaying){bridge.Flush(); Tick();}});
        engine.Faulted+=m=>Dispatcher.InvokeAsync(()=>{if(!closing)Notify(m);});
        Wave.SeekRequested+=ratio=>Safe(()=>{engine.Seek(ratio*engine.Duration);bridge.Flush(); Tick();});
        timer.Tick+=(_,_)=>Tick();
        toastTimer.Tick+=(_,_)=>{Toast.Visibility=Visibility.Collapsed; toastTimer.Stop();};
        saveTimer.Tick+=(_,_)=>Save();
    }
    void HeaderWidth(double width)
    {
        UpdateCaption.Visibility = width < 1040 ? Visibility.Collapsed : Visibility.Visible;
        HotkeysCaption.Visibility = width < 935 ? Visibility.Collapsed : Visibility.Visible;
    }

    internal void ApplyTheme(string mode)
    {
        prefs.Theme = Appearance.Normalize(mode);
        Appearance.Apply(prefs.Theme);
        var selected = prefs.Theme switch { "light" => ThemeLight, "dark" => ThemeDark, _ => ThemeSystem };
        selected.IsChecked = true;
        Wave.RefreshColors();
        OutputPeak.InvalidateVisual();
    }

    void ThemeChanged(object sender, RoutedEventArgs e)
    {
        if (!ready || closing || sender is not RadioButton { IsChecked: true, Tag: string mode } || mode == prefs.Theme)
            return;
        ApplyTheme(mode);
        Save();
    }

    void LanguageChanged(object sender,SelectionChangedEventArgs e)
    {
        if(!ready || LanguageChoice.SelectedItem is not L.Locale language)return;
        string previousError=T("Error");
        prefs.Language=L.Use(language.Code).Code;
        foreach(var song in list)song.RefreshLanguage(previousError);
        if(current==null){ TrackTitle.Text=T("NoTrack"); TrackState.Text=T("Player"); }
        System.Windows.Automation.AutomationProperties.SetName(Wave,T("Position"));
        // Refresh the silent output's display name without reopening either audio device.
        if(MonitorDevice.ItemsSource is List<AudioDevice> choices && choices.Count>0 && choices[0].Id=="")
        {
            refreshing=true;
            try
            {
                int index=MonitorDevice.SelectedIndex;
                var renamed=choices.ToList();
                renamed[0]=new AudioDevice("",T("NoMonitor"),false);
                MonitorDevice.ItemsSource=renamed;
                MonitorDevice.SelectedIndex=index;
            }
            finally { refreshing=false; }
        }
        if(!Monitor.IsEnabled) MonitorNumber.Text=T("Off");
        Toast.Visibility=Visibility.Collapsed;
        LoopStyle(); ShowLibrary(); CheckLabels(); UpdateBadge(); Tick();
        Save();
    }
    void Ready(object sender,RoutedEventArgs e)
    {
        if(ready) return;
        source=(HwndSource)PresentationSource.FromVisual(this)!;
        source.AddHook(HotKeyHook);
        Search.IsKeyboardFocusWithinChanged+=(_,_)=>RegisterKeys();
        Tracks.ItemsSource=list;
        CollectionViewSource.GetDefaultView(list).Filter=x=> x is Song s && s.Title.Contains(Search.Text.Trim(),StringComparison.CurrentCultureIgnoreCase);
        Music.Value=prefs.Music; Voice.Value=prefs.Voice; Monitor.Value=prefs.Monitor;
        prefs.DuckDepth=Math.Clamp(prefs.DuckDepth,1,100);
        prefs.DuckThreshold=Math.Clamp(prefs.DuckThreshold,-60,-20);
        DuckSwitch.IsChecked=prefs.AutoDuck;
        engine.Loop=prefs.Loop;
        LoopStyle();
        ready=true;
        RefreshDevices();
        AddFiles(prefs.Files??new(),prefs.Selected,restoring:true);
        if(initial.Length>0) AddFiles(initial);
        Tick(); timer.Start();
        StartUpdateSchedule();
    }
    protected override void OnClosed(EventArgs e)
    {
        closing=true;
        timer.Stop(); toastTimer.Stop(); saveTimer.Stop();
        lifetime.Cancel(); scan?.Cancel();
        UnregisterKeys();
        if(source!=null && !source.IsDisposed) source.RemoveHook(HotKeyHook);
        bool saved=ready && Save();
        engine.Dispose();
        bridge.Dispose();
        FinishUpdates(saved);
        base.OnClosed(e);
    }
    void Notify(string msg)
    {
        if(closing) return;
        ToastText.Text=msg;
        Toast.Visibility=Visibility.Visible;
        toastTimer.Stop(); toastTimer.Start();
    }
    void HideToast(object sender,MouseButtonEventArgs e) => Toast.Visibility=Visibility.Collapsed;
    void SaveLater() { if(!ready||closing)return; saveTimer.Stop();saveTimer.Start(); }
    bool Save()
    {
        saveTimer.Stop();
        prefs.Files=list.Select(x=>x.File).ToList();
        prefs.TrackHotkeys=list.ToDictionary(x=>x.File,x=>x.Binding,Paths);
        prefs.Selected=current?.File;
        prefs.Music=Music.Value; prefs.Voice=Voice.Value; prefs.Monitor=Monitor.Value;
        prefs.Loop=engine.Loop;
        if(prefs.Write())return true;
        if(!closing)Notify(T("SaveFailed"));
        return false;
    }
    void Safe(Action action)
    {
        try { action(); }
        catch(Exception ex){Notify(ex.Message);}
    }
    void Tick()
    {
        if(hasRoute && bridge.Failed && !probing)
        {
            bridge.Dispose();
            hasRoute=false;
            Send.IsEnabled=false;
            Send.IsChecked=false;
            CheckLabels();
            UpdateLevels();
            Notify(T("MixerLost"));
        }
        bool incoming=hasRoute && bridge.VoiceActive;
        VoiceBadge.Visibility=incoming ? Visibility.Visible : Visibility.Collapsed;
        if(incoming)
        {
            float peak=bridge.VoicePeak;
            VoiceReading.Text=peak>0.001f ? $"{20*Math.Log10(peak):0} dB" : "−∞ dB";
        }
        bool play=engine.IsPlaying;
        bool active=hasRoute && bridge.Active;
        bool sending=hasRoute && Send.IsChecked==true && Music.Value>0;
        bool mixed=active && bridge.Mixing && sending && play;
        string state=probing?T("Probing"): !hasRoute?T("NoRoute"): !sending?T("SendDisabled"):
                mixed?T("MusicInMic"):active?T("Active"): play?T("Waiting"):T("Ready");
        if(RouteState.Text!=state)
        {
            RouteState.Text=state;
            StatusLight.SetResourceReference(System.Windows.Shapes.Shape.FillProperty,
                probing ? "Violet" : !hasRoute || !sending ? "Sub" : play && !mixed ? "Warning" : "Mint");
        }
        OutputPeak.Update(active ? bridge.Peak : 0);
        var duck=mixed && prefs.AutoDuck ? bridge.DuckGain : 1f;
        DuckMeter.Text=duck<.99f ? $"−{(1f-duck)*100:0}%" : "";
        if(shownPlay!=play)
        {
            PlayGlyph.Data=play?Bars:Tri;
            PlayGlyph.Margin=play?new Thickness(0):new Thickness(1,0,0,0);
            shownPlay=play;
        }
        if(current!=null)
        {
            current.Glyph=play?"\uE769":"\uE768";
            double duration=engine.Duration, pos=engine.Position;
            Elapsed.Text=Song.Clock(pos);
            Wave.Progress=duration>0?pos/duration:0;
            TrackState.Text=play?(sending?T("Playing"):T("Listening")):pos>0.01 && pos<duration-.01?T("Paused"):T("Selected");
        }
    }

    void Pick()
    {
        if(busy)return;
        var d=new OpenFileDialog{Title=T("AddTracks"),Filter=T("AudioFiles")+"|*.mp3;*.wav;*.flac;*.aac;*.m4a;*.wma",Multiselect=true};
        choosingFiles=true;
        UnregisterKeys();
        try { if(d.ShowDialog(this)==true) AddFiles(d.FileNames); }
        finally { choosingFiles=false;RegisterKeys(); }
    }
    void AddClick(object sender,RoutedEventArgs e)=>Pick();
    void BlankClick(object sender,MouseButtonEventArgs e)=>Pick();
    void DragFiles(object sender,DragEventArgs e)
    {
        e.Effects=!busy && Overlay.Visibility!=Visibility.Visible && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled=true;
    }
    void DropFiles(object sender,DragEventArgs e)
    {
        if(!busy && Overlay.Visibility!=Visibility.Visible && e.Data.GetData(DataFormats.FileDrop) is string[] files)
            Safe(()=>AddFiles(files.SelectMany(x=>Directory.Exists(x)?Directory.GetFiles(x):new[]{x}).ToArray()));
        e.Handled=true;
    }
    void AddFiles(IEnumerable<string> paths,string? pick=null,bool restoring=false)
    {
        var known=new HashSet<string>(list.Select(t=>t.File),Paths);
        var defaults=new DefaultBindings(list,restoring ? prefs.TrackHotkeys : null);
        Song? first=null;
        if(!restoring) HideSearch();
        foreach(string path in paths)
        {
            if(string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path) ||
               !Formats.Contains(Path.GetExtension(path),Paths) || !known.Add(path))continue;
            Song s=new(path,list.Count){Binding=defaults.ForFile(path,list.Count)};
            list.Add(s);
            first??=s;
            GetTime(s);
        }
        ShowLibrary();
        RegisterKeys();
        if(!restoring && first==null){Notify(T("NoFiles"));return;}
        var pickSong=restoring?list.FirstOrDefault(x=>Paths.Equals(x.File,pick))??list.FirstOrDefault():first;
        if(pickSong!=null && (!engine.IsPlaying||current==null)) SelectSong(pickSong,false);
        if(!restoring)SaveLater();
    }
    async void GetTime(Song s)
    {
        try
        {
            await readers.WaitAsync(lifetime.Token);
            try
            {
                double n=await Task.Run(()=>TrackAnalysis.ReadDuration(s.File),lifetime.Token);
                if(!closing)s.Time=Song.Clock(n);
            }
            finally{readers.Release();}
        }
        catch(Exception) {if(!closing)s.Time=T("Error");}
    }
    void ShowLibrary()
    {
        Count.Text=list.Count.ToString();
        DropBox.Visibility=list.Count==0?Visibility.Visible:Visibility.Collapsed;
        NoMatch.Visibility=list.Count>0 && Tracks.Items.Count==0?Visibility.Visible:Visibility.Collapsed;
        FindBtn.IsEnabled=list.Count>0;
        PrevBtn.IsEnabled=NextBtn.IsEnabled=list.Count>1;
        StopBtn.IsEnabled=current!=null;
        PlayBtn.ToolTip=list.Count==0?T("AddTracks"):T("PlayHint");
    }
    void SelectSong(Song song,bool play)
    {
        if(busy)return;
        if(song!=current)
        {
            try { engine.Load(song.File); }
            catch(Exception ex)
            {
                song.Time=T("Error");
                Notify(ex.Message+"  "+song.Title);
                SyncSelection();
                return;
            }
            bridge.Flush();
            if(current!=null)current.Glyph="\uE768";
            current=song;
            Cover.Select(song.Theme);
            TrackTitle.Text=song.Title; TrackTitle.ToolTip=song.File;
            Total.Text=song.Time=Song.Clock(engine.Duration);
            Format.Text=song.Kind;
            StopBtn.IsEnabled=true;
            Wave.IsEnabled=true;
            Wave.Peaks=null; Wave.Duration=engine.Duration;
            LoadPeaks(song);
            SaveLater();
        }
        SyncSelection();
        if(play) Safe(()=>{engine.Stop();bridge.Flush();StartSong();});
        Tick();
    }
    async void LoadPeaks(Song song)
    {
        scan?.Cancel(); scan?.Dispose();
        scan=CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        var token=scan.Token;
        try
        {
            var peaks=await Task.Run(()=>TrackAnalysis.ReadPeaks(song.File,700,token),token);
            if(!token.IsCancellationRequested && current==song) Wave.Peaks=peaks;
        }
        catch(OperationCanceledException){}
        catch(Exception) { if(!token.IsCancellationRequested)Notify(T("WaveFailed")); }
    }
    void SyncSelection()
    {
        selecting=true;
        try
        {
            Tracks.SelectedItem=current!=null && Tracks.Items.Contains(current)?current:null;
            if(Tracks.SelectedItem!=null)Tracks.ScrollIntoView(Tracks.SelectedItem);
        }
        finally {selecting=false;}
    }
    void Selection(object sender,SelectionChangedEventArgs e)
    {
        if(!selecting && ready && Tracks.SelectedItem is Song song && current!=song)SelectSong(song,false);
    }
    void RowPlay(object sender,RoutedEventArgs e)
    {
        if(((Button)sender).DataContext is not Song s)return;
        if(s==current) TogglePlay(); else SelectSong(s,true);
    }
    void TrackPress(object sender,MouseButtonEventArgs e)
    {
        if(e.ClickCount==2 && (sender as FrameworkElement)?.DataContext is Song s)
        {
            SelectSong(s,true); e.Handled=true;
        }
    }
    void RemoveClick(object sender,RoutedEventArgs e)
    {
        if(((Button)sender).DataContext is not Song s || busy)return;
        int n=list.IndexOf(s);
        if(s==current)
        {
            scan?.Cancel();
            engine.Unload();bridge.Flush();
            current=null;
            Cover.Select(0);TrackState.Text=T("Player");
            Format.Text="";TrackTitle.Text=T("NoTrack");TrackTitle.ToolTip=null;
            Elapsed.Text=Total.Text="0:00";
            Wave.Progress=0;Wave.Duration=0;Wave.Peaks=null;Wave.IsEnabled=false;
        }
        list.Remove(s);
        if(current==null && list.Count>0)SelectSong(list[Math.Min(n,list.Count-1)],false);
        if(list.Count==0) HideSearch();
        ShowLibrary();RegisterKeys();SaveLater();Tick();
    }
    void SearchClick(object sender,RoutedEventArgs e)
    {
        if(SearchBar.Visibility==Visibility.Visible){HideSearch();return;}
        SearchBar.Visibility=Visibility.Visible;
        Search.Focus();
    }
    void SearchChanged(object sender,TextChangedEventArgs e)
    {
        if(!ready)return;
        CollectionViewSource.GetDefaultView(list).Refresh();SyncSelection();ShowLibrary();
    }
    void CloseSearch(object sender,RoutedEventArgs e)=>HideSearch();
    void HideSearch(){Search.Text=""; SearchBar.Visibility=Visibility.Collapsed; Keyboard.ClearFocus();}
    void StartSong()
    {
        if((Output?.Id is not {Length:>0} || Monitor.Value==0) &&
            (!hasRoute || Send.IsChecked!=true || Music.Value==0))
            Notify(T("Muted"));
        engine.Play();
    }
    void TogglePlay()
    {
        if(busy)return;
        if(current==null){if(list.Count==0)Pick();else SelectSong(list[0],true); return;}
        Safe(()=>{
            if(engine.IsPlaying) {engine.Pause();bridge.Flush();}
            else StartSong();
            Tick();
        });
    }
    void PlayClick(object sender,RoutedEventArgs e)=>TogglePlay();
    void StopClick(object? sender,RoutedEventArgs? e)
    {
        if(!busy) Safe(()=>{engine.Stop();bridge.Flush();Tick();});
    }
    void Step(int dir)
    {
        if(list.Count==0 || busy)return;
        int idx=current==null?0:(list.IndexOf(current)+dir+list.Count)%list.Count;
        SelectSong(list[idx],true);
    }
    void Previous(object sender,RoutedEventArgs e)=>Step(-1);
    void Next(object sender,RoutedEventArgs e)=>Step(1);
    void RepeatClick(object sender,RoutedEventArgs e){ engine.Loop=!engine.Loop;LoopStyle();SaveLater(); }
    void LoopStyle()
    {
        LoopBtn.SetResourceReference(Control.ForegroundProperty, engine.Loop ? "Mint" : "Sub");
        if(engine.Loop) LoopBtn.SetResourceReference(Control.BackgroundProperty, "LoopTint");
        else LoopBtn.Background=Brushes.Transparent;
        LoopBtn.ToolTip=engine.Loop?T("LoopOn"):T("Loop");
    }
    void Minimize(object s,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
    void Maximize(object s,RoutedEventArgs e)=>WindowState=WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
    void Exit(object s,RoutedEventArgs e)=>Close();
}
