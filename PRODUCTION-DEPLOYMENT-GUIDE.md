# 🚀 Web Viewer Deployment Guide

## 📦 Technology Stack

**Web Viewer (ScreenShareWebViewer):**
- **Runtime:** .NET 8 (ASP.NET Core)
- **Language:** C# with Razor Pages
- **Frontend:** HTML5, CSS3, JavaScript (ES6+)
- **Protocol:** WebSocket (ws:// and wss://)
- **Port:** 5000 (configurable)

**Output Files Location:**
```
D:\Remote Desktop\Remote Desktop\ScreenShareWebViewer\publish\
```

---

## 🌐 BEST HOSTING OPTIONS FOR ASP.NET CORE

### **1. Railway.app** ⭐ EASIEST

**Why Railway:**
- ✅ Auto-detects .NET
- ✅ $5/month free credit
- ✅ WebSocket support
- ✅ Zero configuration

**Deploy Steps:**

1. **Create account:** https://railway.app (use GitHub)

2. **Install Railway CLI (optional):**
```powershell
# Using npm
npm i -g @railway/cli

# Or use web dashboard (easier)
```

3. **Deploy via GitHub:**
```bash
# Push your code to GitHub
cd "d:\Remote Desktop\Remote Desktop"
git init
git add .
git commit -m "Initial commit"
git remote add origin YOUR_GITHUB_REPO_URL
git push -u origin main

# Then in Railway dashboard:
# - Click "New Project"
# - Select "Deploy from GitHub"
# - Choose your repo
# - Railway auto-builds and deploys!
```

4. **Environment Variables in Railway:**
```
ASPNETCORE_URLS=http://0.0.0.0:$PORT
ASPNETCORE_ENVIRONMENT=Production
```

**Your URL:** `https://yourproject.up.railway.app`

---

### **2. Azure App Service** (Best for .NET)

**Why Azure:**
- ✅ Native .NET support
- ✅ F1 Free tier
- ✅ Easy deployment from VS Code

**Deploy Steps:**

```powershell
# Install Azure CLI
winget install Microsoft.AzureCLI

# Login
az login

# Create resource group
az group create --name ScreenShareRG --location eastus

# Create app service plan (FREE tier)
az appservice plan create `
  --name ScreenSharePlan `
  --resource-group ScreenShareRG `
  --sku F1 `
  --is-linux

# Create web app
az webapp create `
  --name yourname-screenshare `
  --resource-group ScreenShareRG `
  --plan ScreenSharePlan `
  --runtime "DOTNETCORE:8.0"

# Deploy
cd "d:\Remote Desktop\Remote Desktop\ScreenShareWebViewer"
dotnet publish -c Release -o ./publish
cd publish
Compress-Archive -Path * -DestinationPath ../deploy.zip -Force
az webapp deploy `
  --resource-group ScreenShareRG `
  --name yourname-screenshare `
  --src-path ../deploy.zip `
  --type zip
```

**Your URL:** `https://yourname-screenshare.azurewebsites.net`

---

### **3. Render.com**

**Why Render:**
- ✅ 750 hours/month free
- ✅ WebSocket support
- ✅ Auto-deploy from Git

**Deploy Steps:**

1. **Sign up:** https://render.com

2. **Create `render.yaml`** in project root:
```yaml
services:
  - type: web
    name: screenshare-viewer
    env: dotnet
    buildCommand: dotnet publish ScreenShareWebViewer/ScreenShareWebViewer.csproj -c Release -o publish
    startCommand: cd publish && ./ScreenShareWebViewer
    envVars:
      - key: ASPNETCORE_URLS
        value: http://0.0.0.0:$PORT
      - key: ASPNETCORE_ENVIRONMENT
        value: Production
```

3. **Deploy:**
   - Connect GitHub repo
   - Select "New Web Service"
   - Choose your repository
   - Render auto-deploys!

**Your URL:** `https://yourapp.onrender.com`

---

### **4. DigitalOcean App Platform**

**Why DigitalOcean:**
- ✅ $200 free credit
- ✅ Excellent performance
- ✅ WebSocket support

**Deploy Steps:**

1. **Sign up:** https://www.digitalocean.com/

2. **Create `.do/app.yaml`:**
```yaml
name: screenshare-viewer
services:
  - name: web
    source_dir: ScreenShareWebViewer
    dockerfile_path: Dockerfile
    http_port: 5000
    envs:
      - key: ASPNETCORE_URLS
        value: http://0.0.0.0:5000
```

3. **Create Dockerfile** in ScreenShareWebViewer folder:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ScreenShareWebViewer.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ScreenShareWebViewer.dll"]
```

**Your URL:** `https://yourapp-xyz.ondigitalocean.app`

---

## 📋 COMPARISON TABLE

| Provider | Free Tier | Setup | Performance | WebSocket | .NET Support |
|----------|-----------|-------|-------------|-----------|--------------|
| **Railway** | $5 credit/mo | ⭐⭐⭐⭐⭐ | Excellent | ✅ Yes | ✅ Auto |
| **Azure** | F1 (60min/day) | ⭐⭐⭐ | Good | ✅ Yes | ✅ Native |
| **Render** | 750h/mo | ⭐⭐⭐⭐ | Good | ✅ Yes | ✅ Yes |
| **DigitalOcean** | $200 credit | ⭐⭐⭐⭐ | Excellent | ✅ Yes | ✅ Docker |

---

## 🎯 MY RECOMMENDATION

**For Quick Deploy:** Use **Railway.app** - literally just push to GitHub and done!

**For Production:** Use **Azure App Service** - best performance for .NET

---

## ⚠️ IMPORTANT: What Gets Deployed

**ONLY the Web Viewer goes to cloud!**

The **Server MUST run on your PC** to capture the screen.

**Architecture after deployment:**

```
┌─────────────────┐
│   YOUR PC       │
│  Server runs    │ ← Captures YOUR screen
│  (localhost     │
│   :8080)        │
└────────┬────────┘
         │
         │ You need ngrok or port forwarding
         │ for server to be accessible
         │
┌────────┴────────┐
│   CLOUD         │
│  Web Viewer     │ ← Public website
│  (Railway/      │
│   Azure/etc)    │
└────────┬────────┘
         │
         │ HTTPS
         │
┌────────┴────────┐
│  YOUR PHONE     │
│  Browser        │
└─────────────────┘
```

**User Flow:**
1. Phone opens cloud URL → sees connection form
2. User enters: `wss://YOUR-PC-OR-NGROK:8080/screenshare/`
3. User enters auth token
4. Phone connects directly to your PC's server
5. Phone sees your screen!

---

## 📦 FILES GENERATED (in publish folder)

```
ScreenShareWebViewer.dll      ← Main application
ScreenShareWebViewer.exe      ← Executable (Windows)
ScreenShareWebViewer.deps.json ← Dependencies
appsettings.json              ← Configuration
web.config                    ← IIS configuration
*.dll files                   ← Framework libraries
```

**Total size:** ~10MB

---

## 🚀 QUICK DEPLOY SCRIPTS CREATED

I've created these helper scripts:
- `publish-webviewer.ps1` - Builds and publishes
- `DEPLOY-OPTIONS.md` - All deployment options
- `DEPLOYMENT-GUIDE.md` - Detailed instructions

Run: `.\publish-webviewer.ps1` to build for deployment!

---

**Which platform do you want to use?** Railway (easiest) or Azure (best for .NET)?
