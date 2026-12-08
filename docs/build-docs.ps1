<#
.SYNOPSIS
    Generates the HTML documentation with Doxygen.

.DESCRIPTION
    Runs Doxygen with docs/Doxyfile from the repository root and writes the
    site to docs/generated/html. Fails when Doxygen reports any warning, so
    undocumented or wrongly documented code cannot slip in.

.PARAMETER Open
    Opens the generated index.html when the build succeeds.

.EXAMPLE
    ./docs/build-docs.ps1 -Open
#>
[CmdletBinding()]
param(
    [switch] $Open
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

$doxygen = Get-Command doxygen -ErrorAction SilentlyContinue
if (-not $doxygen) {
    $candidate = 'C:\Program Files\doxygen\bin\doxygen.exe'
    if (-not (Test-Path $candidate)) { throw 'Doxygen was not found. Install it from https://www.doxygen.nl and Graphviz for diagrams.' }
    $doxygen = $candidate
}

Push-Location $root
try {
    New-Item -ItemType Directory -Force 'docs/generated' | Out-Null
    & $doxygen 'docs/Doxyfile'
    if ($LASTEXITCODE -ne 0) { throw "Doxygen exited with code $LASTEXITCODE." }

    $log = 'docs/generated/doxygen-warnings.log'
    if ((Test-Path $log) -and (Get-Item $log).Length -gt 0) {
        Get-Content $log
        throw 'Doxygen reported warnings (see above).'
    }

    $index = Join-Path $root 'docs/generated/html/index.html'
    Write-Host "Documentation generated: $index"
    if ($Open) { Start-Process $index }
}
finally {
    Pop-Location
}
