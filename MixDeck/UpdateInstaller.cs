using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using Microsoft.Win32;

namespace MixDeck;

// The original portable player is the installer. A byte-for-byte backup runs
// once, waits for the main window to close, and stays available for rollback.
// No shell, startup task, elevation or downloaded installer command is used.
internal sealed class UpdateInstaller
{
    internal const string Switch="--finish-update";
    internal const string HostMutex=@"Local\MixDeck_Host_4499E87F";
    internal static bool IsMsiInstall(string? player)
    {
        var root=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if(string.IsNullOrEmpty(root) || !string.Equals(player,Path.Combine(root,"Programs","MixDeck","MixDeck.exe"),
            StringComparison.OrdinalIgnoreCase))return false;
        try
        {
            using var key=Registry.CurrentUser.OpenSubKey(@"Software\CovERUshKA\Installer\MixDeck");
            return Guid.TryParse(key?.GetValue("ProductCode") as string,out _);
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            // An inaccessible installer marker must not permit direct EXE replacement.
            return true;
        }
    }
    internal static readonly Version Current=typeof(UpdateInstaller).Assembly.GetName().Version!;
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("SingleFile","IL3000",
        Justification="An empty assembly location is the single-file check. Never overwrite an SDK host or unpackaged executable.")]
    internal static bool Published=>string.IsNullOrEmpty(typeof(UpdateInstaller).Assembly.Location)
        && Environment.ProcessPath?.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)==true;
#if MIXDECK_STANDALONE
    internal const bool Standalone=true;
#else
    internal const bool Standalone=false;
#endif
    readonly string target, nonce;
    internal string Staged=>target+"."+nonce+".pending";
    internal string Backup=>target+"."+nonce+".backup.exe";

    internal UpdateInstaller(string player,string? id=null)
    {
        nonce=id??Guid.NewGuid().ToString("N");
        if(!Guid.TryParseExact(nonce,"N",out _) || !Path.IsPathFullyQualified(player) ||
            !player.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
        target=player;
    }

    internal void Discard()
    {
        try { File.Delete(Staged); }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException) { }
    }

    static FileStream Open(string path,bool moving=false)
    {
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        return new FileStream(path,FileMode.Open,FileAccess.Read,moving ? FileShare.Read|FileShare.Delete : FileShare.Read);
    }

    static string Hash(Stream stream)=>Convert.ToHexStringLower(SHA256.HashData(stream));

    internal void Start(UpdateOffer offer)
    {
        if(!Published || IsMsiInstall(target) || !string.Equals(target,Environment.ProcessPath,StringComparison.OrdinalIgnoreCase) ||
            offer.Version<=Current)throw new InvalidOperationException();
        using var current=Open(target);
        using(var copy=new FileStream(Backup,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            current.CopyTo(copy);
        var psi=new ProcessStartInfo(Backup) { UseShellExecute=false, WorkingDirectory=Path.GetDirectoryName(target)! };
        psi.ArgumentList.Add(Switch);
        psi.ArgumentList.Add(Environment.ProcessId.ToString());
        psi.ArgumentList.Add(nonce);
        psi.ArgumentList.Add(offer.Version.ToString(3));
        psi.ArgumentList.Add(offer.Sha256);
        using var child=Process.Start(psi)??throw new IOException();
    }

    internal static void Finish(string[] args)
    {
        if(!Published || args is not [Switch,var pid,var id,var tag,var hash] ||
            !int.TryParse(pid,out var parentId) || !Guid.TryParseExact(id,"N",out _) ||
            !Version.TryParse(tag,out var version) || version<=Current || version.Revision!=-1 || version.Build<0 ||
            hash.Length!=64 || !hash.All(char.IsAsciiHexDigit))
            throw new InvalidDataException();

        string backup=Environment.ProcessPath!,suffix="."+id+".backup.exe";
        if(!backup.EndsWith(suffix,StringComparison.Ordinal))throw new InvalidDataException();
        var job=new UpdateInstaller(backup[..^suffix.Length],id);
        try
        {
            using var parent=Process.GetProcessById(parentId);
            if(!parent.WaitForExit(30000))throw new TimeoutException();
        }
        catch(ArgumentException) { } // parent already exited
        // The local audio host stays alive for four seconds after its last client closes.
        // Do not terminate a session in use by another application.
        for(int i=0; i<70 && Mutex.TryOpenExisting(HostMutex,out var host); i++)
        {
            host.Dispose();
            Thread.Sleep(100);
        }
        job.Apply(version,hash);
        using var child=Process.Start(new ProcessStartInfo(job.target) {UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(job.target)!});
    }

    internal void Apply(Version version,string digest)
    {
        if(IsMsiInstall(target))throw new InvalidOperationException();
        using var previous=Open(Backup);
        using var pending=Open(Staged,true);
        if(Hash(pending)!=digest)throw new InvalidDataException();
        UpdateFeed.VerifyExecutable(pending,version);
        // Windows cannot replace the destination while its read handle is open.
        // Keep the new bytes locked against writes through the rename.
        using(var player=Open(target))
            if(Hash(previous)!=Hash(player))throw new InvalidDataException();
        // Same-directory rename on the same volume. The old file remains on
        // failure and a verified backup remains after a successful update.
        File.Move(Staged,target,true);
    }
}
