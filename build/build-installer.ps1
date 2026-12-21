param(
    [string]$Version = "0.1.0",
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$OutputDirectory = "artifacts"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$inputDirectory = Join-Path $root "$OutputDirectory/installer-input"

if (Test-Path $inputDirectory) { Remove-Item $inputDirectory -Recurse -Force }

dotnet publish (Join-Path $root "src/TvGameMode.App") `
    -c $Configuration `
    -r $Runtime `
    --self-contained false `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $inputDirectory
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

$compiler = Get-Command iscc -ErrorAction SilentlyContinue
if (-not $compiler) {
    $candidates = @(
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
        "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
        "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
    )
    $path = $candidates | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $path) { throw "Inno Setup 6 (ISCC.exe) was not found. Install it from https://jrsoftware.org/isinfo.php" }
    $compiler = $path
} else {
    $compiler = $compiler.Source
}

& $compiler "/DAppVersion=$Version" "/DSourceDirectory=$inputDirectory" "/DOutputDirectory=$(Join-Path $root $OutputDirectory)" (Join-Path $root "installer/TvGameMode.iss")
if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed" }
