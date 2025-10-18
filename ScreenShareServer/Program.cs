using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using ScreenShareServer.Services;

namespace ScreenShareServer
{
    class Program
    {
        [STAThread]
        static async Task Main(string[] args)
        {
            // Always run console mode for now (WPF has rendering issues)
            await RunConsoleMode();
        }

        static async Task RunConsoleMode()
        {
            Console.WriteLine("╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     SECURE SCREEN SHARE SERVER - CONSOLE MODE             ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Configuration
            int port = 8080;
            int fps = 15;
            
            // Generate token
            var tokenBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            string token = Convert.ToBase64String(tokenBytes);

            Console.WriteLine("SERVER CONFIGURATION:");
            Console.WriteLine($"  Port: {port}");
            Console.WriteLine($"  FPS:  {fps}");
            Console.WriteLine($"  Auth Token: {token}");
            Console.WriteLine();
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine();

            // Initialize services
            var captureService = new ScreenCaptureService(fps, quality: 60);
            var webSocketServer = new WebSocketServerService(port, token);

            int frameCount = 0;
            captureService.FrameCaptured += async (sender, e) =>
            {
                await webSocketServer.BroadcastFrameAsync(e.FrameData);
                frameCount++;
                if (frameCount % 30 == 0) // Update every 2 seconds at 15 fps
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Frames sent: {frameCount} | Clients: {webSocketServer.ConnectedClientsCount}");
                }
            };

            webSocketServer.ClientsChanged += (sender, e) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Clients connected: {webSocketServer.ConnectedClientsCount}");
            };

            try
            {
                Console.WriteLine("Starting WebSocket server...");
                await webSocketServer.StartAsync();
                Console.WriteLine("✓ WebSocket server started!");

                Console.WriteLine("Starting screen capture...");
                await captureService.StartCaptureAsync();
                Console.WriteLine("✓ Screen capture started!");

                Console.WriteLine();
                Console.WriteLine("═══════════════════════════════════════════════════════════");
                Console.WriteLine("SERVER IS RUNNING!");
                Console.WriteLine("═══════════════════════════════════════════════════════════");
                Console.WriteLine();
                Console.WriteLine("WEB VIEWER URL: http://localhost:5000");
                Console.WriteLine($"AUTH TOKEN: {token}");
                Console.WriteLine();
                Console.WriteLine("Press CTRL+C to stop the server...");
                Console.WriteLine();

                // Wait indefinitely
                await Task.Delay(-1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}
