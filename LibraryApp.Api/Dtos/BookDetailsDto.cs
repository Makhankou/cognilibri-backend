namespace LibraryApp.Api.Dtos
{
    public record BookDetailsDto(
        int Id,
        string Title,
        string Authors,
        string? CoverUrl,
        string? Description,
        List<CategoryDto> Categories
    );
}
