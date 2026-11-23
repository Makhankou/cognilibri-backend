using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    // Body of POST /api/books/{bookId}/comments.
    public class CreateBookCommentRequest
    {
        // The service also rejects text that is empty after cleaning.
        [Required]
        [StringLength(1000)]
        public string Text { get; set; } = string.Empty;
    }
}
