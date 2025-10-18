@echo off
echo ================================================
echo   Starting Secure Screen Share Applications
echo ================================================
echo.

cd /d "%~dp0"

echo Starting Screen Share Server...
start "Screen Share Server" cmd /k "cd ScreenShareServer && dotnet run"

timeout /t 3 /nobreak >nul

echo Starting Web Viewer...
start "Web Viewer" cmd /k "cd ScreenShareWebViewer && dotnet run"

timeout /t 5 /nobreak >nul

echo.
echo Opening browser...
start http://localhost:5000

echo.
echo ================================================
echo   Both applications are running!
echo ================================================
echo.
echo Server: Check the "Screen Share Server" window
echo Viewer: Opens at http://localhost:5000
echo.
echo To connect:
echo   1. In server window, click "Generate Token"
echo   2. Click "Start Server"
echo   3. Copy the token
echo   4. In browser, enter ws://localhost:8080/screenshare/
echo   5. Paste the token and click Connect
echo.
pause
