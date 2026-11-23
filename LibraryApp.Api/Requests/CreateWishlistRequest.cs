using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests;

public record CreateWishlistRequest(
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    string Title,

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(100, ErrorMessage = "Author cannot exceed 100 characters.")]
    string Author,

    [StringLength(50, ErrorMessage = "ISBN cannot exceed 50 characters.")]
    [RegularExpression(@"^(?:\d[- ]?){9}[\dX]$|^97[89](?:[- ]?\d){10}$",
        ErrorMessage = "Invalid ISBN format. Must be a valid ISBN-10 or ISBN-13.")]
    string? Isbn
);
