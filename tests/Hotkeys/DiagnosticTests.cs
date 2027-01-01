using static MixDeck.MicDiagnostics;
using static MixDeck.L;

namespace MixDeck;

internal static class DiagnosticTests
{
    internal static void Run()
    {
        static void Expect(bool value, string name)
        {
            if (!value) throw new Exception("Diagnostics: " + name);
        }
        static void Blocked(Facts facts, string key)
        {
            var result = Classify(facts);
            Expect(result.Warning && !result.CanConnect && !result.CanCheck &&
                result.Details.Contains(T(key), StringComparison.Ordinal), key);
        }

        var free = new Facts
        {
            Rate=48000, Channels=1, SupportedEncoding=true, EffectsVisible=true,
            Volume=77, Muted=false, Binding=Route.None
        };
        var setup = Classify(free);
        Expect(setup.CanConnect && !setup.CanCheck && !setup.Warning &&
            setup.Details.Contains("48000 Hz") && setup.Details.Contains(T("DiagFormat",1)) &&
            setup.Details.Contains(T("DiagLevel",77)), "setup and metrics");

        var installed = free with { Binding=Route.Selected, Installed=Module.Current };
        var registered = Classify(installed);
        Expect(registered.CanCheck && !registered.CanConnect && !registered.Warning &&
            registered.Details.Contains(T("DiagConfirm")), "registration alone requires a signal check");
        var old = Classify(installed with { Installed=Module.Legacy });
        Expect(old.Legacy && old.CanCheck && old.Warning && old.Details.Contains(T("DiagLegacy")), "v1 bridge");
        var custom = Classify(installed with { Installed=Module.Different });
        Expect(!custom.Legacy && custom.CanCheck && custom.Warning && custom.Details.Contains(T("ModuleVersion")), "custom build");
        var volumeUnknown = Classify(installed with { Volume=null, Muted=null });
        Expect(volumeUnknown.Warning && volumeUnknown.CanCheck &&
            volumeUnknown.Details.Contains(T("DiagUnknown")), "no hardware volume control");

        Blocked(free with { Binding=Route.Elsewhere }, "DisconnectFirst");
        Blocked(free with { Binding=Route.Orphan }, "RegistrationFailed");
        Blocked(free with { EffectsVisible=false }, "NoEffects");
        Blocked(free with { ForeignEffect=true }, "ExistingEffect");
        Blocked(installed with { Disabled=true }, "Enhancements");
        Blocked(installed with { Installed=Module.Broken }, "RegistrationFailed");
        Blocked(installed with { Installed=Module.DamagedBuffer }, "CorruptBuffer");
        Blocked(installed with { Denied=true, Rate=0 }, "Denied");
        Blocked(installed with { Rate=0 }, "DiagUnknown");
        Blocked(installed with { Rate=7999 }, "UnsupportedFormat");
        Blocked(installed with { Rate=384001 }, "UnsupportedFormat");
        Blocked(installed with { Channels=0 }, "UnsupportedFormat");
        Blocked(installed with { SupportedEncoding=false }, "UnsupportedFormat");
        Blocked(installed with { Volume=0 }, "DiagMuted");
        Blocked(installed with { Muted=true }, "DiagMuted");
        foreach (var rate in new[] {8000,44100,48000,96000,384000})
            Expect(Classify(installed with { Rate=rate, Channels=2 }).CanCheck, "rate " + rate);
        Console.WriteLine("PASS: microphone compatibility, registration, format, mute, availability and legacy routing");
    }
}
