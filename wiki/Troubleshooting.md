# Troubleshooting

Start with a short, familiar audio file, headphones and one microphone. These checks help narrow down where the audio drops out.

| Check | What to do | What the result means |
| --- | --- | --- |
| File and headphones | Turn off **Send to mic**, choose your headphones under **Local playback**, turn up the level and play the file. | If you hear the track, the file decodes and local output works. |
| Microphone effect | Outside a call, choose **Check signal → Check**. | A successful check means the test tones reached the selected Windows input. This test generates its own signal, independent of the file. |
| Track in chat | Enable **Send to mic**, raise **Music in mic** above 0%, choose the same input in chat and start the track. | If the first two checks passed and chat is silent, check the chat app's voice settings. |

## Inspect your microphone without sending a tone

Select the input and click **Diagnostics** beside **Check signal** or **Connect microphone**. The report checks the input format, channels, volume and mute state when available. It also checks for disabled enhancements, effect conflicts, the current binding and the installed module. There is no recording or test tone.

| Result | Next step |
| --- | --- |
| **Ready for setup** | End calls, then choose **Connect microphone**. The driver still has to accept registration. |
| **Effect registered** | Review any warnings. Run **Check signal → Check** outside a call to verify the audio path. |
| **Check settings** | Follow the displayed guidance and choose **Refresh devices**. Check mute and input volume in Windows. |

A virtual microphone may lack a volume control. If **Check signal** remains available, you can still test it. A previous test result refers to that input and cannot confirm the current state of a chat app.

## MixDeck will not open

- If Windows asks for .NET, install `MixDeck-Setup.exe` or run the portable `MixDeck-Standalone.exe`. Both include .NET. The smaller `MixDeck.exe` download requires the .NET 10 Desktop Runtime for x64.
- If MixDeck says it is already running, open the existing window from the taskbar.
- Make sure you downloaded an EXE from **Assets** in the [Windows x64 release](https://github.com/CovERUshKA/MixDeck/releases/latest). The source archives are for building the app.

## My microphone is missing

Check that Windows lists the device as an input and the level meter responds to your voice. For WO Mic, connect the phone first. In MixDeck, choose **Microphone → ⚙ → Refresh devices**. If a driver update made the old input unavailable, disconnect it through the gear menu, then [connect the new input](Installation.md).

## The effect will not connect

| Problem | What to try |
| --- | --- |
| Another effect is already present | MixDeck preserves the manufacturer's settings. Try another microphone or check the existing effect's own settings. |
| The driver provides no effects section | This input is unavailable for connection. Try an input that supports system audio enhancements. |
| Audio enhancements are disabled | Open the selected input's properties in Windows sound settings. If **Audio enhancements** is available, enable device effects. |
| The installed module differs from the embedded copy | To disconnect, open the EXE you used to install the effect. Rebuilding the DLL can change it even if the version number stays the same. |
| Microphone access is denied | Check whether Windows privacy settings allow desktop apps to use your microphone. |

Registering the effect requires administrator approval. If your PC's policies block the module, contact your administrator. Leave Windows protections and registry entries intact.

## MixDeck is waiting for voice chat or the signal check fails

Waiting can be normal when no app is reading the input. Open the microphone test in your chat app or run **Check signal** in MixDeck.

1. Make sure the input is available, unmuted and set above zero.
2. Close apps holding the device in exclusive mode. If an app offers a choice of capture modes, try shared mode with system effects.
3. Reopen your game or chat app after connecting the effect. If Windows has yet to apply the effect, restart the PC and repeat the check.

## The test passes but others hear only my voice

Check **Send to mic** and **Music in mic**. **Local playback** changes only what you hear.

- Select the exact input from MixDeck in chat. The default input may point to a different device.
- If push-to-talk is enabled, hold the transmit key.
- Try disabling chat noise suppression, echo cancellation and automatic gain control one at a time. Check the voice activation threshold. Try a music mode if the app offers one.
- Check whether the app requests raw capture or exclusive access. These modes can bypass system effects.

## Echo, loud music or missing voice

Use headphones or turn off local output under **Local playback** to prevent the microphone from picking up your speakers. Set **Voice during playback** to 100%. Start **Music in mic** at 15–20% and raise it gradually.

## Ducking sounds wrong

Check the processed microphone input in your chat app. Your local headphone volume stays constant. Confirm **Send to mic**, **Auto ducking** and both mixer levels above zero. If the effect predates 1.2, see [Update the microphone module](Installation.md).

For missed quiet words, lower **Voice threshold** from −38 toward −45 dBFS. If keyboard noise causes dips, raise it toward −30. If music disappears completely, reduce **Music reduction** below 100%. [Mixer guide](Usage.md)

## Updates are unavailable or fail verification

If **Updates** offers only **GitHub Releases** for an existing MSI installation, download `MixDeck-Setup.msi` manually and run it with MixDeck closed. To switch to `MixDeck-Setup.exe`, uninstall the old MSI first. See [Installation](Installation.md).

For the wizard installation and both portable builds, open **Check for updates** or click the version badge. Choose **Download**, then **Install and restart**. Run MixDeck without elevation, check that you can replace files in the player folder and close any other copies. If verification fails, keep the old player and check the [release files](https://github.com/CovERUshKA/MixDeck/releases/latest). Discard incomplete downloads.

## A hotkey does nothing

Open **Hotkeys** and check whether global shortcuts are enabled. Close the assignment dialog, try the track's ▶ button and test an available combination such as **Ctrl+Shift+7**. If the button shows a conflict, [change the shortcut](Hotkeys.md). For number pad keys, check Num Lock.

## Report a problem

In the repository's **Issues** section, include the MixDeck version, which EXE you used, Windows version, microphone model and steps to reproduce the issue. Add the results of the three checks at the top of this page and the exact error text. Remove personal file paths, track names and device identifiers. Keep `library.json`, `MixDeckMic.dat` and recordings of conversations out of the report.

[Home](Home.md) · [Installation and removal](Installation.md) · [Privacy and local data](Privacy.md)
