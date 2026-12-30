$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -Path "$PSScriptRoot/../../Assets/_Project/Code/Editor/MuseumBuildChecks.cs"
$sample = Join-Path ([IO.Path]::GetTempPath()) ("museum-" + [guid]::NewGuid().ToString('N'))
$canary = [guid]::NewGuid().ToString('N')

function Assert-Rejected([string]$File, [string]$Content, [string]$Expected) {
    $path = Join-Path $sample $File
    Set-Content -LiteralPath $path -Value $Content
    try {
        [Museum.Editor.MuseumBuildChecks]::Validate($sample)
        throw "Unexpected pass for $File"
    } catch [System.Management.Automation.MethodInvocationException] {
        $errorText = $_.Exception.InnerException.Message
        if ($errorText.Contains($canary)) { throw 'Credential exposed in validation message' }
        if (!$errorText.StartsWith($Expected)) { throw }
        Write-Output "PASS rejected $File"
    } finally {
        Remove-Item -LiteralPath $path
    }
}

New-Item -Path $sample -ItemType Directory | Out-Null
try {
    foreach ($folder in 'Assets', 'Packages', 'ProjectSettings') {
        New-Item -Path (Join-Path $sample $folder) -ItemType Directory | Out-Null
    }
    $version = 'ProjectSettings/ProjectVersion.txt'
    Assert-Rejected $version 'm_EditorVersion: 0.0.0' 'Expected Unity'
    Set-Content -LiteralPath (Join-Path $sample $version) -Value ('m_EditorVersion: ' + [Museum.Editor.MuseumBuildChecks]::EditorVersion)
    Assert-Rejected 'Assets/CONFIG.VDF' '' 'Private configuration'
    Assert-Rejected 'Packages/license.ulf' '' 'Private configuration'
    Assert-Rejected '.env' '' 'Private configuration'
    Assert-Rejected '.env.local' ('STEAM_PASSWORD' + '=' + $canary) 'Possible credential'
    Assert-Rejected 'ProjectSettings/example.json' ('{"password":"' + $canary + '"}') 'Possible credential'
    Assert-Rejected 'Assets/Example.cs' ('string apiKey = "' + $canary + '";') 'Possible credential'
    Assert-Rejected 'Assets/example.pem' ('-----BEGIN ' + 'PRIVATE KEY-----') 'Possible credential'
    Set-Content -LiteralPath (Join-Path $sample 'Assets/example.yml') -Value 'password: $ENV_VAR'
    [Museum.Editor.MuseumBuildChecks]::Validate($sample)
    Write-Output 'PASS clean project and variable reference'
} finally {
    Remove-Item -LiteralPath $sample -Recurse -Force
}
