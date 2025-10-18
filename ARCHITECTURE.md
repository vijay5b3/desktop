# Architecture Documentation

## System Overview

The Secure Screen Share solution consists of two main components that work together to provide real-time screen streaming capabilities:

1. **Screen Share Server** - Desktop application (WPF/Windows)
2. **Web Viewer** - Browser-based client (ASP.NET Core + JavaScript)

## Component Architecture

### 1. Screen Share Server (Desktop Application)

#### Technology Stack
- **Framework**: .NET 8 with WPF (Windows Presentation Foundation)
- **UI**: XAML-based modern interface
- **Networking**: HTTP Listener + WebSocket
- **Graphics**: System.Drawing for screen capture

#### Core Services

##### ScreenCaptureService
```
Responsibilities:
- Continuous screen capture at target FPS
- Screen bounds detection
- Bitmap to JPEG conversion
- Frame data event publishing

Key Methods:
- StartCaptureAsync(): Begins capture loop
- StopCapture(): Stops capture
- CaptureScreen(): Takes screenshot
- BitmapToJpeg(): Encodes to JPEG

Threading Model:
- Runs on background thread
- Uses async/await pattern
- CancellationToken for graceful shutdown
```

##### WebSocketServerService
```
Responsibilities:
- HTTP listener for WebSocket upgrades
- Client connection management
- Authentication handling
- Frame broadcasting to clients

Key Methods:
- StartAsync(): Starts HTTP listener
- StopAsync(): Stops server and disconnects clients
- AuthenticateClientAsync(): Validates client tokens
- BroadcastFrameAsync(): Sends frame to all clients

Threading Model:
- Async accept loop for connections
- Separate task per client
- Concurrent dictionary for thread-safe client storage
```

#### UI Architecture (MainWindow)
```
Components:
- Configuration Panel: Port, Token, FPS settings
- Connection Info: Server URL, instructions
- Client List: Real-time connected clients display
- Status Bar: FPS counter, frame count, activity log

Event Flow:
1. User clicks Start
2. Services initialized
3. UI updates with connection info
4. Timer updates statistics
5. Client connections reflected in UI
```

### 2. Web Viewer (Browser Application)

#### Technology Stack
- **Backend**: ASP.NET Core 8 with Razor Pages
- **Frontend**: Vanilla JavaScript + Canvas API
- **Styling**: Modern CSS3 with responsive design
- **Protocol**: WebSocket (binary + text messages)

#### Architecture Layers

##### Frontend (Browser)
```
Components:
1. Connection Manager
   - WebSocket connection handling
   - Authentication flow
   - Reconnection logic

2. Frame Renderer
   - Canvas-based image display
   - Binary data to image conversion
   - Automatic canvas resizing

3. Statistics Tracker
   - FPS calculation
   - Frame counter
   - Data usage tracking

4. UI Controller
   - Form validation
   - Button state management
   - Alert system
   - Fullscreen mode
```

##### Backend (ASP.NET Core)
```
Components:
1. Program.cs
   - Application configuration
   - Middleware pipeline
   - Routing setup

2. Razor Page (Index)
   - Serves the viewer HTML/CSS/JS
   - Minimal server-side logic

Design Pattern:
- SPA (Single Page Application) approach
- All logic in client-side JavaScript
- Server only serves static content
```

## Data Flow

### Complete Request/Response Flow

