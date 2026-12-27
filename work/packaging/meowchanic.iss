; Inno Setup 6 installer script for Meowchanic for CATIA V5 (v1.1.0)
; Build with: ISCC.exe work\packaging\meowchanic.iss

#define MyAppName "Meowchanic for CATIA V5"
#define MyAppVersion "1.1.0"
#define MyAppPublisher "Abdeljalil HOUMMADA"
#define MyAppURL "https://github.com/Mpsy19/meowchanic-catia"
#define MyAppExeName "meowchanic-catia.exe"

[Setup]
AppId={{8F9B3C1E-42A1-4D7E-9A62-6E5C1B2D3F40}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
DefaultDirName={autopf}\Meowchanic
DefaultGroupName={#MyAppName}
LicenseFile=..\..\LICENSE
OutputDir=..\release
OutputBaseFilename=meowchanic-catia-v{#MyAppVersion}-setup
SetupIconFile=..\assets\meowchanic\meowchanic.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\dev\meowchanic-catia\bin\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\dev\meowchanic-catia\DB\*"; DestDir: "{app}\DB"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\assets\meowchanic\*"; DestDir: "{app}\assets"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\README.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\..\THIRD_PARTY_NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
