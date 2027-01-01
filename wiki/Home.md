# MixDeck for Windows x64

**English** · [Русский](ru/Home.md) · [Download MixDeck](https://github.com/CovERUshKA/MixDeck/releases/latest)

Play an audio file through the microphone you already use in a game or voice chat. The MixDeckMic audio effect mixes the track with your voice. You can set different music levels for your listeners and your headphones.

![MixDeck track library, microphone controls and mixer](../docs/images/mixdeck.png)

## Your first track

1. Download `MixDeck-Setup.exe` from the [latest release](https://github.com/CovERUshKA/MixDeck/releases/latest) and choose a folder in the wizard. For a portable copy or an existing MSI installation, see [Installation](Installation.md). The player starts in English by default. Choose **English** at the top of the window to change it.
2. Before joining a call, select your microphone and open **Diagnostics** to review compatibility without sending a tone. If the device is ready, choose **Connect microphone**. Confirm the system audio effect installation. Windows will briefly interrupt audio.
3. Run **Check signal**. Once MixDeck detects the test tones, select the same microphone in your chat app.
4. Drag a file into the library, turn on **Send to mic** and click ▶ beside the track.
5. Click the keyboard button on the track row to [assign a hotkey](Hotkeys.md). Use **Ctrl+Alt+0** to stop playback from a game.

**Talking over music?** Enable [Auto ducking](Usage.md) to reduce the music your listeners hear while you speak. Your headphones stay at their own level.

**Using your phone?** [VoxLane](https://coverushka.github.io/VoxLane/) and MixDeck 1.3.0 or later can use [the same microphone](Usage.md) at the same time.

**Coming from 1.1?** The [player and microphone effect update separately](Installation.md). MixDeck automatically checks for stable releases by default. If a version badge appears in the upper right, click it and choose **Download → Install and restart** when ready. To enable ducking on an older module, choose **Diagnostics → Update module** outside a call.

**Hardware coverage.** Version 1.1 passed an end-to-end test on Windows 11 x64 with WO Mic Device. The player sent a 44.1 kHz WAV file to the 48 kHz microphone input. Version 1.2 has passed automated tests and still needs verification on a live microphone. Drivers and voice chat filters can affect the result.

## Guides

| What you want to do | Guide |
| --- | --- |
| Download the app, connect a microphone, update or uninstall | [Installation and removal](Installation.md) |
| Play a track in chat and adjust your headphone volume | [Player and mixer](Usage.md) |
| Assign, change or remove a shortcut for any track | [Hotkeys](Hotkeys.md) |
| Find out why a track cuts out or only plays locally | [Troubleshooting](Troubleshooting.md) |
| Check who can hear the audio and what stays on the PC | [Privacy and local data](Privacy.md) |
| Build the app and test the audio effect | [Development](Development.md) |

**Quick starts**

[Deutsch](../docs/readme/README.de.md) · [Español](../docs/readme/README.es.md) · [Français](../docs/readme/README.fr.md) · [Português (BR)](../docs/readme/README.pt-BR.md) · [Українська](../docs/readme/README.uk.md) · [简体中文](../docs/readme/README.zh-CN.md) · [日本語](../docs/readme/README.ja.md) · [한국어](../docs/readme/README.ko.md)
