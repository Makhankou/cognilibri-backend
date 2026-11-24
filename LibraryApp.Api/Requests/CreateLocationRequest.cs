using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    public class CreateLocationRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }
    }
}
