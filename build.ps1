param([string]$Dest=".")
$ErrorActionPreference="Stop"
$out=(Resolve-Path $Dest).Path
Push-Location $PSScriptRoot
try {
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /win32icon:app.ico /resource:UpdateKey.xml,UpdateKey.xml /resource:Casino.html,Casino.html /resource:Player.js,Player.js /resource:Theatre.js,Theatre.js /resource:logo-bar.png,logo-bar.png /r:System.Web.Extensions.dll "/r:$out\Microsoft.Web.WebView2.Core.dll" "/r:$out\Microsoft.Web.WebView2.WinForms.dll" "/out:$out\RemainThankful.exe" Desktop.cs Presence.cs Tools.cs Chrome.cs Startup.cs Appearance.cs Updater.cs Casino.cs
if ($LASTEXITCODE) {throw "Build failed"}
} finally {Pop-Location}
