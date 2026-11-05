namespace LibraryApp.Api.Dtos
{
    // One copy, for the book item page (PSF2F-87).
    public record BookItemDto(
        int Id,
        int BookId,
        // Display format, "K7M-2X9R".
        string ItemCode,
        int LocationId,
        string LocationName,
        // "Available", "BorrowedByYou" or "Unavailable" (someone else has it; who isn't revealed).
        string Status,
        // The planned return date, only when the copy is BorrowedByYou.
        DateOnly? ReturnDate,
        // Only when the copy is BorrowedByYou, so the page can check it in.
        int? ReservationId);
}