```
┌─────────────┐                                    ┌──────────────┐
│   Browser   │                                    │    Server    │
│  (Viewer)   │                                    │  (Desktop)   │
└──────┬──────┘                                    └──────┬───────┘
       │                                                  │
       │  1. HTTP GET /                                   │
       │ ────────────────────────────────────────────────>│
       │                                                  │
       │  2. HTML/CSS/JS (Viewer Page)                    │
       │ <────────────────────────────────────────────────│
       │                                                  │
       │  3. WebSocket Connection Request                 │
       │     ws://server:port/screenshare/                │
       │ ────────────────────────────────────────────────>│
       │                                                  │
       │  4. WebSocket Handshake (101 Switching)          │
       │ <────────────────────────────────────────────────│
       │                                                  │
       │  5. Auth Message (JSON): { token: "..." }        │
       │ ────────────────────────────────────────────────>│
       │                                                  │
       │                            ┌──────────────────┐  │
       │                            │ Validate Token   │  │
       │                            └──────────────────┘  │
       │                                                  │
       │  6. Auth Response: { status: "authenticated" }   │
       │ <────────────────────────────────────────────────│
       │                                                  │
       │                            ┌──────────────────┐  │
       │                            │ Add to client    │  │
       │                            │ list             │  │
       │                            └──────────────────┘  │
       │                                                  │
       │                            ┌──────────────────┐  │
       │                            │ Capture screen   │  │
       │                            │ at target FPS    │  │
       │                            └────────┬─────────┘  │
       │                                     │            │
       │  7. Binary Frame Data (JPEG bytes)  │            │
       │ <───────────────────────────────────┴────────────│
       │ <────────────────────────────────────────────────│
       │ <────────────────────────────────────────────────│
       │     (Continuous stream...)                       │
       │                                                  │
       │  8. Disconnect                                   │
       │ ────────────────────────────────────────────────>│
       │                                                  │
       │                            ┌──────────────────┐  │
       │                            │ Remove from      │  │
       │                            │ client list      │  │
       │                            └──────────────────┘  │
       │                                                  │
```

### Frame Capture and Distribution

```
[Screen Capture Thread]
    │
    ├─> Capture Screen (GDI+)
    │   └─> Copy to Bitmap
    │
    ├─> Encode to JPEG
    │   └─> Quality: 60
    │
    ├─> Fire FrameCaptured Event
    │
    └─> Delay until next frame time
         └─> (1000ms / target_fps)

[Event Handler]
    │
    └─> BroadcastFrameAsync()
         │
         ├─> For each connected client:
         │   │
         │   ├─> Check WebSocket state
         │   ├─> Send binary frame
         │   └─> Handle errors
         │
         └─> Remove disconnected clients
```

### Client-Side Frame Processing

```
[WebSocket onmessage]
    │
    ├─> Check message type
    │   │
    │   ├─> Text: Authentication response
    │   │   └─> Update connection state
    │   │
    │   └─> Binary: Frame data
    │       │
    │       ├─> Convert ArrayBuffer to Blob
    │       ├─> Create Object URL
    │       ├─> Load as Image
    │       │   │
    │       │   └─> img.onload
    │       │       │
    │       │       ├─> Resize canvas
    │       │       ├─> Draw image
    │       │       └─> Revoke Object URL
    │       │
    │       └─> Update statistics
```

## Security Architecture

### Authentication Flow

```
1. Server generates cryptographic token
   - 32 bytes random data
   - Base64 encoded
   - Displayed in UI

2. Client obtains token
   - Out-of-band communication
   - User enters manually

3. Connection established
   - WebSocket handshake
   - No auth yet

4. Client sends auth message
   - JSON: { token: "..." }
   - First message only

5. Server validates
   - Compare with configured token
   - Exact match required

6. Result
   - Success: Client added, streaming starts
   - Failure: Connection closed
```

### Security Layers

```
Layer 1: Network
- Currently: HTTP/WS (unencrypted)
- Recommended: HTTPS/WSS with SSL/TLS

Layer 2: Authentication
- Token-based access control
- Single shared secret
- Future: Per-user tokens, JWT

Layer 3: Authorization
- Binary: Authenticated or not
- Future: Role-based permissions

Layer 4: Transport
- Binary WebSocket for efficiency
- Future: Encryption layer

Layer 5: Application
- Input validation
- Error handling
- Connection limits
```

## Performance Considerations

### Optimization Strategies

