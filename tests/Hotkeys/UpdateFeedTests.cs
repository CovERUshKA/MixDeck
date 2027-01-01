using MixDeck;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

internal static class UpdateFeedTests
{
    const string Api = "https://api.github.com/repos/CovERUshKA/MixDeck/releases/latest";
    const string Root = "https://github.com/CovERUshKA/MixDeck/releases/download/";
    const string Cdn = "https://release-assets.githubusercontent.com/github-production-release-asset/test?signature=fixture";
    const string Small = "MixDeck.exe", Big = "MixDeck-Standalone.exe", Sums = "SHA256SUMS.txt";
    const string Setup = "MixDeck-Setup.exe", Msi = "MixDeck-Setup.msi";

    sealed class Fixture(Func<string,HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            Check(req.Method == HttpMethod.Get && req.Headers.UserAgent.Any() &&
                req.Headers.Authorization == null && !req.Headers.Contains("Cookie"), "request headers");
            return Task.FromResult(respond(req.RequestUri!.AbsoluteUri));
        }
    }

    static void Check(bool success, string scenario)
    {
        if (!success) throw new Exception("Update test failed: " + scenario);
    }

    static async Task Expect<T>(Func<Task> run) where T : Exception
    {
        try { await run(); }
        catch (T) { return; }
        throw new Exception("Expected update failure: " + typeof(T).Name);
    }

    static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));
    static HttpResponseMessage Reply(byte[] bytes) => new(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };
    static HttpResponseMessage Redirect(string url) => new(HttpStatusCode.Found) { Headers = { Location = new Uri(url) } };

    public static async Task RunAsync()
    {
        // Use the test's own x64 apphost as an offline, versioned PE. Never launch staged files.
        string host = Environment.ProcessPath!;
        var info = FileVersionInfo.GetVersionInfo(host);
        Check(info.ProductName == "MixDeck", "run this test via dotnet run on Windows x64");
        byte[] image = await File.ReadAllBytesAsync(host);
        string digest = Hash(image);
        Version expected = new(info.FileMajorPart, info.FileMinorPart, info.FileBuildPart);
        string tag = "v" + expected, prefix = Root + tag + "/";
        var older = new Version(0, 0, 0, 0);
        object Asset(string name, string? hash, long size, string? url = null) =>
            new { name, size, state = "uploaded", digest = hash, browser_download_url = url ?? prefix + name };
        byte[] Metadata(object[] assets, string? version = null, bool draft = false, bool preview = false) =>
            JsonSerializer.SerializeToUtf8Bytes(new { assets, tag_name = version ?? tag, draft, prerelease = preview });
        var framework = Asset(Small, "sha256:" + digest, image.Length);
        var standalone = Asset(Big, "sha256:" + digest.ToUpperInvariant(), image.Length);
        var setup = Asset(Setup, "sha256:" + Hash("wizard"u8.ToArray()), 6);
        var legacy = Asset(Msi, "sha256:" + Hash("msi"u8.ToArray()), 3);
        var regular = Metadata([setup, legacy, framework, standalone]);
        static HttpResponseMessage Unexpected(string url) => throw new Exception("Unexpected request " + url);
        static UpdateFeed Feed(byte[] metadata) =>
            new(new Fixture(url => url == Api ? Reply(metadata) : Unexpected(url)));
        using (var feed = Feed(regular))
        {
            Check(await feed.CheckAsync(expected, false, default) == null, "same version");
            Check(await feed.CheckAsync(new Version(65535,0,0), false, default) == null, "downgrade");
            var offer = await feed.CheckAsync(older, true, default);
            Check(offer?.FileName == Big && offer.Sha256 == digest && offer.Version == expected, "standalone");
            Check((await feed.CheckAsync(older, false, default))?.FileName == Small, "framework portable");
            await Expect<OperationCanceledException>(() => feed.CheckAsync(older, false, new CancellationToken(true)));
        }
        using (var installers = Feed(Metadata([setup, legacy])))
        {
            await Expect<InvalidDataException>(() => installers.CheckAsync(older, false, default));
            await Expect<InvalidDataException>(() => installers.CheckAsync(older, true, default));
        }
        foreach (var meta in new[] { Metadata([], draft:true), Metadata([], preview:true) })
        {
            using var feed = Feed(meta);
            Check(await feed.CheckAsync(older, true, default) == null, "non-public version");
        }
        foreach (var meta in new[] {
            "{}"u8.ToArray(), "{"u8.ToArray(), new byte[2*1024*1024+1],
            Metadata([framework], tag+"-beta"), Metadata([framework], "v1.0.0/../../v2"),
            Metadata([standalone]), Metadata([framework,framework]),
            Metadata([Asset(Small,"sha256:abc",image.Length)]),
            Metadata([Asset(Small,null,image.Length)]),
            Metadata([Asset(Small,"sha256:"+digest,300L*1024*1024)]),
            Metadata([Asset(Small,"sha256:"+digest,image.Length,prefix+Small+"?other=1")]),
            Metadata([Asset(Small,"sha256:"+digest,image.Length,prefix.Replace("CovERUshKA","other")+Small)])
        })
        {
            using var feed = Feed(meta);
            await Expect<InvalidDataException>(() => feed.CheckAsync(older, false, default));
        }
        using (var feed = new UpdateFeed(new Fixture(_ => new HttpResponseMessage(HttpStatusCode.NotFound))))
            await Expect<HttpRequestException>(() => feed.CheckAsync(older, false, default));

        byte[] manifest = Encoding.ASCII.GetBytes($"{Hash("wizard"u8.ToArray())}  {Setup}\r\n" +
            $"{Hash("msi"u8.ToArray())}  {Msi}\r\n{digest.ToUpperInvariant()}  {Small}\r\n{digest}  {Big}\r\n");
        var fallback = Metadata([setup, legacy, Asset(Small, null, image.Length), Asset(Big, null, image.Length),
            Asset(Sums, "sha256:"+Hash(manifest), manifest.Length)]);
        using var valid = new UpdateFeed(new Fixture(url =>
            url == Api ? Reply(fallback) : url == prefix + Sums ? Reply(manifest) :
            url == prefix + Small ? Redirect(Cdn) : url == Cdn ? Reply(image) : Unexpected(url)));
        var selected = await valid.CheckAsync(older, false, default) ?? throw new Exception("Missing offer");
        Check(selected.Sha256 == digest && selected.FileName == Small, "manifest and exact file match");
        using (var bad = new UpdateFeed(new Fixture(url => url == Api ? Reply(fallback) : Reply(new byte[manifest.Length]))))
            await Expect<InvalidDataException>(() => bad.CheckAsync(older, false, default));

        // Inno renames the self-contained build to MixDeck.exe in a user-selected
        // folder. The update must fetch the standalone asset and preserve that name.
        using var installed = new UpdateFeed(new Fixture(url =>
            url == Api ? Reply(fallback) : url == prefix + Sums ? Reply(manifest) :
            url == prefix + Big ? Reply(image) : Unexpected(url)));
        var upgrade = await installed.CheckAsync(older, true, default) ?? throw new Exception("Missing upgrade");
        Check(upgrade.FileName == Big && upgrade.Sha256 == digest, "installed build selects standalone");
        var folder = Directory.CreateTempSubdirectory("Мои игры & Audio - MixDeck Desktop ");
        string path = Path.Combine(folder.FullName,"download.pending");
        try
        {
            string player = Path.Combine(folder.FullName, Small);
            string metadata = Path.Combine(folder.FullName, "unins000.dat");
            Check(!UpdateInstaller.IsMsiInstall(player), "custom install uses executable updates");
            var job = new UpdateInstaller(player);
            Check(Path.GetDirectoryName(job.Staged) == folder.FullName && Path.GetDirectoryName(job.Backup) == folder.FullName,
                "staging and backup stay beside the installed executable");
            File.WriteAllText(player, "previous build");
            File.WriteAllText(metadata, "installer data");
            File.Copy(player, job.Backup);
            foreach (var name in new[] { Setup, Msi })
                await Expect<InvalidDataException>(() => installed.DownloadAsync(
                    upgrade with { FileName = name }, job.Staged, null, default));
            await installed.DownloadAsync(upgrade, job.Staged, null, default);
            job.Apply(upgrade.Version, upgrade.Sha256);
            Check(Hash(await File.ReadAllBytesAsync(player)) == digest && !File.Exists(job.Staged) &&
                !File.Exists(Path.Combine(folder.FullName, Big)) && File.ReadAllText(job.Backup) == "previous build" &&
                File.ReadAllText(metadata) == "installer data", "custom in-place update preserves uninstall data and backup");

            foreach (string target in new[]{ "http://release-assets.githubusercontent.com/untrusted",
                "https://release-assets.githubusercontent.com.invalid/fake", "https://example.com/file", Cdn })
            {
                using var redirected = new UpdateFeed(new Fixture(_ => Redirect(target)));
                await Expect<InvalidDataException>(() => redirected.DownloadAsync(selected,path,null,default));
            }
            await Expect<InvalidDataException>(() => valid.DownloadAsync(selected with { Sha256 = new string('0',64) },path,null,default));
            Check(!File.Exists(path),"hash mismatch cleanup");
            await Expect<InvalidDataException>(() => valid.DownloadAsync(selected with { Size = image.Length + 1 },path,null,default));
            await Expect<OperationCanceledException>(() => valid.DownloadAsync(selected,path,null,new CancellationToken(true)));

            byte[] wrongArch = image.ToArray();
            int peOffset = BitConverter.ToInt32(image,0x3c);
            wrongArch[peOffset+4]=0x4c;
            wrongArch[peOffset+5]=0x01;
            foreach (var payload in new[] { wrongArch, "Not an executable"u8.ToArray() })
            {
                using var bad = new UpdateFeed(new Fixture(_ => Reply(payload)));
                await Expect<InvalidDataException>(() => bad.DownloadAsync(
                    selected with { Size=payload.Length, Sha256=Hash(payload) },path,null,default));
                Check(!File.Exists(path), "invalid image cleanup");
            }
            using (var mismatch = new UpdateFeed(new Fixture(_ => Reply(image))))
                await Expect<InvalidDataException>(() => mismatch.DownloadAsync(
                    selected with { Tag="v0.0.0", Version=new Version(0,0,0) },path,null,default));
            Check(!File.Exists(path), "version mismatch cleanup");
            await valid.DownloadAsync(selected,path,null,default);
            await Expect<IOException>(() => valid.DownloadAsync(selected,path,null,default));
            Check(Hash(await File.ReadAllBytesAsync(path))==digest, "success and existing file protection");
        }
        finally
        {
            foreach (var file in folder.GetFiles()) file.Delete();
            folder.Delete();
        }
        Console.WriteLine("PASS: offline GitHub feed, builds, versions, checksum fallback, redirects, limits, cancellation, PE and staging");
    }
}
