# Privacy and local data

## Who can hear the music?

MixDeck adds the track to the processed signal of your selected microphone. Two apps using that input at the same time can both receive the track. For example, people in a call may hear the music while a screen recorder with microphone capture enabled records it.

To preview a track privately, switch off **Send to mic** and choose your headphones under **Local playback** before starting the track. Disconnecting headphones leaves transmission to chat active.

> **Voice during playback** adjusts your voice only while the effect mixes in music. Even at 0%, your voice becomes audible again when you pause, stop the track or close MixDeck. For a private conversation, mute your microphone in every app using it.

## Diagnostics and Auto ducking

**Diagnostics** reads settings for the selected device and the installed audio effect. It does not start a recording or send a test tone. If the last signal test used this input, its result can appear in the report.

**Auto ducking** measures speech levels locally. During phone transmission, the mixer uses the voice signal after VoxLane processing. Otherwise the system effect measures the original microphone. Neither detector transcribes words.

The local mixer receives audio from apps connected through a Windows named pipe for the current account and session. With VoxLane running, this audio can include your phone microphone. Connected clients receive status and levels. The original Windows microphone stays inside the system audio effect.

## What happens during a signal check?

When you run **Check signal**, the player briefly opens the selected input and sends test tones through it. The check works even when **Send to mic** is off. Run it before joining a call to avoid sending test tones to others.

MixDeck analyzes the levels of two frequencies in memory and reports the result. It does not save a recording of your conversation. During normal playback, the system effect processes your voice in the Windows audio stream. The player receives status information and peak levels.

## Network access

**Automatic checks** are on by default. MixDeck requests public GitHub release information 15 seconds after launch and every six hours while running. It may read a checksum file if release metadata lacks a digest. For wizard and portable installations, the player EXE downloads only when you choose **Download**. Installation requires a separate click on **Install and restart**. Quitting before installation removes the temporary download.

For legacy MSI installations, MixDeck reports available updates. Choose **GitHub Releases** to open the release page and download the new MSI yourself.

GitHub and its download service receive ordinary HTTPS requests, including your public IP address and the MixDeck client name. The updater sends no library, microphone data or account credentials.

To stop scheduled requests, turn off **Automatic checks** in **Updates**. The **Check for updates** button opens that dialog and starts a manual check. **GitHub Releases** opens GitHub in your browser. Local playback and microphone mixing work offline.

## What stays on the PC?

| Location | Contents |
| --- | --- |
| `%LOCALAPPDATA%\MixDeck\library.json` | File paths, selected track, device and mixer settings, language, hotkeys, repeat state and automatic check preference. |
| `%ProgramFiles%\MixDeckMic\MixDeckMic.dll` | The system audio effect Windows loads for the selected input. |
| `%ProgramFiles%\MixDeckMic\MixDeckMic.dat` | A file-backed ring buffer holds a fraction of a second of mixed audio. It can include music, phone voice and other client sounds. The mixer clears the ring when all sources stop normally. After a crash, some samples may remain. |
| Installation folder | The wizard places the self-contained `MixDeck.exe` and the uninstaller in your chosen local folder. |
| Player folder | A temporary `.pending` download and a `.backup.exe` copy of the previous player when installing an update. |
| Windows registry | Effect registration, the link to one input and values used to disconnect it. |

The library points to your original audio files. Access to files in a cloud folder or on a network drive depends on that service. MixDeck requires no account and does not upload tracks to a server.

## Global hotkeys

MixDeck registers your chosen shortcuts with Windows. The settings file contains key and modifier codes. MixDeck does not record text typed into other apps. A single letter registered as a global hotkey can interfere with typing in other windows. You can [change or temporarily disable shortcuts](Hotkeys.md).

## Sharing a bug report

Before posting screenshots, hide private filenames and tooltips containing full paths. Leave out settings files and audio buffers. Include your app version, device model, error text and [test results](Troubleshooting.md).

## Moving your library

Close MixDeck and back up `library.json` along with the audio files. On the new computer, restore the original file paths or add the tracks again. Connect the microphone effect separately on the new device.

[Home](Home.md) · [Disconnect and uninstall](Installation.md)
