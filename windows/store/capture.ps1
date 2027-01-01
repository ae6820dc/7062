$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$out = $env:APP_DIR
# Run only after packaging, replacing the CI working copy, never the MSIX.
dotnet publish "$PSScriptRoot\..\Nyx.csproj" -c Release -o $out -p:DefineConstants=NYX_SCREENSHOTS
# Fixed Version requires read access for app containers in unpackaged tests.
icacls "$out\Runtime" /grant '*S-1-15-2-1:(OI)(CI)(RX)' '*S-1-15-2-2:(OI)(CI)(RX)'
$env:WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS = '--disable-gpu'
$app = Start-Process "$out\Nyx.exe" -WorkingDirectory $PWD.Path -PassThru
if (!$app.WaitForExit(90000)) {
  Write-Host $app.MainWindowTitle
  $app.Kill()
  throw 'Reader timeout'
}
if (Test-Path capture-error.txt) { Get-Content capture-error.txt }
if ($app.ExitCode -ne 0) { throw "Reader exit $($app.ExitCode)" }
Add-Type -AssemblyName System.Drawing
$shots = @(Get-ChildItem screenshots/*.png)
if ($shots.Count -ne 4) { throw 'Expected four captures' }
foreach ($shot in $shots) {
  $im = [Drawing.Bitmap]::new($shot.FullName)
  Write-Host "$($shot.Name) $($im.Width)x$($im.Height) $($shot.Length)"
  if ($im.Width -lt 1366 -or $im.Height -lt 768 -or $shot.Length -lt 10000) { throw 'Invalid screenshot' }
  $im.Dispose()
}
