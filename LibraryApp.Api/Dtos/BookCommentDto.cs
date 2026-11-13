namespace LibraryApp.Api.Dtos
{
    // One comment on the book page. Text is returned as written; the
    // frontend shows it as plain text, so markup is never run.
    public record BookCommentDto(
        int Id,
        string AuthorName,
        // Null for now: no photo source yet, the frontend shows initials.
        string? AuthorAvatarUrl,
        DateTimeOffset CreatedAt,
        string Text);
}
