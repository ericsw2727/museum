# Run only in a disposable copy of the project. Unity imports and bakes assets in place.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe'
$out = Join-Path $root 'Builds'
if (Test-Path -LiteralPath "$out/Windows") { throw 'Use a fresh checkout without Builds/Windows' }
New-Item -ItemType Directory -Path $out -Force | Out-Null
$id = [guid]::NewGuid().ToString('N')
$xml = Join-Path $out "EditMode-$id.xml"
$log = Join-Path $out "EditMode-$id.log"
$arguments = @('-batchmode','-nographics','-projectPath',('"' + $root + '"'),
    '-runTests','-testPlatform','EditMode','-testResults',('"' + $xml + '"'),'-logFile',('"' + $log + '"'))
$process = Start-Process -FilePath $editor -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $xml)) {
    throw "EditMode failed (exit $($process.ExitCode)). See $log"
}
$run = ([xml](Get-Content -LiteralPath $xml -Raw)).'test-run'
if ($run.result -ne 'Passed' -or [int]$run.total -lt 5 -or $run.passed -ne $run.total) {
    throw "EditMode: $($run.passed)/$($run.total) tests passed. See $xml"
}
Write-Output "EditMode: $($run.passed)/$($run.total) tests passed"

& pwsh -NoProfile -NonInteractive -File "$root/Tools/BuildGallery.ps1" -InPlace
if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath "$out/Windows/MuseumRestoration.exe" -PathType Leaf)) {
    throw 'Windows build failed or player missing'
}
foreach ($marker in 'MUSEUM_PREBUILD_OK','MUSEUM_BUILD_OK') {
    if (!(Select-String -Path "$out/GalleryBuild.log" -Pattern "^$marker$" -Quiet)) {
        throw "Missing build marker: $marker"
    }
    Write-Output $marker
}
