using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using ScreenShareServer.Services;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace ScreenShareServer
{
    /// <summary>
    /// Main window of the Screen Share Server application.
    /// Manages UI interactions and coordinates screen capture and streaming services.
    /// </summary>
    public partial class MainWindow : Window
    {
        private ScreenCaptureService? _captureService;
        private WebSocketServerService? _webSocketServer;
        private bool _isRunning;
        private int _frameCounter;
        private DateTime _lastFpsUpdate;
        private int _fpsCounter;
        private DispatcherTimer? _uiUpdateTimer;

        public ObservableCollection<ClientViewModel> ConnectedClients { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            ConnectedClients = new ObservableCollection<ClientViewModel>();
            ClientsListView.ItemsSource = ConnectedClients;
            
            // Generate initial token
            GenerateNewToken();
            
            // Setup UI update timer
            _uiUpdateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _uiUpdateTimer.Tick += UiUpdateTimer_Tick;
            
            _lastFpsUpdate = DateTime.UtcNow;
        }

        /// <summary>
        /// Handles the Start Server button click.
        /// Initializes and starts screen capture and WebSocket services.
        /// </summary>
        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
                return;

            try
            {
                // Validate inputs
                if (!int.TryParse(PortTextBox.Text, out int port) || port < 1 || port > 65535)
                {
                    MessageBox.Show("Please enter a valid port number (1-65535)", "Invalid Port", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(TokenTextBox.Text))
                {
                    MessageBox.Show("Please generate or enter an auth token", "Missing Token", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(FpsTextBox.Text, out int fps) || fps < 1 || fps > 60)
                {
                    MessageBox.Show("Please enter a valid FPS (1-60)", "Invalid FPS", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Disable configuration controls
                PortTextBox.IsEnabled = false;
                TokenTextBox.IsEnabled = false;
                FpsTextBox.IsEnabled = false;
                GenerateTokenButton.IsEnabled = false;
                StartButton.IsEnabled = false;

                // Initialize services
                _captureService = new ScreenCaptureService(fps, quality: 60);
                _webSocketServer = new WebSocketServerService(port, TokenTextBox.Text);

                // Subscribe to events
                _captureService.FrameCaptured += OnFrameCaptured;
                _webSocketServer.ClientsChanged += OnClientsChanged;

                // Start services
                Console.WriteLine("Starting WebSocket server...");
                await _webSocketServer.StartAsync();
                Console.WriteLine("WebSocket server started!");
                
                Console.WriteLine("Starting screen capture service...");
                await _captureService.StartCaptureAsync();
                Console.WriteLine("Screen capture service started!");

                _isRunning = true;
                _frameCounter = 0;
                _fpsCounter = 0;

                // Update UI
                StatusTextBlock.Text = "Server Status: Running";
                ActivityTextBlock.Text = $"Server started on port {port}. Waiting for clients...";
                StopButton.IsEnabled = true;
                
                // Update connection info
                var localIp = GetLocalIPAddress();
                ServerUrlText.Text = $"ws://{localIp}:{port}/screenshare/";

                // Start UI update timer
                _uiUpdateTimer?.Start();

                LogActivity($"Server started successfully on port {port}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Re-enable controls on error
                PortTextBox.IsEnabled = true;
                TokenTextBox.IsEnabled = true;
                FpsTextBox.IsEnabled = true;
                GenerateTokenButton.IsEnabled = true;
                StartButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// Handles the Stop Server button click.
        /// Stops all services and cleans up resources.
        /// </summary>
        private async void StopButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
                return;

            try
            {
                StopButton.IsEnabled = false;

                // Stop services
                _captureService?.StopCapture();
                
                if (_webSocketServer != null)
                {
                    await _webSocketServer.StopAsync();
                }

                // Cleanup
                if (_captureService != null)
                {
                    _captureService.FrameCaptured -= OnFrameCaptured;
                }
                
                if (_webSocketServer != null)
                {
                    _webSocketServer.ClientsChanged -= OnClientsChanged;
                }

                _isRunning = false;
                _uiUpdateTimer?.Stop();

                // Update UI
                StatusTextBlock.Text = "Server Status: Stopped";
                ActivityTextBlock.Text = "Server stopped";
                ServerUrlText.Text = "Not running";
                FpsCounterText.Text = "0";
                FrameCounterText.Text = "0";
                ClientCountText.Text = "0";
                
                ConnectedClients.Clear();

                // Re-enable configuration controls
                PortTextBox.IsEnabled = true;
                TokenTextBox.IsEnabled = true;
                FpsTextBox.IsEnabled = true;
                GenerateTokenButton.IsEnabled = true;
                StartButton.IsEnabled = true;

                LogActivity("Server stopped");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping server: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Generates a new secure authentication token.
        /// </summary>
        private void GenerateTokenButton_Click(object sender, RoutedEventArgs e)
        {
            GenerateNewToken();
        }

        /// <summary>
        /// Generates a cryptographically secure random token.
        /// </summary>
        private void GenerateNewToken()
        {
            var tokenBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            TokenTextBox.Text = Convert.ToBase64String(tokenBytes);
        }

        /// <summary>
        /// Event handler for when a new frame is captured.
        /// Broadcasts the frame to all connected clients.
        /// </summary>
        private async void OnFrameCaptured(object? sender, FrameCapturedEventArgs e)
        {
            if (_webSocketServer != null && _isRunning)
            {
                await _webSocketServer.BroadcastFrameAsync(e.FrameData);
                _frameCounter++;
                _fpsCounter++;
            }
        }

        /// <summary>
        /// Event handler for when the list of connected clients changes.
        /// </summary>
        private void OnClientsChanged(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (_webSocketServer != null)
                {
                    ConnectedClients.Clear();
                    foreach (var client in _webSocketServer.ConnectedClients)
                    {
                        ConnectedClients.Add(new ClientViewModel(client));
                    }
                    
                    ClientCountText.Text = _webSocketServer.ConnectedClientsCount.ToString();
                    
                    if (_webSocketServer.ConnectedClientsCount > 0)
                    {
                        LogActivity($"Active connections: {_webSocketServer.ConnectedClientsCount}");
                    }
                }
            });
        }

        /// <summary>
        /// Timer tick for updating UI statistics.
        /// </summary>
        private void UiUpdateTimer_Tick(object? sender, EventArgs e)
        {
            FrameCounterText.Text = _frameCounter.ToString();
            
            var elapsed = (DateTime.UtcNow - _lastFpsUpdate).TotalSeconds;
            if (elapsed >= 1.0)
            {
                var fps = _fpsCounter / elapsed;
                FpsCounterText.Text = $"{fps:F1}";
                _fpsCounter = 0;
                _lastFpsUpdate = DateTime.UtcNow;
            }
        }

        /// <summary>
        /// Logs activity messages to the status bar.
        /// </summary>
        private void LogActivity(string message)
        {
            Dispatcher.Invoke(() =>
            {
                ActivityTextBlock.Text = $"{DateTime.Now:HH:mm:ss} - {message}";
            });
        }

        /// <summary>
        /// Gets the local IP address of the machine.
        /// </summary>
        private string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch { }
            
            return "localhost";
        }
    }

    /// <summary>
    /// View model for displaying client information in the UI.
    /// </summary>
    public class ClientViewModel
    {
        public string ShortId { get; }
        public string IPAddress { get; }
        public string ConnectedAtFormatted { get; }

        public ClientViewModel(ClientInfo client)
        {
            ShortId = client.Id.Substring(0, Math.Min(8, client.Id.Length));
            IPAddress = client.IPAddress;
            ConnectedAtFormatted = client.ConnectedAt.ToLocalTime().ToString("HH:mm:ss");
        }
    }
}
