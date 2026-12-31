param([Parameter(Mandatory)][string]$Cab,[Parameter(Mandatory)][string]$Sha256)
$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$true
if ((Get-FileHash $Cab).Hash -ne $Sha256) { throw 'CAB hash mismatch' }
$work=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid()))
$out="$work\app"
dotnet publish "$PSScriptRoot\Nyx.csproj" -c Release -o $out
New-Item -ItemType Directory "$work\cab"
expand.exe -F:* $Cab "$work\cab"
$exe=@(Get-ChildItem "$work\cab" -Filter msedgewebview2.exe -Recurse)
if ($exe.Count -ne 1 -or (Get-AuthenticodeSignature $exe[0].FullName).Status -ne 'Valid') {throw 'Invalid runtime'}
Copy-Item $exe[0].Directory.FullName "$out\Runtime" -Recurse
Copy-Item "$PSScriptRoot\AppxManifest.xml" $out
Add-Type -AssemblyName System.Drawing
$img=[Drawing.Image]::FromFile("$out\web\icons\icon-192.png")
@{Logo=50;Small=44;Tile=150}.GetEnumerator() | ForEach-Object {
 $bmp=[Drawing.Bitmap]::new($img,[int]$_.Value,[int]$_.Value)
 $bmp.Save("$out\$($_.Key).png",[Drawing.Imaging.ImageFormat]::Png)
 $bmp.Dispose()
}
$img.Dispose()
$sdk=(Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\makeappx.exe" | Sort-Object FullName -Descending | Select-Object -First 1).DirectoryName
& "$sdk\makeappx.exe" pack /d $out /p Nyx.msix /o
if ($env:NYX_CERT_SHA1) {
 & "$sdk\signtool.exe" sign /sha1 $env:NYX_CERT_SHA1 /fd SHA256 Nyx.msix
 & "$sdk\signtool.exe" verify /pa Nyx.msix
}