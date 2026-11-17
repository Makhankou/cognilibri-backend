namespace LibraryApp.Api.Dtos
{
    // The signed-in user's Dashboard charts. A book counts as read once it is returned.
    public record ReadingStatsDto(
        // The office calendar year the numbers are for.
        int Year,
        // Always 12 counts, January first. A month with no returns is 0.
        IReadOnlyList<int> BooksPerMonth,
        // At most 5, most read first. A book in two categories counts in both.
        IReadOnlyList<CategoryCountDto> TopCategories);
}
