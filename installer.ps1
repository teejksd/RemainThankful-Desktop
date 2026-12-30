$ErrorActionPreference="Stop"
Push-Location $PSScriptRoot
try {
    & ./package.ps1
    $sdk="dist/inno.zip"
    Invoke-WebRequest -UseBasicParsing "https://api.nuget.org/v3-flatcontainer/tools.innosetup/6.4.3/tools.innosetup.6.4.3.nupkg" -OutFile $sdk
    if ((Get-FileHash $sdk).Hash -ne "9D67A2B1155CA5BC825475CEB907AA357C5FEB42E474CFD5347EDDEEF5AD92A5") {throw "Unexpected compiler package"}
    Expand-Archive $sdk dist/inno -Force
    & ./dist/inno/tools/ISCC.exe /Qp Setup.iss
    if ($LASTEXITCODE) {throw "Setup compilation failed"}
} finally {Pop-Location}
