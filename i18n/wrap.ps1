param(
    [Parameter(Mandatory=$true)][string]$Dir,
    [string[]]$Files = @('MainForm.cs','ScreenViewForm.cs','FileBrowser.cs','AppStore.cs','Bridge.cs','Program.cs','Adb.cs')
)

$ErrorActionPreference = 'Stop'
$utf8 = New-Object System.Text.UTF8Encoding $false

function Has-Cjk([string]$s) {
    foreach ($ch in $s.ToCharArray()) {
        $c = [int]$ch
        if (($c -ge 0x4E00 -and $c -le 0x9FFF) -or ($c -ge 0x3400 -and $c -le 0x4DBF)) { return $true }
    }
    return $false
}

foreach ($name in $Files) {
    $path = Join-Path $Dir $name
    $text = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
    $sb = New-Object System.Text.StringBuilder
    $i = 0
    $len = $text.Length
    $wrapped = 0
    $skipped = 0
    while ($i -lt $len) {
        $ch = $text[$i]
        if ($ch -ne '"') { [void]$sb.Append($ch); $i++; continue }

        # verbatim string @"..."
        $isVerbatim = ($i -gt 0 -and $text[$i-1] -eq '@')
        $j = $i + 1
        $body = New-Object System.Text.StringBuilder
        while ($j -lt $len) {
            $c = $text[$j]
            if ($isVerbatim) {
                if ($c -eq '"' -and $j + 1 -lt $len -and $text[$j+1] -eq '"') { [void]$body.Append('""'); $j += 2; continue }
                if ($c -eq '"') { break }
                [void]$body.Append($c); $j++
            } else {
                if ($c -eq '\') { [void]$body.Append($c); if ($j + 1 -lt $len) { [void]$body.Append($text[$j+1]); $j += 2; continue } }
                if ($c -eq '"') { break }
                if ($c -eq "`n") { break }
                [void]$body.Append($c); $j++
            }
        }
        if ($j -ge $len -or $text[$j] -ne '"') { [void]$sb.Append($ch); $i++; continue }

        $lit = $body.ToString()
        $full = $text.Substring($i, $j - $i + 1)

        if (-not (Has-Cjk $lit)) { [void]$sb.Append($full); $i = $j + 1; continue }

        # context: everything before the literal on this line
        $lineStart = $text.LastIndexOf("`n", [Math]::Max(0, $i - 1))
        if ($lineStart -lt 0) { $lineStart = 0 } else { $lineStart++ }
        $before = $text.Substring($lineStart, $i - $lineStart)

        $skip = $false
        if ($before -match '(==|!=)\s*$') { $skip = $true }
        if ($before -match '\.(IndexOf|LastIndexOf|Contains|StartsWith|EndsWith|Equals)\s*\(\s*$') { $skip = $true }
        if ($before -match 'Regex\s*\.\s*\w+\s*\(\s*$') { $skip = $true }
        if ($before -match '\bcase\s*$') { $skip = $true }
        if ($before -match '^\s*//') { $skip = $true }
        if ($lit -match '\\[sSdDwW]' -or $lit -match '\[\^') { $skip = $true }
        if ($isVerbatim) { $skip = $true }

        if ($skip) {
            [void]$sb.Append($full)
            $skipped++
        } else {
            [void]$sb.Append('L.T(' + $full + ')')
            $wrapped++
        }
        $i = $j + 1
    }
    [System.IO.File]::WriteAllText($path, $sb.ToString(), $utf8)
    Write-Output "$name : wrapped=$wrapped skipped=$skipped"
}