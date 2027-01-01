# Player and mixer

## Add tracks

Choose **Add** or press **Ctrl+O** and select one or more files. You can also drag files or a folder into the window. MixDeck adds files directly inside the folder. Drag in subfolders separately.

MixDeck supports MP3, WAV, FLAC, M4A, AAC and WMA files that your computer can decode. The library stores file paths and skips duplicates. If you move a track, add it again and check its hotkey.

| Action | How to do it |
| --- | --- |
| Select without playing | Click the track name. Selecting a different track stops the current one. |
| Play or pause | Click ▶ on the track row or press **Space** in the player. |
| Restart from the beginning | Double-click the row or press the track's hotkey. |
| Jump to a section | Click the waveform or drag across it and release. |
| Loop a track | Turn on repeat to the right of the next-track button. With repeat off, playback stops at the end. |
| Find and play a track | Press **Ctrl+F**, type part of a name and press **Enter** to play the first match. |
| Remove a track from the library | Click the trash icon on the row. The original file stays on disk. |

MixDeck plays one track at a time. Starting another track stops the previous one.

## Set separate levels for chat and headphones

| Control | What it changes |
| --- | --- |
| **Send to mic** | Sends music to apps using the processed microphone input. Switch it off to pass your voice through as usual. |
| **Music in mic** | Sets the track volume for your listeners. At 0%, the track stops reaching the microphone. Other sources can still play. |
| **Voice during playback** | Adjusts your voice level while the effect mixes in music. Pausing or stopping restores the normal microphone level. |
| **Auto ducking** | Temporarily lowers the music sent to the microphone while you speak. |
| **Local playback** | Selects the output device and music volume for you. MixDeck plays only the track through this output. |

**For privacy, mute your microphone in the chat app.** Even at 0% voice volume, your microphone becomes audible again as soon as the effect stops mixing music.

## Set up Auto ducking

This switch starts off. If MixDeck reports an older effect, [update the microphone module](Installation.md) first.

1. Turn on **Send to mic**. Set **Music in mic** to 20% and **Voice during playback** to 100% as a starting point. Ducking needs both levels above zero.
2. In **Mixer**, turn on the **Auto ducking** switch. Click the **Auto ducking** label to adjust the two sliders.
3. Play a track and speak normally in your chat app’s microphone test. The music sent to chat dips while you speak and rises smoothly after a short pause. Your headphones keep playing at the **Local playback** level.

| Setting | Range | Starting point |
| --- | --- | --- |
| **Music reduction** | 1–100% | 70% leaves 30% of the usual music level. At 100%, music fades out completely during speech. |
| **Voice threshold** | −60 to −20 dBFS | Start at −38 dBFS. Try −45 for a quiet voice or −30 if background sound triggers ducking. |

## Use VoxLane and MixDeck together

Select the same MixDeckMic input in [VoxLane](https://coverushka.github.io/VoxLane/), MixDeck 1.3.0 or later and your chat app. In VoxLane, choose the APO route and start phone transmission. Watch the VoxLane badge beside **Microphone**. It shows the processed voice level before **Voice during playback** changes the volume.

Auto ducking follows this incoming signal while active and the original microphone otherwise. Background noise can also cross the threshold. Headphones make it easier to isolate your voice. Stopping a track leaves the phone stream running. Muting the phone can make the original input audible again.

## Try these setups

### Preview a section before a call

Turn off **Send to mic**, choose your headphones under **Local playback**, start the track and find the section on the waveform. Pause there. When ready, enable **Send to mic** and click ▶ to resume from that point. A track hotkey always restarts the file.

### Talk over background music

In **Mixer**, start with **Music in mic** at 20% and **Voice during playback** at 100%. Try your chat app's microphone test. If the music makes your speech hard to understand, lower **Music in mic**. Adjust **Local playback** separately for your headphones.

### Play a sound in a game without hearing it locally

Leave **Send to mic** enabled. Turn off local output in the **Local playback** list, [assign a hotkey](Hotkeys.md) to the track and minimize MixDeck.

[Home](Home.md) · [Hotkeys](Hotkeys.md) · [Troubleshooting](Troubleshooting.md)
