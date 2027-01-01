# Building MixDeck and understanding the audio path

The player uses C# and WPF. MixDeckMic is a user-mode Windows Audio Processing Object (APO) written in C++20. Building it does not require the Windows Driver Kit.

## Prerequisites

| Component | Purpose |
| --- | --- |
| Windows x64 | Target platform for the player and audio module |
| .NET 10 SDK | Build and publish the WPF app |
| Visual Studio 2026 or Build Tools with desktop C++ components | MSBuild and the MSVC v145 x64 toolset |
| Windows SDK 10.0.26100.0 | Windows APO headers and libraries |
| .NET desktop development workload in Visual Studio | Open and build both projects in the IDE |
| [Inno Setup 6.7.4](https://jrsoftware.org/inno-setup/downloads) | Build the Windows installation wizard |

The first build restores NAudio 2.2.1 and project dependencies through NuGet. To build offline, prepare a local feed with all required packages and set `MIXDECK_NUGET_SOURCE` to its path before running `Build.cmd`.

## Build from the repository root

1. Clone the repository or extract the source archive into a writable folder. Keep `MixDeck`, `Shared` and `native` side by side.
2. Open PowerShell in the folder containing `MixDeck.sln` and run the following commands.

   ```powershell
   dotnet --list-sdks
   .\Build.cmd
   ```

3. Check for `publish\MixDeck.exe`. MSBuild first compiles `native\MixDeckMic.dll` for Release x64. Then `dotnet publish` embeds the DLL in the player.
4. Launch the player without elevation. You can try the interface and headphone playback before connecting the microphone effect.

If the build reports a missing `MixDeckMic.dll` resource, run the root `Build.cmd` and check the first stage for errors. On a clean checkout, `dotnet build` on the C# project alone does not produce the native DLL.

## Work in Visual Studio

1. Open `MixDeck.sln` and select **Release | x64**.
2. Check that both projects loaded. To work on C++ alone, you can open `native\MixDeckMic.vcxproj` separately.
3. Build the solution. Its project dependencies put the native module before the WPF app.
4. Run the root `Build.cmd` to publish a single EXE. If the IDE cannot find `Microsoft.NET.Sdk`, check that the .NET 10 SDK and WPF components are installed. With only C++ Build Tools and a separate .NET SDK, use `Build.cmd`.

**Building the app leaves the system audio configuration unchanged.** Save the EXE that installed a custom effect outside `publish`, which the build overwrites. Player updates keep the effect connected. If a custom DLL cannot be verified during a module upgrade, [disconnect it using the original EXE](Installation.md).

## Publish a self-contained EXE

After `Build.cmd` succeeds, publish a second build with the same native module. Run this command in PowerShell at the repository root.

```powershell
dotnet publish MixDeck/MixDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o packages/standalone
```

This creates `packages\standalone\MixDeck.exe`. The release filename for this build is `MixDeck-Standalone.exe`. Keep the existing DLL between publications so both builds contain the same copy of the audio module.

## Build the Windows installer

After publishing the self-contained player, run the following command from the repository root in PowerShell 7.4 or newer.

```powershell
./Build-Setup.ps1 -Exe ./packages/standalone/MixDeck.exe -OutFolder ./packages
```

The script also accepts the same file under its release name, `MixDeck-Standalone.exe`. To specify the compiler, add `-Compiler` followed by the full path to `ISCC.exe`. The output is `packages\MixDeck-Setup.exe`.

The wizard installs the player as `MixDeck.exe` for the current user in the chosen local folder. It adds a Start menu shortcut, an optional desktop shortcut and a Windows uninstall entry. The ten wizard languages use the bundled translations and [Zhenghan Yang’s Simplified Chinese translation](https://github.com/jrsoftware/issrc/blob/09c2c0484f1622b2065786fcab5d7f167dc7c86a/Files/Languages/ChineseSimplified.isl) under the [Inno Setup license](../installer/Inno-LICENSE.txt).

## Test player features offline

Run the test project on Windows x64 from the repository root. It tests hotkeys, library migration, translations, diagnostics and the updater. Update tests use local HTTP fixtures and a test executable. No live release is downloaded.

```powershell
dotnet run --project tests/Hotkeys/HotkeyTests.csproj -c Release
```

For a manual check, switch off **Send to mic**. Add ten short files. Assign a shortcut to the last track and transfer it to another track. Restart the player, test the saved shortcut with the window minimized and then remove the assignment. Verify that other tracks retain their shortcuts.

## Test the audio effect in isolation

Run this from the root of a clean working copy.

```powershell
.\native\build.cmd
```

The script rebuilds the DLL and runs `Smoke.exe`. The test host loads the DLL directly from the build folder without registering it or accessing the microphone. Make sure that folder contains no existing `MixDeckMic.dat`. The test creates its own temporary buffer.

Look for `OK` and exit code 0. The suite covers mono and stereo, silence handling, mixing, peak limiting, repeated ring buffer wraparound, clock drift and sample rates from 8 to 96 kHz. Ducking tests cover the trigger threshold, attack, hold, release, stereo processing, mute, bypass and reset. Device compatibility still requires a hardware test.

For an end-to-end check, connect the effect, run **Check signal** outside a call and play a short local file with local monitoring disabled. Verify the result on the same input in a voice app.

## Audio path

1. `AudioEngine.cs` reads the file, converts the audio to 48 kHz stereo and produces 10 ms blocks. The local WASAPI output has a separate buffer and volume control.
2. `MicBridge.cs` converts stereo to mono. With a current effect it sends blocks through `Shared/MixClient.cs` to a session-local named pipe. `Shared/MixHub.cs` combines active sources and is the sole writer to the 16,384-float ring defined by `native/Bridge.h`. Legacy installations keep the exclusive playback path.
3. `native/MixDeckMic.cpp` implements the APO COM class based on MinimalAPO. `APOProcess` handles the block size, channel count and `BUFFER_SILENT` flag. Music can play even when the input is silent.
4. `native/Mixer.h` matches the microphone sample rate, mixes the signals and limits peaks. If music data stops arriving, the effect passes the voice through normally. Status and peak levels return to the interface.

### Ducking and bridge compatibility

Version 1.2 keeps the 64-byte header and music samples at the same offsets. It appends `duckSettings` at byte 65,600 and `duckGain` at 65,604. The player recognizes both the original 65,600-byte mapping and the 65,608-byte mapping. The old module continues mixing without ducking.

The mixer measures the processed VoxLane signal before applying the MixDeck voice fader. It ducks music and disables native ducking during phone transmission. Other local clients can use the [SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK). The bridge can hold samples of the mixed phone and app audio.

Without a phone stream, the effect reads the input before mixing. Two consecutive 5 ms windows over the energy threshold trigger a 24 ms fade to the reduced music level. A 200 ms hold bridges pauses between words, followed by a 400 ms return to normal volume. Detection bypasses muted voice. Original microphone samples remain in the audio effect.

### Release requirements

Build both player variants with the same native module. Publish `MixDeck-Setup.exe`, `MixDeck-Standalone.exe`, `MixDeck.exe`, `MixDeck-Setup.msi` and `SHA256SUMS.txt` under a stable tag matching the file version, such as `v1.4.1`. The MSI is for users who already have an MSI installation. Their player opens GitHub Releases so they can download the new MSI manually.

The updater checks the [GitHub latest release endpoint](https://docs.github.com/en/rest/releases/releases#get-the-latest-release) for `CovERUshKA/MixDeck`. The wizard installation and the self-contained portable build both use `MixDeck-Standalone.exe` for in-app updates. The smaller portable build uses `MixDeck.exe`. MixDeck verifies GitHub's SHA-256 asset digest or uses the release checksum file when the digest is absent. The EXEs remain unsigned.

Only published, non-elevated player builds can install updates. A check only advertises a newer version. Download and installation require separate user actions. Disable **Automatic checks** in **Updates** to avoid scheduled checks on a custom build. Microphone module upgrades use their own confirmation and privilege check.

## Code map

| Files | Responsibilities |
| --- | --- |
| `MixDeck/MainWindow.xaml`, `MainWindow.xaml.cs`, `Routing.cs` | Interface, track list, player commands and device selection |
| `MixDeck/Languages/en.json` | English interface strings for the default language |
| `MixDeck/Library.cs`, `DefaultBindings.cs`, `Hotkey.cs`, `HotkeyControls.cs` | Settings, migration of existing shortcuts, conflict detection and hotkey registration |
| `MixDeck/TrackAnalysis.cs`, `WaveDisplay.cs` | Track duration and waveform rendering |
| `MixDeck/MicDiagnostics.cs`, `MicrophoneControls.cs` | Read-only compatibility checks and ducking controls |
| `MixDeck/UpdateFeed.cs`, `UpdateControls.cs`, `UpdateInstaller.cs` | Release checks, preferences, file verification and replacement |
| `MixDeck/MicProbe.cs` | Detection of test tones in the processed input |
| `MixDeck/MicSetup.cs`, `App.xaml.cs`, `native/Registration.h` | Setup, embedded DLL verification, effect registration and removal |

The microphone setup in MixDeck connects the effect to the selected capture endpoint through `FxProperties`. The endpoint binding and information needed to remove it live under `HKLM\SOFTWARE\MixDeck\CaptureEffect`. Driver changes can reset the binding. Use the MixDeck interface to connect and disconnect the effect.

See [Third-party components](../THIRD_PARTY_NOTICES.md) for the player, runtime, native module and installer notices.

[Home](Home.md) · [Installation and removal](Installation.md) · [Privacy and local data](Privacy.md)
