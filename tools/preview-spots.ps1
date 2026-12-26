# Build and run the Huang Wuyi spot preview without touching the installed app.
# Usage (from anywhere): powershell -ExecutionPolicy Bypass -File .\tools\preview-spots.ps1
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$out = Join-Path $root 'preview\out'
$exe = Join-Path $root 'preview\SpotPreview.exe'
New-Item -ItemType Directory -Path $out -Force | Out-Null
New-Item -ItemType Directory -Path (Split-Path -Parent $exe) -Force | Out-Null
Get-ChildItem -LiteralPath $out -Filter '*.png' -ErrorAction SilentlyContinue | Remove-Item -Force
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $csc)) { throw "C# compiler not found: $csc" }
$sources = @(Get-ChildItem -LiteralPath (Join-Path $root 'src') -Filter '*.cs' | ForEach-Object FullName)
Push-Location $root
try {
    & $csc /nologo /unsafe /codepage:65001 /optimize+ /platform:x64 /target:exe /main:SpotPreview "/out:$exe" @sources (Join-Path $PSScriptRoot 'SpotPreview.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Preview build failed.' }
    & $exe $out
    if ($LASTEXITCODE -ne 0) { throw 'Preview render failed.' }
}
finally {
    Pop-Location
}
Write-Host "Preview written to: $out"
Get-ChildItem -LiteralPath $out -Filter '*.png' | Sort-Object Name | Select-Object Name, Length | Format-Table -AutoSize
