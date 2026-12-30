[Setup]
AppId=RemainThankfulDesktop
AppName=Remain Thankful Desktop
AppVersion=0.11.0
AppVerName=Remain Thankful Desktop Preview 11
AppPublisher=Remain Thankful Desktop project
AppSupportURL=https://github.com/teejksd/RemainThankful-Desktop/issues
DefaultDirName={localappdata}\Programs\RemainThankfulDesktop
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
DisableProgramGroupPage=yes
DisableDirPage=no
SetupIconFile=app.ico
UninstallDisplayIcon={app}\RemainThankful.exe
OutputDir=dist
OutputBaseFilename=RemainThankful-Setup-x64
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no

[Registry]
Root: HKCU; Subkey: "Software\RemainThankfulDesktop"; ValueType: string; ValueName: "InstallPath"; ValueData: "{app}"; Flags: uninsdeletevalue uninsdeletekeyifempty

[Tasks]
Name: "desktop"; Description: "Create a desktop shortcut"; Flags: unchecked

[Files]
Source: "dist\RemainThankful\RemainThankful.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "dist\RemainThankful\README.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "dist\RemainThankful\LICENSE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "dist\RemainThankful\NOTICE.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "dist\RemainThankful\Microsoft.Web.WebView2.Core.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "dist\RemainThankful\Microsoft.Web.WebView2.WinForms.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "dist\RemainThankful\WebView2Loader.dll"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\Remain Thankful"; Filename: "{app}\RemainThankful.exe"
Name: "{userdesktop}\Remain Thankful"; Filename: "{app}\RemainThankful.exe"; Tasks: desktop

[Run]
Filename: "{app}\RemainThankful.exe"; Description: "Open Remain Thankful"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{userstartup}\RemainThankfulDesktop.lnk"
