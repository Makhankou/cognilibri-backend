namespace LibraryApp.Api.Dtos
{
    // ItemCodes are the office's copies in display format ("K7M-2X9R"), sorted.
    public record LocationCopiesDto(int LocationId, string LocationName, string? Address, int Count, IReadOnlyList<string> ItemCodes);
}
