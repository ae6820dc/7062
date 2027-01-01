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

$deploy=(Get-Content "$PSScriptRoot\Deploy.ps1" -Raw -Encoding utf8).Replace('@THUMB@',$thumb)
$command=[Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($deploy))
(Get-Content "$PSScriptRoot\Setup.cs.in" -Raw).Replace('@COMMAND@',$command).Replace('@THUMB@',$thumb).Replace('@HASH@',$hash).Replace('@CER@',$cerHash) | Set-Content "$work\Setup.cs" -Encoding utf8BOM
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /out:Nyx-Setup.exe /win32icon:"$PSScriptRoot\..\nyx\reader\icons\nyx-reader.ico" /resource:Nyx.msix,Nyx.msix /resource:Nyx.cer,Nyx.cer "$work\Setup.cs"
$env:NYX_THUMB=$thumb
powershell.exe -NoProfile -File "$PSScriptRoot\Test.ps1"
& "$sdk\signtool.exe" verify /pa Nyx.msix
Remove-Item "Cert:\LocalMachine\TrustedPeople\$thumb"
Write-Host "SIZE Nyx-Setup.exe $((Get-Item Nyx-Setup.exe).Length) SHA256 $((Get-FileHash Nyx-Setup.exe).Hash)"

# Reuse the published files. Only the Store manifest differs.
$manifest = "$out\AppxManifest.xml"
[xml]$xml = Get-Content $manifest -Raw
$xml.Package.Identity.Name = 'CD8000FE.NyxReader'
$xml.Package.Identity.Publisher = 'CN=98109D30-C69F-4664-A6AC-2E0E393CAD7E'
$xml.Package.Properties.PublisherDisplayName = 'CD8000FE'
$xml.Save($manifest)
$store = "Nyx-Reader-Store-$($xml.Package.Identity.Version)-x64.msix"
& "$sdk\makeappx.exe" pack /d $out /p $store /o | Select-Object -Last 8
$zip = [IO.Compression.ZipFile]::OpenRead((Resolve-Path $store).Path)
try {
  $htmlFiles = @($zip.Entries | Where-Object { $_.FullName -match '^web/.*[.]html$' })
  if ($htmlFiles.Count -ne 1 -or $htmlFiles[0].FullName -ne 'web/2/1/reader.html') { throw 'Unexpected web sample in package' }
  Write-Host "Packaged reader: $($htmlFiles[0].FullName)"
  if ($zip.GetEntry('AppxSignature.p7x')) { throw 'Expected unsigned MSIX' }
  $reader = [IO.StreamReader]::new($zip.GetEntry('AppxManifest.xml').Open())
  try { [xml]$check = $reader.ReadToEnd() } finally { $reader.Dispose() }
  $id = $check.Package.Identity
  if ($id.Name -cne 'CD8000FE.NyxReader' -or $id.Publisher -cne 'CN=98109D30-C69F-4664-A6AC-2E0E393CAD7E' -or
      $check.Package.Properties.PublisherDisplayName -cne 'CD8000FE' -or $id.Version -ne '1.0.7.0') { throw 'Incorrect Store identity' }
  Write-Host "Unsigned $($id.Name) $($id.Publisher) $($id.Version)"
} finally { $zip.Dispose() }
Write-Host "SIZE $store $((Get-Item $store).Length) SHA256 $((Get-FileHash $store).Hash)"
if ($env:GITHUB_OUTPUT) { "app=$out" >> $env:GITHUB_OUTPUT }
