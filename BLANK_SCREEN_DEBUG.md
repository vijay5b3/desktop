# 🔍 Blank Screen Troubleshooting Guide

## Issue: Connected but Blank Screen

You're seeing:
- ✅ Connection successful (green status)
- ✅ "Connected" message
- ❌ But no screen image appears

## 🔎 Diagnosis Steps

### Step 1: Check Server Console Window

Look for the "Screen Share Server Console" window. You should see:

**What to look for:**
```
=== Screen Share Server Console ===
Screen bounds: 1920x1080 (or your resolution)
WebSocket server started on port 8080
Client [id] attempting to connect...
Client [id] authenticated and connected from ::1
✓ Screen capture working! Frame size: [number] bytes
```

**If you see errors:**
- "Error capturing screen" = Screen capture failing
- "Access denied" = Permission issue
- No "Screen capture working" message = Capture not working

### Step 2: Check Server UI

In the desktop application window:

**Check these values:**
- Status: Should say "Running" ✅
- Active Connections: Should show "1" ✅
- FPS Counter: Should be updating (e.g., "15.0") ✅
- Frames Sent: Should be increasing ✅

**If Frames Sent is 0:**
- Screen capture is not working
- Check console for errors

**If Frames Sent is increasing:**
- Capture works, issue is with transmission or browser

### Step 3: Check Browser Console

Press **F12** in the browser, go to "Console" tab:

**What to look for:**
```
✅ WebSocket connected
✅ Authentication successful  
✅ Receiving binary messages
❌ No images loading
```

**Common errors:**
- "Failed to load image" = Data format issue
- "WebSocket error" = Connection problem
- No binary messages = Server not sending frames

### Step 4: Check Network Tab

Press **F12**, go to "Network" tab, filter by "WS" (WebSocket):

**You should see:**
- WebSocket connection established ✅
- Messages tab showing binary frames ✅
- Data size increasing ✅

**If no binary messages:**
- Server not broadcasting frames
- Check if capture service started

## 🔧 Common Fixes

### Fix 1: Screen Capture Permission

**Problem**: Windows may block screen capture

**Solution**:
1. Right-click the server app → "Run as Administrator"
2. Or: Settings → Privacy → Screen capture → Allow

### Fix 2: Graphics.CopyFromScreen Fails

**Problem**: CopyFromScreen might not work in some environments

**Solution**: Already added error logging. Check console for specific error.

### Fix 3: Server Not Started Properly

**Problem**: You connected before starting capture

**Solution**:
1. In server window, click "Stop Server"
2. Click "Start Server" again
3. Wait for "Running" status
4. Then reconnect from browser

### Fix 4: Wrong Screen Bounds

**Problem**: Using default 1920x1080 on different resolution

**Check**: Console should show your actual screen resolution

### Fix 5: JPEG Encoding Fails

**Problem**: Image encoder not working

**Check**: Console for "Error capturing screen"

## 📊 Expected Debug Output

### Server Console (Normal Operation)
```
Screen bounds: 1920x1080
WebSocket server started on port 8080
Client abc-123 attempting to connect...
Client abc-123 authenticated and connected from ::1
✓ Screen capture working! Frame size: 245678 bytes
```

### Server UI (Normal Operation)
```
Status: Running
Active Connections: 1
FPS: 15.0
Frames Sent: 450 (increasing)
```

### Browser Console (Normal Operation)
```
Connecting to server...
WebSocket connected
Authentication successful
Receiving frames... (binary messages)
Frame displayed
```

## 🎯 Quick Test

To verify screen capture is working:

### In Server Console, you should see:
1. `Screen bounds: [width]x[height]` ← Detects your screen
2. `✓ Screen capture working! Frame size: [number] bytes` ← Capture works
3. Numbers increasing over time ← Continuous capture

### If screen capture is NOT working:
- You'll see: `Error capturing screen: [error message]`
- Or: `Using default screen bounds: 1920x1080` (fallback)
- Or: No messages at all (service not started)

## 🛠️ Debug Commands

### Check if services started:
In server UI, look at the status bar at bottom:
- FPS counter updating = ✅ Capture working
- FPS = 0 = ❌ Capture not working

### Force restart:
1. Click "Stop Server"
2. Close server app completely
3. Restart from `start-debug.ps1`
4. Generate new token
5. Start server
6. Reconnect

## 📝 Information to Collect

If the issue persists, collect this info:

1. **From Server Console:**
   - All error messages
   - Screen bounds message
   - "Screen capture working" message (yes/no)

2. **From Server UI:**
   - Status text
   - FPS value
   - Frames Sent value
   - Active Connections value

3. **From Browser Console (F12):**
   - Any error messages
   - WebSocket connection status
   - Number of binary messages received

4. **From Network Tab (F12 → Network → WS):**
   - WebSocket messages count
   - Total data transferred

## 🎓 Understanding the Flow

```
┌─────────────────┐
│ Screen Capture  │ ← Should log: "Screen capture working!"
└────────┬────────┘
         │ Frame Data (JPEG bytes)
         ▼
┌─────────────────┐
│ OnFrameCaptured │ ← Increments frame counter
└────────┬────────┘
         │ Broadcast
         ▼
┌─────────────────┐
│ WebSocket Send  │ ← Binary message to all clients
└────────┬────────┘
         │ Network
         ▼
┌─────────────────┐
│ Browser Receive │ ← Should see in Network tab
└────────┬────────┘
         │ Process
         ▼
┌─────────────────┐
│ Canvas Display  │ ← Image appears
└─────────────────┘
```

**If screen is blank, one of these steps is failing!**

Check the console output to see where it stops.

## 🚀 Next Steps

1. **Start the applications** using `start-debug.ps1`
2. **Watch the Server Console** window for debug messages
3. **Start the server** and check for "Screen capture working!"
4. **Connect from browser** and watch for binary messages
5. **Check all three places**:
   - Server Console (debug messages)
   - Server UI (statistics)
   - Browser Console (F12 → Console)

---

**Most likely causes:**
1. ❌ Screen capture not started (click "Start Server")
2. ❌ Permission issue (try Run as Administrator)
3. ❌ Graphics.CopyFromScreen failing (check console)
4. ❌ JPEG encoding failing (check console)

**Check the Server Console window now to see which step is failing!**
