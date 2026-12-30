# Requires PowerShell 7. Run from a clean checkout, with no Unity installation.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = (Resolve-Path "$PSScriptRoot/../..").Path
Set-Location -LiteralPath $root
Add-Type -Path 'Assets/_Project/Code/Editor/MuseumBuildChecks.cs'
[Museum.Editor.MuseumBuildChecks]::Validate($root)

# Unity also builds from copies containing just these three directories.
# Check the remaining tracked files (including tools and workflows) here.
$files = git -c core.quotePath=false ls-files -- ':!Assets' ':!Packages' ':!ProjectSettings'
if ($LASTEXITCODE) { throw 'Cannot list tracked files' }
foreach ($file in $files) {
    [Museum.Editor.MuseumBuildChecks]::CheckFile((Join-Path $root $file))
}

# Catch configuration regressions before the licensed EditMode run.
foreach ($module in 'Core', 'Common') {
    $file = "Assets/_Project/Code/$module/Museum.$module.asmdef"
    $asm = Get-Content -LiteralPath $file -Raw | ConvertFrom-Json
    if ($asm.name -cne "Museum.$module" -or $asm.noEngineReferences -isnot [bool] -or
        !$asm.noEngineReferences -or $asm.overrideReferences -isnot [bool] -or
        !$asm.overrideReferences -or $asm.references.Count -or $asm.precompiledReferences.Count) {
        throw "$file must not depend on Unity, plugins or other project assemblies"
    }
}
$tests = Get-Content 'Assets/_Project/Code/Tests/EditMode/Museum.Tests.EditMode.asmdef' -Raw | ConvertFrom-Json
if ($tests.name -cne 'Museum.Tests.EditMode' -or $tests.includePlatforms.Count -ne 1 -or
    $tests.includePlatforms[0] -cne 'Editor' -or $tests.defineConstraints -cnotcontains 'UNITY_INCLUDE_TESTS') {
    throw 'EditMode tests must stay out of the player'
}
Write-Output 'MUSEUM_CHECK_OK'
