#Requires -Version 7.0
<#
.SYNOPSIS
Runs all standalone native test projects, including projects with several targets.
#>
[CmdletBinding()]
param(
    [ValidateRange(1, 128)]
    [int]$Jobs = 2
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$projects = @(Get-ChildItem -Path "$root/native/src/tests/*/xmake.lua" -File | Sort-Object FullName)
if ($projects.Count -eq 0) {
    throw 'No standalone native test projects found.'
}

foreach ($project in $projects) {
    $directory = $project.DirectoryName
    Write-Host "Testing $directory"
    # Each project must resolve its own packages, even when invoked from the repository root.
    Push-Location -LiteralPath $directory
    try {
        xmake f -P $directory -m releasedbg -a x64 -y
        if ($LASTEXITCODE -ne 0) {
            throw "Configuration failed in $directory."
        }
        xmake build -P $directory -j $Jobs
        if ($LASTEXITCODE -ne 0) {
            throw "Build failed in $directory."
        }
        xmake run -P $directory --all
        if ($LASTEXITCODE -ne 0) {
            throw "Tests failed in $directory."
        }
    }
    finally {
        Pop-Location
    }
}
