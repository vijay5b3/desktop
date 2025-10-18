# Quick Start Guide

Get up and running with Secure Screen Share in 5 minutes!

## Step 1: Build the Projects

Open PowerShell in the project directory:

```powershell
cd "d:\Remote Desktop\Remote Desktop"
dotnet build SecureScreenShare.sln
```

Wait for the build to complete. You should see "Build succeeded."

## Step 2: Start the Server

```powershell
cd ScreenShareServer
dotnet run
```

A window will open with the Screen Share Server interface.

## Step 3: Configure the Server

In the server window:

1. **Port**: Leave as `8080` (or change if needed)
2. **Auth Token**: Click "🔑 Generate Token" button
3. **Target FPS**: Leave as `15` (adjust for performance)
4. Click "▶ Start Server"

## Step 4: Note the Connection Info

After starting, look for:
- **Server URL**: Something like `ws://192.168.1.100:8080/screenshare/`
- **Auth Token**: A long random string (copy this!)

## Step 5: Start the Web Viewer

Open a NEW PowerShell window:

```powershell
cd "d:\Remote Desktop\Remote Desktop\ScreenShareWebViewer"
dotnet run
```

You'll see: "Now listening on: http://0.0.0.0:5000"

## Step 6: Connect from Browser

1. Open your browser
2. Go to: `http://localhost:5000`
3. Paste the **Server URL** from Step 4
4. Paste the **Auth Token** from Step 4
5. Click "🔌 Connect"

## Step 7: View the Screen

You should now see the server's screen in your browser! 🎉

## Common Issues

### Can't connect?

**Check the server URL format:**
- Must start with `ws://`
- Must end with `/screenshare/`
- Example: `ws://192.168.1.100:8080/screenshare/`

**Check the token:**
- Copy-paste it directly (don't type manually)
- Make sure there are no extra spaces

**Check the network:**
- Are both devices on the same network?
- Is the firewall blocking port 8080?

### Server won't start?

**Port already in use:**
```powershell
# Find what's using port 8080
netstat -ano | findstr :8080

# Kill the process (replace PID with the number from above)
taskkill /PID <PID> /F
```

**Permission denied:**
- Run PowerShell as Administrator
- Or use a different port (above 1024)

### Poor performance?

**Reduce FPS:**
- Lower the Target FPS to 10 or 5
- This reduces CPU and bandwidth usage

**Check network:**
- Use a wired connection if possible
- Close other network-intensive applications

## Testing on Different Devices

### Same Computer
- Server: `ws://localhost:8080/screenshare/`
- Works great for testing

### Same Network (LAN)
1. Find your server's IP:
   ```powershell
   ipconfig
   ```
   Look for "IPv4 Address" (e.g., 192.168.1.100)

2. Use: `ws://[YOUR-IP]:8080/screenshare/`

3. Connect from any device on the same network

### Over Internet (Advanced)
- Requires port forwarding on your router
- **Not recommended without HTTPS/WSS**
- See README.md for security setup

## Next Steps

- ✅ Read the full [README.md](README.md) for detailed documentation
- ✅ Review [ARCHITECTURE.md](ARCHITECTURE.md) to understand how it works
- ✅ Check security recommendations before using in production
- ✅ Experiment with FPS and quality settings

## Need Help?

1. Check the server window for error messages
2. Check the browser console (F12) for errors
3. Review the Troubleshooting section in README.md
4. Make sure both applications are running

---

**Enjoy your screen sharing! 🖥️➡️📱**
