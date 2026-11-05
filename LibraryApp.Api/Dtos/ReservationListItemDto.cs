namespace LibraryApp.Api.Dtos
{
    // One row of the My reservations page.
    public record ReservationListItemDto(
        int Id,
        int BookId,
        string Title,
        string Authors,
        string? CoverUrl,
        double? Rating,
        string Office,
        // "Borrowed" or "Returned".
        string Status,
        DateTimeOffset ReservedAt,
        // The planned return date while borrowed, the actual one once returned.
        DateOnly ReturnDate);
}
