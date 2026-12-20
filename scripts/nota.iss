; SPDX-License-Identifier: AGPL-3.0-only
; Inno Setup script for the Nota Windows installer. Driven by scripts/package-win.ps1,
; which passes /DAppVersion=<semver> and /DPubDir=<self-contained publish dir>.

; MBStudio91: the installer shows this name
#define AppName "MBStudio91 DAW"
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef Arch
  #define Arch "x64"
#endif
#ifndef PubDir
  #define PubDir "..\dist\publish-" + Arch
#endif

[Setup]
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=MBStudio91
; MBStudio91: its own id, so it installs beside Nota instead of over it
AppId={{6B1C9A47-91D2-4F0E-B5A1-91C0D3E7A291}
DefaultDirName={autopf}\MBStudio91 DAW
DefaultGroupName=MBStudio91 DAW
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Nota.App.exe
OutputDir=..\dist
OutputBaseFilename=MBStudio91-DAW-Setup-{#AppVersion}-{#Arch}
Compression=lzma2
SolidCompression=yes
#if Arch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif
WizardStyle=modern

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"

[Files]
Source: "{#PubDir}\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{group}\MBStudio91 DAW"; Filename: "{app}\Nota.App.exe"
Name: "{commondesktop}\MBStudio91 DAW"; Filename: "{app}\Nota.App.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Nota.App.exe"; Description: "Launch MBStudio91 DAW"; Flags: nowait postinstall skipifsilent
; In-app update (AppUpdater): the installer runs /SILENT with /relaunch=1 after "Restart
; now": start Nota again, un-elevated, once the files are in place.
Filename: "{app}\Nota.App.exe"; Flags: nowait runasoriginaluser; Check: RelaunchAfterUpdate

[Code]
function RelaunchAfterUpdate: Boolean;
begin
  Result := WizardSilent and (ExpandConstant('{param:relaunch|0}') = '1');
end;
