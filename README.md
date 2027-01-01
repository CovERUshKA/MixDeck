**English** · [Русский](docs/readme/README.ru.md) · [Deutsch](docs/readme/README.de.md) · [Español](docs/readme/README.es.md) · [Français](docs/readme/README.fr.md) · [Português (BR)](docs/readme/README.pt-BR.md) · [Українська](docs/readme/README.uk.md) · [简体中文](docs/readme/README.zh-CN.md) · [日本語](docs/readme/README.ja.md) · [한국어](docs/readme/README.ko.md)

# MixDeck

Play a sound effect, a song or a countdown through the **microphone you already use**. MixDeck blends the file with your voice on Windows. Set a hotkey for each track and trigger it without leaving your game.

**[Download for Windows x64](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe)** · [All builds and checksums](https://github.com/CovERUshKA/MixDeck/releases/latest) · [User guide](wiki/Home.md) · [Troubleshooting](wiki/Troubleshooting.md)

![English MixDeck window with a five-track library, keyboard shortcuts, microphone selection and separate voice, music and headphone controls](docs/images/mixdeck.png)

## Choose a download

| File | Requirements |
| --- | --- |
| [**MixDeck-Standalone.exe**](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) | Recommended for Windows 10/11 x64. Includes the .NET runtime. |
| [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) | Smaller download for PCs with the [.NET 10 Desktop Runtime for x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). |

Download **one** EXE, keep it in a writable folder and run it without administrator privileges. Both builds include the MixDeckMic audio effect. The app starts in English. Use the globe menu in the title bar to switch languages at any time.

## Play your first track

1. **Preview locally.** Open MixDeck, click **Add** or drop files or a folder into **Library**. Select your headphones under **Local playback** and leave **Send to mic** off to listen privately.
2. **Connect once.** Outside a call, choose the microphone you use in voice chat. Choose **Diagnostics** to review compatibility without recording or sending a tone. If the input is ready, choose **Connect microphone → Connect**. The unsigned system effect needs administrator permission. Connecting it briefly restarts Windows Audio.
3. **Check the input.** Click **Check signal → Check**. The two-second test is audible to apps using that microphone, even with **Send to mic** off. MixDeck saves no recording.
4. **Play in chat.** Keep that same microphone selected in your chat app. Enable **Send to mic**, start with **Music in mic** low and press ▶. Adjust **Voice during playback** independently of your headphone volume.

The player accepts MP3, WAV, FLAC, AAC, M4A and WMA files. Decoding depends on installed Windows codecs. Click the waveform to seek, enable repeat for a loop, or press **Ctrl+F** to find a track.

## Talk over music

Turn on **Auto ducking** in the mixer. Click its name to set **Music reduction** and **Voice threshold**. The defaults lower music in the microphone by 70% when the input passes −38 dBFS. Your headphone volume stays the same. Ducking starts off and uses the microphone level, so loud background noise can trigger it too.

![English Auto ducking settings for music reduction and voice threshold](docs/images/ducking.png)

## Updates

![Normal Check for updates button above an example v1.3.0 notification](docs/images/updates.png)

*The second row shows an example of a newer version.*

Click **Check for updates** in the top bar to check GitHub Releases and open **Updates**. The **Automatic checks** switch is on by default. MixDeck checks 15 seconds after each launch and every six hours while running. Turn it off to check only when you choose.

When a newer stable build is available, the button becomes a bright version badge in the upper-right corner. Click the badge, then **Download → Install and restart**. MixDeck checks the SHA-256 digest, architecture and version and keeps a backup of the old EXE. Downloading and installing each require your approval. If you quit before installing, MixDeck deletes the temporary file.

Updating the player leaves the microphone effect connected. The 1.1 module still plays tracks. For ducking, end calls and choose **Diagnostics → Update module** or open **Auto ducking → Update module**. Updating a verified older module needs administrator approval and briefly interrupts Windows audio. [See the upgrade guide](wiki/Installation.md).

## One hotkey per track

Click the keyboard button on a track, press a key such as **F8** or a combination such as **Ctrl+Shift+K**, then click **Save**. You can assign tracks beyond the first nine. Shortcuts stay with the file when other rows are removed.

![English Track hotkey dialog showing Ctrl+Shift+K for Countdown](docs/images/hotkeys.png)

| Action | How |
| --- | --- |
| Play from the beginning with MixDeck minimized | Press the track’s hotkey. The first nine default to **Ctrl+Alt+1** through **Ctrl+Alt+9**. |
| Move a shortcut to another track | Enter it on the new track and choose **Reassign**. |
| Clear a shortcut | Click its button and choose **Unassign**. |
| Stop from another app | Press **Ctrl+Alt+0** with global hotkeys enabled. |
| Pause all global shortcuts | Choose **Hotkeys → Disable global hotkeys**. |

An orange shortcut is already in use. Choose another combination. Single letters can interrupt typing in other apps. [See the complete keyboard guide](wiki/Hotkeys.md).

## Compatibility and removal

MixDeckMic is a user-mode Windows Audio Processing Object (APO) built in C++. It connects to one capture device at a time. No separate equalizer or virtual audio cable is required.

- **Version 1.1 was tested on Windows 11 x64 with VB-Audio Virtual Cable output.** The 1.2 effect has passed automated tests. A live microphone test of this version is still pending. Other drivers may reserve the effect slot or bypass audio processing. MixDeck leaves existing third-party effects in place. Chat noise suppression may filter music.
- **Every app using the processed input can hear the mix.** Your voice returns to its normal level when playback stops. Use the chat app’s mute control when you need privacy.
- **Before removing MixDeck**, choose **Microphone → ⚙ → Disconnect**. Wait for audio to return, then close the app. Deleting the EXE alone leaves the effect registered.

[Setup and removal](wiki/Installation.md) · [Mixer controls](wiki/Usage.md) · [Privacy and local files](wiki/Privacy.md) · [Report a problem](https://github.com/CovERUshKA/MixDeck/issues/new/choose)

## Build and contribute

Run `.\Build.cmd` from the repository root with .NET 10 SDK, MSVC v145 x64 and Windows SDK 10.0.26100.0 installed. The script builds the native effect, embeds it in the player and writes `publish\MixDeck.exe`. Building does not register the effect.

[Build and tests](wiki/Development.md) · [Translations](docs/Translation.md) · [Contributing](CONTRIBUTING.md) · [Changes](CHANGELOG.md) · [Component notices](THIRD_PARTY_NOTICES.md)

The screenshots use an example library. Audio files are not included. No license is specified for the original MixDeck code.
