using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    // Nullable with [Required], so a missing date is a 400 instead of a silent default.
    public class UpdateReservationRequest
    {
        [Required]
        public DateOnly? PlannedReturnDate { get; set; }
    }
}
