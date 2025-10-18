# Secure Screen Share Solution

A complete screen sharing solution built with .NET 8, featuring a desktop server application and a web-based viewer. This project enables secure, real-time screen streaming over the internet using WebSocket technology.

## 🎯 Features

### Screen Share Server (Desktop App)
- **Real-time Screen Capture**: Captures the primary screen at configurable FPS (1-60)
- **WebSocket Streaming**: Efficient streaming to multiple clients simultaneously
- **Token-Based Authentication**: Secure client connections with cryptographic tokens
- **Connection Management**: Monitor connected clients with IP addresses and connection times
- **Modern WPF UI**: Clean, intuitive interface with real-time statistics
- **Cross-Platform Ready**: Built on .NET 8 with Windows support (extensible to Linux/macOS)

### Web Viewer Application
- **Browser-Based**: No installation required for viewers
- **Responsive Design**: Works on desktop, tablet, and mobile browsers
- **Real-Time Streaming**: Low-latency screen viewing
- **Connection Statistics**: FPS counter, frame count, and data usage
- **Fullscreen Mode**: Immersive viewing experience
- **Error Handling**: Graceful handling of network issues

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Windows 10/11 (for the server desktop app)
- Modern web browser (Chrome, Firefox, Edge, Safari) for the viewer
- Visual Studio 2022 or VS Code (recommended for development)

## 🚀 Getting Started

### 1. Clone or Extract the Project

```powershell
cd "d:\Remote Desktop\Remote Desktop"
```

### 2. Build the Solution

```powershell
# Build both projects
dotnet build SecureScreenShare.sln
```

### 3. Run the Screen Share Server

```powershell
# Navigate to the server project
cd ScreenShareServer

# Run the application
dotnet run
```

Or open the solution in Visual Studio and run the `ScreenShareServer` project.

### 4. Configure the Server

1. **Set Port**: Default is 8080. You can change this in the UI.
2. **Generate Token**: Click "🔑 Generate Token" to create a secure authentication token.
3. **Adjust FPS**: Set the target frames per second (default: 15, range: 1-60).
4. **Start Server**: Click "▶ Start Server" to begin screen sharing.

### 5. Run the Web Viewer

```powershell
# Open a new terminal
cd ScreenShareWebViewer

# Run the web application
dotnet run
```

The web viewer will be available at: `http://localhost:5000`

### 6. Connect from the Web Viewer

1. Open a browser and navigate to `http://localhost:5000`
2. Enter the **Server URL** (shown in the desktop app, e.g., `ws://192.168.1.100:8080/screenshare/`)
3. Enter the **Authentication Token** (shown in the desktop app)
4. Click "🔌 Connect"

## 🏗️ Architecture Overview

### System Components

```
┌─────────────────────────────────────────────────────────┐
│                  Screen Share Server                     │
│                    (Desktop App)                         │
│  ┌────────────────────────────────────────────────────┐ │
│  │  ScreenCaptureService                              │ │
│  │  - Captures screen at target FPS                   │ │
│  │  - Converts to JPEG for efficient streaming        │ │
│  └────────────────┬───────────────────────────────────┘ │
│                   │ Frame Data                           │
│                   ▼                                      │
│  ┌────────────────────────────────────────────────────┐ │
│  │  WebSocketServerService                            │ │
│  │  - Manages client connections                      │ │
│  │  - Handles authentication                          │ │
│  │  - Broadcasts frames to all clients                │ │
│  └────────────────┬───────────────────────────────────┘ │
│                   │                                      │
└───────────────────┼──────────────────────────────────────┘
                    │ WebSocket (Binary)
                    ▼
┌─────────────────────────────────────────────────────────┐
│               Web Viewer Application                     │
│                  (ASP.NET Core)                          │
│  ┌────────────────────────────────────────────────────┐ │
│  │  WebSocket Client (JavaScript)                     │ │
│  │  - Connects to server                              │ │
│  │  - Authenticates with token                        │ │
│  │  - Receives and displays frames                    │ │
│  └────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────┘
```

### Authentication Flow

1. Client connects to WebSocket endpoint
2. Client sends authentication message with token
3. Server validates token
4. On success, server sends confirmation and starts streaming
5. On failure, server closes connection

### Data Flow

1. **Capture**: Screen is captured as a Bitmap at target FPS
2. **Encode**: Bitmap is encoded to JPEG with quality setting
3. **Broadcast**: JPEG bytes are sent to all authenticated clients via WebSocket
4. **Render**: Client receives bytes, creates image, and displays on canvas

## 🔒 Security Considerations

### Current Implementation (Development)

- **Authentication**: Token-based authentication for client connections
- **Transport**: HTTP/WS (unencrypted) - suitable for local networks only
- **Token Generation**: Cryptographically secure random tokens

### Production Recommendations

⚠️ **This implementation is for development/testing. For production use:**

1. **Enable HTTPS/WSS**:
   ```csharp
   // In WebSocketServerService, use secure WebSocket
   _httpListener.Prefixes.Add($"https://+:{Port}/screenshare/");
   ```

2. **SSL/TLS Certificates**:
   - Obtain valid SSL certificates from a Certificate Authority
   - For testing, you can create self-signed certificates

