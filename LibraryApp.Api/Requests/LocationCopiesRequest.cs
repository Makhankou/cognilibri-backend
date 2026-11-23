using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    public class LocationCopiesRequest
    {
        public int LocationId { get; set; }

        [Range(0, 9999, ErrorMessage = "Copies must be a whole number from 0 to 9999.")]
        public int Count { get; set; }
    }
}
