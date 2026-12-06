# LiveSaver bouwen – maakt per processortype een map in .\dist met LiveSaver.exe, LiveSaver.scr en themes\
# Vereist: .NET 8 SDK (winget install Microsoft.DotNet.SDK.8)
#
#   .\build.ps1                 -> x64 en ARM64
#   .\build.ps1 -Runtime win-x64

param(
    [string[]] $Runtime = @("win-x64", "win-arm64"),
    [string]   $Configuration = "Release",
    [string]   $Version = "1.0.0"
)

$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "src\LiveSaver\LiveSaver.csproj"

foreach ($rid in $Runtime) {
    $out = Join-Path $PSScriptRoot "dist\$rid"
    Write-Host "== Bouwen voor $rid ==" -ForegroundColor Cyan

    dotnet publish $project `
        -c $Configuration `
        -r $rid `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:DebugType=none `
        -p:Version=$Version `
        -o $out
    if ($LASTEXITCODE -ne 0) { throw "Bouwen voor $rid mislukt" }

    # Windows start schermbeveiligingen als .scr: dat is gewoon dezelfde .exe met een andere extensie.
    Copy-Item (Join-Path $out "LiveSaver.exe") (Join-Path $out "LiveSaver.scr") -Force

    $zip = Join-Path $PSScriptRoot "dist\LiveSaver-$rid.zip"
    Compress-Archive -Path "$out\*" -DestinationPath $zip -Force
    Write-Host "Klaar: $zip" -ForegroundColor Green
}
