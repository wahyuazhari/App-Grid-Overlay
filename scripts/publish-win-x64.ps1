$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot "src\GridOverlay\GridOverlay.csproj"
$output = Join-Path $repoRoot "publish\win-x64"

dotnet publish $project -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true `
  -p:PublishReadyToRun=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:AssemblyName=GridOverlay `
  -o $output

Write-Host "Published executable: $output\GridOverlay.exe"
