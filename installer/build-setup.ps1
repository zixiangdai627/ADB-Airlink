param(
    [string]$Output = "AirLink ADB Setup.exe",
    [string]$OutDir = ""
)

$ErrorActionPreference = 'Stop'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$dist = Join-Path $root 'dist'
if ($OutDir -eq '') { $OutDir = $dist }
$outPath = Join-Path $OutDir $Output
$manifest = Join-Path $root 'installer\payload.txt'

# Stage everything into an ASCII-only temp folder: csc splits /resource:name,path
# on the comma and mis-parses paths that contain spaces.
$stage = Join-Path $env:TEMP ("airlink-setup-" + [guid]::NewGuid().ToString("N").Substring(0, 8))
New-Item -ItemType Directory -Path $stage -Force | Out-Null

$payload = @()
$index = 0
foreach ($line in (Get-Content -Path $manifest -Encoding UTF8)) {
    $trimmed = $line.Trim()
    if ($trimmed.Length -eq 0) { continue }
    $parts = $trimmed -split "`t", 2
    if ($parts.Length -lt 2) { throw "bad payload line: $trimmed" }
    $source = Join-Path $dist $parts[1]
    if (-not (Test-Path -LiteralPath $source)) { throw "missing payload file: $source" }
    $index++
    $staged = Join-Path $stage ("p{0:D2}.bin" -f $index)
    Copy-Item -LiteralPath $source -Destination $staged -Force
    $payload += ,@($parts[0], $staged)
}

$iconStaged = Join-Path $stage 'app.ico'
Copy-Item -LiteralPath (Join-Path $root 'app.ico') -Destination $iconStaged -Force

$themeStaged = Join-Path $stage 'Theme.cs'
$controlsStaged = Join-Path $stage 'Controls.cs'
$installerStaged = Join-Path $stage 'Installer.cs'
$locStaged = Join-Path $stage 'Localization.cs'
$stringsStaged = Join-Path $stage 'Strings.g.cs'
$pickerStaged = Join-Path $stage 'LangPicker.cs'
Copy-Item -LiteralPath (Join-Path $root 'Theme.cs') -Destination $themeStaged -Force
Copy-Item -LiteralPath (Join-Path $root 'Controls.cs') -Destination $controlsStaged -Force
Copy-Item -LiteralPath (Join-Path $root 'installer\Installer.cs') -Destination $installerStaged -Force
Copy-Item -LiteralPath (Join-Path $root 'Localization.cs') -Destination $locStaged -Force
Copy-Item -LiteralPath (Join-Path $root 'Strings.g.cs') -Destination $stringsStaged -Force
Copy-Item -LiteralPath (Join-Path $root 'LangPicker.cs') -Destination $pickerStaged -Force

$tempOut = Join-Path $stage 'setup.exe'

$cscArgs = @(
    '/nologo',
    '/preferreduilang:en-US',
    '/langversion:5',
    '/target:winexe',
    '/optimize+',
    ("/win32icon:" + $iconStaged),
    ("/out:" + $tempOut),
    '/reference:System.dll',
    '/reference:System.Drawing.dll',
    '/reference:System.Windows.Forms.dll',
    '/reference:System.Core.dll',
    $locStaged,
    $stringsStaged,
    $pickerStaged,
    $themeStaged,
    $controlsStaged,
    $installerStaged
)

foreach ($item in $payload) {
    $cscArgs += ("/resource:" + $item[1] + "," + $item[0])
}

& $csc $cscArgs
$code = $LASTEXITCODE
if ($code -ne 0) {
    Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue
    throw "compile failed, exit $code"
}

if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }
Copy-Item -LiteralPath $tempOut -Destination $outPath -Force
Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue

$info = Get-Item -LiteralPath $outPath
"built: $($info.FullName)"
"size : $([math]::Round($info.Length / 1MB, 2)) MB"
