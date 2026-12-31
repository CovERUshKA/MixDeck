# Installation and removal

## Choose one download

Open the [latest MixDeck release](https://github.com/CovERUshKA/MixDeck/releases/latest) and expand **Assets**. Both builds run on Windows x64.

| File | Choose it if… |
| --- | --- |
| `MixDeck-Standalone.exe` | You are unsure whether .NET is installed. This download includes the runtime. |
| `MixDeck.exe` | You already have the .NET 10 Desktop Runtime for x64 and want the smaller file. |

The **Source code** archives are for [building the app](Development.md). Both EXEs include MixDeckMic. You do not need a separate DLL, virtual cable or third-party equalizer.

> **Keep the EXE you use to connect the microphone.** You will need it to disconnect the effect before updating or removing MixDeck. The app compares the installed DLL with its embedded copy during removal.

### Verify your download

If the release includes `SHA256SUMS.txt`, download it from the same release. Open PowerShell in your download folder and run the command for your file.

```powershell
Get-FileHash -LiteralPath .\MixDeck-Standalone.exe -Algorithm SHA256
```

For the smaller build, replace the filename with `MixDeck.exe`. Compare the `Hash` value with the entry for that file in `SHA256SUMS.txt`. Uppercase and lowercase letters are equivalent. If the values differ, do not run the file. Check the release and download it again.

## Connect your microphone

First, confirm that Windows picks up your voice. If you use WO Mic, connect your phone in the WO Mic client first. End calls and stop recording before setup. Connecting the effect restarts the Windows Audio service, which may interrupt all sound on the PC for a few seconds.

1. Launch the EXE normally. The player runs without administrator privileges. It starts in English by default. To switch languages, open the **English** menu beside the globe.
2. In the microphone panel, select the input you use in chat. For WO Mic, look for **Microphone (WO Mic Device)**.
3. Click **Connect microphone**, verify the device name in the dialog and choose **Connect**.
4. Windows requests administrator permission to register the effect. The module is unsigned. Approve the request only if you have verified the build and trust its source. If your PC blocks it, contact your administrator.
5. Wait for audio to return. If MixDeck asks you to restart Windows, save your work and restart the computer.

MixDeck connects to one input at a time and preserves existing third-party effects. A connection may fail if the driver already uses the required effect slot or does not allow processing. See [Troubleshooting](Troubleshooting.md).

## Check the signal before a call

1. Choose **Check signal**, then **Check**. MixDeck pauses track playback and sends quiet test tones to the microphone for about two seconds. Other apps using the input can hear them even when **Send to mic** is off.
2. When MixDeck detects the signal, select the same input in your game or chat app.
3. Add a local audio file, enable **Send to mic**, set **Music in mic** to a low level and play the track. Use your chat app's microphone test to preview the result if available.

MixDeck checks the processed Windows input. A chat app may then apply noise suppression, voice activation or other filters.

## Switch microphones

Click the gear in the microphone panel, choose **Disconnect** and approve the Windows prompt. Select the new input and repeat the connection steps. If you plugged in the device after opening MixDeck, use the gear menu and choose **Refresh devices**.

## Update MixDeck

1. Close voice chat apps. To back up settings and hotkeys, keep a copy of `%LOCALAPPDATA%\MixDeck\library.json`. Your audio files are stored separately.
2. In the previous version, choose **Microphone → ⚙ → Disconnect** and approve the Windows prompt. Wait for audio to return.
3. Close the old version. Run the new EXE, connect the microphone and check the signal again. Leave your settings file and original tracks in place to keep your library.

## Remove MixDeck

To stop sending tracks temporarily, turn off **Send to mic** or close the player. The audio effect stays registered.

To remove the effect, launch the same EXE you used to connect it. Choose **Microphone → ⚙ → Disconnect** and approve the Windows prompt. Wait for audio to return and for **Connect microphone** to reappear. Then close the app and delete the EXE. You can also delete `%LOCALAPPDATA%\MixDeck\library.json` if you no longer want your library and settings. This leaves your original audio files intact.

If you lost the EXE, retrieve the same file from the original release. For a custom build, use your saved copy of that build. Deleting the EXE alone leaves the system effect connected.

[Home](Home.md) · [Player and mixer](Usage.md) · [Troubleshooting](Troubleshooting.md)
