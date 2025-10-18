# System Diagrams and Visualizations

Visual representations of the Secure Screen Share system architecture and flows.

## High-Level System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                        HOST COMPUTER                             │
│                                                                  │
│  ┌────────────────────────────────────────────────────────────┐ │
│  │         Screen Share Server (Desktop App)                  │ │
│  │                                                            │ │
│  │  ┌─────────────────────────────────────────────────────┐  │ │
│  │  │  WPF User Interface                                 │  │ │
│  │  │  • Start/Stop Controls                              │  │ │
│  │  │  • Configuration (Port, Token, FPS)                 │  │ │
│  │  │  • Client List                                      │  │ │
│  │  │  • Statistics Display                               │  │ │
│  │  └─────────────────┬───────────────────────────────────┘  │ │
│  │                    │                                       │ │
│  │  ┌─────────────────▼───────────────────────────────────┐  │ │
│  │  │  ScreenCaptureService                               │  │ │
│  │  │  • Captures screen at target FPS                    │  │ │
│  │  │  • Converts to JPEG                                 │  │ │
│  │  │  • Fires FrameCaptured events                       │  │ │
│  │  └─────────────────┬───────────────────────────────────┘  │ │
│  │                    │ Frame Data                            │ │
│  │                    ▼                                       │ │
│  │  ┌──────────────────────────────────────────────────────┐ │ │
│  │  │  WebSocketServerService                              │ │ │
│  │  │  • Manages connections                               │ │ │
│  │  │  • Authenticates clients                             │ │ │
│  │  │  • Broadcasts frames                                 │ │ │
│  │  └──────────────────┬───────────────────────────────────┘ │ │
│  │                     │                                      │ │
│  └─────────────────────┼──────────────────────────────────────┘ │
│                        │ Port 8080 (WebSocket)                  │
└────────────────────────┼────────────────────────────────────────┘
                         │
                         │ Internet / Local Network
                         │
    ┌────────────────────┼─────────────────────────────────────┐
    │                    ▼                                      │
    │  ┌─────────────────────────────────────────────────────┐ │
    │  │  Web Viewer (ASP.NET Core)                          │ │
    │  │  Port 5000 (HTTP)                                   │ │
    │  │                                                     │ │
    │  │  ┌───────────────────────────────────────────────┐ │ │
    │  │  │  Browser (HTML + JavaScript)                  │ │ │
    │  │  │                                               │ │ │
    │  │  │  ┌─────────────────────────────────────────┐ │ │ │
    │  │  │  │  Connection UI                          │ │ │ │
    │  │  │  │  • Server URL input                     │ │ │ │
    │  │  │  │  • Token input                          │ │ │ │
    │  │  │  │  • Connect/Disconnect buttons           │ │ │ │
    │  │  │  └─────────────────────────────────────────┘ │ │ │
    │  │  │                                               │ │ │
    │  │  │  ┌─────────────────────────────────────────┐ │ │ │
    │  │  │  │  WebSocket Client                       │ │ │ │
    │  │  │  │  • Connects to server                   │ │ │ │
    │  │  │  │  • Sends authentication                 │ │ │ │
    │  │  │  │  • Receives frame data                  │ │ │ │
    │  │  │  └──────────────┬──────────────────────────┘ │ │ │
    │  │  │                 │ Binary Frame Data           │ │ │
    │  │  │                 ▼                             │ │ │
    │  │  │  ┌─────────────────────────────────────────┐ │ │ │
    │  │  │  │  Canvas Renderer                        │ │ │ │
    │  │  │  │  • Converts bytes to image              │ │ │ │
    │  │  │  │  • Displays on canvas                   │ │ │ │
    │  │  │  │  • Updates statistics                   │ │ │ │
    │  │  │  └─────────────────────────────────────────┘ │ │ │
    │  │  │                                               │ │ │
    │  │  └───────────────────────────────────────────────┘ │ │
    │  │                                                     │ │
    │  └─────────────────────────────────────────────────────┘ │
    │                                                           │
    │                    CLIENT DEVICE                          │
    │              (Desktop, Tablet, or Mobile)                 │
    └───────────────────────────────────────────────────────────┘
