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
# Apply translations only to the bundled reader, never to imported books.
$formats = Get-Content "$PSScriptRoot/../nyx/reader/2/1/formats.js" -Raw -Encoding utf8
foreach ($line in Get-Content "$PSScriptRoot/english.txt" -Encoding utf8) {
    $from, $to = $line -split '\|', 2
    if (!$from -or !$to -or !($html.Contains($from) -or $formats.Contains($from))) {
        throw "Unmatched reader translation: $from"
    }
    $html = $html.Replace($from, $to)
    $formats = $formats.Replace($from, $to)
}
# Bookmarks created by a previous version may still have Hungarian chapter labels.
$html = $html.Replace('btn.textContent = bm.label;', 'btn.textContent = book.chapters[bm.chapter]?.label || bm.label;')
# Each inline script has its own CSP hash. Preserve the source restrictions.
function Get-ScriptHashes([string]$page) {
    foreach ($block in [regex]::Matches($page, '(?s)<script>(.*?)</script>')) {
        $code = $block.Groups[1].Value -replace '\r\n?', "`n"
        $hash = [Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($code))
        'sha256-' + [Convert]::ToBase64String($hash)
    }
}
$before = @(Get-ScriptHashes $source)
$after = @(Get-ScriptHashes $html)
if (!$before.Count -or $before.Count -ne $after.Count) { throw 'Unexpected reader scripts' }
for ($i=0; $i -lt $before.Count; $i++) {
    if (!$source.Contains($before[$i])) { throw 'Source CSP mismatch' }
    $html = $html.Replace($before[$i], $after[$i])
}
Set-Content -LiteralPath (Join-Path $OutDir 'web/2/1/reader.html') -Value $html -Encoding utf8
Set-Content -LiteralPath (Join-Path $OutDir 'web/2/1/formats.js') -Value $formats -Encoding utf8
