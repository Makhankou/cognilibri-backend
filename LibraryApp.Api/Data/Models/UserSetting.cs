namespace LibraryApp.Api.Data.Models
{
    public class UserSetting
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;
        public bool NotifyReturnDate { get; set; }
        public bool NotifyWaitlistAvailable { get; set; }
        public bool NotifyWishlistAvailable { get; set; }

    }
}
