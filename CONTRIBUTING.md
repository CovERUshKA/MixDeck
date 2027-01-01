# Contributing to MixDeck

## Report a problem or suggest a feature

Start with [Troubleshooting](wiki/Troubleshooting.md) and [open issues](https://github.com/CovERUshKA/MixDeck/issues). If nobody has reported the problem, [open an issue](https://github.com/CovERUshKA/MixDeck/issues/new/choose). Include your Windows version, the MixDeck build and the shortest steps that reproduce the problem.

For audio issues, tell us whether you hear the track locally, whether the signal test passes and which voice chat app you use. Run the test outside a call. Keep voice recordings, library files, personal file paths and device IDs out of public reports.

For ducking issues, include the reduction, threshold and the status shown by **Diagnostics**. For updates, include the current and offered version, the build variant and whether automatic checks were enabled. Keep signed download URLs private.

For a feature request, give an example of what you want to do and how you expect it to work.

## Submit a change

1. Fork the repository if needed and create a branch for one change.
2. Follow the [build guide](wiki/Development.md). Running `.\Build.cmd` from the repository root creates `publish\MixDeck.exe`. Building requires no system registration.
3. Test the behavior you changed. Update the relevant page in `wiki/` if the controls or setup steps changed.
4. Open a pull request. Describe the fix, how to verify it and any remaining limitations. For visible changes, include a screenshot with sample tracks.

## Run the local checks

From the repository root, run these commands in PowerShell.

```powershell
dotnet run --project tests/Hotkeys/HotkeyTests.csproj -c Release
.\native\build.cmd
```

The first command tests hotkeys, library migration, translations, diagnostics and the updater with offline fixtures. The second rebuilds the DLL and tests mixing, ducking, silence, sample rate conversion and timing with synthetic audio. Both run without attaching the effect to a microphone.

For library or hotkey changes, turn off microphone routing and add sample tracks. Assign a shortcut, try a conflicting assignment, clear it and restart MixDeck to check the saved state.

For changes to the shared buffer, keep the layouts in `native/Bridge.h` and `MixDeck/MicBridge.cs` in sync. Keep locks and memory allocations out of the audio callback.

The player and effect update separately. To test custom builds, keep the EXE that installed the effect outside your build folder. If MixDeck cannot verify that DLL, use the matching EXE to disconnect the old module before installing a different one. Leave the effect connected for ordinary player updates.

For updater changes, keep the automated tests offline. Verify that scheduled checks only announce the version, that **Download** and **Install and restart** require separate clicks and that exiting clears any staged file. Test both download variants and failures involving redirects, checksums and file replacement. A release must have a stable tag such as `v1.2.0` and use the exact asset names below.

## Translations

See [Translating MixDeck](docs/Translation.md) for the UI resources and tests. Keep screenshots in English and use an example library.

## Continuous integration

[GitHub Actions](.github/workflows/build.yml) runs the checks and builds both Windows x64 variants. The `MixDeck-win-x64` artifact contains both executables and `SHA256SUMS.txt`. Releases are published separately. Keep binaries and personal settings out of commits.
