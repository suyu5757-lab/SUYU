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

[InstallDelete]
; 清理旧版残留：仅删程序目录下的可执行与缓存文件，保留用户数据
; 用户数据位于 %USERPROFILE%\.codex\config.toml 与 %LOCALAPPDATA%\CodexProviderSwitcher\  不在此删除
Type: filesandordirs; Name: "{app}\*.old"
Type: files; Name: "{app}\unins*.exe"
Type: files; Name: "{app}\unins*.dat"

[Run]
Filename: "{app}\CodexProviderSwitcher.exe"; Description: "启动 {#AppName}"; Flags: nowait postinstall skipifsilent

[Code]
function GetUninstallString(out UninstallString: string): Boolean;
var
  Tmp: string;
begin
  Result := False;
  { Per-user install (PrivilegesRequired=lowest) 优先查 HKCU，兼容旧版可能写在 HKLM 的情况 }
  if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{B7C9B302-1D70-4FBD-9F1A-6E8E4C1C3B48}_is1', 'UninstallString', Tmp) then
  begin
    UninstallString := Tmp;
    Result := True;
    Exit;
  end;
  if RegQueryStringValue(HKLM, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{B7C9B302-1D70-4FBD-9F1A-6E8E4C1C3B48}_is1', 'UninstallString', Tmp) then
  begin
    UninstallString := Tmp;
    Result := True;
    Exit;
  end;
  { 64-bit 视图兜底 }
  if RegQueryStringValue(HKLM64, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{B7C9B302-1D70-4FBD-9F1A-6E8E4C1C3B48}_is1', 'UninstallString', Tmp) then
  begin
    UninstallString := Tmp;
    Result := True;
  end;
end;

function StripQuotes(const S: string): string;
var
  Tmp: string;
begin
  Tmp := Trim(S);
  if (Length(Tmp) >= 2) and (Tmp[1] = '"') and (Tmp[Length(Tmp)] = '"') then
    Result := Copy(Tmp, 2, Length(Tmp) - 2)
  else
    Result := Tmp;
end;

function InitializeSetup(): Boolean;
var
  UninstallString: string;
  UninstallExe: string;
  Params: string;
  SepPos: Integer;
  ResultCode: Integer;
begin
  Result := True;
  if GetUninstallString(UninstallString) then
  begin
    UninstallString := Trim(UninstallString);
    { UninstallString 形如 "\"C:\...\unins000.exe\" 或 "C:\...\unins000.exe" 带参 }
    if (Length(UninstallString) > 0) and (UninstallString[1] = '"') then
    begin
      SepPos := Pos('" "', UninstallString);
      if SepPos > 0 then
      begin
        UninstallExe := Copy(UninstallString, 1, SepPos);
        UninstallExe := StripQuotes(UninstallExe);
        Params := Trim(Copy(UninstallString, SepPos + 2, MaxInt));
      end
      else
      begin
        UninstallExe := StripQuotes(UninstallString);
        Params := '';
      end;
    end
    else
    begin
      SepPos := Pos(' ', UninstallString);
      if SepPos > 0 then
      begin
        UninstallExe := Copy(UninstallString, 1, SepPos - 1);
        Params := Trim(Copy(UninstallString, SepPos + 1, MaxInt));
      end
      else
      begin
        UninstallExe := UninstallString;
        Params := '';
      end;
    end;

    if FileExists(UninstallExe) then
    begin
      { 静默卸载旧版：/SILENT 不弹向导，/SUPPRESSMSGBOXES 压制提示，/NORESTART 避免重启 }
      { 仅删程序文件，注册的 Codex 配置/备份/凭据由卸载器本身保留（见 README） }
      if Params <> '' then
        Params := Params + ' /SILENT /SUPPRESSMSGBOXES /NORESTART'
      else
        Params := '/SILENT /SUPPRESSMSGBOXES /NORESTART';

      Exec(UninstallExe, Params, '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
      { 卸载失败不阻断新版安装；仅当返回需重启代码时交由后续安装处理 }
      Sleep(800);
    end;
  end;
end;
