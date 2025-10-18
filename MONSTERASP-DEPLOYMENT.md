# 🚀 MONSTERASP DEPLOYMENT GUIDE

## ✅ WHAT'S READY:

**Application:** ScreenShareWebViewer (Web interface for screen sharing)
**Published Files:** `D:\Remote Desktop\Remote Desktop\ScreenShareWebViewer\publish-monsterasp\`
**ZIP Package:** `D:\Remote Desktop\Remote Desktop\ScreenShareWebViewer\ScreenShareWebViewer-MonsterASP.zip`

---

## 📋 DEPLOYMENT STEPS FOR MONSTERASP:

### **STEP 1: Login to MonsterASP Control Panel**

1. Go to: https://admin.monsterasp.net/
2. Login with your credentials
3. Navigate to your hosting control panel

### **STEP 2: Check Your Hosting Plan**

**IMPORTANT: Verify these requirements:**
- ✅ **ASP.NET Core 8.0** support
- ✅ **WebSocket** support (critical for screen sharing!)
- ✅ **Windows Server** or **Linux** hosting

**Where to check:**
- Control Panel → "Hosting Plan Details"
- Look for ".NET Core" or "ASP.NET Core" version

**If your plan doesn't support .NET Core 8.0:**
- You may need to upgrade or use a different hosting method (see alternatives below)

### **STEP 3: Upload Files**

**Option A: FTP Upload (Recommended)**

1. **Get FTP credentials** from MonsterASP control panel
2. **Open FTP client** (FileZilla, WinSCP, or Windows File Explorer)
3. **Connect to your FTP:**
   - Host: `ftp.yourdomain.com` (check your panel)
   - Username: Your FTP username
   - Password: Your FTP password
   - Port: 21

4. **Navigate to web root:**
   - Usually: `wwwroot` or `public_html` or `httpdocs`

5. **Upload ALL files** from:
   `D:\Remote Desktop\Remote Desktop\ScreenShareWebViewer\publish-monsterasp\`

**Option B: File Manager Upload**

1. In MonsterASP control panel, find **"File Manager"**
2. Navigate to your web root folder
3. **Upload** the ZIP file: `ScreenShareWebViewer-MonsterASP.zip`
4. **Extract** the ZIP in the web root
5. **Delete** the ZIP file after extraction

### **STEP 4: Configure Application**

**Create or modify `web.config`:**

The `web.config` file should already be in your published files. Verify it contains:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\ScreenShareWebViewer.dll" 
                  stdoutLogEnabled="false" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

### **STEP 5: Set Application Pool**

**In IIS Manager (if you have access):**
1. Application Pool → .NET CLR Version: **No Managed Code**
2. Managed Pipeline Mode: **Integrated**

**In MonsterASP Control Panel:**
1. Look for **"Application Pool Settings"** or **".NET Version"**
2. Select: **"No Managed Code"** or **".NET Core"**

### **STEP 6: Test Your Deployment**

1. Open browser and go to: `http://yourdomain.com`
2. You should see the Screen Share Viewer page
3. Test the connection form (won't connect yet, server not running)

---

## ⚠️ IMPORTANT NOTES:

### **Architecture After MonsterASP Deployment:**

```
┌────────────────────────────────────────┐
│  MONSTERASP (Cloud)                    │
│  URL: http://yourdomain.com            │
│  - Shows connection form               │
│  - Users enter server URL & token      │
└────────────────────────────────────────┘
                ↓
         (User connects to)
                ↓
┌────────────────────────────────────────┐
│  YOUR PC (Local)                       │
│  - Server captures screen              │
│  - Exposed via ngrok                   │
│  - URL: wss://xyz.ngrok.io/screenshare/│
└────────────────────────────────────────┘
```

### **How Users Access:**

1. **User opens:** `http://yourdomain.com` (MonsterASP hosted)
2. **User enters:**
   - Server URL: `wss://xyz.ngrok-free.app/screenshare/` (your PC via ngrok)
   - Auth Token: (from your server console)
3. **User clicks Connect**
4. **User sees your screen!**

---

## 🔧 TROUBLESHOOTING:

### **Issue: 500 Internal Server Error**

**Solution:**
1. Check `.NET Core 8.0` is installed on server
2. Verify `web.config` is correct
3. Check application pool is set to "No Managed Code"

### **Issue: 404 Not Found**

**Solution:**
1. Verify files are in correct web root
2. Check default document is set to `index.html` or application handles root

### **Issue: Application doesn't start**

**Solution:**
1. Enable logging in `web.config`: `stdoutLogEnabled="true"`
2. Check logs folder: `logs\stdout`
3. Contact MonsterASP support for server logs

### **Issue: WebSocket connections fail**

**Solution:**
1. Verify MonsterASP plan supports WebSocket
2. Check firewall settings
3. May need to request WebSocket enablement from support

---

## 🌐 ALTERNATIVE: If MonsterASP Doesn't Support .NET Core 8

**If your MonsterASP plan doesn't support ASP.NET Core 8.0:**

### **Option 1: Use Railway.app Instead (FREE)**
- Perfect .NET Core support
- Automatic deployment
- No configuration needed
- Deploy in 5 minutes

### **Option 2: Use Azure App Service (FREE)**
- Microsoft hosting
- Native .NET support
- F1 free tier

### **Option 3: Upgrade MonsterASP Plan**
- Contact support to upgrade to plan with .NET Core 8 support

---

## 📞 MONSTERASP SUPPORT:

If you encounter issues:
1. **Contact MonsterASP Support**
2. **Ask specifically about:**
   - ".NET Core 8.0 support"
   - "WebSocket support"
   - "ASP.NET Core hosting requirements"

---

## 📦 FILES READY FOR UPLOAD:

**Location:** `D:\Remote Desktop\Remote Desktop\ScreenShareWebViewer\`

**Files:**
- ✅ `publish-monsterasp\` folder - All application files
- ✅ `ScreenShareWebViewer-MonsterASP.zip` - Ready to upload

**Upload via:**
- FTP (recommended for all files)
- Control Panel File Manager (upload ZIP and extract)

---

## 🚀 QUICK START CHECKLIST:

- [ ] Login to MonsterASP control panel
- [ ] Verify .NET Core 8.0 support
- [ ] Get FTP credentials
- [ ] Upload files to web root
- [ ] Configure application pool
- [ ] Test: Open `http://yourdomain.com`
- [ ] On your PC: Start server with ngrok
- [ ] Test connection from deployed site

---

## 💡 RECOMMENDED NEXT STEPS:

1. **First:** Try uploading to MonsterASP
2. **If it works:** Great! You have a permanent URL
3. **If .NET Core not supported:** Use Railway.app (5 min setup, free)

**Need help with any step?** Let me know! 🎯
