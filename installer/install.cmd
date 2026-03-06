@echo off
setlocal

set "SRC=%~dp0"
set "APPDIR=%LocalAppData%\MiniTodo"
set "PROGRAMS=%AppData%\Microsoft\Windows\Start Menu\Programs\MiniTodo"

if not exist "%APPDIR%" mkdir "%APPDIR%"
if not exist "%PROGRAMS%" mkdir "%PROGRAMS%"

copy /Y "%SRC%MiniTodo.exe" "%APPDIR%\MiniTodo.exe" >nul
copy /Y "%SRC%uninstall.cmd" "%APPDIR%\uninstall.cmd" >nul

powershell -NoProfile -ExecutionPolicy Bypass -Command "& { $ws = New-Object -ComObject WScript.Shell; $target = Join-Path $env:LOCALAPPDATA 'MiniTodo\MiniTodo.exe'; $work = Join-Path $env:LOCALAPPDATA 'MiniTodo'; $programs = Join-Path ([Environment]::GetFolderPath('Programs')) 'MiniTodo\MiniTodo.lnk'; $desktop = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'MiniTodo.lnk'; $startLink = $ws.CreateShortcut($programs); $startLink.TargetPath = $target; $startLink.WorkingDirectory = $work; $startLink.IconLocation = $target + ',0'; $startLink.Save(); $desktopLink = $ws.CreateShortcut($desktop); $desktopLink.TargetPath = $target; $desktopLink.WorkingDirectory = $work; $desktopLink.IconLocation = $target + ',0'; $desktopLink.Save() }"

start "" "%APPDIR%\MiniTodo.exe"
exit /b 0
