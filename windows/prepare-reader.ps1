param([Parameter(Mandatory)][string]$OutDir)
$ErrorActionPreference = 'Stop'
# Only the generated Windows entry point is shipped. Never edit the web reader.
$source = Get-Content "$PSScriptRoot/../nyx/reader/2/1/sample1.html" -Raw -Encoding utf8
$story = Get-Content "$PSScriptRoot/store/sample.json" -Raw -Encoding utf8
if (($story | ConvertFrom-Json).chapters.Count -ne 3) { throw 'Invalid sample' }
$pattern = [regex]"(?<=atob\(')[A-Za-z0-9+/=]+(?='\))"
if ($pattern.Matches($source).Count -ne 1) { throw 'Unexpected reader sample format' }
$payload = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($story))
$html = $pattern.Replace($source, $payload).Replace('<link rel="manifest" href="./sample1.webmanifest">','')
if ($html.Contains($pattern.Match($source).Value)) { throw 'Old sample retained' }
Set-Content -LiteralPath (Join-Path $OutDir 'web/2/1/reader.html') -Value $html -Encoding utf8
