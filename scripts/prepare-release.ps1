#Requires -Version 7.0
<#
.SYNOPSIS
Validates a release tag and optionally packs the templates against the release SDK.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$Tag,
    [switch]$PackTemplates
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

git merge-base --is-ancestor HEAD refs/remotes/origin/main
if ($LASTEXITCODE -ne 0) {
    throw "Release tag '$Tag' must point to a commit on main."
}

$sdkProject = 'sdk/dotnet/src/F4Forge.Net/F4Forge.Net.csproj'
$version = dotnet msbuild $sdkProject -nologo -p:Configuration=Release -getProperty:PackageVersion
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($version)) {
    throw 'Could not read the SDK package version.'
}
if ($Tag -cne "v$version") {
    throw "Release tag '$Tag' must match SDK package version 'v$version'."
}

if (-not $PackTemplates) {
    return
}

# Keep the packaged template and its default SDK reference on the same release.
$configPath = Resolve-Path -LiteralPath 'templates/F4Forge.Plugin/.template.config/template.json'
$originalConfig = [IO.File]::ReadAllBytes($configPath)
$config = Get-Content -LiteralPath $configPath -Raw | ConvertFrom-Json
$config.symbols.sdkVersion.defaultValue = $version
try {
    $config | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $configPath
    dotnet pack templates/F4Forge.Templates.csproj -c Release -o build/templates `
        "-p:PackageVersion=$version" `
        "-p:RepositoryUrl=$env:GITHUB_SERVER_URL/$env:GITHUB_REPOSITORY" `
        "-p:RepositoryCommit=$env:GITHUB_SHA"
    if ($LASTEXITCODE -ne 0) {
        throw 'Template packaging failed.'
    }
}
finally {
    [IO.File]::WriteAllBytes($configPath, $originalConfig)
}
