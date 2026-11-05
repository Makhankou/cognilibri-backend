using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Services
{
    // The "Frontend" config section. Deployed values come from the App Service
    // settings (Frontend__BaseUrl).
    public class FrontendOptions
    {
        // Where the React app runs, e.g. "http://localhost:5173". QR labels link to its pages.
        [Required]
        [Url]
        public string BaseUrl { get; set; } = string.Empty;
    }
}
