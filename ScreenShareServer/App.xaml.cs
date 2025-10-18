using System.Windows;

namespace ScreenShareServer
{
    /// <summary>
    /// Main application entry point for the Secure Screen Share Server.
    /// </summary>
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Configure application settings
            ShutdownMode = ShutdownMode.OnMainWindowClose;
        }
    }
}
