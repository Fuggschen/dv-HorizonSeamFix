param (
    [string]$OutputDirectory = "$PSScriptRoot/dist"
)

$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

$modInfo = Get-Content -Raw -Path "Info.json" | ConvertFrom-Json
$version = $modInfo.Version

dotnet build "HorizonSeamFix/HorizonSeamFix.csproj" -c Release "-p:Version=$version"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$stageDir = "$OutputDirectory/tmp/HorizonSeamFix"
if (Test-Path "$OutputDirectory/tmp") { Remove-Item -Recurse -Force "$OutputDirectory/tmp" }
New-Item -ItemType Directory -Force $stageDir | Out-Null
Copy-Item "HorizonSeamFix/bin/Release/net48/$($modInfo.AssemblyName)", "Info.json" -Destination $stageDir

$zip = "$OutputDirectory/HorizonSeamFix_v$version.zip"
Compress-Archive -Force -Path "$OutputDirectory/tmp/HorizonSeamFix" -DestinationPath $zip
Remove-Item -Recurse -Force "$OutputDirectory/tmp"

Write-Host "Created $zip"
