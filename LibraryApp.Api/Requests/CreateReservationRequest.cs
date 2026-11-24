using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    // Nullable with [Required], so a missing field is a 400 instead of a silent 0.
    public class CreateReservationRequest
    {
        [Required]
        public int? BookId { get; set; }

        [Required]
        public int? LocationId { get; set; }

        // As typed from the label ("K7M-2X9R"); the service normalizes and checks it.
        [Required]
        [StringLength(20)]
        public string ItemCode { get; set; } = string.Empty;

        [Required]
        public DateOnly? PlannedReturnDate { get; set; }
    }
}
