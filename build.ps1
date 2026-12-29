param(
    [switch]$Test
)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    if (!(Test-Path -LiteralPath $compiler)) { throw '64-bit .NET Framework compiler required' }
    $out = 'bin'
    New-Item -ItemType Directory -Path $out -Force | Out-Null
    $sources = @('src\*.cs','src\Pocket\*.cs')
    $resources = @()
    $resources += Get-ChildItem -Path .\sounds\*.wav -File | Sort-Object Name | ForEach-Object {
        "/resource:$($_.FullName),$($_.Name)"
    }
    $resources += Get-ChildItem -Path .\art\*.png -File | Sort-Object Name | ForEach-Object {
        "/resource:$($_.FullName),$($_.Name)"
    }
    & $compiler /nologo /unsafe /codepage:65001 /optimize+ /platform:x64 /target:winexe /win32icon:src\cat.ico "/out:$out\PawCursor.exe" @resources @sources
    if ($LASTEXITCODE) { throw 'Build failed. Close any running copy in bin before rebuilding.' }

    if ($Test) {
        $check = Start-Process -FilePath "$out\PawCursor.exe" -ArgumentList '--test' -WindowStyle Hidden -PassThru
        if (!$check.WaitForExit(60000)) { $check.Kill(); throw 'Test timed out' }
        if ($check.ExitCode -ne 0) { throw "Animation or audio test failed ($($check.ExitCode))" }
        Write-Output 'PASS: 872 frames / 15 coats / 16 actions / 3 timed paw hits / 11 cues'
        Write-Output 'PASS: live motion at 30, 60 and 120 Hz / short and long chases, turns, wake-up, busy cursor, 21 Studio actions, triple swat, gesture switching, pet, 17-click burst, roll and paw placement'
        Write-Output 'PASS: 2.2 guide / Smart drag-follow / Playful hop-drag / two-roll hop wheel / circle follow / close 3-lap orbit / release click / fixed pins / smart office / reduce motion'
        Write-Output 'PASS: quiet update parser / Windows-asset filtering / version ordering / SHA-256 rejection / four-way idle rest'
        Write-Output 'PASS: Huang Wuyi wardrobe (tie+hat / scarf / scarf+hat / locked non-Huang snapshots, 360-degree and action pixel checks) and 4-tab 732x520 UI with Wardrobe drawer button'
    }
    Get-FileHash "$out\PawCursor.exe"
} finally {
    Pop-Location
}