3. **Token Management**:
   - Store tokens securely (never hardcode)
   - Implement token expiration
   - Use refresh tokens for long sessions
   - Consider implementing rate limiting

4. **Network Security**:
   - Use a VPN for remote access
   - Configure firewall rules
   - Use strong passwords/tokens (minimum 32 bytes)
   - Limit access to trusted networks

5. **Access Control**:
   - Implement user authentication
   - Add IP whitelisting
   - Log all connection attempts
   - Monitor for suspicious activity

6. **Data Protection**:
   - Encrypt sensitive data at rest
   - Use secure communication channels
   - Implement screen content filtering (if needed)

## ⚙️ Configuration Options

### Server Configuration

**Port Settings**:
- Default: 8080
- Valid range: 1-65535
- Ensure the port is not blocked by firewall

**FPS Settings**:
- Default: 15 FPS
- Range: 1-60 FPS
- Higher FPS = smoother but more bandwidth

**Quality Settings** (in code):
- JPEG Quality: 60 (0-100)
- Located in `ScreenCaptureService.cs`

### Web Viewer Configuration

**Port Settings**:
- Default: 5000 (HTTP)
- Configure in `appsettings.json`

## 🛠️ Troubleshooting

### Server Won't Start

**Issue**: Port already in use
```
Solution: Change the port number or stop the application using that port
Command: netstat -ano | findstr :8080
```

**Issue**: Firewall blocking connections
```
Solution: Add firewall exception for the application
Windows: Settings > Windows Security > Firewall & network protection
```

### Clients Can't Connect

**Issue**: Wrong server URL
```
Solution: Verify the URL format: ws://IP:PORT/screenshare/
Example: ws://192.168.1.100:8080/screenshare/
```

**Issue**: Authentication failure
```
Solution: Ensure the token matches exactly (copy-paste recommended)
```

**Issue**: Network connectivity
```
Solution: Ensure both devices are on the same network or have internet connectivity
Test: ping [server-ip]
```

### Performance Issues

**Issue**: Low FPS or lag
```
Solutions:
1. Reduce target FPS in server settings
2. Lower JPEG quality in code (edit ScreenCaptureService.cs)
3. Ensure good network connection
4. Close unnecessary applications
```

**Issue**: High bandwidth usage
```
Solutions:
1. Reduce FPS (15 FPS is recommended for most uses)
2. Lower JPEG quality
3. Reduce screen resolution on host
```

## 📁 Project Structure

```
SecureScreenShare/
│
├── SecureScreenShare.sln          # Solution file
│
├── ScreenShareServer/             # Desktop server application
│   ├── Services/
│   │   ├── ScreenCaptureService.cs       # Screen capture logic
│   │   └── WebSocketServerService.cs     # WebSocket server
│   ├── MainWindow.xaml            # WPF UI markup
│   ├── MainWindow.xaml.cs         # UI code-behind
│   ├── App.xaml                   # Application definition
│   ├── App.xaml.cs                # Application startup
│   └── ScreenShareServer.csproj   # Project file
│
└── ScreenShareWebViewer/          # Web viewer application
    ├── Pages/
    │   ├── Index.cshtml           # Main viewer page
    │   └── Index.cshtml.cs        # Page model
    ├── Program.cs                 # Application entry point
    ├── appsettings.json           # Configuration
    └── ScreenShareWebViewer.csproj # Project file
```

## 🔧 Development

### Building for Release

```powershell
# Build in Release mode
dotnet build -c Release

# Publish self-contained server app (includes .NET runtime)
cd ScreenShareServer
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# Publish web viewer
cd ../ScreenShareWebViewer
dotnet publish -c Release -o ./publish
```

### Extending the Project

**Add HTTPS Support**:
1. Generate SSL certificate
2. Update `WebSocketServerService` to use HTTPS
3. Configure certificate in `HttpListener`

**Add Recording**:
1. Store frames to disk
2. Implement video encoding (e.g., FFmpeg integration)
3. Add recording controls to UI

**Add Multi-Monitor Support**:
1. Update `GetScreenBounds()` in `ScreenCaptureService`
2. Add monitor selection UI
3. Handle screen resolution changes

**Add Remote Control**:
1. Implement mouse/keyboard input from viewer
2. Add security confirmation dialogs
3. Send input events back to server

## 📝 License

This project is provided as-is for educational and development purposes. Use at your own risk.

## 🤝 Contributing

Feel free to fork, modify, and enhance this project. Some ideas for contributions:

- Add support for Linux/macOS screen capture
- Implement HTTPS/WSS support
- Add multi-monitor selection
- Implement frame compression improvements
- Add user management system
- Create mobile apps for viewing

## 📞 Support

For issues and questions:
1. Check the Troubleshooting section
2. Review the code comments
3. Examine the browser console for errors
4. Check Windows Event Viewer for server errors

## 🎓 Learning Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [WPF Documentation](https://docs.microsoft.com/dotnet/desktop/wpf)
- [WebSocket Protocol](https://datatracker.ietf.org/doc/html/rfc6455)
- [System.Drawing Documentation](https://docs.microsoft.com/dotnet/api/system.drawing)

---

**Built with ❤️ using .NET 8 and modern web technologies**
