using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using MixDeck;

static class UpgradeTests
{
    static void Check(bool success,string name)
    {
        if(!success)throw new Exception(name);
    }
    static void ExpectRejection(Action invalid)
    {
        try { invalid(); throw new Exception("Unsafe replacement"); }
        catch(InvalidDataException) { }
    }
    internal static void Run()
    {
        var settings=JsonSerializer.Deserialize<Options>("{}")!;
        Check(settings.AutomaticUpdates && !settings.AutoDuck && settings.DuckDepth==70 &&
              settings.DuckThreshold==-38, "Migration defaults");
        settings.AutomaticUpdates=false; settings.DuckDepth=43;settings.AutoDuck=true;settings.DuckThreshold=-30;
        var restored=JsonSerializer.Deserialize<Options>(JsonSerializer.Serialize(settings))!;
        Check(!restored.AutomaticUpdates && restored.AutoDuck && restored.DuckThreshold==-30 &&
            restored.DuckDepth==43,"Preferences roundtrip");
        var dir=Directory.CreateTempSubdirectory("MixDeck-test-");
        try
        {
            SharedBridgeTests.Run(dir);
            // Exercise the file swap using a copy of the test host. Nothing runs.
            string player=Path.Combine(dir.FullName,"MixDeck copy.exe");
            var job=new UpdateInstaller(player);
            File.WriteAllText(player,"previous");
            File.Copy(player,job.Backup);
            File.Copy(Environment.ProcessPath!,job.Staged);
            var expected=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(job.Staged)));
            var targetVersion=new Version(1,0,0);
            ExpectRejection(()=>job.Apply(targetVersion,new string('0',64)));
            Check(File.ReadAllText(player)=="previous","Existing file changed");
            File.WriteAllText(player,"subsequent change");
            ExpectRejection(()=>job.Apply(targetVersion,expected));
            File.WriteAllText(player,"previous");
            job.Apply(targetVersion,expected);
            Check(!File.Exists(job.Staged) && File.ReadAllText(job.Backup)=="previous" &&
                  Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(player)))==expected,"Backup and replacement");
        }
        finally { foreach(var f in dir.GetFiles()) f.Delete(); dir.Delete(); }
        Console.WriteLine("PASS: v1/v2 bridge, ducking controls, probe bypass, update preference, replacement and rollback copy");
    }
}
