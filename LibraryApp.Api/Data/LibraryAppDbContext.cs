using LibraryApp.Api.Data.Models;
using Microsoft.EntityFrameworkCore;


namespace LibraryApp.Api.Data
{
    public class LibraryAppDbContext : DbContext
    {

        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<WishlistRequest> WishlistRequests { get; set; }
        public DbSet<WishlistVote> WishlistVotes { get; set; }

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

            modelBuilder.Entity<WishlistRequest>(entity =>
            {
                entity.Property(r => r.Title).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Author).IsRequired().HasMaxLength(100);
                entity.Property(r => r.CoverUrl).HasMaxLength(500);
                entity.Property(r => r.RequestedByUserId).IsRequired().HasMaxLength(200);

                // Store the status as text ("Open", "Ordered"...) so it's readable in the database.
                entity.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

                entity.Property(r => r.RequestedAt).HasDefaultValueSql("SYSDATETIMEOFFSET()");

                // The list endpoint always filters by status.
                entity.HasIndex(r => r.Status);
            });

            modelBuilder.Entity<WishlistVote>(entity =>
            {
                entity.Property(v => v.UserId).IsRequired().HasMaxLength(200);
                entity.Property(v => v.VotedAt).HasDefaultValueSql("SYSDATETIMEOFFSET()");

                entity.HasOne(v => v.WishlistRequest)
                    .WithMany(r => r.Votes)
                    .HasForeignKey(v => v.WishlistRequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                // One vote per user per request.
                entity.HasIndex(v => new { v.WishlistRequestId, v.UserId }).IsUnique();
            });
        }
    }
}
