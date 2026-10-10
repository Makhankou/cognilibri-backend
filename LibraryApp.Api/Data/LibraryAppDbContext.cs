using LibraryApp.Api.Data.Models;
using Microsoft.EntityFrameworkCore;


namespace LibraryApp.Api.Data
{
    public class LibraryAppDbContext : DbContext
    {

        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Book> Books { get; set; }

        public LibraryAppDbContext(DbContextOptions<LibraryAppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(category => category.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(category => category.Name)
                    .IsUnique();

                entity.HasData(
                    new Category { Id = 1, Name = "Business" },
                    new Category { Id = 2, Name = "Computer Science" },
                    new Category { Id = 3, Name = "Data Science" },
                    new Category { Id = 4, Name = "Design" },
                    new Category { Id = 5, Name = "Development" },
                    new Category { Id = 6, Name = "Productivity" }
                );
            });

            modelBuilder.Entity<Location>(entity =>
            {
                entity.Property(location => location.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(location => location.Name)
                    .IsUnique();

                entity.HasData(
                    new Location { Id = 1, Name = "Vilnius" },
                    new Location { Id = 2, Name = "Kaunas" },
                    new Location { Id = 3, Name = "Klaipėda" },
                    new Location { Id = 4, Name = "Warsaw" }
                );
            });
        }
    }
}
