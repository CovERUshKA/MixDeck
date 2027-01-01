using static MixDeck.L;
#if !MIXDECK_DIAGNOSTIC_TESTS
using Microsoft.Win32;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
#endif

namespace MixDeck;

// Inspect settings only. A successful registration is not evidence that a capture
// client actually receives the mix. MicProbe is a separate, user-initiated test.
internal static class MicDiagnostics
{
    internal sealed record Report(string Header, string Details, bool CanCheck,
        bool CanConnect, bool Warning, bool Legacy);

    internal enum Route { None, Elsewhere, Selected, Orphan }
    internal enum Module { Absent, Current, Legacy, Different, Broken, DamagedBuffer }
    internal sealed record Facts
    {
        internal int Rate, Channels;
        internal bool SupportedEncoding, Denied;
        internal int? Volume;
        internal bool? Muted;
        internal bool EffectsVisible, ForeignEffect, Disabled;
        internal Route Binding;
        internal Module Installed;
    }

    internal static Report Classify(Facts device)
    {
        var details = new List<string>();
        var metrics = new List<string>();
        if (device.Rate > 0) metrics.Add($"{device.Rate} Hz");
        if (device.Channels > 0) metrics.Add(T("DiagFormat", device.Channels));
        if (device.Volume is int volume) metrics.Add(T("DiagLevel", volume));
        if (metrics.Count != 0) details.Add(string.Join("  ·  ", metrics));

        var problems = new List<string>();
        if (device.Denied) problems.Add(T("Denied"));
        else if (device.Rate == 0) problems.Add(T("DiagUnknown"));
        else if (device.Rate is < 8000 or > 384000 || device.Channels <= 0 || !device.SupportedEncoding)
            problems.Add(T("UnsupportedFormat"));
        if (device.Muted == true || device.Volume == 0) problems.Add(T("DiagMuted"));

        if (device.Binding == Route.Elsewhere) problems.Add(T("DisconnectFirst"));
        if (!device.EffectsVisible) problems.Add(T("NoEffects"));
        else
        {
            if (device.Disabled) problems.Add(T("Enhancements"));
            if (device.ForeignEffect) problems.Add(T("ExistingEffect"));
            if (!device.Disabled && !device.ForeignEffect)
            {
                if (device.Binding == Route.Orphan || device.Binding == Route.Selected &&
                    device.Installed is Module.Broken or Module.Absent)
                    problems.Add(T("RegistrationFailed") + " " + T("Reinstall"));
                else if (device.Installed == Module.DamagedBuffer)
                    problems.Add(T("CorruptBuffer") + " " + T("Reinstall"));
            }
        }

        bool canCheck = problems.Count == 0 && device.Binding == Route.Selected;
        bool canConnect = problems.Count == 0 && device.Binding == Route.None;
        bool legacy = device.Installed == Module.Legacy;
        // A missing volume control is common on virtual audio devices. The signal
        // test remains available if all mandatory settings can be inspected.
        if ((device.Volume == null || device.Muted == null) && !device.Denied &&
            device.Rate != 0 && device.Muted != true && device.Volume != 0)
            problems.Add(T("DiagUnknown"));
        if (legacy) problems.Add(T("DiagLegacy"));
        if (device.Installed == Module.Different) problems.Add(T("ModuleVersion"));
        details.AddRange(problems);
        if (canCheck) details.Add(T("DiagConfirm"));
        if (canConnect) details.Add(T("ConnectMic") + " → " + T("CheckSignal"));
        bool warning = problems.Count > 0;
        var header = !canCheck && !canConnect ? T("DiagReview") : canCheck ? T("DiagInstalled") : T("DiagReady");
        return new Report(header, string.Join("\n", details), canCheck, canConnect, warning, legacy);
    }

#if !MIXDECK_DIAGNOSTIC_TESTS
    private static Report Failed(string reason) => new(T("DiagReview"), reason, false, false, true, false);

