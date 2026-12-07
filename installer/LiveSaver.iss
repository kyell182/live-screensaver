; LiveSaver – installatieprogramma (Inno Setup 6.3+)
;
; Installeert per gebruiker (geen beheerdersrechten) in %LocalAppData%\Programs\LiveSaver,
; met snelkoppelingen in het Startmenu, een vermelding bij Instellingen > Apps en een nette verwijderaar.
; Wordt gebouwd door de GitHub-workflow:
;   iscc /DAppVersion=1.4.0 /DArch=x64 installer\LiveSaver.iss
;   iscc /DAppVersion=1.4.0 /DArch=arm64 installer\LiveSaver.iss

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef Arch
  #define Arch "x64"
#endif

#if Arch == "arm64"
  #define ArchAllowed "arm64"
#else
  #define ArchAllowed "x64compatible"
#endif

[Setup]
; Vaste id: zo herkent Windows een nieuwere versie als update van dezelfde app.
AppId={{45F91A15-DAC5-4EA2-B7CE-F72A31522C0B}
AppName=LiveSaver
AppVersion={#AppVersion}
AppVerName=LiveSaver {#AppVersion}
AppPublisher=Kyell182
AppPublisherURL=https://github.com/kyell182/live-screensaver
AppSupportURL=https://github.com/kyell182/live-screensaver/issues
AppUpdatesURL=https://github.com/kyell182/live-screensaver/releases
DefaultDirName={localappdata}\Programs\LiveSaver
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed={#ArchAllowed}
ArchitecturesInstallIn64BitMode={#ArchAllowed}
MinVersion=10.0.17763
OutputDir=..\dist
OutputBaseFilename=LiveSaver-Setup-{#Arch}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\assets\icon\LiveSaver.ico
CloseApplications=yes
RestartApplications=no
UninstallDisplayIcon={app}\LiveSaver.exe
UninstallDisplayName=LiveSaver
VersionInfoVersion={#AppVersion}
VersionInfoProductName=LiveSaver

[Languages]
Name: "dutch"; MessagesFile: "compiler:Languages\Dutch.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "screensaver"; Description: "LiveSaver instellen als schermbeveiliging"; GroupDescription: "Na de installatie:"
Name: "desktopicon"; Description: "Snelkoppeling op het bureaublad"; GroupDescription: "Na de installatie:"; Flags: unchecked

[Files]
Source: "..\dist\win-{#Arch}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\LiveSaver"; Filename: "{app}\LiveSaver.exe"; Comment: "Instellingen van LiveSaver"
Name: "{autoprograms}\LiveSaver - scherm vergrendelen"; Filename: "{app}\LiveSaver.exe"; Parameters: "/lock"; Comment: "Live scherm tonen en daarna vergrendelen (Ctrl+Alt+L)"; HotKey: ctrl+alt+l
Name: "{autodesktop}\LiveSaver"; Filename: "{app}\LiveSaver.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\LiveSaver.exe"; Parameters: "/register"; Tasks: screensaver; Flags: runhidden waituntilterminated
Filename: "{app}\LiveSaver.exe"; Description: "LiveSaver openen"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{app}\LiveSaver.exe"; Parameters: "/unregister"; Flags: runhidden waituntilterminated; RunOnceId: "Unregister"

[UninstallDelete]
; Door LiveSaver zelf aangemaakt (schermbeveiliging en restanten van updates).
Type: files; Name: "{app}\LiveSaver.scr"
Type: files; Name: "{app}\*.old"
