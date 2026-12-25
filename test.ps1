$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot 'out\NyxSensors.exe'
$info = (Get-Item $exe).VersionInfo
if ($info.ProductName -ne 'NYX Sensor Engine' -or $info.ProductVersion -ne '0.1.0') { throw 'Metadata' }
$help = & $exe --help
if ($LASTEXITCODE -ne 0 -or $help -notmatch 'NYX Sensor Engine') { throw 'Help' }
foreach ($arg0 in @('ABC','--invalid','1234')) {
    & $exe $arg0
    if ($LASTEXITCODE -ne 2) { throw 'Argument validation' }
}
if (-not (Test-Path "$PSScriptRoot\out\LibreHardwareMonitorLib.dll")) {
    & $exe --json
    if ($LASTEXITCODE -ne 3) { throw 'Missing library handling' }
}
Write-Host 'Smoke tests OK' -ForegroundColor Green

# The last negative test deliberately returns a nonzero process code.
exit 0
