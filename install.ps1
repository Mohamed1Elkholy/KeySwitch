# KeySwitch - install script (no admin rights required)
# Copies KeySwitch.exe to %LOCALAPPDATA%\KeySwitch and adds a Startup shortcut.
$ErrorActionPreference = 'Stop'

$source = Join-Path $PSScriptRoot 'KeySwitch.exe'
if (-not (Test-Path $source)) { throw "KeySwitch.exe was not found next to install.ps1" }

$dest = Join-Path $env:LOCALAPPDATA 'KeySwitch'
New-Item -ItemType Directory -Path $dest -Force | Out-Null
Copy-Item -Path $source -Destination (Join-Path $dest 'KeySwitch.exe') -Force

$startup = [Environment]::GetFolderPath('Startup')
$lnk = Join-Path $startup 'KeySwitch.lnk'
$ws = New-Object -ComObject WScript.Shell
$sc = $ws.CreateShortcut($lnk)
$sc.TargetPath = Join-Path $dest 'KeySwitch.exe'
$sc.WorkingDirectory = $dest
$sc.Description = 'KeySwitch - Right Alt+Shift toggles Arabic/English input language'
$sc.WindowStyle = 7
$sc.Save()

Get-Process KeySwitch -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 400
Start-Process -FilePath (Join-Path $dest 'KeySwitch.exe')

Write-Host ""
Write-Host "KeySwitch installed successfully."
Write-Host "  Program : $dest\KeySwitch.exe"
Write-Host "  Startup : $lnk"
Write-Host "  Status  : running now and will start automatically with Windows"
