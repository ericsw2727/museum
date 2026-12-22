param([switch]$InPlace)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.6.3f1\Editor\Unity.exe'
# Separate cache keeps the Windows build independent of a user's live editor session.
if ($InPlace) {
    # A failed batch compile can leave a zero-byte file. Unity holds a live editor's lock open.
    $lock = Join-Path $root 'Temp\UnityLockfile'
    if (Test-Path -LiteralPath $lock) {
        try {
            $probe = [System.IO.File]::Open($lock,[System.IO.FileMode]::Open,[System.IO.FileAccess]::Read,[System.IO.FileShare]::None)
            $probe.Dispose()
        } catch { throw 'Editor already open. Use the Museum menu to bake in-place.' }
    }
    $snapshot = $root
} else {
    $snapshot = Join-Path $root 'Builds\GalleryCheck'
    New-Item -ItemType Directory -Force -Path $snapshot | Out-Null
    foreach ($folder in 'Assets','Packages','ProjectSettings') {
        # Moved or deleted files must not linger in the copy, or scripts compile twice.
        $stale = Join-Path $snapshot $folder
        if (Test-Path -LiteralPath $stale) { Remove-Item -LiteralPath $stale -Recurse -Force }
        Copy-Item -LiteralPath (Join-Path $root $folder) -Destination $snapshot -Recurse -Force
    }
}
$env:MUSEUM_OUTPUT = Join-Path $root 'Builds\Windows'
$log = Join-Path $root 'Builds\GalleryBuild.log'
$argsUnity = @('-batchmode','-nographics','-quit','-projectPath',('"' + $snapshot + '"'),'-executeMethod','MuseumAssetBake.BakeAndBuild','-logFile',('"' + $log + '"'))
$result = Start-Process -FilePath $editor -ArgumentList $argsUnity -WindowStyle Hidden -PassThru -Wait
Select-String -Path $log -Pattern 'error CS|Shader error|error occurred while|BuildFailed|MUSEUM_BUILD|Build completed|aborting batchmode|Exception:' | Select-Object -Last 24 | ForEach-Object { $_.Line }
exit $result.ExitCode


