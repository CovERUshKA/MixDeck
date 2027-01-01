# Third-party components

MixDeck includes the following components and notices.

| Component | Use | Notice |
| --- | --- | --- |
| NAudio 2.2.1 and its audio packages | File playback, sample conversion and Windows audio APIs | [Mark Heath, MIT](MixDeck/NAudio-LICENSE.txt) |
| MinimalAPO | Starting point for the native MixDeckMic effect | [Original public-domain dedication](native/MinimalAPO-License.txt) |
| .NET runtime | Included in the self-contained player, both portable and installed | [License](MixDeck/Notices/dotnet-runtime.txt) and [third-party notices](MixDeck/Notices/dotnet-third-party.txt) |
| .NET Windows Desktop | WPF runtime in the self-contained player | [License](MixDeck/Notices/windowsdesktop.txt) |
| [Inno Setup 6.7.4](https://jrsoftware.org/inno-setup/downloads) | Windows installation wizard and bundled translations | [Inno Setup license](installer/Inno-LICENSE.txt) |
| [Simplified Chinese translation](installer/ChineseSimplified.isl) | Simplified Chinese messages in the wizard | [Zhenghan Yang (Kira), upstream source](https://github.com/jrsoftware/issrc/blob/09c2c0484f1622b2065786fcab5d7f167dc7c86a/Files/Languages/ChineseSimplified.isl) under the [Inno Setup license](installer/Inno-LICENSE.txt) |

Both player builds embed the NAudio and MinimalAPO notices. The self-contained build embeds the runtime notices as well. The example tracks in the screenshots are illustrative. No audio files or third-party microphone drivers are distributed.

These notices cover the respective components. No project license is specified for the original MixDeck code.
