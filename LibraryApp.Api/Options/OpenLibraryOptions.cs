using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Options
{
    // The "OpenLibrary" config section.
    public class OpenLibraryOptions
    {
        [Required]
        [Url]
        public string BaseUrl { get; set; } = string.Empty;
    }
}