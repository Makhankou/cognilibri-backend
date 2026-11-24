using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Requests
{
    public class CreateCategoryRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
