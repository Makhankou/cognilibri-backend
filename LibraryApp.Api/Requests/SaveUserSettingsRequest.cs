using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    public class SaveUserSettingsRequest
    {
        [Required]
        [Range(1, 4, ErrorMessage = "LocationId must be between 1 and 4.")]
        public int? LocationId { get; set; }
        [Required]
        public bool? NotifyReturnDate { get; set; }
        [Required]
        public bool? NotifyWaitlistAvailable { get; set; }
        [Required]
        public bool? NotifyWishlistAvailable { get; set; }
    }
}
