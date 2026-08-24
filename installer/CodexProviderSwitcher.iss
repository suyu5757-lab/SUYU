#define AppName "Codex Provider Switcher"
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#define AppPublisher "Local developer"
#ifndef PublishDir
  #define PublishDir "..\artifacts\publish\1.0.0\win-x64"
#endif

[Setup]
AppId={{B7C9B302-1D70-4FBD-9F1A-6E8E4C1C3B48}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\Codex Provider Switcher
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\dist\installer
OutputBaseFilename=CodexProviderSwitcher-{#AppVersion}-win-x64-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\app\CodexProviderSwitcher.App\Assets\CodexProviderSwitcher.ico
UninstallDisplayIcon={app}\CodexProviderSwitcher.exe
VersionInfoDescription=Codex Provider Switcher installer
VersionInfoProductName={#AppName}
VersionInfoProductVersion={#AppVersion}
VersionInfoCompany={#AppPublisher}
CloseApplications=yes
RestartApplications=no
Uninstallable=yes
ChangesAssociations=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "快捷方式："; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\CodexProviderSwitcher.exe"; WorkingDir: "{app}"; IconFilename: "{app}\CodexProviderSwitcher.exe"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\CodexProviderSwitcher.exe"; WorkingDir: "{app}"; IconFilename: "{app}\CodexProviderSwitcher.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\CodexProviderSwitcher.exe"; Description: "启动 {#AppName}"; Flags: nowait postinstall skipifsilent
