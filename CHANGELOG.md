# Changelog

## 1.2.0

- Inspect the selected microphone’s format, input level, audio enhancements, effect registration and compatibility in **Diagnostics**. The audible signal check remains a separate action.
- Lower music automatically while speaking. **Auto ducking** is off by default. Adjust the reduction from 1% to 100% and the trigger level from −60 to −20 dBFS. Local playback stays at its own level.
- Keep using the 1.1 effect for playback or choose **Update module** to add ducking. The system module requires a separate administrator confirmation.
- See a bright version badge when GitHub Releases has a newer stable build. **Automatic checks** run 15 seconds after each launch and every six hours. Turn them off in **Updates** or use **Check for updates** at any time.
- Choose **Download** and then **Install and restart** to update the player. MixDeck verifies the download and keeps a backup. Quitting before installation discards the temporary file.
- Added offline tests for diagnostics, update verification, staging and ducking.

## 1.1.0

- Assign a global shortcut to any track. Change, remove or move shortcuts between tracks. Orange buttons flag conflicts.
- Keep existing numbered shortcuts when opening a 1.0 library. Removing another row no longer shifts assignments.
- Change the interface language from the title bar. The ten choices are English, Russian, German, Spanish, French, Brazilian Portuguese, Ukrainian, Simplified Chinese, Japanese and Korean. New profiles start in English.
- Choose a self-contained download or a smaller build for the .NET 10 Desktop Runtime. Both include the same MixDeckMic effect.
- Added English screenshots, translated getting-started guides, a bilingual wiki and tests for shortcuts, library migration and translations.

## 1.0.0

- Play local audio through one compatible Windows microphone with the MixDeckMic capture effect.
- Control music, voice and headphone levels separately. Test the processed input before a call.
- Search a local library, seek on the waveform, repeat tracks and trigger the first nine tracks with numbered shortcuts.
