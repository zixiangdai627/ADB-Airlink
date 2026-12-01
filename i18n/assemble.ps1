param(
    [Parameter(Mandatory=$true)][string]$Dir,
    [Parameter(Mandatory=$true)][string]$Source,
    [Parameter(Mandatory=$true)][string]$TrFile,
    [Parameter(Mandatory=$true)][string]$Out
)

$ErrorActionPreference = 'Stop'
$src = Get-Content -Raw -Encoding UTF8 (Join-Path $Dir $Source) | ConvertFrom-Json
$lines = Get-Content -Encoding UTF8 (Join-Path $Dir $TrFile) | Where-Object { $_.Trim().Length -gt 0 }

$map = @{}
foreach ($line in $lines) {
    $p = $line -split '@@'
    if ($p.Count -ne 7) { throw "bad field count ($($p.Count)) in: $($p[0])" }
    $id = "$($p[0])".Trim()
    if ($map.ContainsKey($id)) { throw "duplicate id $id" }
    $vals = @($p[1], $p[2], $p[3], $p[4], $p[5], $p[6])
    for ($i = 0; $i -lt 6; $i++) {
        if ([string]::IsNullOrWhiteSpace($vals[$i])) { throw "empty locale for id $id" }
    }
    $map[$id] = $vals
}

$missing = @()
foreach ($s in $src) { if (-not $map.ContainsKey("$($s.id)")) { $missing += "$($s.id)" } }
if ($missing.Count -gt 0) { throw "missing ids: $($missing -join ',')" }

$sb = New-Object System.Text.StringBuilder
[void]$sb.Append('{')
$first = $true
foreach ($s in $src) {
    $id = "$($s.id)"
    $v = $map[$id]
    if (-not $first) { [void]$sb.Append(',') }
    $first = $false
    $obj = [ordered]@{ en = $v[0]; fr = $v[1]; it = $v[2]; de = $v[3]; es = $v[4]; hant = $v[5] }
    [void]$sb.Append(('"' + $id + '":' + ($obj | ConvertTo-Json -Compress)))
}
[void]$sb.Append('}')

$outPath = Join-Path $Dir $Out
[System.IO.File]::WriteAllText($outPath, $sb.ToString(), (New-Object System.Text.UTF8Encoding $false))
$check = Get-Content -Raw -Encoding UTF8 $outPath | ConvertFrom-Json
$count = ($check.PSObject.Properties | Measure-Object).Count
Write-Output "wrote $Out : $count entries"