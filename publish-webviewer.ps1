# Publish Web Viewer to Cloud

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  PUBLISH WEB VIEWER" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

$publishPath = "d:\Remote Desktop\Remote Desktop\ScreenShareWebViewer"

Write-Host "[1/3] Cleaning previous build..." -ForegroundColor Yellow
cd $publishPath
dotnet clean | Out-Null

Write-Host "[2/3] Publishing Release build..." -ForegroundColor Yellow
dotnet publish -c Release -o "./publish"

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n[3/3] Build successful!" -ForegroundColor Green
    Write-Host "`nPublished files are in: $publishPath\publish" -ForegroundColor White
    Write-Host "`n========================================" -ForegroundColor Cyan
    Write-Host "  DEPLOYMENT OPTIONS" -ForegroundColor Cyan
    Write-Host "========================================`n" -ForegroundColor Cyan
    
    Write-Host "1. Azure App Service:" -ForegroundColor Yellow
    Write-Host "   az webapp deploy --resource-group ScreenShareRG --name your-app-name --src-path ./publish`n"
    
    Write-Host "2. Railway.app:" -ForegroundColor Yellow
    Write-Host "   - Go to https://railway.app" -ForegroundColor White
    Write-Host "   - Connect GitHub repository" -ForegroundColor White
    Write-Host "   - Auto-deploys!`n" -ForegroundColor White
    
    Write-Host "3. Render.com:" -ForegroundColor Yellow
    Write-Host "   - Go to https://render.com" -ForegroundColor White
    Write-Host "   - New Web Service from Git" -ForegroundColor White
    Write-Host "   - Build: dotnet publish -c Release" -ForegroundColor White
    Write-Host "   - Start: cd publish && dotnet ScreenShareWebViewer.dll`n" -ForegroundColor White
    
    Write-Host "4. FTP Upload:" -ForegroundColor Yellow
    Write-Host "   - Upload contents of ./publish folder" -ForegroundColor White
    Write-Host "   - to your web host`n" -ForegroundColor White
    
    Write-Host "`nPress any key to open publish folder..." -ForegroundColor Green
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    explorer "./publish"
} else {
    Write-Host "`n[ERROR] Build failed!" -ForegroundColor Red
}

Write-Host "`n"
