using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Data.Models
{
    public class UserSetting
    {
        public int Id { get; set; }
        [StringLength(40)]
        public string UserId { get; set; } = string.Empty;

        [StringLength(150)]
        public string UserName { get; set; } = string.Empty;

        [StringLength(150)]
        public string DisplayName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Email { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;
        public bool NotifyReturnDate { get; set; }
        public bool NotifyWaitlistAvailable { get; set; }
        public bool NotifyWishlistAvailable { get; set; }

    }
}
