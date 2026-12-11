@echo off
setlocal
cd /d "%~dp0"
echo ==========================================
echo       SWIFTLITE - START ALL 4 APIS
echo ==========================================
echo.
where powershell.exe >nul 2>nul
if errorlevel 1 (
  echo ERROR: Cannot find Windows PowerShell.
  pause
  exit /b 1
)
if not exist "%~dp0Start-SwiftLite.ps1" (
  echo ERROR: Start-SwiftLite.ps1 is not in this folder.
  echo Put Run-SwiftLite.bat and Start-SwiftLite.ps1 beside each other.
  pause
  exit /b 1
)
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Start-SwiftLite.ps1"
echo.
echo Script finished. If an error appeared above, take a screenshot and send it.
pause
endlocal
