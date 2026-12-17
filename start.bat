@echo off
setlocal
rem KeySwitch - run the tool from this folder (or from the installed location)
set "HERE=%~dp0"
if exist "%HERE%KeySwitch.exe" (
    start "" "%HERE%KeySwitch.exe"
    exit /b 0
)
if exist "%LOCALAPPDATA%\KeySwitch\KeySwitch.exe" (
    start "" "%LOCALAPPDATA%\KeySwitch\KeySwitch.exe"
    exit /b 0
)
echo KeySwitch.exe not found. Run install.bat first.
pause
