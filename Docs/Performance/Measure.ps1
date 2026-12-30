#requires -Version 7.0
[CmdletBinding()]
param(
    [string]$Editor = 'C:\Program Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe',
    [switch]$PrepareOnly,
    [string]$Prepared,
    [switch]$CheckOnly
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$builds = Join-Path $root 'Builds'
if (!$Prepared) {
    $commit = git -C $root rev-parse --verify HEAD
    if ($LASTEXITCODE -or $commit -cnotmatch '^[0-9a-f]{40}$') { throw 'Expected a local Git commit' }
    $Prepared = Join-Path $builds "perf-$commit"
    New-Item -Path $Prepared -ItemType Directory -Force | Out-Null
    $zip = Join-Path $Prepared 'source.zip'
    git -C $root archive --format=zip --output=$zip $commit -- Assets Packages ProjectSettings
    if ($LASTEXITCODE) { throw 'Unable to archive HEAD' }
    @{ commit=$commit; sha256=(Get-FileHash -LiteralPath $zip).Hash } |
        ConvertTo-Json | Set-Content -LiteralPath (Join-Path $Prepared 'source.json')
    if ($PrepareOnly) { Write-Host "Prepared $Prepared"; return }
}
$manifest = Get-Content -Raw -LiteralPath (Join-Path $Prepared 'source.json') | ConvertFrom-Json
$zip = Join-Path $Prepared 'source.zip'
$commit = $manifest.commit
if ($commit -cnotmatch '^[0-9a-f]{40}$' -or (Get-FileHash -LiteralPath $zip).Hash -cne $manifest.sha256) {
    throw 'Unexpected benchmark source'
}
if ((Get-Item -LiteralPath $Editor).VersionInfo.ProductVersion -ne '6000.6.3f1_45d8eee7de74') {
    throw 'Expected Unity 6000.6.3f1 (45d8eee7de74)'
}
$mode = if ($CheckOnly) { 'check' } else { 'run' }
$dir = Join-Path $builds ("$mode-" + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
Write-Host "Commit $commit, output $dir"
New-Item -Path $dir -ItemType Directory | Out-Null
[IO.Compression.ZipFile]::ExtractToDirectory($zip, $dir)
$define = Join-Path $dir 'Assets/csc.rsp'
if (Test-Path -LiteralPath $define) { throw 'Check existing compiler options before adding MUSEUM_PERF' }
Set-Content -LiteralPath $define -Value '-define:MUSEUM_PERF' -Encoding ascii
foreach ($file in 'PerfRecorder.cs','PerfScenes.cs') {
    $source = Join-Path $dir "Assets/_Project/Code/App/Diagnostics/$file"
    if (!(Select-String -LiteralPath $source -SimpleMatch '#if MUSEUM_PERF && !UNITY_EDITOR' -Quiet)) {
        throw "Missing player guard on $file"
    }
}
Copy-Item -LiteralPath (Join-Path $Prepared 'source.json') -Destination $dir
if ($CheckOnly) { Write-Host 'Input verified. No Unity process started.'; return }

# The same bake, Windows target and BuildOptions.None as Tools/BuildGallery.ps1.
$log = Join-Path $dir 'Build.log'
$windows = Join-Path $dir 'Windows'
$exe = Join-Path $windows 'MuseumRestoration.exe'
$previous = $env:MUSEUM_OUTPUT
try {
    $env:MUSEUM_OUTPUT = $windows
    $buildArgs = @('-batchmode','-nographics','-quit','-projectPath',('"' + $dir + '"'),
                   '-executeMethod','MuseumAssetBake.BakeAndBuild','-logFile',('"' + $log + '"'))
    $build = Start-Process -FilePath $Editor -ArgumentList $buildArgs -WindowStyle Hidden -PassThru -Wait
} finally { $env:MUSEUM_OUTPUT = $previous }
if ($build.ExitCode -ne 0 -or !(Test-Path -LiteralPath $exe) -or
    !(Select-String -LiteralPath $log -Pattern '^MUSEUM_PREBUILD_OK' -Quiet) -or
    !(Select-String -LiteralPath $log -Pattern '^MUSEUM_BUILD_OK' -Quiet)) {
    throw "Build failed. See $log"
}
$playerLog = Join-Path $dir 'Player.log'
Write-Host 'Windows build OK. Keep the game visible for B01, B02, B03 (about 6 minutes).'
$player = Start-Process -FilePath $exe -PassThru -ArgumentList @(
    '-force-d3d11','-screen-fullscreen','0','-screen-width','1920','-screen-height','1080',
    '-oceanPlay','-museumPerf',$commit,'-logFile',('"' + $playerLog + '"'))
if (!$player.WaitForExit(540000)) {
    $player.CloseMainWindow() | Out-Null
    throw "Benchmark timed out. See $playerLog"
}
if ($player.ExitCode -ne 0 -or !(Select-String -LiteralPath $playerLog -Pattern '^MUSEUM_PERF_OK' -Quiet) -or
    (Select-String -LiteralPath $playerLog -Pattern '^\w*Exception:|^Crash!!!' -Quiet)) {
    throw "Player failed. See $playerLog"
}
$result = Join-Path $dir 'Performance/summary.csv'
$rows = @(Import-Csv -LiteralPath $result)
if ($rows.Count -ne 3) { throw 'Expected all three scenes' }
for ($i = 0; $i -lt $rows.Count; $i++) {
    $r = $rows[$i]
    $scene = @('B01','B02','B03')[$i]
    $frames = [IO.File]::ReadLines((Join-Path $dir "Performance/$scene.csv")) | Measure-Object
    if ($r.scene -ne $scene -or $r.commit -cne $commit -or [int]$r.completed -ne @(1,26,8)[$i] -or
        [double]$r.elapsed_s -lt @(60,180,90)[$i] -or [int]$r.frames -ne ($frames.Count - 1) -or
        [int]$r.render_frames -le 0 -or [int]$r.render_frames -gt [int]$r.frames -or
        [double]$r.p50_ms -le 0 -or [double]$r.p95_ms -lt [double]$r.p50_ms -or
        [double]$r.p99_ms -lt [double]$r.p95_ms -or [double]$r.peak_used_mib -le 0 -or
        [int]$r.max_draw_calls -le 0 -or [int]$r.max_triangles -le 0 -or
        $r.quality -ne 'Medium' -or $r.api -ne 'Direct3D11' -or $r.vsync -ne '0') {
        throw "Invalid measurement for $scene"
    }
    if ($r.render_frames -ne $r.frames) { Write-Warning "$scene rendered $($r.render_frames) of $($r.frames) frames" }
    if ([int]$r.background_frames -gt 0 -or $r.width -ne '1920' -or $r.height -ne '1080') {
        Write-Warning "Check focus and actual resolution for $scene before comparing results."
    }
}
$rows | Format-Table scene,frames,p50_ms,p95_ms,p99_ms,peak_used_mib,max_draw_calls,max_triangles
Write-Host "Verified $result"
