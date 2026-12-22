param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$OutputDirectory = "artifacts",
    [string]$Version = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$publishDirectory = Join-Path $root "$OutputDirectory/portable"
$zipPath = Join-Path $root "$OutputDirectory/TvGameMode-portable-$Runtime.zip"
$versionArguments = if ($Version) { @("-p:Version=$Version") } else { @() }

if (Test-Path $publishDirectory) { Remove-Item $publishDirectory -Recurse -Force }
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }

dotnet publish (Join-Path $root "src/TvGameMode.App") `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    @versionArguments `
    -o $publishDirectory
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Compress-Archive -Path (Join-Path $publishDirectory "*") -DestinationPath $zipPath -CompressionLevel Optimal
Write-Host "Portable build: $zipPath"
