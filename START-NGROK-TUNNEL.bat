@echo off
echo ===============================================
echo   NGROK TUNNEL - Access from Your Phone
echo ===============================================
echo.
echo This will create a public URL you can access from anywhere!
echo.
echo Step 1: Download ngrok from https://ngrok.com/download
echo Step 2: Extract ngrok.exe to this folder
echo Step 3: Run this script
echo.
echo ===============================================
echo.

if not exist ngrok.exe (
    echo ERROR: ngrok.exe not found!
    echo.
    echo Please:
    echo 1. Download from: https://ngrok.com/download
    echo 2. Extract ngrok.exe to: %~dp0
    echo 3. Run this script again
    echo.
    pause
    exit
)

echo Starting ngrok tunnel for web viewer...
echo.
echo After starting, you'll get a URL like: https://abc123.ngrok.io
echo.
echo Use that URL on your phone to access the viewer!
echo.

start cmd /k "cd /d %~dp0 && ngrok http 5000"

timeout /t 3 /nobreak >nul

echo.
echo ===============================================
echo Open the ngrok window to see your public URL!
echo ===============================================
echo.
pause
