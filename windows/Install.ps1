$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$thumb='@THUMB@'
if ((Get-FileHash .\Nyx.msix).Hash -ne '@HASH@' -or (Get-FileHash .\Nyx.cer).Hash -ne '@CER@') {throw 'Wrong or damaged files'}
$c=[System.Security.Cryptography.X509Certificates.X509Certificate2]::new((Resolve-Path .\Nyx.cer).Path)
if ($c.Thumbprint -ne $thumb -or $c.Subject -ne 'CN=Hexa' -or $c.NotBefore -gt (Get-Date) -or $c.NotAfter -lt (Get-Date)) {throw 'Check certificate and system clock'}
if (!(Test-Path "Cert:\LocalMachine\TrustedPeople\$thumb")) {
 throw 'Missing machine trust. Follow README.txt step 3 first.'
}
$s=Get-AuthenticodeSignature .\Nyx.msix
Write-Host "Signature $($s.Status) $($s.SignerCertificate.Thumbprint)"
if ($s.SignerCertificate.Thumbprint -ne $thumb -or $s.Status -ne 'Valid') {throw $s.StatusMessage}
Add-AppxPackage -Path (Resolve-Path .\Nyx.msix).Path -ErrorAction Stop
$app=Get-AppxPackage -Name Hexa.NyxReader
if (!$app -or $app.Publisher -ne $c.Subject -or $app.Version -ne '1.0.4.0' -or $app.Status -ne 'Ok') {throw 'Package registration failed'}
Write-Host "Installed $($app.PackageFullName) $($app.Status)"