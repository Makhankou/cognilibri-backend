namespace LibraryApp.Api.Dtos
{
    public record UserSettingsDto(
        int LocationId,
        bool NotifyReturnDate,
        bool NotifyWaitlistAvailable,
        bool NotifyWishlistAvailable);
}
