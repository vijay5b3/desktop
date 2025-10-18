# Runtime Configuration Notes

## Important: Localhost vs Network Binding

The server has been configured to use `localhost` instead of `+` (all interfaces) to avoid requiring administrator privileges.

### What This Means

**Current Configuration (localhost)**:
- ✅ No admin rights required
- ✅ Server starts without elevation
- ⚠️ Only accessible from the same computer
- ⚠️ Other devices on network cannot connect directly

**To Enable Network Access**:

If you need to access the server from other devices on your network, you have two options:

### Option 1: Run as Administrator (Recommended for Testing)
1. Right-click PowerShell
2. Select "Run as Administrator"
3. Navigate to the project folder
4. Run the server

Then change line 48 in `ScreenShareServer\Services\WebSocketServerService.cs`:
```csharp
// Change from:
_httpListener.Prefixes.Add($"http://localhost:{Port}/screenshare/");

// To:
_httpListener.Prefixes.Add($"http://+:{Port}/screenshare/");
```

### Option 2: Reserve URL Without Admin (Permanent Solution)
Run this command once as Administrator:
```powershell
netsh http add urlacl url=http://+:8080/screenshare/ user=EVERYONE
```

Then you can use the `http://+:{Port}` prefix without admin rights.

### Option 3: Use Specific IP Address
Change line 48 to use your computer's IP:
```csharp
_httpListener.Prefixes.Add($"http://192.168.1.100:{Port}/screenshare/");
```
Replace `192.168.1.100` with your actual IP address.

## Current Setup (Localhost Only)

For **same-computer testing**:
1. Server URL: `ws://localhost:8080/screenshare/`
2. Web Viewer: `http://localhost:5000`
3. Connect using localhost in both

This is perfect for:
- Initial testing
- Development
- Single-computer demonstrations

## Firewall Configuration

If you enable network access, you may need to allow the port through Windows Firewall:

```powershell
# Run as Administrator
New-NetFirewallRule -DisplayName "Screen Share Server" -Direction Inbound -LocalPort 8080 -Protocol TCP -Action Allow
```

## Troubleshooting

### Error: "Access Denied" or "Permission Denied"
- You're trying to use `http://+` without admin rights
- Solution: Use localhost or run as administrator

### Error: "Port already in use"
- Another application is using port 8080
- Solution: Change the port in the server UI or stop the other application

### Error: "Cannot connect from other device"
- You're using localhost binding
- Solution: Follow Option 1, 2, or 3 above

## Testing Checklist

### Same Computer (Current Setup)
- [ ] Server starts without errors
- [ ] Web viewer loads at http://localhost:5000
- [ ] Can connect using ws://localhost:8080/screenshare/
- [ ] Screen appears in browser
- [ ] Can disconnect and reconnect

### Network Access (After Configuration)
- [ ] Server accessible from other devices
- [ ] Firewall rule configured
- [ ] Using correct IP address
- [ ] Clients can connect using ws://[SERVER-IP]:8080/screenshare/

---

**Current Status**: Configured for localhost access (no admin required)
**For Network Access**: See options above
