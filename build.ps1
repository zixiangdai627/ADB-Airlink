# Builds AirLink ADB.exe with the .NET Framework C# compiler.
# Usage:  powershell -ExecutionPolicy Bypass -File .\build.ps1 [-OutDir .\dist]

param(
    [string]$OutDir = ".\dist"
)

$ErrorActionPreference = 'Stop'

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = 'C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) {
    throw "找不到 .NET Framework 4.x 的 csc.exe。请先安装 .NET Framework 4.8：https://dotnet.microsoft.com/download/dotnet-framework/net48"
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir -Force | Out-Null }
$out = Join-Path $OutDir 'AirLink ADB.exe'

$sources = @(
    'AssemblyInfo.cs',
    'Program.cs',
    'Theme.cs',
    'Controls.cs',
    'LangPicker.cs',
    'Adb.cs',
    'Bridge.cs',
    'AppNames.cs',
    'AppNames.g.cs',
    'AppStore.cs',
    'FileBrowser.cs',
    'ScreenViewForm.cs',
    'Localization.cs',
    'Strings.g.cs',
    'MainForm.cs'
) | ForEach-Object { Join-Path $root $_ }

$args = @(
    '/nologo',
    '/preferreduilang:en-US',
    '/langversion:5',
    '/optimize+',
    '/target:winexe',
    ('/win32icon:' + (Join-Path $root 'app.ico')),
    ('/win32manifest:' + (Join-Path $root 'app.manifest')),
    ('/out:' + $out),
    '/reference:System.dll',
    '/reference:System.Drawing.dll',
    '/reference:System.Windows.Forms.dll',
    '/reference:System.Core.dll'
) + $sources

& $csc $args
if ($LASTEXITCODE -ne 0) { throw "编译失败，退出码 $LASTEXITCODE" }

$info = Get-Item -LiteralPath $out
"built: $($info.FullName)"
"size : $([math]::Round($info.Length / 1KB)) KB"

# 安装包（可选）：需要 dist 里已有全部 payload 文件
# powershell -ExecutionPolicy Bypass -File .\installer\build-setup.ps1 -OutDir .\dist