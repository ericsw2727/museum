$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$player = Join-Path $root 'Builds\Windows\MuseumRestoration.exe'
$log = Join-Path $root 'Builds\GalleryTest.log'

# The player must be visible for capture. A hidden DX11 window returns an empty back buffer.
& $player -museumSmokeTest -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -force-d3d11 -logFile $log | Out-Null
Select-String -Path $log -Pattern 'PASS |Exception|error|MUSEUM_SMOKE' | ForEach-Object { $_.Line }
if ($LASTEXITCODE -ne 0 -or !(Select-String -Path $log -Pattern 'MUSEUM_SMOKE_OK' -Quiet)) { throw "Walkthrough failed" }
