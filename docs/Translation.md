# Translating MixDeck

English is the default interface and the fallback for an unknown language. The selector beside the globe changes the interface without restarting playback. MixDeck stores the selected language in the local library. Device names, track names, Windows prompts and errors returned directly by drivers can appear in the system language.

## Edit an existing language

1. Open [the language files](../MixDeck/Languages/). Use [en.json](../MixDeck/Languages/en.json) as the reference. Each file is a flat UTF-8 JSON object.
2. Change only the values. Keep `{0}` where the app inserts a name or key. Preserve paragraph breaks written as `\n\n`.
3. Keep the labels for mixer controls and track buttons short. Use the same names in the [translated guides](readme/). The screenshots are always in English.
4. Run `dotnet run --project tests/Hotkeys/HotkeyTests.csproj -c Release`. It checks all embedded locales for missing or extra keys, empty strings, invalid substitutions, selection and fallback.
5. [Build](../wiki/Development.md) and check the language in the library, mixer, microphone setup and shortcut editor. Test the narrowest window. You can inspect these screens without installing the audio effect.

## Add a language

Copy `MixDeck/Languages/en.json` to a file named with its language tag, such as `it.json`. Add the tag and native display name to `L.Languages` in [L.cs](../MixDeck/L.cs). The player and tests embed every JSON file in that folder automatically.

Translate the quick start in `docs/readme/README.<tag>.md`. Update the language links in the root README and every translation. If the language changes text direction or needs a different layout, test the controls before submitting a change.
