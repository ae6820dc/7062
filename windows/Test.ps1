$ErrorActionPreference='Stop'
if (Test-Path "Cert:\LocalMachine\TrustedPeople\$env:NYX_THUMB") {throw 'Already trusted'}
try {
 Add-AppxPackage -Path (Resolve-Path .\Nyx.msix).Path -ErrorAction Stop
} catch {
 Write-Host "Before import: $($_.Exception.Message)"
}
if (Get-AppxPackage Hexa.NyxReader) {throw 'Unexpected untrusted installation'}
Import-Certificate -FilePath .\Nyx.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null
& .\Install.ps1