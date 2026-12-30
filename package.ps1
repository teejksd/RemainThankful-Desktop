$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$dest=New-Item -ItemType Directory -Force dist/RemainThankful
$sdk=New-Item -ItemType Directory -Force dist/sdk
$version="1.0.4443.33"
Invoke-WebRequest -UseBasicParsing "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile dist/sdk.zip
if ((Get-FileHash dist/sdk.zip).Hash -ne "A570CB0767DB31C525040C4F889AA32CEDBD71FF92D5FC2E0E98B85F9530D44B") {throw "Unexpected WebView2 package"}
Expand-Archive dist/sdk.zip $sdk.FullName -Force
Copy-Item dist/sdk/lib/net462/Microsoft.Web.WebView2.Core.dll,dist/sdk/lib/net462/Microsoft.Web.WebView2.WinForms.dll,dist/sdk/runtimes/win-x64/native/WebView2Loader.dll,dist/sdk/LICENSE.txt,dist/sdk/NOTICE.txt,README.txt $dest.FullName
& ./build.ps1 $dest.FullName
Compress-Archive $dest.FullName dist/RemainThankful-Windows-x64.zip -Force
