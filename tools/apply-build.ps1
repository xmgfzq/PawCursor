# Install the freshly built source\bin\PawCursor.exe and restart it.
# Usage (from anywhere): powershell -ExecutionPolicy Bypass -File .\tools\apply-build.ps1
# Settings in %LOCALAPPDATA%\PawCursor\settings.txt are kept untouched.
param([switch]$NoStart)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$built = Join-Path $root 'bin\PawCursor.exe'
$appDir = Join-Path (Split-Path -Parent $root) 'app'
$target = Join-Path $appDir 'PawCursor.exe'
if (!(Test-Path -LiteralPath $built)) { throw "Build first: .\build.ps1 -Test (missing $built)" }
if (!(Test-Path -LiteralPath $appDir)) { throw "App folder not found: $appDir" }
$procs = @(Get-Process -Name PawCursor -ErrorAction SilentlyContinue)
if ($procs.Count -gt 0) {
    $procs | Stop-Process -Force
    Start-Sleep -Milliseconds 800
}
Copy-Item -LiteralPath $built -Destination $target -Force
$hash = (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash.ToLower()
Write-Host "Installed: $target"
Write-Host "SHA256:    $hash"
if (!$NoStart) {
    Start-Process -FilePath $target -WorkingDirectory $appDir
    Start-Sleep -Seconds 2
    $p = @(Get-Process -Name PawCursor -ErrorAction SilentlyContinue)
    if ($p.Count -gt 0) { Write-Host "PawCursor started (PID $($p[0].Id))." } else { Write-Warning 'PawCursor did not stay running.' }
}
