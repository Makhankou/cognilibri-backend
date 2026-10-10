namespace LibraryApp.Api.Dtos
{
    public record BookCatalogDto(
        int Id,
        string Title,
        string Authors,
        string? CoverUrl,
        double? Rating,
        int RatingCount,
        string Availability,
        List<int> CategoryIds
    );

    public record PagedResultDto<T>(
        List<T> Items,
        int TotalCount,
        int Page,
        int PageSize,
        int TotalPages
    );
}