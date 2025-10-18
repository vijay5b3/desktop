@echo off
cls
echo ================================================================
echo   COMPLETE SETUP - Server + Viewer + Ngrok
echo ================================================================
echo.
echo This will start everything you need!
echo.
echo ================================================================
echo.

REM Check if ngrok exists
if not exist ngrok.exe (
    echo [!] ngrok.exe not found!
    echo.
    echo Please download ngrok from: https://ngrok.com/download
    echo Extract ngrok.exe to: %~dp0
    echo.
    pause
    exit
)

REM Start server
echo [1/3] Starting Screen Share Server...
start "Screen Share Server" cmd /k "cd /d %~dp0ScreenShareServer && dotnet run"
timeout /t 3 /nobreak >nul

REM Start web viewer
echo [2/3] Starting Web Viewer...
start "Web Viewer" cmd /k "cd /d %~dp0ScreenShareWebViewer && dotnet run"
timeout /t 5 /nobreak >nul

REM Start ngrok
echo [3/3] Starting Ngrok Tunnel...
start "Ngrok Tunnel" cmd /k "cd /d %~dp0 && ngrok http 5000"
timeout /t 3 /nobreak >nul

echo.
echo ================================================================
echo   ALL SERVICES STARTED!
echo ================================================================
echo.
echo Check the NGROK window for your public URL
echo Example: https://abc123.ngrok-free.app
echo.
echo Use that URL on your phone to access the viewer!
echo.
echo ================================================================
echo.
pause
