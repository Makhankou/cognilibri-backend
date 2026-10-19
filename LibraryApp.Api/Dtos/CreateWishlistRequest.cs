using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos;

public record CreateWishlistRequest(
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot be longer than 200 characters.")]
    string Title,

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(100, ErrorMessage = "Author cannot be longer than 100 characters.")]
    string Author,

    [RegularExpression(@"^(?:ISBN(?:-13)?:?)(?=[0-9]{13}$|(?=(?:[0-9]+[-\s]){4})[-\s0-9]{17}$)97[89][-\s]?[0-9]{1,5}[-\s]?[0-9]+[-\s]?[0-9]+[-\s]?[0-9X]$|^(?:ISBN(?:-10)?:?)(?=[0-9X]{10}$|(?=(?:[0-9]+[-\s]){3})[-\s0-9X]{13}$)[0-9]{1,5}[-\s]?[0-9]+[-\s]?[0-9]+[-\s]?[0-9X]$",
        ErrorMessage = "Invalid ISBN format. Please provide a valid ISBN-10 or ISBN-13.")]
    string? Isbn,

    [StringLength(1000, ErrorMessage = "Notes cannot be longer than 1000 characters.")]
    string? Notes,

    DateOnly? PublicationDate
);
