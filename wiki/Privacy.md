# Privacy and local data

## Who can hear the music?

MixDeck adds the track to the processed signal of your selected microphone. Two apps using that input at the same time can both receive the track. For example, people in a call may hear the music while a screen recorder with microphone capture enabled records it.

To preview a track privately, switch off **Send to mic** and choose your headphones under **Local playback** before starting the track. Disconnecting headphones leaves transmission to chat active.

> **Voice during playback** adjusts your voice only while the effect mixes in music. Even at 0%, your voice becomes audible again when you pause, stop the track or close MixDeck. For a private conversation, mute your microphone in every app using it.

## What happens during a signal check?

When you run **Check signal**, the player briefly opens the selected input and sends test tones through it. The check works even when **Send to mic** is off. Run it before joining a call to avoid sending test tones to others.

MixDeck analyzes the levels of two frequencies in memory and reports the result. It does not save a recording of your conversation. During normal playback, the system effect processes your voice in the Windows audio stream. The player receives status information, the sample rate and the peak signal level.

## What stays on the PC?

| Location | Contents |
| --- | --- |
| `%LOCALAPPDATA%\MixDeck\library.json` | File paths, selected track, device and mixer settings, language, hotkeys and repeat state. |
| `%ProgramFiles%\MixDeckMic\MixDeckMic.dll` | The system audio effect Windows loads for the selected input. |
| `%ProgramFiles%\MixDeckMic\MixDeckMic.dat` | A ring buffer holding the last fraction of a second of music, status and levels. The player clears the audio buffer on a normal stop. After a crash, some data may remain until the next launch. |
| Windows registry | Effect registration, the link to one input and values used to disconnect it. |

The library points to your original audio files. Access to files in a cloud folder or on a network drive depends on that service. MixDeck requires no account and does not upload tracks to a server.

## Global hotkeys

MixDeck registers your chosen shortcuts with Windows. The settings file contains key and modifier codes. MixDeck does not record text typed into other apps. A single letter registered as a global hotkey can interfere with typing in other windows. You can [change or temporarily disable shortcuts](Hotkeys.md).

## Sharing a bug report

Before posting screenshots, hide private filenames and tooltips containing full paths. Leave out settings files and audio buffers. Include your app version, device model, error text and [test results](Troubleshooting.md).

## Moving your library

Close MixDeck and back up `library.json` along with the audio files. On the new computer, restore the original file paths or add the tracks again. Connect the microphone effect separately on the new device.

[Home](Home.md) · [Disconnect and uninstall](Installation.md)
