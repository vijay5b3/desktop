@echo off
cls
echo.
echo ================================================================
echo    STARTING SCREEN SHARE SERVER IN CONSOLE MODE
echo ================================================================
echo.
echo This will start the server with visible output.
echo Copy the Auth Token and use it in the web viewer.
echo.
echo ================================================================
echo.

cd /d "d:\Remote Desktop\Remote Desktop\ScreenShareServer"
dotnet run --console

pause
