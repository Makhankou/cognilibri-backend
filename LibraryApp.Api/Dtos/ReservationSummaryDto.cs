namespace LibraryApp.Api.Dtos
{
    // The signed-in user's numbers for the Dashboard tiles and due banner.
    public record ReservationSummaryDto(
        int BorrowedCount,
        // Borrowed and due today or within the next 3 days. Overdue loans aren't included.
        int DueSoonCount,
        int OverdueCount,
        // Check-ins whose return falls in this / last office calendar year.
        int ReadThisYearCount,
        int ReadLastYearCount,
        // The borrowed loan due first, when it is overdue or due soon; otherwise null.
        DueLoanDto? MostUrgentLoan);
}