```

## Authentication Flow

```
┌─────────┐                                               ┌─────────┐
│ Client  │                                               │ Server  │
└────┬────┘                                               └────┬────┘
     │                                                         │
     │  1. WebSocket Connection Request                       │
     │  ws://server:8080/screenshare/                         │
     ├────────────────────────────────────────────────────────>│
     │                                                         │
     │  2. WebSocket Handshake Response (101 Switching)       │
     │<────────────────────────────────────────────────────────┤
     │                                                         │
     │  Connection established but NOT authenticated          │
     │                                                         │
     │  3. Send Authentication Message (JSON)                 │
     │  { "token": "base64_encoded_secret" }                  │
     ├────────────────────────────────────────────────────────>│
     │                                                         │
     │                              ┌─────────────────────┐   │
     │                              │ Validate Token      │   │
     │                              │ • Compare exact     │   │
     │                              │ • Case sensitive    │   │
     │                              └─────────┬───────────┘   │
     │                                        │               │
     │                                   Valid? ◄─────┐       │
     │                                        │       │       │
     │                            ┌───────────▼─┐  ┌─▼─────────────┐
     │                            │   YES      │  │      NO       │
     │                            └─────┬──────┘  └─┬─────────────┘
     │                                  │           │             │
     │  4a. Success Response            │           │  4b. Close  │
     │  { "status": "authenticated" }   │           │  Connection │
     │<─────────────────────────────────┤           │             │
     │                                  │           ├────────────>│
     │                                  │           │   Reject    │
     │  ┌──────────────────────────┐   │           │             │
     │  │ Add to client list       │◄──┘           │             X
     │  │ Start streaming frames   │               │
     │  └──────────────────────────┘               │
     │                                              │
     │  5. Binary Frame Stream (continuous)        │
     │  [JPEG bytes] [JPEG bytes] [JPEG bytes]...  │
     │<─────────────────────────────────────────────┤
     │<─────────────────────────────────────────────┤
     │<─────────────────────────────────────────────┤
     │                                              │
     │  User views screen in real-time              │
     │                                              │
```

## Data Flow - Frame Capture to Display

```
SERVER SIDE                                          CLIENT SIDE
────────────                                         ───────────

┌──────────────────┐
│  Physical Screen │
└────────┬─────────┘
         │
         │ GDI+ API
         ▼
┌───────────────────────────────┐
│  Screen Capture               │
│  • GetScreenBounds()          │
│  • CopyFromScreen()           │
│  • Create Bitmap              │
└───────────┬───────────────────┘
            │ Raw Bitmap
            │ (~6-8 MB for 1080p)
            ▼
┌───────────────────────────────┐
│  JPEG Encoding                │
│  • Quality: 60                │
│  • System.Drawing.Imaging     │
│  • EncoderParameters          │
└───────────┬───────────────────┘
            │ JPEG bytes
            │ (~100-500 KB)
            ▼
┌───────────────────────────────┐
│  FrameCaptured Event          │
│  • Fire to subscribers        │
│  • Pass byte array            │
└───────────┬───────────────────┘
            │
            ▼
┌───────────────────────────────┐
│  WebSocket Broadcast          │
│  • For each client:           │
│  •   Check connection state   │      WebSocket (Binary)
│  •   SendAsync(bytes)         │ ─────────────────────────┐
└───────────────────────────────┘                          │
                                                            │
                                                            │
                                                            ▼
                                           ┌─────────────────────────────┐
                                           │  WebSocket.onmessage        │
                                           │  • Receive ArrayBuffer      │
                                           └────────────┬────────────────┘
                                                        │ JPEG bytes
                                                        ▼
                                           ┌─────────────────────────────┐
                                           │  Blob Creation              │
                                           │  • ArrayBuffer → Blob       │
                                           │  • type: 'image/jpeg'       │
                                           └────────────┬────────────────┘
                                                        │
                                                        ▼
                                           ┌─────────────────────────────┐
                                           │  Image Loading              │
                                           │  • Create object URL        │
                                           │  • Load as <img>            │
                                           └────────────┬────────────────┘
                                                        │ img.onload
                                                        ▼
                                           ┌─────────────────────────────┐
                                           │  Canvas Rendering           │
                                           │  • Resize canvas            │
                                           │  • ctx.drawImage()          │
                                           │  • Update display           │
                                           └────────────┬────────────────┘
                                                        │
                                                        ▼
                                           ┌─────────────────────────────┐
                                           │  User Sees Frame            │
                                           │  • Visual update            │
                                           │  • Statistics update        │
                                           └─────────────────────────────┘

                                           ⟲ Repeat at target FPS
