using LibraryApp.Api.Data.Models;

namespace LibraryApp.Api.Dtos
{
    public record BookDetailsDto(
        int Id,
        string Title,
        string Authors,
        string? CoverUrl,
        double? Rating,
        int RatingCount,
        string Availability,
        string? Description,
        List<CategoryDto> Categories,
        string? Isbn,
        BookFormat? Format,
        int? PageCount,
        DateOnly? PublicationDate,
        string? Publisher,
        string? EditionLanguage,
        string? Series,
        List<LocationCopiesDto> Copies
    );
}
