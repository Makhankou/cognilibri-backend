namespace LibraryApp.Api.Dtos
{
    // A borrowed book named in the Dashboard's due banner.
    public record DueLoanDto(
        string Title,
        // Days until the planned return date; negative when overdue.
        int DaysLeft);
}