```

## Service Interaction Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                          MainWindow (UI)                         │
│                                                                  │
│  User Actions:                        Display Updates:           │
│  • Start Server ──────┐              • Connection Info           │
│  • Stop Server        │              • Client List               │
│  • Generate Token     │              • FPS Counter               │
│  • Configure Settings │              • Frame Counter             │
└───────────────────────┼──────────────────────────────────────────┘
                        │
        ┌───────────────┴────────────────┐
        │                                │
        ▼                                ▼
┌──────────────────────┐      ┌────────────────────────┐
│ ScreenCaptureService │      │ WebSocketServerService │
│                      │      │                        │
│ • StartCaptureAsync()│      │ • StartAsync()         │
│ • StopCapture()      │      │ • StopAsync()          │
│ • CaptureScreen()    │      │ • AuthenticateClient() │
│                      │      │ • BroadcastFrame()     │
└──────────┬───────────┘      └────────┬───────────────┘
           │                           │
           │ FrameCaptured Event       │
           └──────────────┬────────────┘
                          │
                          ▼
                   Frame Distribution
                          │
         ┌────────────────┼────────────────┐
         │                │                │
         ▼                ▼                ▼
    ┌─────────┐      ┌─────────┐     ┌─────────┐
    │ Client 1│      │ Client 2│     │ Client N│
    └─────────┘      └─────────┘     └─────────┘
```

## Multi-Client Broadcasting

```
Server captures screen once per frame:

   Screen Capture (15 FPS)
          │
          │ Every 66ms
          ▼
   ┌──────────────┐
   │ Single Frame │  ← One capture
   │  (JPEG bytes)│
   └──────┬───────┘
          │
          │ Broadcast to all
          │
    ┌─────┴─────┬─────────┬──────────┐
    │           │         │          │
    ▼           ▼         ▼          ▼
┌────────┐ ┌────────┐ ┌────────┐ ┌────────┐
│Client 1│ │Client 2│ │Client 3│ │Client N│
└────────┘ └────────┘ └────────┘ └────────┘

All clients receive:
• Same frame data
• At the same time
• Same quality

Bandwidth = Frame_Size × FPS × Client_Count
Example: 300KB × 15 × 5 = 22.5 MB/s
```

## Connection State Machine

```
CLIENT STATES:

┌─────────────┐
│ Disconnected│◄─────────────────────┐
└──────┬──────┘                      │
       │ Connect()                   │
       ▼                             │
┌─────────────┐                      │
│ Connecting  │                      │
└──────┬──────┘                      │
       │ WebSocket opened            │
       ▼                             │
┌──────────────┐                     │
│Authenticating│                     │
└──────┬───────┘                     │
       │                             │
   ┌───┴────┐                        │
   │ Valid? │                        │
   └───┬────┘                        │
       │                             │
    ┌──┴──┐                          │
  YES│  │NO                          │
    │    └───────────────────────────┘
    ▼
┌─────────────┐
│ Authenticated│
└──────┬──────┘
       │ Receive frames
       ▼
┌─────────────┐
│  Streaming  │◄───┐ Continuous
└──────┬──────┘    │ frame reception
       │           │
       └───────────┘
       │
       │ Error or Disconnect
       ▼
┌─────────────┐
│Disconnected │
└─────────────┘
```

## Performance Optimization Points

```
┌─────────────────────────────────────────────────────────────┐
│                  OPTIMIZATION LAYERS                         │
└─────────────────────────────────────────────────────────────┘

Layer 1: CAPTURE OPTIMIZATION
┌──────────────────────────────────────┐
│ • Capture only changed regions       │
│ • Use hardware acceleration          │
│ • Adjust capture region              │
│ • Reduce resolution if needed        │
└──────────────────────────────────────┘
           ▼
Layer 2: ENCODING OPTIMIZATION
┌──────────────────────────────────────┐
│ • Adaptive JPEG quality              │
│ • Frame skipping under load          │
│ • Parallel encoding (multi-thread)   │
│ • Use modern codecs (H.264/H.265)    │
└──────────────────────────────────────┘
           ▼
Layer 3: TRANSPORT OPTIMIZATION
┌──────────────────────────────────────┐
│ • Delta frames (send changes only)   │
│ • Compression (gzip/brotli)          │
│ • Adaptive bitrate                   │
│ • Connection pooling                 │
└──────────────────────────────────────┘
           ▼
Layer 4: CLIENT OPTIMIZATION
┌──────────────────────────────────────┐
│ • Hardware-accelerated rendering     │
│ • Frame buffering                    │
│ • Adaptive quality requests          │
│ • WebGL rendering                    │
└──────────────────────────────────────┘
```

