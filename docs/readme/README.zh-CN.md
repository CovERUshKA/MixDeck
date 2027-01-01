[English](../../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Français](README.fr.md) · [Português (BR)](README.pt-BR.md) · [Українська](README.uk.md) · **简体中文** · [日本語](README.ja.md) · [한국어](README.ko.md)

# MixDeck

MixDeck 可以将本地音乐或音效与麦克风人声混合，直接送入游戏或语音聊天。你可以继续使用原来的麦克风，并分别调节对方和自己耳机里听到的音乐音量。

![MixDeck 曲库与混音器（英文界面）](../images/mixdeck.png)

**外观。** 在应用或网站顶部选择主题。显示器图标表示跟随系统，太阳表示浅色，月亮表示深色。每个应用和浏览器都会分别保存设置。

## 下载

适用于 Windows 10 / 11 x64。选择一个版本即可。

- **[MixDeck-Setup.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Setup.exe)** — 推荐使用的安装程序，已包含 .NET。
- [MixDeck-Standalone.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck-Standalone.exe) — 自带 .NET 的便携版。
- [MixDeck.exe](https://github.com/CovERUshKA/MixDeck/releases/latest/download/MixDeck.exe) — 体积更小的便携版，需要 [.NET 10 Desktop Runtime x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)。

在安装向导中为 `MixDeck.exe` 选择文件夹。程序会在“开始”菜单中添加快捷方式，你也可以选择创建桌面快捷方式。

如需继续使用 MSI 版，请手动从 [GitHub Releases](https://github.com/CovERUshKA/MixDeck/releases/latest) 下载 `MixDeck-Setup.msi`，关闭 MixDeck 后运行该文件进行更新。如要改用 `MixDeck-Setup.exe`，请先卸载 MSI 版。

三个版本都包含 MixDeckMic 音频效果模块。使用便携版时，请保留 EXE 文件，以便日后断开该模块。

## 首次使用

1. 在加入语音聊天前打开程序。界面默认为英语，点击窗口顶部的 **English**，选择 **简体中文**。
2. 在**麦克风**面板选择平时使用的输入设备，点击**连接麦克风 → 连接**。模块未签名，请先确认文件来源可信，再批准 Windows 的管理员权限请求。连接和断开模块时，电脑声音会中断几秒。
3. 点击**检测信号 → 检测**。测试约需两秒，不保存录音。即使关闭了音乐传送，通话中的其他人也可能听到测试音。检测成功后，在游戏或语音软件中选择同一个麦克风。
4. 点击**添加**，或将音频文件拖入曲库。开启**传入麦克风**，先调低**传入麦克风的音乐**音量，再点击曲目旁的 ▶。
5. 点击另一首曲目的 ▶ 即可切换，原曲目会停止。按**空格**暂停或继续，点击波形可跳转。用**本地播放**单独设置耳机和自己听到的音乐音量。

## 为每首曲目设置快捷键

![为曲目分配快捷键（英文界面）](../images/hotkeys.png)

点击曲目时长右侧的键盘按钮，按下 **F8** 或 **Ctrl+Shift+7** 等按键，再点击**保存**。橙色表示快捷键已被占用。选择**重新分配**会将快捷键从原曲目移至当前曲目。选择**取消分配**可移除快捷键并保留曲目。

前九首曲目默认使用 **Ctrl+Alt+1～9**，第十首及以后的曲目也能单独设置。窗口最小化后，全局快捷键仍然有效。按曲目快捷键可从头播放，按 **Ctrl+Alt+0** 可停止。若只绑定一个字母，在其他应用中打字也可能触发播放。

## 如何通过 VoxLane 使用手机麦克风？

在 [VoxLane](https://coverushka.github.io/VoxLane/)、MixDeck 1.3.0 或更高版本以及语音软件中，选择同一个已启用 MixDeckMic 音频效果（APO）的麦克风。在 MixDeck 中开启“传入麦克风”和“自动闪避”。MixDeck 会根据 VoxLane 处理后的人声，在你说话时自动降低音乐音量。

[SharedMic SDK](https://github.com/CovERUshKA/VoxLane/tree/main/SDK)

## 使用限制与卸载

- 支持 Windows 能解码的 MP3、WAV、FLAC、M4A、AAC 和 WMA 文件。曲库保存文件路径，移动文件后需要重新添加。
- 一次只能连接一个麦克风。部分驱动和独占或原始采集模式可能会跳过系统音频效果。若检测通过但对方听不到音乐，请检查语音软件的降噪、自动增益和语音激活阈值。
- 暂停或停止播放后，人声音量会恢复正常。如需静音，请在语音软件中关闭麦克风。
- 如果 VoxLane 或其他应用仍在使用该效果，请保持连接。如果不再需要，请选择**麦克风 → ⚙ → 断开连接**并确认。等声音恢复后再退出。请在 Windows 设置中卸载安装版，或直接删除便携版 EXE。曲库、设置和快捷键保存在 `%LOCALAPPDATA%\MixDeck\library.json`。

## 1.2.0 新功能

- **麦克风 → 诊断**可检查输入设备的设置和兼容性，不会录音或发送测试音。若想确认声音能否传入麦克风，请在通话前单独运行**检测信号**。
- 点击**混音器 → 自动闪避**，设置**人声阈值**和**音乐衰减幅度**（百分比）。打开右侧开关后，说话时传入麦克风的音乐会自动减弱，耳机音量保持不变。如果使用的是 1.1 版模块，请点击**更新模块**。此操作需要管理员权限并会重启 Windows 音频服务，请先结束通话。
- 点击窗口顶部的**检查更新**可手动检查并打开**更新**窗口。**自动检查更新**默认开启，可随时关闭。开启后，MixDeck 会在每次启动时及之后每隔 6 小时检查一次 GitHub Releases。使用新安装程序安装的版本和两个便携版都支持在应用内更新。更新时会保留原安装目录。有新版本时，右上角的按钮会变成醒目的版本号标签 **vX.Y.Z**。点击该标签，依次选择**下载 → 安装并重启**即可更新。程序不会自动下载或安装更新。

更多说明与故障排查请参阅 [Wiki](../../wiki/Home.md)。
