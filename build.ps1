# KeySwitch - build script
# Rebuilds KeySwitch.exe from src\KeySwitch.cs using the C# compiler that ships with Windows (.NET Framework 4.x).
$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$src = Join-Path $root 'src\KeySwitch.cs'
$out = Join-Path $root 'KeySwitch.exe'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
if (-not (Test-Path $csc)) { throw 'csc.exe (.NET Framework 4.x) was not found on this system.' }

& $csc /nologo /target:winexe /optimize "/out:$out" "$src"
if ($LASTEXITCODE -ne 0) { throw "Build failed (csc exit code $LASTEXITCODE)." }
Write-Host "Built: $out"
