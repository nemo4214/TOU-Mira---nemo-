; Installer for the custom Town Of Us Mira mod.
; Build it with Inno Setup 6 (free): open this file and press Compile.
; Everything inside the "payload" folder is copied into the Among Us folder.

#define ModName "nemo"
#define ModVersion "1.0"
#define DefaultGameDir "C:\Program Files (x86)\Steam\steamapps\common\Among Us"

[Setup]
AppId={{7C1E5B1A-4D3F-4B7B-9E0B-3D6F0B6A2C11}
AppName={#ModName}
AppVersion={#ModVersion}
AppPublisher={#ModName}
DefaultDirName={code:GetAmongUsDir}
AppendDefaultDirName=no
DisableProgramGroupPage=yes
DisableReadyPage=yes
DirExistsWarning=no
UsePreviousAppDir=no
PrivilegesRequired=admin
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
OutputDir=Output
OutputBaseFilename=nemo-Setup
UninstallDisplayName={#ModName}

[Messages]
WelcomeLabel1=Welcome to {#ModName}
WelcomeLabel2=This will install the mod into your Among Us folder.%n%nClose Among Us before you continue.%n%nClick Next to choose the folder, then Install.
FinishedHeadingLabel={#ModName} is installed
FinishedLabel=Setup has finished. Start Among Us and the mod will load.%n%nThe first launch can take a minute while the mod prepares itself.

[Files]
Source: "payload\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Run]
Filename: "{app}\Among Us.exe"; Description: "Start Among Us now"; Flags: postinstall shellexec nowait skipifsilent unchecked

[Code]
const
  GameExe = 'Among Us.exe';

function HasGame(const Dir: String): Boolean;
begin
  Result := (Dir <> '') and FileExists(AddBackslash(Dir) + GameExe);
end;

{ Reads the folder from a line such as:   "path"    "D:\\SteamLibrary" }
function PathFromVdfLine(const Line: String): String;
var
  S: String;
  P: Integer;
begin
  Result := '';
  S := Trim(Line);
  if Pos('"path"', S) <> 1 then
    Exit;
  Delete(S, 1, 6);
  S := Trim(S);
  if (Length(S) < 2) or (S[1] <> '"') then
    Exit;
  Delete(S, 1, 1);
  P := Pos('"', S);
  if P = 0 then
    Exit;
  Result := Copy(S, 1, P - 1);
  StringChangeEx(Result, '\\', '\', True);
end;

function FindInLibraries(const SteamDir: String): String;
var
  Lines: TArrayOfString;
  I: Integer;
  Lib, Candidate: String;
begin
  Result := '';
  if not LoadStringsFromFile(AddBackslash(SteamDir) + 'steamapps\libraryfolders.vdf', Lines) then
    Exit;
  for I := 0 to GetArrayLength(Lines) - 1 do
  begin
    Lib := PathFromVdfLine(Lines[I]);
    if Lib <> '' then
    begin
      Candidate := AddBackslash(Lib) + 'steamapps\common\Among Us';
      if HasGame(Candidate) then
      begin
        Result := Candidate;
        Exit;
      end;
    end;
  end;
end;

{ Order: the default Steam path, then the Steam install folder, then every Steam library. }
function GetAmongUsDir(Param: String): String;
var
  SteamDir, Found: String;
begin
  Result := '{#DefaultGameDir}';
  if HasGame(Result) then
    Exit;

  SteamDir := '';
  if not RegQueryStringValue(HKLM32, 'SOFTWARE\Valve\Steam', 'InstallPath', SteamDir) then
    RegQueryStringValue(HKCU, 'Software\Valve\Steam', 'SteamPath', SteamDir);
  StringChangeEx(SteamDir, '/', '\', True);

  if SteamDir <> '' then
  begin
    if HasGame(AddBackslash(SteamDir) + 'steamapps\common\Among Us') then
    begin
      Result := AddBackslash(SteamDir) + 'steamapps\common\Among Us';
      Exit;
    end;
    Found := FindInLibraries(SteamDir);
    if Found <> '' then
    begin
      Result := Found;
      Exit;
    end;
  end;

  { Common Epic Games install location. Other locations remain selectable in the wizard. }
  if HasGame('C:\Program Files\Epic Games\Among Us') then
    Result := 'C:\Program Files\Epic Games\Among Us'
  else if HasGame('C:\Program Files (x86)\Epic Games\Among Us') then
    Result := 'C:\Program Files (x86)\Epic Games\Among Us';
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = wpSelectDir then
  begin
    if not HasGame(WizardDirValue) then
    begin
      MsgBox('Among Us.exe was not found in this folder.' + #13#10 +
             'Please choose the Among Us game folder.', mbError, MB_OK);
      Result := False;
    end;
  end;
end;
