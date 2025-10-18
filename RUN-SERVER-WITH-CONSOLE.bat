@echo off
echo ===============================================
echo  SCREEN SHARE SERVER - DEBUG MODE
echo ===============================================
echo.
echo This window will show debug messages.
echo Look for:
echo   - "Screen bounds: ..." (screen detection)
echo   - "Screen capture working!" (first frame)
echo   - "Starting WebSocket server..."
echo   - "Starting screen capture service..."
echo.
echo ===============================================
echo.

cd /d "d:\Remote Desktop\Remote Desktop\ScreenShareServer"
dotnet run

pause
