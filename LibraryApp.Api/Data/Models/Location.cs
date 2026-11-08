namespace LibraryApp.Api.Data.Models
{
    public class Location
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        // Optional: offices created before addresses existed have none.
        public string? Address { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
