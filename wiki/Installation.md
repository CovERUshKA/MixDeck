# Installation and removal

## Choose one download

Open the [latest MixDeck release](https://github.com/CovERUshKA/MixDeck/releases/latest) and expand **Assets**. All downloads run on Windows x64.

| File | Choose it if… |
| --- | --- |
| `MixDeck-Setup.exe` | Recommended for a new installation. Choose a folder and shortcuts. The .NET runtime is included. |
| `MixDeck-Standalone.exe` | Run a portable copy with the .NET runtime included. |
| `MixDeck.exe` | Run a smaller portable copy using the .NET 10 Desktop Runtime for x64 already on your PC. |

The **Source code** archives are for [building the app](Development.md). All downloads include MixDeckMic. You do not need a separate DLL, virtual cable or third-party equalizer.

**Already using the MSI?** To switch to the new wizard, close MixDeck and uninstall the old copy through **Settings → Apps → Installed apps** before running `MixDeck-Setup.exe`. Leave your audio files and `%LOCALAPPDATA%\MixDeck\library.json` in place to keep your library and hotkeys. To stay on MSI, follow the [legacy update instructions](#update-the-player).

### Verify your download

If the release includes `SHA256SUMS.txt`, download it from the same release. Open PowerShell in your download folder and run the command for your file.

```powershell
Get-FileHash -LiteralPath .\MixDeck-Setup.exe -Algorithm SHA256
```

For a portable download, substitute its exact filename. Compare the `Hash` value with the entry for that file in `SHA256SUMS.txt`. Uppercase and lowercase letters are equivalent. If the values differ, do not run the file. Check the release and download it again.

## Install MixDeck 1.4.1

1. Run `MixDeck-Setup.exe` under your own Windows account. Choose one of the ten wizard languages.
2. Keep the default `%LOCALAPPDATA%\Programs\MixDeck Desktop` or select a local folder where your account can replace files. Setup installs the self-contained player as `MixDeck.exe` there. The folder `%LOCALAPPDATA%\Programs\MixDeck` is reserved for MSI installations.
3. Choose whether to add a desktop shortcut. Complete the wizard and open **MixDeck** from the Start menu.

For a portable build, save the downloaded player in a writable folder and run it directly. Keep a copy of the build used to connect your microphone, especially for custom builds. You may need it to remove an older effect.

## Connect your microphone

First, confirm that Windows picks up your voice. If you use WO Mic, connect your phone in the WO Mic client first. End calls and stop recording before setup. Connecting the effect restarts the Windows Audio service, which may interrupt all sound on the PC for a few seconds.

1. Open MixDeck without administrator privileges. The player starts in English by default. To switch languages, open the **English** menu beside the globe.
2. In the microphone panel, select the input you use in chat. For WO Mic, look for **Microphone (WO Mic Device)**.
3. Open **Diagnostics** to review audio settings without recording or sending sound. If the input is ready, click **Connect microphone**, verify the device name in the dialog and choose **Connect**.
4. Windows requests administrator permission to register the effect. The module is unsigned. Approve the request only if you have verified the build and trust its source. If your PC blocks it, contact your administrator.
5. Wait for audio to return. If MixDeck asks you to restart Windows, save your work and restart the computer.

MixDeck connects to one input at a time and preserves existing third-party effects. A connection may fail if the driver already uses the required effect slot or does not allow processing. See [Troubleshooting](Troubleshooting.md).

## Check the signal before a call

1. Choose **Check signal**, then **Check**. MixDeck pauses track playback and sends quiet test tones to the microphone for about two seconds. Other apps using the input can hear them even when **Send to mic** is off.
2. When MixDeck detects the signal, select the same input in your game or chat app.
3. Add a local audio file, enable **Send to mic**, set **Music in mic** to a low level and play the track. Use your chat app's microphone test to preview the result if available.

MixDeck checks the processed Windows input. A chat app may then apply noise suppression, voice activation or other filters.

## Switch microphones

Close VoxLane and other apps using the mixer. Click the gear in the microphone panel, choose **Disconnect** and approve the Windows prompt. Select the new input and repeat the connection steps. If you plugged in the device after opening MixDeck, use the gear menu and choose **Refresh devices**.

## Update the player

**The microphone stays connected during a player update.** Close other apps using the mixer before installing an update. Leave the audio files and `%LOCALAPPDATA%\MixDeck\library.json` in place to keep the library and shortcuts.

In the player's top bar, click **Check for updates** to check GitHub Releases right away and open the **Updates** dialog.

**Automatic checks** are on by default. MixDeck looks for a newer public stable release 15 seconds after each launch and every six hours while running. Turn off this switch to stop scheduled checks. Manual checks remain available. Checking for a version never downloads or installs a player EXE.

**Legacy MSI installation.** MixDeck notifies you when an update is available. Choose **GitHub Releases**, download `MixDeck-Setup.msi` manually, close the player and run the MSI.

**Wizard installation and both portable builds**

1. When a new build is available, the button in the upper-right corner turns into a bright badge showing the version. Click the badge to open **Updates**.
2. Select **Download**. MixDeck downloads the same build type you are using and verifies the SHA-256 digest, x64 format, product name and version.
3. Choose **Install and restart** when you can interrupt playback. MixDeck replaces the player in the same folder and keeps the previous EXE alongside it with a name ending in `.backup.exe`. The wizard installation keeps the name `MixDeck.exe` and your shortcuts continue to work.

If you exit MixDeck before choosing **Install and restart**, the temporary file is discarded and the current player stays in place. You can download the update again later.

If an update fails, close other copies, check the folder permissions and try again. You can also download the correct EXE from [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest). Keep Windows security protections enabled.

## Update the microphone module for ducking

The 1.1 effect still supports playback. The player updater leaves installed system files alone. To use [Auto ducking](Usage.md) with an older effect, upgrade it separately.

1. End calls and close apps using the microphone.
2. Select the connected input and open **Diagnostics** or **Auto ducking**. Choose **Update module** and confirm the prompt.
3. Windows asks for administrator permission and briefly interrupts audio. MixDeck checks the existing module before replacing it.
4. Once audio returns, run **Check signal → Check** before a call. Enable **Auto ducking** in the mixer.

If the older DLL cannot be verified, open the EXE that installed it, choose **Microphone → ⚙ → Disconnect**, then connect the input from the new EXE. This fallback applies only to replacing the effect.

## Remove MixDeck

To stop sending tracks temporarily, turn off **Send to mic** or close the player. The audio effect stays registered.

Leave the effect connected if VoxLane or another app still needs it. Otherwise close those apps, choose **Microphone → ⚙ → Disconnect** and approve the Windows prompt. Wait for audio to return and for **Connect microphone** to reappear.

Close MixDeck. For a wizard or legacy MSI installation, uninstall MixDeck through **Settings → Apps → Installed apps**. For a portable copy, delete the player EXE. You can delete unwanted `.backup.exe` copies and, if you no longer want your library and settings, `%LOCALAPPDATA%\MixDeck\library.json`. Your original audio files stay in place.

If the player cannot verify the installed DLL, try the EXE that connected it. If you lost it, retrieve the same file from the original release. For a custom build, use your saved copy of that build. Deleting the EXE alone leaves the system effect connected.

[Home](Home.md) · [Player and mixer](Usage.md) · [Troubleshooting](Troubleshooting.md)
