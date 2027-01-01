$ErrorActionPreference = 'Stop'
$trust = "Cert:\LocalMachine\TrustedPeople\$env:NYX_THUMB"
function Install-AndCheck($path, $version) {
    $p = Start-Process $path -ArgumentList '--test' -PassThru -Wait
    if ($p.ExitCode -ne 0) { throw ('Setup failed 0x{0:X8}' -f $p.ExitCode) }
    $app = Get-AppxPackage Hexa.NyxReader
    Write-Host "Installed $($app.PackageFullName) $($app.Status)"
    if (!$app -or $app.Publisher -ne 'CN=Hexa' -or $app.Version -ne $version -or $app.Status -ne 'Ok') { throw 'Wrong registration' }
    return $app
}
function Remove-AndCheck($app) {
    Remove-AppxPackage -Package $app.PackageFullName
    if (Get-AppxPackage Hexa.NyxReader) { throw 'Uninstall failed' }
    Write-Host 'Uninstalled Hexa.NyxReader'
}
if ((Test-Path $trust) -or (Get-AppxPackage Hexa.NyxReader)) { throw 'Expected clean machine' }
Write-Host 'Clean: no Nyx package or signing certificate'
$app = Install-AndCheck .\Nyx-Setup.exe '1.0.4.0'
if (!(Test-Path $trust)) { throw 'Missing machine trust' }
Remove-AndCheck $app
if (Test-Path .\previous\Nyx-Setup.exe) {
    Remove-Item $trust
    $old = '.\previous\Nyx-Setup.exe'
    if ((Get-FileHash $old).Hash -ne '2833952AB96DE2A59C279468C782FCC5D68719A914093CB2027C5012D6E578BF') { throw 'Unexpected previous installer' }
    $before = Install-AndCheck $old '1.0.1.0'
    $after = Install-AndCheck .\Nyx-Setup.exe '1.0.4.0'
    if ($before.PackageFamilyName -ne $after.PackageFamilyName -or !(Test-Path $trust)) { throw 'Upgrade failed' }
    Write-Host "In-place upgrade OK: $($after.PackageFamilyName)"
    Remove-AndCheck $after
}
