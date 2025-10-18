# Azure Deployment Guide

## Prerequisites:
1. Azure Account (free: https://azure.microsoft.com/free)
2. Azure CLI installed

## Quick Deploy Steps:

### Option A: Deploy via Azure Portal (Easiest)

1. **Create Azure Account:**
   - Go to: https://azure.microsoft.com/free
   - Sign up (requires credit card but won't charge for free tier)

2. **Create App Service:**
   - Go to Azure Portal: https://portal.azure.com
   - Click "Create a resource"
   - Search "Web App"
   - Click "Create"
   
3. **Configure:**
   - Subscription: Your subscription
   - Resource Group: Create new "ScreenShareRG"
   - Name: "yourname-screenshare" (must be unique)
   - Publish: Code
   - Runtime stack: .NET 8 (LTS)
   - Operating System: Windows
   - Region: Choose nearest
   - Pricing Plan: F1 (Free)

4. **Deploy:**
   - Use VS Code Azure Extension
   - Or upload via FTP/Git

### Option B: Deploy via Azure CLI (Faster)

```powershell
# Login to Azure
az login

# Create resource group
az group create --name ScreenShareRG --location eastus

# Create app service plan (Free tier)
az appservice plan create --name ScreenSharePlan --resource-group ScreenShareRG --sku F1

# Create web app
az webapp create --name yourname-screenshare --resource-group ScreenShareRG --plan ScreenSharePlan --runtime "DOTNET:8.0"

# Deploy
cd "ScreenShareWebViewer"
dotnet publish -c Release
cd bin/Release/net8.0-windows/publish
az webapp deploy --resource-group ScreenShareRG --name yourname-screenshare --src-path .
```

### Option C: Deploy to Railway.app (Simplest)

1. Go to: https://railway.app
2. Sign in with GitHub
3. Click "New Project"
4. Select "Deploy from GitHub repo"
5. Choose your repository
6. Railway auto-detects .NET and deploys!
7. Get URL: https://yourproject.railway.app

---

## Important: Server Configuration

⚠️ **The server MUST run on your local machine!** It captures YOUR screen.

Only the **web viewer** goes to cloud. Architecture:

```
[Your PC] ──── Screen Capture Server (localhost:8080)
                         ↑
                         │ WebSocket
                         │
[Cloud] ──────  Web Viewer (shows connection form)
                         ↓
[Your Phone] ── Connects to: ws://YOUR-PC-IP:8080
```

---

## Alternative: Use Ngrok (Easiest!)

Instead of publishing, use **ngrok** to expose your local server:

1. Download: https://ngrok.com (free)
2. Run:
```powershell
ngrok http 5000
```
3. Get public URL: https://abc123.ngrok.io
4. Access from phone!

This is MUCH easier for your use case!
