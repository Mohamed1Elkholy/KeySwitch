# KeySwitch - uninstall script (no admin rights required)
$ErrorActionPreference = 'SilentlyContinue'

Get-Process KeySwitch -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 400

$lnk = Join-Path ([Environment]::GetFolderPath('Startup')) 'KeySwitch.lnk'
if (Test-Path $lnk) { Remove-Item -Path $lnk -Force }

$dest = Join-Path $env:LOCALAPPDATA 'KeySwitch'
if (Test-Path $dest) { Remove-Item -Path $dest -Recurse -Force }

Write-Host "KeySwitch uninstalled (Startup shortcut and %LOCALAPPDATA%\KeySwitch removed)."
