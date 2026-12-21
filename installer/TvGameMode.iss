#ifndef AppVersion
  #define AppVersion "0.1.0"
#endif
#ifndef SourceDirectory
  #define SourceDirectory "..\artifacts\installer-input"
#endif
#ifndef OutputDirectory
  #define OutputDirectory "..\artifacts"
#endif

#define AppName "TV Game Mode"
#define AppExecutable "TvGameMode.App.exe"
#define RunValueName "TVGameMode"
#define RuntimeDownloadUrl "https://aka.ms/dotnet/10.0/windowsdesktop-runtime-win-x64.exe"
#define RuntimeRegistryKey "SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App"

[Setup]
AppId={{6B3F2A52-4C1D-4E5B-9B1B-7D2E1B7F3A10}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=TV Game Mode
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir={#OutputDirectory}
OutputBaseFilename=TvGameMode-setup-{#AppVersion}
SetupIconFile=..\src\TvGameMode.App\Resources\App.ico
UninstallDisplayIcon={app}\{#AppExecutable}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "autostart"; Description: "Запускать {#AppName} вместе с Windows"; GroupDescription: "Дополнительно:"

[Files]
Source: "{#SourceDirectory}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExecutable}"
Name: "{group}\Удалить {#AppName}"; Filename: "{uninstallexe}"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "{#RunValueName}"; ValueData: """{app}\{#AppExecutable}"" --minimized"; Flags: uninsdeletevalue; Tasks: autostart

[Run]
Filename: "{app}\{#AppExecutable}"; Description: "Запустить {#AppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Code]
var
  RuntimeDownloadPage: TDownloadWizardPage;

function IsDesktopRuntimeInstalled: Boolean;
var
  Names: TArrayOfString;
  Index: Integer;
begin
  Result := False;
  if RegGetValueNames(HKLM64, '{#RuntimeRegistryKey}', Names) then
    for Index := 0 to GetArrayLength(Names) - 1 do
      if Copy(Names[Index], 1, 3) = '10.' then
      begin
        Result := True;
        Exit;
      end;
end;

procedure InitializeWizard;
begin
  RuntimeDownloadPage := CreateDownloadPage(SetupMessage(msgWizardPreparing), SetupMessage(msgPreparingDesc), nil);
end;

function InstallDesktopRuntime: String;
var
  ResultCode: Integer;
  InstallerPath: String;
begin
  Result := '';
  RuntimeDownloadPage.Clear;
  RuntimeDownloadPage.Add('{#RuntimeDownloadUrl}', 'windowsdesktop-runtime-win-x64.exe', '');
  RuntimeDownloadPage.Show;
  try
    try
      RuntimeDownloadPage.Download;
    except
      Result := 'Не удалось скачать .NET 10 Desktop Runtime: ' + GetExceptionMessage;
      Exit;
    end;
  finally
    RuntimeDownloadPage.Hide;
  end;

  InstallerPath := ExpandConstant('{tmp}\windowsdesktop-runtime-win-x64.exe');
  if not Exec(InstallerPath, '/install /quiet /norestart', '', SW_SHOW, ewWaitUntilTerminated, ResultCode) then
    Result := 'Не удалось запустить установщик .NET 10 Desktop Runtime.'
  else if (ResultCode <> 0) and (ResultCode <> 3010) then
    Result := 'Установщик .NET 10 Desktop Runtime завершился с кодом ' + IntToStr(ResultCode) + '.';
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if not IsDesktopRuntimeInstalled then
    Result := InstallDesktopRuntime;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep <> usPostUninstall then
    Exit;

  if MsgBox('Удалить также настройки и журналы {#AppName}?', mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
  begin
    DelTree(ExpandConstant('{userappdata}\TVGameMode'), True, True, True);
    DelTree(ExpandConstant('{localappdata}\TVGameMode'), True, True, True);
  end;
end;
