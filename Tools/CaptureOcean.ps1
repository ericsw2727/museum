param([switch]$Stills)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$player = Join-Path $root 'Builds\Windows\MuseumRestoration.exe'
$log = Join-Path $root 'Builds\OceanCapture.log'
$mode = if ($Stills) { '-oceanStills' } else { '-oceanReel' }

if (!(Test-Path -LiteralPath $player -PathType Leaf)) { throw "Build the Windows player first: $player" }
if (!$Stills) {
    $blender = Join-Path $env:ProgramFiles 'Blender Foundation\Blender 5.2\blender.exe'
    if (!(Test-Path -LiteralPath $blender -PathType Leaf)) {
        $blender = (Get-Command blender.exe -CommandType Application -ErrorAction Stop | Select-Object -First 1).Source
    }
}

# DX11 capture requires a real back buffer. Wait for the player to close the WAV.
$started = [DateTime]::UtcNow
& $player $mode -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -force-d3d11 -logFile $log | Out-Null
$code = $LASTEXITCODE
if (!(Test-Path -LiteralPath $log -PathType Leaf) -or (Get-Item -LiteralPath $log).LastWriteTimeUtc -lt $started) {
    throw "The Unity player did not write a new log: $log"
}
Select-String -LiteralPath $log -Pattern 'OCEAN_|Exception|error' | ForEach-Object { $_.Line }
if ($code -ne 0 -or !(Select-String -LiteralPath $log -Pattern 'OCEAN_CAPTURE_OK' -Quiet)) {
    throw "Room 10 capture failed ($code). See $log"
}
if ($Stills) {
    $shots = Join-Path $root 'Builds\Screenshots\Ocean'
    $fresh = @(Get-ChildItem -LiteralPath $shots -File -Filter '*.png' | Where-Object {
        $_.LastWriteTimeUtc -ge $started -and $_.Length -gt 0
    })
    if (!$fresh.Count) { throw "No new screenshots in $shots" }
    $fresh | Sort-Object Name | ForEach-Object { $_.FullName }
    return
}

$encoder = Join-Path $PSScriptRoot 'EncodeOcean.py'
$movie = Join-Path $root 'Builds\Museum-Ocean.mp4'
$renderLog = Join-Path $root 'Builds\OceanEncode.log'
& $blender --background --factory-startup --python-exit-code 1 --python $encoder | Set-Content -LiteralPath $renderLog -Encoding UTF8
if ($LASTEXITCODE -ne 0 -or !(Select-String -LiteralPath $renderLog -Pattern 'OCEAN_MP4_OK' -Quiet) -or
    !(Test-Path -LiteralPath $movie -PathType Leaf) -or (Get-Item -LiteralPath $movie).LastWriteTimeUtc -lt $started) {
    Get-Content -LiteralPath $renderLog -Tail 12
    throw "Room 10 encode failed. See $renderLog"
}
Select-String -LiteralPath $renderLog -Pattern 'OCEAN_MP4_OK' | ForEach-Object { $_.Line }
