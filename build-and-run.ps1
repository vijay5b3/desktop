# Secure Screen Share - Build and Run Script
# This script builds and runs both the server and web viewer

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Secure Screen Share - Setup Script" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path

# Function to check if .NET 8 SDK is installed
function Test-DotNetSDK {
    try {
        $version = dotnet --version
        Write-Host "✓ .NET SDK detected: $version" -ForegroundColor Green
        return $true
    }
    catch {
        Write-Host "✗ .NET SDK not found!" -ForegroundColor Red
        Write-Host "  Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
        return $false
    }
}

# Function to build the solution
function Build-Solution {
    Write-Host ""
    Write-Host "Building the solution..." -ForegroundColor Yellow
    
    $buildResult = dotnet build "$scriptPath\SecureScreenShare.sln" --configuration Release
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Build successful!" -ForegroundColor Green
        return $true
    }
    else {
        Write-Host "✗ Build failed!" -ForegroundColor Red
        return $false
    }
}

# Function to start the server
function Start-Server {
    Write-Host ""
    Write-Host "Starting Screen Share Server..." -ForegroundColor Yellow
    Write-Host "The server window will open shortly." -ForegroundColor Cyan
    Write-Host ""
    
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$scriptPath\ScreenShareServer'; Write-Host 'Screen Share Server' -ForegroundColor Cyan; Write-Host ''; dotnet run"
}

# Function to start the web viewer
function Start-WebViewer {
    Write-Host ""
    Write-Host "Starting Web Viewer..." -ForegroundColor Yellow
    Write-Host "The web viewer will be available at: http://localhost:5000" -ForegroundColor Cyan
    Write-Host ""
    
    Start-Sleep -Seconds 2
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$scriptPath\ScreenShareWebViewer'; Write-Host 'Screen Share Web Viewer' -ForegroundColor Cyan; Write-Host 'Listening on: http://localhost:5000' -ForegroundColor Green; Write-Host ''; dotnet run"
}

# Function to open browser
function Open-Browser {
    Start-Sleep -Seconds 5
    Write-Host "Opening browser..." -ForegroundColor Yellow
    Start-Process "http://localhost:5000"
}

# Main execution
Write-Host "Step 1: Checking prerequisites..." -ForegroundColor Yellow

if (-not (Test-DotNetSDK)) {
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}

Write-Host ""
Write-Host "Step 2: Building projects..." -ForegroundColor Yellow

if (-not (Build-Solution)) {
    Write-Host ""
    Write-Host "Press any key to exit..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit 1
}

Write-Host ""
Write-Host "Step 3: Starting applications..." -ForegroundColor Yellow
Write-Host ""

# Ask user what to start
Write-Host "What would you like to do?" -ForegroundColor Cyan
Write-Host "  1. Start both Server and Web Viewer (Recommended)" -ForegroundColor White
Write-Host "  2. Start Server only" -ForegroundColor White
Write-Host "  3. Start Web Viewer only" -ForegroundColor White
Write-Host "  4. Exit" -ForegroundColor White
Write-Host ""

$choice = Read-Host "Enter your choice (1-4)"

switch ($choice) {
    "1" {
        Start-Server
        Start-WebViewer
        Open-Browser
        Write-Host ""
        Write-Host "================================================" -ForegroundColor Green
        Write-Host "  Both applications started successfully!" -ForegroundColor Green
        Write-Host "================================================" -ForegroundColor Green
        Write-Host ""
        Write-Host "Next steps:" -ForegroundColor Cyan
        Write-Host "  1. In the Server window, click 'Generate Token'" -ForegroundColor White
        Write-Host "  2. Click 'Start Server'" -ForegroundColor White
        Write-Host "  3. Copy the Server URL and Token" -ForegroundColor White
        Write-Host "  4. In the browser, paste the URL and Token" -ForegroundColor White
        Write-Host "  5. Click 'Connect'" -ForegroundColor White
        Write-Host ""
    }
    "2" {
        Start-Server
        Write-Host ""
        Write-Host "Server started! Check the opened window." -ForegroundColor Green
    }
    "3" {
        Start-WebViewer
        Open-Browser
        Write-Host ""
        Write-Host "Web Viewer started! Browser will open shortly." -ForegroundColor Green
    }
    "4" {
        Write-Host "Exiting..." -ForegroundColor Yellow
        exit 0
    }
    default {
        Write-Host "Invalid choice. Exiting..." -ForegroundColor Red
        exit 1
    }
}

Write-Host ""
Write-Host "Press any key to close this window..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
