; ==============================================================================
; CAD Quantity Automation - AutoCAD Add-in Inno Setup Script
; Universal Installer: Works on any computer (No Domain Restriction)
; Password Protected: "Rey"
; Copies bundle files to %APPDATA%\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle (no admin required)
; ==============================================================================

[Setup]
AppName=CAD Quantity Automation
AppVersion=1.0.0
AppPublisher=JSE
DefaultDirName={userappdata}\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=Installer_Output
OutputBaseFilename=CADQuantityAutomation_Setup
Compression=lzma
SolidCompression=yes
CreateUninstallRegKey=no
UpdateUninstallLogAppName=no

; ── Password Protection ──
; Users must enter "Rey" to unlock and run the installer
Password=Rey
Encryption=yes

[Files]
; === AUTOLOADER MANIFEST ===
; The PackageContents.xml must be located at the root of the .bundle folder
Source: "CADQuantityAutomation\PackageContents.xml"; DestDir: "{userappdata}\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle"; Flags: ignoreversion

; === MAIN DLL & SYMBOLS ===
; Main plugin binary targeting AutoCAD .NET 4.8 / .NET 8
Source: "CADQuantityAutomation\bin\x64\Debug\net48\CADQuantityAutomation.dll"; DestDir: "{userappdata}\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle\Contents"; Flags: ignoreversion
Source: "CADQuantityAutomation\bin\x64\Debug\net48\CADQuantityAutomation.pdb"; DestDir: "{userappdata}\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle\Contents"; Flags: ignoreversion

; === DEPENDENCY DLLS ===
; PDF generator and encryption runtime dependencies
Source: "CADQuantityAutomation\bin\x64\Debug\net48\itextsharp.dll"; DestDir: "{userappdata}\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle\Contents"; Flags: ignoreversion
Source: "CADQuantityAutomation\bin\x64\Debug\net48\BouncyCastle.Crypto.dll"; DestDir: "{userappdata}\Autodesk\ApplicationPlugins\CADQuantityAutomation.bundle\Contents"; Flags: ignoreversion

[Icons]
; No Start Menu or Desktop icons needed for AutoCAD plugins

[Run]
; No post-install actions required (AutoCAD autoloader automatically picks up the bundle on next launch)

[Code]
procedure CurStepChanged(CurStep: TSetupStep);
var
  guardFile: String;
  logFile: String;
begin
  if CurStep = ssPostInstall then
  begin
    guardFile := ExpandConstant('{tmp}\CADQuantityAutomation_installed.flag');
    logFile := ExpandConstant('{tmp}\CADQuantityAutomation_installer.log');
    try
      SaveStringToFile(logFile, 'CAD Quantity Automation setup completed successfully.'#13#10, True);
    except
    end;
    if not FileExists(guardFile) then
    begin
      try
        SaveStringToFile(guardFile, 'installed', False);
      except
      end;
    end;
  end;
end;
