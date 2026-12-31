using static MixDeck.L;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace MixDeck;

public partial class MainWindow
{
    [DllImport("user32.dll",SetLastError=true)]
    static extern bool RegisterHotKey(IntPtr hwnd,int id,uint mod,uint key);
    [DllImport("user32.dll",SetLastError=true)]
    static extern bool UnregisterHotKey(IntPtr hwnd,int id);

    HwndSource? source;
    readonly Dictionary<int,Song?> registered=new();
    Song? editingSong;
    Hotkey? pending;
    Button? commitKey;
    bool choosingFiles;

    // Use the combination itself as the id. Filtering, removing and adding rows
    // must not redirect a queued WM_HOTKEY to an unrelated number in the list.
    const uint NoRepeat=0x4000;
    static int IdFor(Hotkey key)=>0x3000+(key.Mods<<8)+key.Vk;
    bool TryRegister(Hotkey key,Song? song)
    {
        if(source==null || source.IsDisposed || !key.IsValid) return false;
        int id=IdFor(key);
        if(registered.ContainsKey(id) || !RegisterHotKey(source.Handle,id,(uint)key.Mods|NoRepeat,(uint)key.Vk))return false;
        registered.Add(id,song);
        return true;
    }
    void UnregisterKeys()
    {
        if(source!=null && !source.IsDisposed)
            foreach(int id in registered.Keys) UnregisterHotKey(source.Handle,id);
        registered.Clear();
    }
    void RegisterKeys()
    {
        UnregisterKeys();
        if(closing || !ready || choosingFiles || source==null || source.IsDisposed || editingSong!=null)return;
        if(prefs.Keys && list.Count>0 && !TryRegister(Hotkey.Stop,null))
            Notify(T("StopBusy"));
        foreach(var song in list)
        {
            song.Conflict=prefs.Keys && song.Binding is Hotkey key &&
                !(Search.IsKeyboardFocusWithin && key.IsTypingKey) && !TryRegister(key,song);
        }
    }
    IntPtr HotKeyHook(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp,ref bool handled)
    {
        if(msg==0x0312 && registered.TryGetValue((int)wp,out var song) && !closing && !busy)
        {
            handled=true;
            if(editingSong!=null || choosingFiles)return IntPtr.Zero;
            if(song==null) StopClick(null,null);
            else if(Overlay.Visibility!=Visibility.Visible) SelectSong(song,true);
        }
        return IntPtr.Zero;
    }

    void EditShortcut(object sender,RoutedEventArgs e)
    {
        if(busy || sender is not Button {DataContext:Song song})return;
        e.Handled=true;
        editingSong=song;
        pending=null;
        UnregisterKeys();
        Dialog(T("Hotkey"),T("HotkeyHelp"),
            (T("Unassign"),false,()=>CommitShortcut(null)),(T("Cancel"),false,CloseDialog),
            (T("Save"),true,()=>{if(pending is Hotkey key)CommitShortcut(key);}));
        DialogButtons.Children[0].IsEnabled=song.Binding!=null;
        commitKey=(Button)DialogButtons.Children[2];
        commitKey.IsEnabled=false;
        KeyEditor.Visibility=Visibility.Visible;
        EditingTitle.Text=song.Title;
        EditingTitle.ToolTip=song.File;
        PreviousKey.Text=song.Binding is Hotkey old ? T("Current",old.Label)+(song.Conflict?" "+T("InUse"):"") : T("Unbound");
        KeyPreview.Text=T("PressKeys");
        KeyMessage(T("KeyExamples"));
        Keyboard.Focus(KeyEditor);
    }
    void KeyMessage(string text,bool warning=false)
    {
        KeyStatus.Text=text;
        KeyStatus.Foreground=warning?Brushes.SandyBrown:ColorOf("Sub");
    }
    void RejectShortcut(string text)
    {
        pending=null;
        commitKey!.IsEnabled=false;
        commitKey.Content=T("Save");
        KeyMessage(text,true);
    }
    Song? OtherOwner(Hotkey key)=>list.FirstOrDefault(song=>song!=editingSong && song.Binding==key);
    bool Available(Hotkey key)
    {
        if(!TryRegister(key,editingSong))return false;
        UnregisterKeys();
        return true;
    }
    void CaptureShortcut(KeyEventArgs e)
    {
        e.Handled=true;
        if(e.IsRepeat)return;
        if(e.Key==Key.Escape){CloseDialog();return;}
        if(e.Key==Key.Enter && Keyboard.Modifiers==ModifierKeys.None)
        {
            if(pending is Hotkey chosen && commitKey!.IsEnabled)CommitShortcut(chosen);
            return;
        }
        if(!Hotkey.TryCapture(e,out var key,out var error))
        {
            if(error!=null){KeyPreview.Text=T("TryAgain"); RejectShortcut(error);}
            return;
        }
        PreviewShortcut(key);
    }
    void PreviewShortcut(Hotkey key)
    {
        KeyPreview.Text=key.Label;
        if(key==Hotkey.Stop)
        {
            RejectShortcut(T("StopReserved"));
            return;
        }
        if(!Available(key))
        {
            RejectShortcut(T("KeyTaken"));
            return;
        }
        pending=key;
        var other=OtherOwner(key);
        commitKey!.IsEnabled=true;
        commitKey.Content=other!=null?T("Reassign"):T("Save");
        var warnings=new List<string>();
        if(other!=null)
        {
            string label=other.Title.Length<=42?other.Title:other.Title[..39]+"…";
            warnings.Add(T("ReassignNote",label));
        }
        if(key.Mods==0 && key.IsTypingKey)
            warnings.Add(T("TypingWarning"));
        if(!prefs.Keys)warnings.Add(T("KeysOff"));
        if(warnings.Count>0)KeyMessage(string.Join(" ",warnings),true);
        else KeyMessage(T("ConfirmKey"));
    }
    void CommitShortcut(Hotkey? key)
    {
        var song=editingSong;
        if(song==null)return;
        if(key is Hotkey hk && !Available(hk))
        {
            RejectShortcut(T("KeyLost"));
            return;
        }
        var previous=song.Binding;
        var other=key is Hotkey value?OtherOwner(value):null;
        if(other!=null)other.Binding=null;
        song.Binding=key;
        if(!Save())
        {
            song.Binding=previous;
            if(other!=null)other.Binding=key;
            KeyMessage(T("KeySaveFailed"),true);
            return;
        }
        CloseDialog();
        if(song.Conflict) Notify(T("SavedBusy"));
        else if(key==null)Notify(T("Removed"));
        else Notify($"{key.Value.Label}   ·   {song.Title}");
    }
    void FinishEdit()
    {
        if(editingSong==null)return;
        editingSong=null;
        pending=null;
        commitKey=null;
        KeyEditor.Visibility=Visibility.Collapsed;
        Keyboard.ClearFocus();
        RegisterKeys();
    }
}

