namespace MixDeck;

// Upgrade the old numbered slots once. Never renumber an existing assignment.
internal sealed class DefaultBindings
{
    readonly Dictionary<string,Hotkey?> saved=new(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<Hotkey> taken=new(){Hotkey.Stop};

    internal DefaultBindings(IEnumerable<Song> existing, Dictionary<string,Hotkey?>? snapshot)
    {
        foreach(var song in existing)
            if(song.Binding is Hotkey key) taken.Add(key);
        if(snapshot==null) return;
        foreach(var pair in snapshot)
        {
            var key=pair.Value;
            saved[pair.Key]=key is Hotkey hk && hk.IsValid && taken.Add(hk) ? hk : null;
        }
    }

    internal Hotkey? ForFile(string path,int index)
    {
        if(saved.TryGetValue(path,out var restored)) return restored;
        if(index>=9) return null;
        var preferred=Hotkey.Default(index+1);
        if(taken.Add(preferred)) return preferred;
        for(int i=1;i<=9;i++)
            if(taken.Add(Hotkey.Default(i)))return Hotkey.Default(i);
        return null;
    }
}
