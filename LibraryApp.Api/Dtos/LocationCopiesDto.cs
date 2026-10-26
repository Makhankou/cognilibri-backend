namespace LibraryApp.Api.Dtos
{
    // Count is the office's copies that aren't reserved or borrowed. ItemCodes
    // are all of its copies in display format ("K7M-2X9R"), sorted.
    public record LocationCopiesDto(int LocationId, string LocationName, string? Address, int Count, IReadOnlyList<string> ItemCodes);
}
