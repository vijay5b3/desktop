using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ScreenShareWebViewer.Pages
{
    /// <summary>
    /// Page model for the main screen viewer page.
    /// Handles the web-based client interface for viewing shared screens.
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
            _logger.LogInformation("Screen viewer page accessed");
        }
    }
}
