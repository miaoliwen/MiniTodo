@echo off
setlocal

set "APPDIR=%LocalAppData%\MiniTodo"
set "PROGRAMS=%AppData%\Microsoft\Windows\Start Menu\Programs\MiniTodo"

if exist "%PROGRAMS%\MiniTodo.lnk" del /F /Q "%PROGRAMS%\MiniTodo.lnk"
if exist "%PROGRAMS%" rmdir "%PROGRAMS%" 2>nul
for /f "usebackq delims=" %%i in (`powershell -NoProfile -Command "[Environment]::GetFolderPath('DesktopDirectory')"`) do set "DESKTOPDIR=%%i"
if exist "%DESKTOPDIR%\MiniTodo.lnk" del /F /Q "%DESKTOPDIR%\MiniTodo.lnk"
if exist "%APPDIR%\MiniTodo.exe" taskkill /IM MiniTodo.exe /F >nul 2>nul
if exist "%APPDIR%\MiniTodo.exe" del /F /Q "%APPDIR%\MiniTodo.exe"
if exist "%APPDIR%\uninstall.cmd" del /F /Q "%APPDIR%\uninstall.cmd"
if exist "%APPDIR%" rmdir "%APPDIR%" 2>nul
exit /b 0
