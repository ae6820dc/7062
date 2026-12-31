$ErrorActionPreference='Stop'
$PSNativeCommandUseErrorActionPreference=$true

$work=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid()))
$out="$work\app"
dotnet publish "$PSScriptRoot\Nyx.csproj" -c Release -o $out
$page=(Invoke-WebRequest https://developer.microsoft.com/en-us/microsoft-edge/webview2/).Content.Replace('\u002F','/')
$links=[regex]::Matches($page,'https://[^"''<>\s]+?\.x64\.cab') | ForEach-Object Value | Where-Object { $_ -match '^https://[^/]+\.microsoft\.com/.+Microsoft\.WebView2\.FixedVersionRuntime\.' }
if (!$links) {
  [regex]::Matches($page,'.{0,70}(FixedVersionRuntime|\.cab|edgeupdates|download-api).{0,100}') | Select-Object -First 8 -ExpandProperty Value
  throw 'No Microsoft Fixed Version x64 CAB link'
}
$url=$links | Sort-Object { [version]([regex]::Match($_,'\d+\.\d+\.\d+\.\d+').Value) } -Descending | Select-Object -First 1
Write-Host $url
Invoke-WebRequest $url -OutFile "$work\runtime.cab"
New-Item -ItemType Directory "$work\cab"
expand.exe -F:* "$work\runtime.cab" "$work\cab" | Out-Null
$exe=@(Get-ChildItem "$work\cab" -Filter msedgewebview2.exe -Recurse)
if ($exe.Count -ne 1) {throw 'Expected one WebView2 executable'}
$sig=Get-AuthenticodeSignature $exe[0].FullName
if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch 'CN=Microsoft Corporation,') {throw 'Invalid runtime'}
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
& "$sdk\makeappx.exe" pack /d $out /p Nyx.msix /o | Select-Object -Last 12
$cert=New-SelfSignedCertificate -Type CodeSigningCert -HashAlgorithm SHA256 -KeyLength 3072 -Subject 'CN=Hexa' -KeyUsage DigitalSignature -KeyExportPolicy NonExportable -CertStoreLocation Cert:\CurrentUser\My -TextExtension '2.5.29.19={text}CA=false'
Export-Certificate -Cert $cert -FilePath Nyx.cer | Out-Null
& "$sdk\signtool.exe" sign /sha1 $cert.Thumbprint /fd SHA256 Nyx.msix
$hash=(Get-FileHash Nyx.msix).Hash
$thumb=$cert.Thumbprint
$cerHash=(Get-FileHash Nyx.cer).Hash
Write-Host "MSIX=$hash CER=$cerHash Thumbprint=$thumb"
(Get-Content "$PSScriptRoot\README.md" -Raw).Replace('@THUMB@',$thumb).Replace('@HASH@',$hash).Replace('@CER@',$cerHash) | Set-Content README.txt -Encoding utf8BOM
(Get-Content "$PSScriptRoot\Install.ps1" -Raw).Replace('@THUMB@',$thumb).Replace('@HASH@',$hash).Replace('@CER@',$cerHash) | Set-Content Install.ps1 -Encoding utf8BOM
Remove-Item "Cert:\CurrentUser\My\$thumb" -DeleteKey
$env:NYX_THUMB=$thumb
powershell.exe -NoProfile -File "$PSScriptRoot\Test.ps1"
& "$sdk\signtool.exe" verify /pa Nyx.msix
Get-Item Nyx.msix,Nyx.cer,README.txt,Install.ps1 | ForEach-Object { Write-Host "SIZE $($_.Name) $($_.Length)" }
