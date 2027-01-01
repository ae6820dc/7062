[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
$ErrorActionPreference = 'Stop'
try {
    $phase = 'The MSIX signature is invalid.'
    $sig = Get-AuthenticodeSignature -LiteralPath $env:NYX_PACKAGE
    if ($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Thumbprint -ne '@THUMB@') {
        throw "$($sig.Status) $($sig.StatusMessage)"
    }
    $phase = 'Windows could not install the app.'
    Add-AppxPackage -Path $env:NYX_PACKAGE
    $phase = 'Unexpected package version or status.'
    $app = Get-AppxPackage -Name Hexa.NyxReader
    if (!$app -or $app.Publisher -ne 'CN=Hexa' -or $app.Version -ne '1.0.7.0' -or $app.Status -ne 'Ok') {
        throw "Hexa.NyxReader $($app.Version) $($app.Status)"
    }
    'OK'
} catch {
    "$phase $($_.Exception.Message) $($_.FullyQualifiedErrorId)"
    exit $_.Exception.HResult
}
