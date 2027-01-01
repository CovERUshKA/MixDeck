using MixDeck;
using System.Windows.Input;
using System.Text.Json;
static void check(bool result, string title)
{
    if (!result) throw new Exception(title);
}
int n=0;
foreach(Key vk in Enum.GetValues<Key>().Distinct())
{
    foreach (ModifierKeys mod in Enumerable.Range(0,16).Select(x=>(ModifierKeys)x))
    {
        if (Hotkey.TryCreate(vk, mod, out var h, out var e))
        {
            check(h.IsValid && e==null && !h.Label.Contains("—"),$"label {vk},{mod}");
            check((h.Mods & 8)==0,"Win");
            check(JsonSerializer.Deserialize<Hotkey>(JsonSerializer.Serialize(h))==h,"JSON");
            n++;
        }
    }
}
check(Hotkey.Stop.Label=="Ctrl+Alt+0","Stop");
check(Hotkey.Default(9).Label=="Ctrl+Alt+9" && !Hotkey.Default(10).IsValid && !Hotkey.Default(0).IsValid,"Defaults");
foreach(var (key,mod,label,typing) in new (Key,ModifierKeys,string,bool)[]{
    (Key.D1,ModifierKeys.Control|ModifierKeys.Alt,"Ctrl+Alt+1",false),
    (Key.NumPad7,ModifierKeys.None,"Num 7",true),
    (Key.Space,ModifierKeys.Control,"Ctrl+Space",true),
    (Key.B,ModifierKeys.Shift,"Shift+B",true),
    (Key.F8,ModifierKeys.None,"F8",false),
    (Key.End,ModifierKeys.Control,"Ctrl+End",true),
    (Key.S, ModifierKeys.Alt|ModifierKeys.Shift|ModifierKeys.Control,"Ctrl+Alt+Shift+S",false)})
{
    check(Hotkey.TryCreate(key,mod,out var h,out var err)&&h.IsTypingKey==typing&&h.Label==label,$"Case {key}: {h.Label}, {h.IsTypingKey}, {err}");
}
foreach(var (key,mod) in new (Key,ModifierKeys)[]{(Key.F12,0),(Key.F4,ModifierKeys.Alt),(Key.Enter,0),(Key.Escape,0),(Key.LWin,0),(Key.Space,0),(Key.Delete,ModifierKeys.Alt|ModifierKeys.Control),(Key.O,ModifierKeys.Control),(Key.F,ModifierKeys.Control)})
    check(!Hotkey.TryCreate(key,mod,out _,out var err) && !string.IsNullOrEmpty(err),$"reserved {key}");
check(!Hotkey.TryCreate(Key.LeftShift,0,out _,out var m) && m==null,"modifier");
check(JsonSerializer.Serialize(Hotkey.Default(1))=="{\"Vk\":49,\"Mods\":3}","serialization");
Console.WriteLine($"PASS: {n} vk/mod combinations, labels and serialization");
var oldList=Enumerable.Range(1,27).Select(i=>new Song($"track-{i}.wav",i)).ToList();
var migration=new DefaultBindings(Array.Empty<Song>(),null);
for(int i=0;i<oldList.Count;i++)
{
    oldList[i].Binding=migration.ForFile(oldList[i].File,i);
    check(oldList[i].Binding==(i<9?Hotkey.Default(i+1):null),"migration");
}
oldList[0].Binding=null;
oldList[9].Binding=new Hotkey(0x77,0);
oldList[26].Binding=Hotkey.Default(1);
oldList.RemoveAt(2);
var state=new Options{Files=oldList.Select(s=>s.File).ToList(),TrackHotkeys=oldList.ToDictionary(s=>s.File,s=>s.Binding)};
var saved=JsonSerializer.Deserialize<Options>(JsonSerializer.Serialize(state))!;
var reloaded=new DefaultBindings([],saved.TrackHotkeys);
int pos=0;
foreach(var s in oldList.AsEnumerable().Reverse())
    check(reloaded.ForFile(s.File.ToUpperInvariant(),pos++)==s.Binding,"persistence after delete and reorder");
var duplicates=new DefaultBindings([],new(){["a"]=Hotkey.Default(2),["b"]=Hotkey.Default(2),["c"]=Hotkey.Stop,["d"]=new Hotkey(999,0)});
check(duplicates.ForFile("a",0)==Hotkey.Default(2) && duplicates.ForFile("b",1)==null && duplicates.ForFile("c",2)==null && duplicates.ForFile("d",3)==null,"reject invalid, duplicate, reserved");
Console.WriteLine("PASS: existing 27-track library, clear, reassign, reload, duplicate and reserved cases");
var legacy = JsonSerializer.Deserialize<Options>("""{"Language":"ru","Files":["one.wav"]}""")!;
check(legacy.Theme == "system", "existing libraries follow Windows by default");
foreach (string mode in new[] { "dark", "light", "system" })
{
    legacy.Theme = mode;
    var roundTrip = JsonSerializer.Deserialize<Options>(JsonSerializer.Serialize(legacy))!;
    check(roundTrip.Theme == mode && roundTrip.Language == "ru" && roundTrip.Files.SequenceEqual(["one.wav"]),
        "theme preference preserves library and language");
}
Console.WriteLine("PASS: theme defaults and persistence");
var en=L.Read("en");
check(en.Count>150 && new Options().Language=="en","English default");
foreach(var item in L.Languages)
{
    var localized=L.Read(item.Code);
    check(localized.Keys.ToHashSet().SetEquals(en.Keys),item.Code+" translation keys");
    check(L.Use(item.Code)==item && L.T("Language")==localized["Language"],item.Code+" selection");
    check(JsonSerializer.Deserialize<Options>(JsonSerializer.Serialize(new Options { Language=item.Code }))!.Language==item.Code,"language persistence");
    foreach(var (id,value) in localized)
    {
        check(!string.IsNullOrWhiteSpace(value),item.Code+"."+id);
        check(en[id].Split("{0}").Length==value.Split("{0}").Length,item.Code+"."+id+" placeholder");
        check(string.Format(value,"TRACK")==L.T(id,"TRACK"),item.Code+"."+id+" formatting");
    }
}
check(L.Use("unknown").Code=="en" && L.T("Save")=="Save","fallback");
Console.WriteLine($"PASS: {L.Languages.Length} languages, {en.Count} messages each, formatting, persistence and fallback");
DiagnosticTests.Run();
UpgradeTests.Run();
await UpdateFeedTests.RunAsync();
