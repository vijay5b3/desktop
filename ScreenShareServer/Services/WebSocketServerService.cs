using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScreenShareServer.Services
{
    /// <summary>
    /// WebSocket server that handles client connections and streams screen data.
    /// Supports authentication, connection management, and secure communication.
    /// </summary>
    public class WebSocketServerService
    {
        private readonly HttpListener _httpListener;
        private readonly ConcurrentDictionary<string, ConnectedClient> _clients;
        private readonly string _authToken;
        private bool _isRunning;
        private CancellationTokenSource? _cancellationTokenSource;

        public int Port { get; }
        public int ConnectedClientsCount => _clients.Count;
        public IEnumerable<ClientInfo> ConnectedClients => _clients.Values.Select(c => c.Info);

        /// <summary>
        /// Event fired when the list of connected clients changes.
        /// </summary>
        public event EventHandler? ClientsChanged;

        public WebSocketServerService(int port, string authToken)
        {
            Port = port;
            _authToken = authToken;
            _httpListener = new HttpListener();
            _clients = new ConcurrentDictionary<string, ConnectedClient>();
        }

        /// <summary>
        /// Starts the WebSocket server and begins accepting client connections.
        /// </summary>
        public async Task StartAsync()
        {
            if (_isRunning)
                return;

            _isRunning = true;
            _cancellationTokenSource = new CancellationTokenSource();

            try
            {
                // Configure HTTP listener for WebSocket connections
                // Using localhost to avoid requiring administrator privileges
                _httpListener.Prefixes.Add($"http://localhost:{Port}/screenshare/");
                _httpListener.Start();

                Console.WriteLine($"WebSocket server started on port {Port}");

                // Accept client connections in background
                _ = Task.Run(() => AcceptClientsAsync(_cancellationTokenSource.Token));
            }
            catch (HttpListenerException ex)
            {
                _isRunning = false;
                throw new Exception($"Failed to start server on port {Port}. Error: {ex.Message}. " +
                    $"Make sure the port is not in use and you have necessary permissions.", ex);
            }
        }

        /// <summary>
        /// Stops the WebSocket server and disconnects all clients.
        /// </summary>
        public async Task StopAsync()
        {
            if (!_isRunning)
                return;

            _isRunning = false;
            _cancellationTokenSource?.Cancel();

            // Disconnect all clients
            foreach (var client in _clients.Values)
            {
                await DisconnectClientAsync(client);
            }

            _clients.Clear();
            _httpListener.Stop();
            _httpListener.Close();

            Console.WriteLine("WebSocket server stopped");
        }

        /// <summary>
        /// Accepts incoming WebSocket connection requests.
        /// </summary>
        private async Task AcceptClientsAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && _isRunning)
            {
                try
                {
                    var context = await _httpListener.GetContextAsync();
                    
                    if (context.Request.IsWebSocketRequest)
                    {
                        _ = Task.Run(() => HandleClientConnectionAsync(context), cancellationToken);
                    }
                    else
                    {
                        context.Response.StatusCode = 400;
                        context.Response.Close();
                    }
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    Console.WriteLine($"Error accepting client: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Handles a new WebSocket client connection, including authentication.
        /// </summary>
        private async Task HandleClientConnectionAsync(HttpListenerContext context)
        {
            WebSocketContext? wsContext = null;
            
            try
            {
                wsContext = await context.AcceptWebSocketAsync(null);
                var webSocket = wsContext.WebSocket;
                var clientId = Guid.NewGuid().ToString();

                Console.WriteLine($"Client {clientId} attempting to connect...");

                // Authenticate the client
                var isAuthenticated = await AuthenticateClientAsync(webSocket);
                
                if (!isAuthenticated)
                {
                    Console.WriteLine($"Client {clientId} authentication failed");
                    await webSocket.CloseAsync(WebSocketCloseStatus.PolicyViolation, 
                        "Authentication failed", CancellationToken.None);
                    return;
                }

                // Add authenticated client
                var client = new ConnectedClient
                {
                    Id = clientId,
                    WebSocket = webSocket,
                    Info = new ClientInfo
                    {
                        Id = clientId,
                        ConnectedAt = DateTime.UtcNow,
                        IPAddress = context.Request.RemoteEndPoint?.Address.ToString() ?? "Unknown"
                    }
                };

                _clients.TryAdd(clientId, client);
                ClientsChanged?.Invoke(this, EventArgs.Empty);

                Console.WriteLine($"Client {clientId} authenticated and connected from {client.Info.IPAddress}");

                // Keep connection alive and handle messages
                await HandleClientMessagesAsync(client);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling client connection: {ex.Message}");
            }
            // Note: Don't dispose WebSocket here - it's managed by HandleClientMessagesAsync
            // and will be cleaned up when the client disconnects
        }

        /// <summary>
        /// Authenticates a client by verifying the auth token.
        /// </summary>
        private async Task<bool> AuthenticateClientAsync(WebSocket webSocket)
        {
            try
            {
                var buffer = new byte[1024];
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), 
                    CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    var authMessage = JsonConvert.DeserializeObject<AuthMessage>(message);

                    if (authMessage?.Token == _authToken)
                    {
                        // Send authentication success
                        var response = JsonConvert.SerializeObject(new { status = "authenticated" });
                        var responseBytes = Encoding.UTF8.GetBytes(response);
                        await webSocket.SendAsync(new ArraySegment<byte>(responseBytes),
                            WebSocketMessageType.Text, true, CancellationToken.None);
                        return true;
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Handles incoming messages from a connected client.
        /// </summary>
        private async Task HandleClientMessagesAsync(ConnectedClient client)
        {
            var buffer = new byte[1024];

            try
            {
                while (client.WebSocket.State == WebSocketState.Open)
                {
                    var result = await client.WebSocket.ReceiveAsync(
                        new ArraySegment<byte>(buffer), CancellationToken.None);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving from client {client.Id}: {ex.Message}");
            }
            finally
            {
                // Remove client
                _clients.TryRemove(client.Id, out _);
                ClientsChanged?.Invoke(this, EventArgs.Empty);
                await DisconnectClientAsync(client);
                Console.WriteLine($"Client {client.Id} disconnected");
            }
        }

        /// <summary>
        /// Broadcasts a screen frame to all connected clients.
        /// </summary>
        public async Task BroadcastFrameAsync(byte[] frameData)
        {
            if (!_isRunning || _clients.IsEmpty)
                return;

            var disconnectedClients = new List<string>();

            // Send frame to all connected clients
            foreach (var client in _clients.Values)
            {
                try
                {
                    if (client.WebSocket.State == WebSocketState.Open)
                    {
                        await client.WebSocket.SendAsync(
                            new ArraySegment<byte>(frameData),
                            WebSocketMessageType.Binary,
                            true,
                            CancellationToken.None);
                    }
                    else
                    {
                        disconnectedClients.Add(client.Id);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending to client {client.Id}: {ex.Message}");
                    disconnectedClients.Add(client.Id);
                }
            }

            // Clean up disconnected clients
            foreach (var clientId in disconnectedClients)
            {
                if (_clients.TryRemove(clientId, out var client))
                {
                    await DisconnectClientAsync(client);
                }
            }

            if (disconnectedClients.Any())
            {
                ClientsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Disconnects a specific client.
        /// </summary>
        private async Task DisconnectClientAsync(ConnectedClient client)
        {
            try
            {
                if (client.WebSocket.State == WebSocketState.Open)
                {
                    await client.WebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Server closing",
                        CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing client {client.Id}: {ex.Message}");
            }
        }

        private class ConnectedClient
        {
            public string Id { get; set; } = string.Empty;
            public WebSocket WebSocket { get; set; } = null!;
            public ClientInfo Info { get; set; } = null!;
        }

        private class AuthMessage
        {
            public string? Token { get; set; }
        }
    }

    /// <summary>
    /// Information about a connected client.
    /// </summary>
    public class ClientInfo
    {
        public string Id { get; set; } = string.Empty;
        public DateTime ConnectedAt { get; set; }
        public string IPAddress { get; set; } = string.Empty;
    }
}
