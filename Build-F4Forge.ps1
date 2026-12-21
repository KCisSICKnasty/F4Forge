param(
    [ValidateSet('debug', 'release', 'releasedbg')]
    [string]$Mode = 'releasedbg',
    [ValidateRange(1, 128)]
    [int]$Jobs = 2,
    [switch]$RunTests,
    [switch]$BuildArchive
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$script:Author = 'kcissicknasty'

if (-not (Get-Command xmake -ErrorAction SilentlyContinue)) {
    throw 'xmake is missing from PATH.'
}

if ($BuildArchive) {
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw 'dotnet is missing from PATH.'
    }
    & (Join-Path $PSScriptRoot 'scripts\build-archive.ps1') -Jobs $Jobs
    if ($LASTEXITCODE -ne 0) {
        throw "build-archive.ps1 failed with exit code $LASTEXITCODE."
    }
    return
}

if ($RunTests) {
    $projects = @(Get-ChildItem -Path (Join-Path $PSScriptRoot 'native/src/tests/*/xmake.lua') -File | Sort-Object FullName)
    if ($projects.Count -eq 0) {
        throw 'No standalone native test projects found.'
    }
    foreach ($project in $projects) {
        $directory = $project.DirectoryName
        Write-Output "Testing $directory"
        Push-Location -LiteralPath $directory
        try {
            & xmake f -P $directory -m $Mode -a x64 -y
            if ($LASTEXITCODE -ne 0) {
                throw "Configuration failed in $directory."
            }
            & xmake build -P $directory -j $Jobs
            if ($LASTEXITCODE -ne 0) {
                throw "Build failed in $directory."
            }
            & xmake run -P $directory --all
            if ($LASTEXITCODE -ne 0) {
                throw "Tests failed in $directory."
            }
        } finally {
            Pop-Location
        }
    }
    return
}

Push-Location -LiteralPath $PSScriptRoot
try {
    & xmake f -P $PSScriptRoot -m $Mode -a x64 -y
    if ($LASTEXITCODE -ne 0) {
        throw "xmake configure failed with exit code $LASTEXITCODE."
    }
    & xmake build -P $PSScriptRoot -j $Jobs F4Forge
    if ($LASTEXITCODE -ne 0) {
        throw "xmake build failed with exit code $LASTEXITCODE."
    }
} finally {
    Pop-Location
}
