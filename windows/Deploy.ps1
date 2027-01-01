[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
$ErrorActionPreference = 'Stop'
try {
    $phase = 'Az MSIX aláírása érvénytelen.'
    $sig = Get-AuthenticodeSignature -LiteralPath $env:NYX_PACKAGE
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Thumbprint -ne '@THUMB@') {
        throw "$($sig.Status) $($sig.StatusMessage)"
    }
    $phase = 'A Windows nem tudta telepíteni az alkalmazást.'
    Add-AppxPackage -Path $env:NYX_PACKAGE
    $phase = 'A telepített verzió vagy állapot hibás.'
    $app = Get-AppxPackage -Name Hexa.NyxReader
    if (!$app -or $app.Publisher -ne 'CN=Hexa' -or $app.Version -ne '1.0.4.0' -or $app.Status -ne 'Ok') {
        throw "Hexa.NyxReader $($app.Version) $($app.Status)"
    }
    'OK'
} catch {
    "$phase $($_.Exception.Message) $($_.FullyQualifiedErrorId)"
    exit $_.Exception.HResult
}