## Security Layers

```
┌─────────────────────────────────────────────────────────────┐
│                     SECURITY ARCHITECTURE                    │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│ Layer 7: Application Security                               │
│ • Input validation                                           │
│ • Output encoding                                            │
│ • Error handling                                             │
│ • Logging and monitoring                                     │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│ Layer 6: Session Management                                 │
│ • Token expiration                                           │
│ • Session tracking                                           │
│ • Activity monitoring                                        │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│ Layer 5: Authentication & Authorization                     │
│ • Token-based auth (current)                                 │
│ • Multi-factor auth (future)                                 │
│ • Role-based access (future)                                 │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│ Layer 4: Transport Security                                 │
│ • TLS/SSL encryption (recommended)                           │
│ • Certificate validation                                     │
│ • Secure WebSocket (WSS)                                     │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│ Layer 3: Network Security                                   │
│ • Firewall rules                                             │
│ • Port configuration                                         │
│ • IP whitelisting (optional)                                 │
│ • VPN tunneling (recommended)                                │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│ Layer 2: Rate Limiting & DDoS Protection                    │
│ • Connection limits                                          │
│ • Request throttling                                         │
│ • Failed attempt tracking                                    │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│ Layer 1: Physical Security                                  │
│ • Server physical access                                     │
│ • Client device security                                     │
│ • Network infrastructure                                     │
└─────────────────────────────────────────────────────────────┘
```

## Deployment Topology

### Development Setup
```
┌────────────────────────────────────┐
│        Same Computer               │
│                                    │
│  ┌──────────┐    ┌──────────┐     │
│  │  Server  │    │  Viewer  │     │
│  │  :8080   │◄──►│  :5000   │     │
│  └──────────┘    └──────────┘     │
│        │              │            │
│        └──────┬───────┘            │
│           localhost                │
└────────────────────────────────────┘
```

### Local Network Setup
```
┌─────────────────────┐         ┌──────────────────────┐
│  Server Computer    │         │   Viewer Devices     │
│  192.168.1.100      │         │                      │
│                     │         │  ┌────────────────┐  │
│  ┌──────────────┐   │         │  │   Desktop      │  │
│  │   Server     │   │ ◄──────►│  │  Browser       │  │
│  │   :8080      │   │         │  └────────────────┘  │
│  └──────────────┘   │         │                      │
│                     │         │  ┌────────────────┐  │
│                     │         │  │   Laptop       │  │
│                     │ ◄──────►│  │  Browser       │  │
│                     │         │  └────────────────┘  │
│                     │         │                      │
└─────────────────────┘         │  ┌────────────────┐  │
                                │  │   Tablet       │  │
                                │  │  Browser       │  │
                                │  └────────────────┘  │
                                └──────────────────────┘
          Private Network (192.168.x.x)
```

### Production Setup (Recommended)
```
                   Internet
                      │
                      ▼
              ┌───────────────┐
              │  Firewall     │
              │  (Port 443)   │
              └───────┬───────┘
                      │
                      ▼
              ┌───────────────┐
              │ Load Balancer │
              │  SSL/TLS      │
              └───────┬───────┘
                      │
        ┌─────────────┼─────────────┐
        │             │             │
        ▼             ▼             ▼
  ┌──────────┐  ┌──────────┐  ┌──────────┐
  │ Server 1 │  │ Server 2 │  │ Server N │
  │  WSS     │  │  WSS     │  │  WSS     │
  └──────────┘  └──────────┘  └──────────┘
        │
        ▼
  ┌──────────────┐
  │   Logging    │
  │   Analytics  │
  │   Monitoring │
  └──────────────┘
```

---

These diagrams provide visual understanding of the system architecture, 
data flows, and deployment options. Refer to ARCHITECTURE.md for 
detailed technical explanations of each component.
