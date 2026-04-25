param(
    [string]$Runtime = "win-x64",
    [string]$Configuration = "Release",
    [switch]$CreateZip
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $repoRoot "src\QuietPaste.App\QuietPaste.App.csproj"
$artifactsRoot = Join-Path $repoRoot "artifacts"
$publishRoot = Join-Path $artifactsRoot "publish\$Runtime"
$zipPath = Join-Path $artifactsRoot "QuietPaste-$Runtime.zip"

New-Item -ItemType Directory -Force -Path $artifactsRoot | Out-Null
New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null

dotnet publish $projectPath `
    -c $Configuration `
    -r $Runtime `
    --self-contained false `
    -p:WindowsPackageType=None `
    -o $publishRoot

if ($CreateZip) {
    if (-not (Test-Path (Join-Path $publishRoot "QuietPaste.App.exe"))) {
        throw "Expected publish output was not found in $publishRoot"
    }

    if (Test-Path $zipPath) {
        Remove-Item -LiteralPath $zipPath -Force
    }

    Compress-Archive -Path (Join-Path $publishRoot "*") -DestinationPath $zipPath
    Write-Host "Created zip: $zipPath"
}

Write-Host "Publish output: $publishRoot"
