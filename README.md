**English** · [Русский](docs/readme/README.ru.md) · [Deutsch](docs/readme/README.de.md) · [Español](docs/readme/README.es.md) · [Français](docs/readme/README.fr.md) · [Português (BR)](docs/readme/README.pt-BR.md) · [Українська](docs/readme/README.uk.md) · [简体中文](docs/readme/README.zh-CN.md) · [日本語](docs/readme/README.ja.md) · [한국어](docs/readme/README.ko.md)

# MixDeck

Play a sound effect, a song or a countdown through the **microphone you already use**. MixDeck blends the file with your voice on Windows. Set a hotkey for each track and trigger it without leaving your game.

Use your Android phone as a microphone with [VoxLane](https://coverushka.github.io/VoxLane/). MixDeck can play tracks through the same input and reduce the music level when you speak.

**[Download the Windows x64 installer](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** · [All builds and checksums](https://github.com/CovERUshKA/MixDeck/releases/latest) · [User guide](wiki/Home.md) · [Troubleshooting](wiki/Troubleshooting.md)

![English MixDeck window with a five-track library, keyboard shortcuts, microphone selection and separate voice, music and headphone controls](docs/images/mixdeck.png)

**Appearance.** Use the theme control at the top of the app or website. The monitor follows the system, the sun selects light mode and the moon selects dark mode. Each app and browser saves its own choice.

## Choose a download

| File | Requirements |
| --- | --- |
| **[MixDeck-Setup.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** | Recommended installer with .NET included. |
| [MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) | Portable version with .NET included. |
| [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) | Smaller portable version. Requires [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). |

Choose **one** download for Windows 10/11 x64. In the setup wizard, select a folder for `MixDeck.exe`. You’ll get a Start menu shortcut and can also add one to the desktop. For a portable version, keep the EXE in a writable folder.

Already using the MSI? To stay on MSI, download `MixDeck-Setup.msi` manually from [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest) and run it with MixDeck closed. To switch to `MixDeck-Setup.exe`, uninstall the MSI version first.

Start the player without administrator privileges. All downloads include the MixDeckMic effect. You decide when to connect it to a microphone. The app starts in English. Use the globe menu in the title bar to switch languages.

## Play your first track

1. **Preview locally.** Open MixDeck, click **Add** or drop files or a folder into **Library**. Select your headphones under **Local playback** and leave **Send to mic** off to listen privately.
2. **Connect once.** Outside a call, choose the microphone you use in voice chat. Choose **Diagnostics** to review compatibility without recording or sending a tone. If the input is ready, choose **Connect microphone → Connect**. The unsigned system effect needs administrator permission. Connecting it briefly restarts Windows Audio.
3. **Check the input.** Click **Check signal → Check**. The two-second test is audible to apps using that microphone, even with **Send to mic** off. MixDeck saves no recording.
4. **Play in chat.** Keep that same microphone selected in your chat app. Enable **Send to mic**, start with **Music in mic** low and press ▶. Adjust **Voice during playback** independently of your headphone volume.

The player accepts MP3, WAV, FLAC, AAC, M4A and WMA files. Decoding depends on installed Windows codecs. Click the waveform to seek, enable repeat for a loop, or press **Ctrl+F** to find a track.

## Talk over music

Turn on **Auto ducking** in the mixer. Click its name to set **Music reduction** and **Voice threshold**. The defaults lower music in the microphone by 70% when the input passes −38 dBFS. Your headphone volume stays the same. Ducking starts off and uses the microphone level, so loud background noise can trigger it too.

![English Auto ducking settings for music reduction and voice threshold](docs/images/ducking.png)

## Use your phone as the microphone

1. Connect the MixDeckMic effect to a compatible Windows input once. If [VoxLane](https://coverushka.github.io/VoxLane/) already connected that input, keep the existing setup. The effect supplied with MixDeck 1.2 works with 1.3.0.
2. Select the same **APO** input in VoxLane, the **Microphone** panel in MixDeck and your game. Start voice transmission on the phone. The VoxLane badge beside the microphone title shows the level after phone audio processing.
3. Turn on **Send to mic** and **Auto ducking**. With phone audio active, MixDeck measures the processed voice before applying **Voice during playback**. When the phone stream stops, ducking uses the original microphone again.

Stopping a track leaves the phone stream running. Muting the phone can leave the original Windows microphone audible. **Mute the input in your game for privacy.**

Developers can send additional audio sources to the local mixer with the [SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK).

## Updates

![Normal Check for updates button above an example v1.3.0 notification](docs/images/updates.png)

*The second row shows an example of a newer version.*

Click **Check for updates** in the top bar to check GitHub Releases and open **Updates**. The **Automatic checks** switch is on by default. MixDeck checks 15 seconds after each launch and every six hours while running. Turn it off to check only when you choose.

When a newer stable build is available, click the bright version badge. Before updating, close VoxLane and other apps using the mixer. Your library, shortcuts and settings stay in `%LOCALAPPDATA%\MixDeck\library.json`.

- **New installer** — Choose **Download → Install and restart** and follow the wizard. MixDeck updates in its current folder.
- **Existing MSI installation** — Choose **GitHub Releases** in the update window, download `MixDeck-Setup.msi` manually, close MixDeck and run the file.
- **Portable EXE** — Choose **Download → Install and restart**. MixDeck checks the SHA-256 digest, architecture and version and keeps a backup of the old EXE. Download and installation each require your approval. If you quit before installing, MixDeck discards the temporary file.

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

- **Compatibility varies by driver.** Version 1.3.0 passed offline tests with simulated voice and music sources. A live microphone test is still pending. Drivers may reserve the effect slot or bypass processing. MixDeck leaves existing third-party effects in place. Chat noise suppression may filter music.
- **Every app using the processed input can hear the mix.** Your voice returns to its normal level when playback stops. Use the chat app’s mute control when you need privacy.
- **Keep the effect connected** if VoxLane or another app still needs it. Otherwise close those apps, choose **Microphone → ⚙ → Disconnect** and wait for audio to return. Close MixDeck. Remove the installed version from Windows **Installed apps** or delete the portable EXE.

[Setup and removal](wiki/Installation.md) · [Mixer controls](wiki/Usage.md) · [Privacy and local files](wiki/Privacy.md) · [Report a problem](https://github.com/CovERUshKA/MixDeck/issues/new/choose)

## Build and contribute

Run `.\Build.cmd` from the repository root with .NET 10 SDK, MSVC v145 x64 and Windows SDK 10.0.26100.0 installed. The script builds the native effect, embeds it in the player and writes `publish\MixDeck.exe`. Building does not register the effect.

[Build and tests](wiki/Development.md) · [Translations](docs/Translation.md) · [Contributing](CONTRIBUTING.md) · [Changes](CHANGELOG.md) · [Component notices](THIRD_PARTY_NOTICES.md)

The screenshots use an example library. Audio files are not included. No license is specified for the original MixDeck code.
