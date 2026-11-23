using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    // Both optional: returning a book must not be blocked by feedback.
    public class CheckInReservationRequest
    {
        [Range(1, 5)]
        public int? Rating { get; set; }

        [StringLength(1000)]
        public string? Review { get; set; }
    }
}
