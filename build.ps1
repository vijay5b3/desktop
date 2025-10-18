# Quick Build Script
# Just builds the solution without running

Write-Host "Building Secure Screen Share Solution..." -ForegroundColor Cyan
Write-Host ""

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path

dotnet build "$scriptPath\SecureScreenShare.sln" --configuration Release

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "✓ Build successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "To run the applications:" -ForegroundColor Cyan
    Write-Host "  Server: cd ScreenShareServer; dotnet run" -ForegroundColor White
    Write-Host "  Viewer: cd ScreenShareWebViewer; dotnet run" -ForegroundColor White
}
else {
    Write-Host ""
    Write-Host "✗ Build failed!" -ForegroundColor Red
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
