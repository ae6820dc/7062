$ErrorActionPreference = 'Stop'
$trust = "Cert:\LocalMachine\TrustedPeople\$env:NYX_THUMB"
if ((Test-Path $trust) -or (Get-AppxPackage Hexa.NyxReader)) { throw 'Expected clean machine' }
Write-Host 'Clean: no Nyx package or signing certificate'
$p = Start-Process .\Nyx-Setup.exe -ArgumentList '--test' -PassThru -Wait
if ($p.ExitCode -ne 0) { throw ('Setup failed 0x{0:X8}' -f $p.ExitCode) }
if (!(Test-Path $trust)) { throw 'Missing machine trust' }
$app = Get-AppxPackage Hexa.NyxReader
Write-Host "Installed $($app.PackageFullName) $($app.Status)"
if (!$app -or $app.Publisher -ne 'CN=Hexa' -or $app.Version -ne '1.0.1.0' -or $app.Status -ne 'Ok') { throw 'Wrong registration' }
Remove-AppxPackage -Package $app.PackageFullName
if (Get-AppxPackage Hexa.NyxReader) { throw 'Uninstall failed' }
Write-Host 'Uninstalled Hexa.NyxReader'
