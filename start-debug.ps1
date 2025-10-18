# Run both applications with visible console output
$ErrorActionPreference = "Continue"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Starting Screen Share Applications" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# Kill any existing instances
Write-Host "Cleaning up old instances..." -ForegroundColor Yellow
Get-Process | Where-Object {$_.ProcessName -like "*ScreenShareServer*"} | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1

# Start the server
Write-Host "`nStarting Server..." -ForegroundColor Green
Write-Host "Look for the desktop window that opens." -ForegroundColor White
Write-Host "Steps:" -ForegroundColor Yellow
Write-Host "  1. Click 'Generate Token'" -ForegroundColor White
Write-Host "  2. Click 'Start Server'" -ForegroundColor White
Write-Host "  3. Copy the token`n" -ForegroundColor White

Start-Process powershell -ArgumentList "-NoExit", "-Command", @"
Set-Location 'd:\Remote Desktop\Remote Desktop\ScreenShareServer'
Write-Host '=== Screen Share Server Console ===' -ForegroundColor Cyan
Write-Host 'This window shows server debug messages'`n -ForegroundColor Yellow
dotnet run
"@

Start-Sleep -Seconds 3

# Start the web viewer
Write-Host "Starting Web Viewer..." -ForegroundColor Green
Write-Host "Browser will open at http://localhost:5000`n" -ForegroundColor White

Start-Process powershell -ArgumentList "-NoExit", "-Command", @"
Set-Location 'd:\Remote Desktop\Remote Desktop\ScreenShareWebViewer'
Write-Host '=== Web Viewer Console ===' -ForegroundColor Cyan
Write-Host 'Listening on: http://localhost:5000'`n -ForegroundColor Green
dotnet run
"@

Start-Sleep -Seconds 5

# Open browser
Write-Host "Opening browser..." -ForegroundColor Green
Start-Process "http://localhost:5000"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Both Applications Started!" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

Write-Host "Connection Info:" -ForegroundColor Yellow
Write-Host "  Server URL: ws://localhost:8080/screenshare/" -ForegroundColor White
Write-Host "  Token: (Get from server window)`n" -ForegroundColor White

Write-Host "Troubleshooting:" -ForegroundColor Yellow
Write-Host "  - Check the 'Screen Share Server Console' window for debug messages" -ForegroundColor White
Write-Host "  - Check the 'Web Viewer Console' window for connection logs" -ForegroundColor White
Write-Host "  - Press F12 in browser to see JavaScript console`n" -ForegroundColor White

Write-Host "Press any key to close this window..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
