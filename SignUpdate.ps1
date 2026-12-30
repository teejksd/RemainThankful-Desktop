param([switch]$Initialize)
$ErrorActionPreference='Stop'
# The publisher key stays in the Windows user key store. Nothing secret is written to the project.
$settings=[System.Security.Cryptography.CspParameters]::new(24)
$settings.KeyContainerName="RemainThankfulDesktop.Release.1"
$settings.Flags=[System.Security.Cryptography.CspProviderFlags]::UseNonExportableKey
if(!$Initialize){$settings.Flags=[System.Security.Cryptography.CspProviderFlags]::UseExistingKey}
$key=[System.Security.Cryptography.RSACryptoServiceProvider]::new(3072,$settings)
try {
    $pub=Join-Path $PSScriptRoot 'UpdateKey.xml'
    if ($Initialize -and !(Test-Path $pub)) {
        [IO.File]::WriteAllText($pub,$key.ToXmlString($false))
        return
    }
    if ($key.ToXmlString($false) -ne [IO.File]::ReadAllText($pub).Trim()){throw "Different publisher key"}
    $setup=Join-Path $PSScriptRoot 'dist\RemainThankful-Setup-x64.exe'
    $version=(Get-Item $setup).VersionInfo.ProductVersion.Trim()
    if($version -notmatch '^\d+\.\d+\.\d+$'){throw "Missing installer version"}
    $tag="v$version-preview"
    $digest=(Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash.ToLowerInvariant()
    $message=[Text.Encoding]::UTF8.GetBytes("RemainThankfulDesktop/$tag/$digest")
    $sig=$key.SignData($message,[Security.Cryptography.CryptoConfig]::MapNameToOID("SHA256"))
    [IO.File]::WriteAllBytes("$setup.sig",$sig)
    Write-Output "Signed $tag for the desktop updater"
} finally {$key.Dispose()}

