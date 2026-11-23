namespace LibraryApp.Api.Dtos
{
    // Office is null when the user has none yet (never saved one, or it was
    // deleted); the frontend then sends them to choose it.
    public record CurrentUserDto(string Id, string? Name, string? Email, OfficeDto? Office, bool IsAdmin);
}