    internal static Report Inspect(string? endpointId)
    {
        if (string.IsNullOrWhiteSpace(endpointId)) return Failed(T("SelectMic"));
        if (!Guid.TryParse(endpointId.Split('.').Last(), out var id)) return Failed(T("MicChanged"));
        try
        {
            using var devices = new MMDeviceEnumerator();
            using var endpoint = devices.GetDevice(endpointId);
            if (endpoint == null || endpoint.State != DeviceState.Active || endpoint.DataFlow != DataFlow.Capture)
                return Failed(T("Unavailable"));

            var facts = new Facts();
            // GetMixFormat requires no Initialize, Start or capture buffer.
            try
            {
                using var client = endpoint.CreateAudioClient();
                var format = client.MixFormat.AsStandardWaveFormat();
                facts.Rate = format.SampleRate;
                facts.Channels = format.Channels;
                facts.SupportedEncoding =
                    format.Encoding == WaveFormatEncoding.IeeeFloat && format.BitsPerSample == 32 ||
                    format.Encoding == WaveFormatEncoding.Pcm && format.BitsPerSample is 8 or 16 or 24 or 32;
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex.HResult == unchecked((int)0x80070005))
            {
                facts.Denied = true;
            }
            catch (Exception ex) when (ex is COMException or NotSupportedException or ArgumentException)
            {
                // Preserve the driver and registration findings if the format cannot be queried.
            }
            try
            {
                var volume = endpoint.AudioEndpointVolume;
                facts.Muted = volume.Mute;
                var scalar = volume.MasterVolumeLevelScalar;
                if (scalar is >= 0f and <= 1f)
                    facts.Volume = scalar == 0 ? 0 : Math.Max(1, (int)Math.Round(scalar * 100));
            }
            catch (Exception ex) when (ex is COMException or NotSupportedException or UnauthorizedAccessException or InvalidCastException)
            {
                // Read failures leave the optional level/mute values unknown.
            }

            ReadEffectState(id, facts);
            return Classify(facts);
        }
        catch (COMException) { return Failed(T("Unavailable") + " " + T("Refresh")); }
        catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException or IOException or
            InvalidOperationException or NotSupportedException or ArgumentException or InvalidCastException)
        {
            return Failed(T("DiagUnknown"));
        }
    }

    private static void ReadEffectState(Guid id, Facts facts)
    {
        Guid? attached = MicSetup.Selected;
        facts.Binding = attached == null ? Route.None : attached == id ? Route.Selected : Route.Elsewhere;
        using var effects = Registry.LocalMachine.OpenSubKey(MicSetup.FxPath(id), writable: false);
        if (effects == null) return;
        facts.EffectsVisible = true;
        facts.Disabled = effects.GetValue(MicSetup.Disable) is 1;
        foreach (int slot in MicSetup.EffectSlots)
        {
            if (effects.GetValue(MicSetup.Fx + slot) is not object value) continue;
            if (!MicSetup.Ours(value)) facts.ForeignEffect = true;
            else if (attached == null) facts.Binding = Route.Orphan;
        }
        if (facts.Binding != Route.Selected || facts.Disabled || facts.ForeignEffect) return;
        if (!MicSetup.Configured(id))
        {
            facts.Installed = Module.Broken;
            return;
        }
        var buffer = new FileInfo(MicSetup.Data);
        if ((buffer.Attributes & FileAttributes.ReparsePoint) != 0)
        {
            facts.Installed = Module.DamagedBuffer;
            return;
        }
        // The first bridge format had no ducking settings. A custom build of the
        // new module can differ byte-for-byte but use the current layout.
        bool same = MicSetup.CurrentModule();
        facts.Installed = buffer.Length switch
        {
            MicBridge.LegacyLength when !same => Module.Legacy,
            MicBridge.Length => same || MicSetup.RecordedModule() ? Module.Current : Module.Different,
            _ => Module.DamagedBuffer
        };
    }
#endif
}
