using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos;

public record CreateWishlistRequest(
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    string Title,

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(100, ErrorMessage = "Author cannot exceed 100 characters.")]
    string Author,

    // ISBN jest teraz w pełni opcjonalny, a regex akceptuje formaty z prefiksem lub bez
    [StringLength(50, ErrorMessage = "ISBN cannot exceed 50 characters.")]
    [RegularExpression(@"^(?:(?:ISBN(?:-10)?:?\s*)?[0-9X]{10}|(?:ISBN(?:-13)?:?\s*)?[0-9]{13}|(?:97[89][- ]?)?[0-9]{1,5}[- ]?[0-9]+[- ]?[0-9]+[- ]?[0-9X])$",
        ErrorMessage = "Invalid ISBN format. Must be a valid ISBN-10 or ISBN-13.")]
    string? Isbn,

    [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
    string? Notes,

    string? PublicationDate
);

public record WishlistResponseDto(
    int Id,
    string Title,
    string Author,
    string? Isbn,
    string? Notes,
    string? PublicationDate,
    string Status,
    DateTimeOffset RequestedAt,
    string RequestedByUserId
);
