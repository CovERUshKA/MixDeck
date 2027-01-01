using static MixDeck.L;
using Microsoft.Win32;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Security.Cryptography;
using System.Reflection;
using System.Runtime.InteropServices;

namespace MixDeck;

internal static class MicSetup
{
    internal const string ClassId = "{4499E87F-C614-4F0C-B551-211641044D54}";
    private const string Capture = @"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\Capture\";
    internal const string Fx = "{d04e05a6-594b-4fb6-a80d-01af5eed7d1d},";
    internal static readonly int[] EffectSlots = [1,2,5,6,7,13,14,15];
    private const string Association = Fx + "0", Legacy = Fx + "1", Stream = Fx + "5";
    internal const string Disable = "{1da5d803-d492-4edd-8c23-e0c0ffee7f0e},5";
    private const string AnyPin = "{00000000-0000-0000-0000-000000000000}";
    private const string Record = @"SOFTWARE\MixDeck\CaptureEffect";
    internal static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"MixDeckMic");
    internal static readonly string Data = Path.Combine(Root,"MixDeckMic.dat");
    private static readonly string Dll = Path.Combine(Root,"MixDeckMic.dll");
    internal static string FxPath(Guid id) => Capture+id.ToString("B")+@"\FxProperties";
    internal static Guid GuidOf(string id) => Guid.Parse(id.Split('.').Last());
    internal static Guid? Selected
    {
        get
        {
            using var k = Registry.LocalMachine.OpenSubKey(Record);
            return Guid.TryParse(k?.GetValue("Device") as string,out Guid guid) ? guid : null;
        }
    }
    internal static bool Ours(object? value) => string.Equals(value as string,ClassId,StringComparison.OrdinalIgnoreCase);
    internal static bool Configured(Guid id)
    {
        if(id!=Selected || !File.Exists(Dll) || !File.Exists(Data)) return false;
        using var k = Registry.LocalMachine.OpenSubKey(FxPath(id));
        using var com = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Classes\CLSID\" + ClassId + @"\InprocServer32");
        return string.Equals(com?.GetValue(null) as string,Dll,StringComparison.OrdinalIgnoreCase)
            && (Ours(k?.GetValue(Legacy)) || Ours(k?.GetValue(Stream))) && k?.GetValue(Disable) is not 1;
    }
    public static bool IsAdmin => new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

    private static RegistryKey? OpenFx(Guid id) => Registry.LocalMachine.OpenSubKey(FxPath(id),
        RegistryKeyPermissionCheck.ReadWriteSubTree,RegistryRights.ReadKey | RegistryRights.SetValue);
    private static void CheckPath(string path)
    {
        if((File.Exists(path) || Directory.Exists(path)) && (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
            throw new IOException(T("UnexpectedLink")+" " + path);
    }
    private static byte[] Payload()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("MixDeckMic.dll") ?? throw new FileNotFoundException(T("MissingModule"));
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        return bytes.ToArray();
    }
    private static void PrepareFiles()
    {
        CheckPath(Root);
        Directory.CreateDirectory(Root);
        CheckPath(Dll);
        CheckPath(Data);
        byte[] image=Payload();
        if (!File.Exists(Dll) || !File.ReadAllBytes(Dll).AsSpan().SequenceEqual(image))
        {
            string temp=Path.Combine(Root,Guid.NewGuid().ToString("N")+".tmp");
            try
            {
                using(var fs=new FileStream(temp,FileMode.CreateNew,FileAccess.Write)) fs.Write(image);
                File.Move(temp,Dll,true);
            }
            finally { if(File.Exists(temp)) File.Delete(temp); }
        }
        // Only this user and the audio service need access to the stream.
        // The DLL and directory keep Program Files permissions.
        if(!File.Exists(Data))
        {
            using var fs=new FileStream(Data,FileMode.CreateNew,FileAccess.ReadWrite);
            fs.SetLength(MicBridge.Length);
        }
        var info = new FileInfo(Data);
        if(info.Length!=MicBridge.Length) throw new IOException(T("CorruptBuffer"));
        var acl = new FileSecurity();
        acl.SetAccessRuleProtection(true,false);
        void Allow(SecurityIdentifier id,FileSystemRights rights) =>
            acl.AddAccessRule(new FileSystemAccessRule(id,rights,AccessControlType.Allow));
        Allow(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid,null),FileSystemRights.FullControl);
        Allow(new SecurityIdentifier(WellKnownSidType.LocalSystemSid,null),FileSystemRights.FullControl);
        Allow(new SecurityIdentifier(WellKnownSidType.LocalServiceSid,null),FileSystemRights.Read | FileSystemRights.Write);
        Allow(WindowsIdentity.GetCurrent().User!,FileSystemRights.Read | FileSystemRights.Write);
        foreach (var service in new[]{"Audiosrv","AudioEndpointBuilder"})
        {
            try { Allow((SecurityIdentifier)new NTAccount("NT SERVICE",service).Translate(typeof(SecurityIdentifier)), FileSystemRights.Read|FileSystemRights.Write); }
            catch(IdentityNotMappedException) { }
        }
        info.SetAccessControl(acl);
    }
    [UnmanagedFunctionPointer(CallingConvention.StdCall)]
    private delegate int Registration();
    // The distributed 1.0/1.1 APO predates the protected installation record.
    private const string LegacyDigest="B08252C1C94453E9D489729BFBFEBEC15CF7109666D178F2FF2924200179DE9A";
    private static string Digest(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes));
    internal static bool CurrentModule()
    {
        CheckPath(Root); CheckPath(Dll);
        return File.Exists(Dll) && File.ReadAllBytes(Dll).AsSpan().SequenceEqual(Payload());
    }
    internal static bool RecordedModule()
    {
        CheckPath(Root);CheckPath(Dll);
        using var record=Registry.LocalMachine.OpenSubKey(Record);
        return record?.GetValue("ModuleSHA256") is string expected && File.Exists(Dll)
            && expected==Digest(File.ReadAllBytes(Dll));
    }
    private static void VerifyModule(bool allowInstalled=false)
    {
        CheckPath(Root); CheckPath(Dll);
        var image=File.ReadAllBytes(Dll);
        if(image.AsSpan().SequenceEqual(Payload()))return;
        if(allowInstalled)
        {
            using var record=Registry.LocalMachine.OpenSubKey(Record);
            var digest=Digest(image);
            if(digest==LegacyDigest || record?.GetValue("ModuleSHA256") as string==digest)return;
        }
        throw new InvalidDataException(T("ModuleVersion"));
    }
    private static void Register(bool install)
    {
        VerifyModule(!install);
        IntPtr module = NativeLibrary.Load(Dll);
        try
        {
            var export = NativeLibrary.GetExport(module,install ? "DllRegisterServer" : "DllUnregisterServer");
            int hr=Marshal.GetDelegateForFunctionPointer<Registration>(export)();
            if(hr<0) Marshal.ThrowExceptionForHR(hr);
        }
        finally { NativeLibrary.Free(module); }
    }

    internal static void VerifyUpgrade(Guid id)
    {
        if(!IsAdmin)throw new UnauthorizedAccessException(T("Admin"));
        if(!Configured(id))throw new InvalidOperationException(T("MicChanged"));
        VerifyModule(true);
        CheckPath(Data);
        if(new FileInfo(Data).Length!=MicBridge.LegacyLength)
            throw new InvalidDataException(T("ModuleVersion"));
    }
    // The COM class, registration and endpoint do not change between v1 and v2.
    // Keep the old pair until both new files have been verified.
    internal static void Upgrade(Guid id)
    {
        VerifyUpgrade(id);
        using var record=Registry.LocalMachine.OpenSubKey(Record,true) ?? throw new InvalidOperationException(T("MicChanged"));
        string suffix="."+Guid.NewGuid().ToString("N")+".bak";
        string oldDll=Dll+suffix,oldData=Data+suffix;
        File.Move(Dll,oldDll);
        try
        {
            File.Move(Data,oldData);
            try
            {
                PrepareFiles();
                VerifyModule();
                record.SetValue("ModuleSHA256",Digest(Payload()));
            }
            catch { File.Move(oldData,Data,true); throw; }
        }
        catch { File.Move(oldDll,Dll,true); throw; }
        foreach(var file in new[]{oldDll,oldData})
            try { File.Delete(file); } catch(IOException) { } catch(UnauthorizedAccessException) { }
    }
    // Only attach in an unoccupied effect slot. Do not replace vendor effects
    // or change the device ACL, global audio policy or Windows signing policy.
    internal static void Attach(Guid id,bool stream=false)
    {
        if(!IsAdmin) throw new UnauthorizedAccessException(T("Admin"));
        if(Selected is Guid other && other!=id) throw new InvalidOperationException(T("DisconnectFirst"));
        using var k=OpenFx(id) ?? throw new InvalidOperationException(T("NoEffects"));
        foreach(int slot in EffectSlots)
            if(k.GetValue(Fx+slot) is object obj && !Ours(obj))
                throw new InvalidOperationException(T("ExistingEffect"));
        if(k.GetValue(Disable) is 1) throw new InvalidOperationException(T("Enhancements"));
        string slotName=stream?Stream:Legacy, previous=stream?Legacy:Stream;
        bool existing=Selected==id;
        if(existing && File.Exists(Dll) && !CurrentModule())throw new InvalidDataException(T("ModuleVersion"));
        PrepareFiles();
        Register(true);
        var was=k.GetValue(previous);
        bool addAssociation=k.GetValue(Association)==null;
        try
        {
            using var own=Registry.LocalMachine.CreateSubKey(Record);
            own.SetValue("Device",id.ToString("B"));
            own.SetValue("ModuleSHA256",Digest(Payload()));
            if(addAssociation)
            {
                own.SetValue("AddedAssociation",1);
                k.SetValue(Association,AnyPin);
            }
            if(Ours(was)) k.DeleteValue(previous);
            k.SetValue(slotName,ClassId);
            if(!Configured(id)) throw new IOException(T("RegistrationFailed"));
        }
        catch
        {
            if(Ours(was)) k.SetValue(previous,ClassId);
            if(!existing || Ours(was)) if(Ours(k.GetValue(slotName))) k.DeleteValue(slotName);
            if(addAssociation && k.GetValue(Association) as string==AnyPin) k.DeleteValue(Association);
            if(!existing)
            {
                Registry.LocalMachine.DeleteSubKey(Record,false);
                Register(false);
            }
            throw;
        }
    }
    internal static void Detach()
    {
        if(!IsAdmin) throw new UnauthorizedAccessException(T("Admin"));
        if(Selected is not Guid id) return;
        VerifyModule(true);
        using(var k=OpenFx(id))
        using(var own=Registry.LocalMachine.OpenSubKey(Record))
        {
            if(k!=null)
            {
                foreach(string slot in new[]{Legacy,Stream}) if(Ours(k.GetValue(slot))) k.DeleteValue(slot);
                if(own?.GetValue("AddedAssociation") is 1 && k.GetValue(Association) as string==AnyPin &&
                   EffectSlots.All(s=>k.GetValue(Fx+s)==null)) k.DeleteValue(Association);
            }
        }
        Register(false);
        Registry.LocalMachine.DeleteSubKey(Record,false);
        RemoveFilesIfFree();
    }
    internal static void RemoveFilesIfFree()
    {
        if(Selected!=null) return;
        CheckPath(Root);
        foreach(string file in new[]{Data,Dll})
        {
            try { CheckPath(file); if(File.Exists(file)) File.Delete(file); }
            catch(IOException) { }
            catch(UnauthorizedAccessException) { }
        }
        try { if(Directory.Exists(Root)) Directory.Delete(Root,false); } catch(IOException) { }
    }
}
