using System.ComponentModel.DataAnnotations;
using LibraryApp.Api.Data.Models;

namespace LibraryApp.Api.Requests
{
    public class CreateBookRequest
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Add at least one author.")]
        public List<string> Authors { get; set; } = [];

        [StringLength(4000)]
        public string? Description { get; set; }

        // Hyphens and spaces are allowed here; the service checks the digits.
        [Required]
        [StringLength(17)]
        public string Isbn { get; set; } = string.Empty;

        public BookFormat? Format { get; set; }

        [Required]
        [Range(1, 10000)]
        public int? PageCount { get; set; }

        [Required]
        public DateOnly? PublicationDate { get; set; }

        [StringLength(200)]
        public string? Publisher { get; set; }

        [StringLength(50)]
        public string? EditionLanguage { get; set; }

        [StringLength(200)]
        public string? Series { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Select at least one category.")]
        public List<int> CategoryIds { get; set; } = [];

        [Required]
        public List<LocationCopiesRequest> Copies { get; set; } = [];

        // A data URL ("data:image/png;base64,..."), or null for no cover.
        public string? Cover { get; set; }
    }
}
