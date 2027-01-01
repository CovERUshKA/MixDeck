; Standard Inno Setup wizard. Build with ../Build-Setup.ps1.
[Setup]
AppId={{DA6BE72A-DF90-4907-BDE4-25D51BE84360}
AppName=MixDeck
AppVersion={#AppVersion}
VersionInfoVersion={#AppVersion}.0
AppPublisher=CovERUshKA
AppPublisherURL=https://github.com/CovERUshKA/MixDeck
AppSupportURL=https://github.com/CovERUshKA/MixDeck/issues
DefaultDirName={localappdata}\Programs\MixDeck Desktop
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
WizardStyle=modern
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
AllowNetworkDrive=no
AllowRootDirectory=no
RestartApplications=no
UninstallDisplayIcon={app}\MixDeck.exe
SetupIconFile=..\MixDeck\MixDeck.ico
OutputBaseFilename=MixDeck-Setup
Compression=lzma2/normal
SolidCompression=yes

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "de"; MessagesFile: "compiler:Languages\German.isl"
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "ptBR"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "uk"; MessagesFile: "compiler:Languages\Ukrainian.isl"
Name: "ja"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "ko"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "zhCN"; MessagesFile: "ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceExe}"; DestDir: "{app}"; DestName: "MixDeck.exe"

[Icons]
Name: "{userprograms}\MixDeck"; Filename: "{app}\MixDeck.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\MixDeck"; Filename: "{app}\MixDeck.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\MixDeck.exe"; WorkingDir: "{app}"; Description: "{cm:LaunchProgram,MixDeck}"; Flags: nowait postinstall skipifsilent

[CustomMessages]
en.Legacy=The folder %1 is reserved for the MSI edition. If you have it installed, uninstall it before switching to this wizard. Choose a different folder.
ru.Legacy=Папка %1 зарезервирована для MSI. Если у вас установлена MSI-версия MixDeck, удалите её перед переходом на новый установщик. Выберите другую папку.
de.Legacy=Der Ordner %1 ist für die MSI-Version reserviert. Deinstallieren Sie diese vor dem Wechsel, falls sie installiert ist. Wählen Sie einen anderen Ordner.
fr.Legacy=Le dossier %1 est réservé à la version MSI. Si elle est installée, désinstallez-la avant de changer de version. Choisissez un autre dossier.
es.Legacy=La carpeta %1 está reservada para la versión MSI. Si está instalada, desinstálela antes de usar este asistente. Elija otra carpeta.
ptBR.Legacy=A pasta %1 está reservada para a versão MSI. Se ela estiver instalada, desinstale-a antes de usar este assistente. Escolha outra pasta.
uk.Legacy=Папку %1 зарезервовано для MSI. Якщо у вас установлено MSI-версію MixDeck, видаліть її перед переходом на новий інсталятор. Виберіть іншу папку.
ja.Legacy=フォルダー %1 は MSI 版専用です。MSI 版をお使いの場合は、先にアンインストールしてください。別のフォルダーを選択してください。
ko.Legacy=%1 폴더는 MSI 버전 전용입니다. MSI 버전이 설치되어 있다면 먼저 제거하세요. 다른 폴더를 선택하세요.
zhCN.Legacy=文件夹 %1 为 MSI 版保留。如果已安装 MSI 版，请先卸载该版本，再使用此向导。请选择其他文件夹。

[Code]
// UpdateInstaller.IsMsiInstall reserves this path for Windows Installer.
function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if (CompareText(RemoveBackslashUnlessRoot(ExpandFileName(WizardDirValue)),
                  ExpandConstant('{localappdata}\Programs\MixDeck')) = 0) or
     RegValueExists(HKCU, 'Software\CovERUshKA\Installer\MixDeck', 'ProductCode') then
    Result := FmtMessage(CustomMessage('Legacy'), [ExpandConstant('{localappdata}\Programs\MixDeck')]);
end;
