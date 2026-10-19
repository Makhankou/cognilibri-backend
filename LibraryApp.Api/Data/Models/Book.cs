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
        // Digits only (ISBN-10 may end in X). Nullable because some seeded books have none.
        [MaxLength(13)]
        public string? Isbn { get; set; }
        public BookFormat? Format { get; set; }
        public int? PageCount { get; set; }
        public DateOnly? PublicationDate { get; set; }
        [MaxLength(200)]
        public string? Publisher { get; set; }
        [MaxLength(50)]
        public string? EditionLanguage { get; set; }
        [MaxLength(200)]
        public string? Series { get; set; }
        public double? Rating { get; set; }
        public int RatingCount { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        // Entra object id of the admin who registered the book. Null for seeded books.
        [MaxLength(200)]
        public string? CreatedByUserId { get; set; }
        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<BookItem> Items { get; set; } = new List<BookItem>();
        public BookCover? Cover { get; set; }
    }
}