#### 1. Screen Capture
```
Current:
- Captures entire screen
- Fixed quality JPEG encoding
- GDI+ for Windows

Optimizations:
- Capture only changed regions (delta frames)
- Adaptive quality based on content
- Hardware acceleration (if available)
- Multiple encoding profiles
```

#### 2. Network Transmission
```
Current:
- Full frame every capture
- No compression beyond JPEG

Optimizations:
- Frame differencing
- Additional compression (gzip/brotli)
- Adaptive quality based on bandwidth
- Frame dropping when congested
```

#### 3. Client Rendering
```
Current:
- Canvas-based rendering
- Full frame replacement

Optimizations:
- WebGL rendering
- Partial updates
- Hardware acceleration
- Frame buffering
```

### Resource Management

#### Memory
```
Server:
- One bitmap per capture (~6-8 MB for 1920x1080)
- Reused between frames
- JPEG buffer (~100-500 KB per frame)
- Client connection objects (~1 KB each)

Client:
- Canvas buffer (screen size dependent)
- Image objects (temporary)
- WebSocket buffers (~1 MB default)
```

#### CPU
```
Server:
- Screen capture: ~5-15% per core (depends on resolution)
- JPEG encoding: ~10-20% per core
- WebSocket handling: ~1-5% per client

Client:
- Canvas rendering: ~5-10% per core
- Image decoding: ~5-15% per core
- WebSocket: ~1-5%
```

#### Network
```
Bandwidth (1920x1080):
- 15 FPS, Quality 60: ~2-5 Mbps
- 30 FPS, Quality 60: ~4-10 Mbps
- Per client: Full bandwidth

Formula:
Bandwidth = FPS × Average_Frame_Size × Client_Count
```

## Extensibility Points

### Adding Features

#### 1. Recording
```
Location: ScreenCaptureService.FrameCaptured event
Action: Subscribe and write frames to video file
Requirements: FFmpeg wrapper or video encoding library
```

#### 2. Multi-Monitor
```
Location: ScreenCaptureService.GetScreenBounds()
Action: Detect and allow selection of monitors
UI: Add dropdown for monitor selection
```

#### 3. Remote Control
```
Server: Add input injection service
Client: Capture mouse/keyboard events
Protocol: Add control message type
Security: Require explicit permission
```

#### 4. User Management
```
Server: Add user database
Auth: Replace token with username/password
Protocol: Update auth message format
UI: Add user management interface
```

## Testing Strategy

### Unit Tests
```
ScreenCaptureService:
- Test capture initialization
- Test FPS timing
- Test error handling

WebSocketServerService:
- Test authentication logic
- Test client management
- Test broadcast logic
- Test error scenarios
```

### Integration Tests
```
End-to-End:
- Start server
- Connect client
- Verify frame reception
- Test disconnection
- Test multiple clients
```

### Performance Tests
```
Load Testing:
- Multiple simultaneous clients
- Different FPS settings
- Different quality settings
- Network latency simulation
```

## Deployment Architecture

### Development
```
Server: localhost:8080
Viewer: localhost:5000
Network: Same machine
```

### Local Network
```
Server: 192.168.x.x:8080
Viewer: Any device on LAN
Network: Private network
Firewall: Configure for port 8080
```

### Internet (Production)
```
Server: Public IP or domain
SSL: Required (HTTPS/WSS)
Firewall: Configured for public access
Load Balancer: For multiple instances
CDN: For web viewer static files
```

## Monitoring and Diagnostics

### Server Metrics
```
- Capture FPS (actual vs target)
- Frames sent per second
- Connected clients count
- Network throughput
- CPU usage
- Memory usage
```

### Client Metrics
```
- Received FPS
- Frame latency
- Data received
- Connection stability
- Rendering performance
```

### Logging
```
Server:
- Console output for events
- Connection attempts
- Authentication results
- Errors and exceptions

Client:
- Browser console
- Connection status
- Frame statistics
- Errors and warnings
```

---

This architecture is designed to be modular, extensible, and maintainable while providing efficient real-time screen sharing capabilities.
