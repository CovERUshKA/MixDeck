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

The first build restores NAudio 2.2.1 and project dependencies through NuGet. To build offline, prepare a local feed with all required packages and set `MIXDECK_NUGET_SOURCE` to its path before running `Build.cmd`.

## Build from the repository root

1. Clone the repository or extract the source archive into a writable folder. Keep `MixDeck` and `native` side by side.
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

**Building the app leaves the system audio configuration unchanged.** Before replacing an installed effect, [disconnect it using the same build that installed it](Installation.md). Save that EXE outside `publish`, which the build overwrites.

## Publish a self-contained EXE

After `Build.cmd` succeeds, publish a second build with the same native module. Run this command in PowerShell at the repository root.

```powershell
dotnet publish MixDeck/MixDeck.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o packages/standalone
```

This creates `packages\standalone\MixDeck.exe`. The release filename for this build is `MixDeck-Standalone.exe`. Keep the existing DLL between publications so both builds contain the same copy of the audio module.

## Test hotkeys and translations

Run the shortcut, migration and translation tests from the repository root.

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

Look for `OK` and exit code 0. The suite covers mono and stereo, silence handling, mixing, peak limiting, repeated ring buffer wraparound, clock drift and sample rates from 8 to 96 kHz. Device compatibility still requires a hardware test.

For an end-to-end check, connect the effect, run **Check signal** outside a call and play a short local file with local monitoring disabled. Verify the result on the same input in a voice app.

## Audio path

1. `AudioEngine.cs` reads the file, converts the audio to 48 kHz stereo and produces 10 ms blocks. The local WASAPI output has a separate buffer and volume control.
2. `MicBridge.cs` downmixes stereo to mono and writes music into a ring buffer of 16,384 floats. `native/Bridge.h` defines the 64-byte header layout. Update both sides together when changing that format.
3. `native/MixDeckMic.cpp` implements the APO COM class based on MinimalAPO. `APOProcess` handles the block size, channel count and `BUFFER_SILENT` flag. Music can play even when the input is silent.
4. `native/Mixer.h` matches the microphone sample rate, mixes the signals and limits peaks. If music data stops arriving, the effect passes the voice through normally. Status and peak levels return to the interface.

## Code map

| Files | Responsibilities |
| --- | --- |
| `MixDeck/MainWindow.xaml`, `MainWindow.xaml.cs`, `Routing.cs` | Interface, track list, player commands and device selection |
| `MixDeck/Languages/en.json` | English interface strings for the default language |
| `MixDeck/Library.cs`, `DefaultBindings.cs`, `Hotkey.cs`, `HotkeyControls.cs` | Settings, migration of existing shortcuts, conflict detection and hotkey registration |
| `MixDeck/TrackAnalysis.cs`, `WaveDisplay.cs` | Track duration and waveform rendering |
| `MixDeck/MicProbe.cs` | Detection of test tones in the processed input |
| `MixDeck/MicSetup.cs`, `App.xaml.cs`, `native/Registration.h` | Setup, embedded DLL verification, effect registration and removal |

The installer connects the effect to the selected capture endpoint through `FxProperties`. The endpoint binding and information needed to remove it live under `HKLM\SOFTWARE\MixDeck\CaptureEffect`. Driver changes can reset the binding. Use the MixDeck interface to connect and disconnect the effect.

See `native/MinimalAPO-License.txt`, `MixDeck/NAudio-LICENSE.txt` and `MixDeck/Notices/` for component notices.

[Home](Home.md) · [Installation and removal](Installation.md) · [Privacy and local data](Privacy.md)
