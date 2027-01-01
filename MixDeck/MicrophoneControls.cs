using System.Windows;
using System.Windows.Controls;
using static MixDeck.L;

namespace MixDeck;

public partial class MainWindow
{
    int dialogId;
    string? lastTestId;
    bool lastTestOk;

    TextBlock Detail(string text,string color="Sub",double size=13)
    {
        var row=new TextBlock { Text=text, Foreground=ColorOf(color), FontSize=size,
            TextWrapping=TextWrapping.Wrap, Margin=new Thickness(0,6,0,4) };
        KeyList.Children.Add(row);
        return row;
    }
    void ToggleRow(string label,bool value,Action<bool> apply)
    {
        var line=new DockPanel { Margin=new Thickness(0,4,0,9) };
        var toggle=new CheckBox { Style=(Style)FindResource("Switch"),IsChecked=value };
        System.Windows.Automation.AutomationProperties.SetName(toggle,label);
        toggle.Click+=(_,_)=>apply(toggle.IsChecked==true);
        DockPanel.SetDock(toggle,Dock.Right);
        line.Children.Add(toggle);
        line.Children.Add(new TextBlock {Text=label,VerticalAlignment=VerticalAlignment.Center,
            TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,8,0),FontWeight=FontWeights.SemiBold});
        KeyList.Children.Add(line);
    }
    void ChangeDuck(bool enabled)
    {
        DuckSwitch.IsChecked=prefs.AutoDuck=enabled;
        UpdateLevels(); SaveLater();
    }
    void DuckToggle(object s,RoutedEventArgs e)
    {
        if(hasRoute && !bridge.SupportsDucking)
        {
            DuckSwitch.IsChecked=prefs.AutoDuck;
            DuckClick(s,e);
            return;
        }
        ChangeDuck(DuckSwitch.IsChecked==true);
    }
    void UpgradePrompt() => Dialog(T("UpgradeModule"),T("UpgradeInfo"),
        (T("Cancel"),false,CloseDialog),(T("UpgradeModule"),true,()=>Setup(true,true)));

    void DuckClick(object s,RoutedEventArgs e)
    {
        if(busy)return;
        if(hasRoute && !bridge.SupportsDucking)
        {
            Dialog(T("Duck"),T("DuckInfo")+"\n\n"+T("DiagLegacy"),
                (T("Cancel"),false,CloseDialog),(T("UpgradeModule"),true,UpgradePrompt));
            return;
        }
        Dialog(T("Duck"),T("DuckInfo"),(T("Done"),true,CloseDialog));
        KeyList.Visibility=Visibility.Visible;
        ToggleRow(T("Duck"),prefs.AutoDuck,ChangeDuck);
        void Adjust(string name,int current,int min,int max,string suffix,Action<int> change)
        {
            var line=new DockPanel {Margin=new Thickness(0,12,0,4)};
            var metric=new TextBlock {Text=current+suffix, Foreground=ColorOf("Mint"), FontWeight=FontWeights.SemiBold};
            DockPanel.SetDock(metric,Dock.Right);
            line.Children.Add(metric);
            line.Children.Add(new TextBlock {Text=T(name), TextWrapping=TextWrapping.Wrap});
            KeyList.Children.Add(line);
            var slider=new Slider {Minimum=min, Maximum=max, Value=current, TickFrequency=1, IsSnapToTickEnabled=true};
            System.Windows.Automation.AutomationProperties.SetName(slider,T(name));
            slider.ValueChanged+=(_,args)=>{
                int v=(int)Math.Round(args.NewValue);
                metric.Text=v+suffix;
                change(v);UpdateLevels();SaveLater();
            };
            KeyList.Children.Add(slider);
        }
        Adjust("DuckDepth",prefs.DuckDepth,1,100,"%",v=>prefs.DuckDepth=v);
        Adjust("DuckThreshold",prefs.DuckThreshold,-60,-20," dBFS",v=>prefs.DuckThreshold=v);
        Detail(T("DuckTip"));
        if(!hasRoute) Detail(T("NoRoute")+" · "+T("ConnectMic"),"Violet");
    }

    async void DiagnosticsClick(object sender,RoutedEventArgs e)
    {
        if(busy)return;
        var endpoint=Input;
        Dialog(T("Diagnostics"),T("DiagRunning"),(T("Cancel"),false,CloseDialog));
        int ticket=dialogId;
        MicDiagnostics.Report report;
        try { report=await Task.Run(()=>MicDiagnostics.Inspect(endpoint?.Id)); }
        catch { report=new(T("DiagReview"),T("DiagUnknown"),false,false,true,false); }
        if(closing || dialogId!=ticket || Input?.Id!=endpoint?.Id)return;
        var actions=new List<(string,bool,Action)>
        {
            (T("Refresh"),false,()=>{CloseDialog();RefreshDevices();DiagnosticsClick(sender,e);})
        };
        if(hasRoute && report.Legacy)actions.Add((T("UpgradeModule"),false,UpgradePrompt));
        if(hasRoute && report.CanCheck)actions.Add((T("CheckSignal"),true,()=>CheckClick(sender,e)));
        else if(!hasRoute && report.CanConnect)actions.Add((T("ConnectMic"),true,()=>SettingsClick(sender,e)));
        else actions.Add((T("Done"),true,CloseDialog));
        Dialog(T("Diagnostics"),endpoint?.Name??T("NoDevices"),actions.ToArray());
        KeyList.Visibility=Visibility.Visible;
        Detail(report.Header,report.Warning?"Violet":"Mint",17).FontWeight=FontWeights.SemiBold;
        Detail(report.Details,"Fg",14).LineHeight=22;
        if(hasRoute && endpoint?.Id==lastTestId)
            Detail(lastTestOk?T("DiagVerified"):T("DiagMissed"),lastTestOk?"Mint":"Violet");
        Detail(T("DiagInfo"));
    }
}
