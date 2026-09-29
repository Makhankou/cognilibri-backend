using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos
{
    public class CreateCategoryRequest
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
