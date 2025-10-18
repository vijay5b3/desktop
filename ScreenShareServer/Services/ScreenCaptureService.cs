using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ScreenShareServer.Services
{
    /// <summary>
    /// Service responsible for capturing screen content at regular intervals.
    /// Supports cross-platform screen capture with Windows-specific optimizations.
    /// </summary>
    public class ScreenCaptureService
    {
        private readonly int _targetFps;
        private readonly int _quality;
        private bool _isCapturing;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _firstCapture = true;

        /// <summary>
        /// Event fired when a new frame is captured and ready to be streamed.
        /// </summary>
        public event EventHandler<FrameCapturedEventArgs>? FrameCaptured;

        public bool IsCapturing => _isCapturing;

        public ScreenCaptureService(int targetFps = 15, int quality = 60)
        {
            _targetFps = targetFps;
            _quality = quality;
        }

        /// <summary>
        /// Starts continuous screen capture at the specified FPS.
        /// </summary>
        public async Task StartCaptureAsync()
        {
            if (_isCapturing)
                return;

            _isCapturing = true;
            _cancellationTokenSource = new CancellationTokenSource();

            await Task.Run(() => CaptureLoop(_cancellationTokenSource.Token));
        }

        /// <summary>
        /// Stops the screen capture process.
        /// </summary>
        public void StopCapture()
        {
            _isCapturing = false;
            _cancellationTokenSource?.Cancel();
        }

        /// <summary>
        /// Main capture loop that continuously captures screen at target FPS.
        /// </summary>
        private async Task CaptureLoop(CancellationToken cancellationToken)
        {
            var frameDelay = TimeSpan.FromMilliseconds(1000.0 / _targetFps);

            while (!cancellationToken.IsCancellationRequested)
            {
                var startTime = DateTime.UtcNow;

                try
                {
                    var frameData = CaptureScreen();
                    if (frameData != null)
                    {
                        FrameCaptured?.Invoke(this, new FrameCapturedEventArgs(frameData));
                    }
                }
                catch (Exception ex)
                {
                    // Log error but continue capturing
                    Console.WriteLine($"Screen capture error: {ex.Message}");
                }

                var elapsed = DateTime.UtcNow - startTime;
                var delay = frameDelay - elapsed;

                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }

        /// <summary>
        /// Captures the entire primary screen and returns it as a JPEG byte array.
        /// Uses Windows GDI+ for screen capture.
        /// </summary>
        private byte[]? CaptureScreen()
        {
            try
            {
                // Get primary screen bounds
                var screenBounds = GetScreenBounds();

                using var bitmap = new Bitmap(screenBounds.Width, screenBounds.Height, PixelFormat.Format32bppArgb);
                using var graphics = Graphics.FromImage(bitmap);

                // Copy screen content to bitmap
                graphics.CopyFromScreen(
                    screenBounds.Left,
                    screenBounds.Top,
                    0,
                    0,
                    screenBounds.Size,
                    CopyPixelOperation.SourceCopy);

                // Convert to JPEG for efficient streaming
                var jpegData = BitmapToJpeg(bitmap);
                
                // Log first successful capture
                if (jpegData != null && jpegData.Length > 0 && _firstCapture)
                {
                    Console.WriteLine($"✓ Screen capture working! Frame size: {jpegData.Length} bytes");
                    _firstCapture = false;
                }
                
                return jpegData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error capturing screen: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return null;
            }
        }

        /// <summary>
        /// Converts a bitmap to JPEG format with specified quality.
        /// </summary>
        private byte[] BitmapToJpeg(Bitmap bitmap)
        {
            using var memoryStream = new MemoryStream();
            
            // Set JPEG quality encoder parameters
            var encoderParameters = new EncoderParameters(1);
            encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, _quality);

            var jpegCodec = GetJpegCodec();
            bitmap.Save(memoryStream, jpegCodec, encoderParameters);

            return memoryStream.ToArray();
        }

        /// <summary>
        /// Gets the JPEG image codec info.
        /// </summary>
        private ImageCodecInfo GetJpegCodec()
        {
            var codecs = ImageCodecInfo.GetImageEncoders();
            foreach (var codec in codecs)
            {
                if (codec.MimeType == "image/jpeg")
                    return codec;
            }
            throw new Exception("JPEG codec not found");
        }

        /// <summary>
        /// Gets the bounds of the primary screen.
        /// Cross-platform compatible method.
        /// </summary>
        private Rectangle GetScreenBounds()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Windows-specific: Get primary monitor bounds
                    var primaryScreen = System.Windows.Forms.Screen.PrimaryScreen;
                    if (primaryScreen != null)
                    {
                        Console.WriteLine($"Screen bounds: {primaryScreen.Bounds.Width}x{primaryScreen.Bounds.Height}");
                        return primaryScreen.Bounds;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting screen bounds: {ex.Message}");
            }
            
            // Default fallback
            Console.WriteLine("Using default screen bounds: 1920x1080");
            return new Rectangle(0, 0, 1920, 1080);
        }
    }

    /// <summary>
    /// Event arguments containing captured frame data.
    /// </summary>
    public class FrameCapturedEventArgs : EventArgs
    {
        public byte[] FrameData { get; }
        public DateTime Timestamp { get; }

        public FrameCapturedEventArgs(byte[] frameData)
        {
            FrameData = frameData;
            Timestamp = DateTime.UtcNow;
        }
    }
}
