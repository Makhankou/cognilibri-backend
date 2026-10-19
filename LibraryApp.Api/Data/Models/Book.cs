using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Data.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MaxLength(100)]
        public string Author { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? CoverUrl { get; set; }
        [MaxLength(4000)]
        public string? Description { get; set; }
        public double? Rating { get; set; }
        public int RatingCount { get; set; }
        public int Copies { get; set; }
        public ICollection<Category> Categories { get; set; } = new List<Category>();
    }
}
