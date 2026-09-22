namespace LibraryApp.Api.Data.Models
{
    public class Location
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
