using static MixDeck.L;
using System.IO;
using System.Text.Json;
using System.ComponentModel;

namespace MixDeck;

internal sealed class Options
{
    public string Theme { get; set; }="system";
    public string Language { get; set; }="en";
    public List<string> Files { get; set; } = new();
    public string? Selected { get; set; }
    public string? Input { get; set; }
    public string? Output { get; set; }
    public double Music { get; set; }=55;
    public double Voice { get; set; }=100;
    public double Monitor { get; set; }=35;
    public bool Send { get; set; }=true;
    public bool Loop { get; set; }
    public bool Keys { get; set; }=true;
    public bool AutoDuck { get; set; }
    public int DuckDepth { get; set; }=70;
    public int DuckThreshold { get; set; }=-38;
    public bool AutomaticUpdates { get; set; }=true;
    public DateTimeOffset? LastUpdateCheck { get; set; }
    // Missing entries come from pre-1.1 libraries. Null means deliberately unassigned.
    public Dictionary<string,Hotkey?> TrackHotkeys { get; set; }=new(StringComparer.OrdinalIgnoreCase);
    private static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MixDeck");
    private static string FileName => Path.Combine(Folder,"library.json");
    public static Options Read()
    {
        try { return JsonSerializer.Deserialize<Options>(File.ReadAllText(FileName)) ?? new(); }
        catch { return new(); }
    }
    public bool Write()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            var temp=FileName+".tmp";
            File.WriteAllText(temp,JsonSerializer.Serialize(this));
            File.Move(temp,FileName,true);
            return true;
        }
        catch { return false; }
    }
}
internal sealed class Song : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    string time="…",glyph="\uE768";
    Hotkey? binding;
    bool conflict;
    public string File { get; }
    public string Title => Path.GetFileNameWithoutExtension(File);
    public string Kind => Path.GetExtension(File).TrimStart('.').ToUpperInvariant();
    public string Time {get=>time; set{time=value;Notify(nameof(Time));}}
    public Hotkey? Binding
    {
        get=>binding;
        set{binding=value;Conflict=false;Notify(nameof(Shortcut));Notify(nameof(KeyHint));}
    }
    public bool Conflict
    {
        get=>conflict;
        set{if(conflict!=value){conflict=value;Notify(nameof(Conflict));Notify(nameof(KeyHint));}}
    }
    public string Shortcut => Binding?.Label ?? T("Assign");
    public void RefreshLanguage(string previousError)
    {
        if(Time==previousError)Time=T("Error");
        Notify(nameof(Shortcut));
        Notify(nameof(KeyHint));
    }
    public string KeyHint => Conflict ? T("Conflict",Shortcut)
        : Binding==null ? T("AssignHint") : T("ChangeHint",Shortcut);
    public string Glyph {get=>glyph;set{if(value!=glyph){glyph=value;Notify(nameof(Glyph));}}}
    public int Theme {get;}
    public Song(string file,int n)
    {
        File=file;Theme=n%5;
    }
    void Notify(string prop) => PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(prop));
    public static string Clock(double t)
    {
        if(!double.IsFinite(t) || t<0 || t>315360000) return "0:00";
        var s=TimeSpan.FromSeconds(t);
        return (int)s.TotalHours>0 ? $"{(int)s.TotalHours}:{s.Minutes:00}:{s.Seconds:00}" : $"{s.Minutes}:{s.Seconds:00}";
    }
}
