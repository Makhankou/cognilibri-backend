using LibraryApp.Api.Data.Models;

namespace LibraryApp.Api.Dtos
{
    // Details found for an ISBN, to pre-fill the register-book form.
    // A field is null when the source didn't have a clean value for it.
    public record BookLookupDto(
        string? Title,
        List<string> Authors,
        string? Description,
        int? PageCount,
        DateOnly? PublicationDate,
        string? Publisher,
        string? EditionLanguage,
        BookFormat? Format,
        // A data URL ("data:image/jpeg;base64,..."), like CreateBookRequest.Cover.
        string? Cover
    );
}
