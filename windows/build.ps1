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
$cert=New-SelfSignedCertificate -Type Custom -Subject 'CN=Hexa' -KeyUsage DigitalSignature -KeyExportPolicy NonExportable -CertStoreLocation Cert:\CurrentUser\My -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3','2.5.29.19={text}')
Export-Certificate -Cert $cert -FilePath Nyx.cer | Out-Null
& "$sdk\signtool.exe" sign /sha1 $cert.Thumbprint /fd SHA256 Nyx.msix
Import-Certificate -FilePath Nyx.cer -CertStoreLocation Cert:\LocalMachine\TrustedPeople | Out-Null
& "$sdk\signtool.exe" verify /pa Nyx.msix
Write-Host "Bytes=$((Get-Item Nyx.msix).Length) SHA256=$((Get-FileHash Nyx.msix).Hash) Certificate=$($cert.Thumbprint)"
