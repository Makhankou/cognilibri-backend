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

            modelBuilder.Entity<Book>(entity =>
            {
                // Many-to-many: a book can be in several categories and a category
                // can hold many books. The join table is named explicitly so the
                // seed rows below can refer to its columns.
                entity.HasMany(book => book.Categories)
                    .WithMany()
                    .UsingEntity(
                        "BookCategory",
                        r => r.HasOne(typeof(Category)).WithMany().HasForeignKey("CategoryId"),
                        l => l.HasOne(typeof(Book)).WithMany().HasForeignKey("BookId"),
                        j =>
                        {
                            j.HasKey("BookId", "CategoryId");
                            j.HasData(
                                new { BookId = 1, CategoryId = 2 },
                                new { BookId = 2, CategoryId = 2 },
                                new { BookId = 2, CategoryId = 5 },
                                new { BookId = 3, CategoryId = 5 },
                                new { BookId = 3, CategoryId = 6 },
                                new { BookId = 4, CategoryId = 4 },
                                new { BookId = 5, CategoryId = 1 },
                                new { BookId = 6, CategoryId = 3 },
                                new { BookId = 6, CategoryId = 5 },
                                new { BookId = 7, CategoryId = 1 },
                                new { BookId = 7, CategoryId = 3 },
                                new { BookId = 8, CategoryId = 2 },
                                new { BookId = 9, CategoryId = 5 },
                                new { BookId = 10, CategoryId = 2 },
                                new { BookId = 10, CategoryId = 3 },
                                new { BookId = 11, CategoryId = 2 },
                                new { BookId = 11, CategoryId = 5 },
                                new { BookId = 12, CategoryId = 5 }
                            );
                        });

                entity.HasData(
                    new Book { Id = 1, Title = "The Annotated Turing: A Guided Tour Through Alan Turing's Historic Paper on Computability and the Turing Machine", Author = "Charles Petzold", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780470229057-L.jpg?default=false", Rating = 4.22, RatingCount = 18, Copies = 2 },
                    new Book { Id = 2, Title = "Algorithms", Author = "Robert Sedgewick, Kevin Wayne", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780321573513-L.jpg?default=false", Rating = 4.22, RatingCount = 31, Copies = 2 },
                    new Book { Id = 3, Title = "The Pragmatic Programmer", Author = "Andy Hunt, Dave Thomas", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg?default=false", Rating = 4.22, RatingCount = 42, Copies = 0 },
                    new Book { Id = 4, Title = "Don't Make Me Think, Revisited", Author = "Steve Krug", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780321965516-L.jpg?default=false", Rating = 4.25, RatingCount = 27, Copies = 2 },
                    new Book { Id = 5, Title = "Made to Stick", Author = "Chip Heath, Dan Heath", CoverUrl = "https://covers.openlibrary.org/b/isbn/9781400064281-L.jpg?default=false", Rating = 3.95, RatingCount = 12, Copies = 2 },
                    new Book { Id = 6, Title = "Hands-on Machine Learning with Scikit-Learn, Keras, and TensorFlow", Author = "Aurélien Géron", CoverUrl = "https://covers.openlibrary.org/b/isbn/9781492032649-L.jpg?default=false", Rating = 4.54, RatingCount = 23, Copies = 0 },
                    new Book { Id = 7, Title = "Big Data", Author = "Brian Clegg", CoverUrl = null, Rating = 3.17, RatingCount = 6, Copies = 2 },
                    new Book { Id = 8, Title = "The Code Book: The Science of Secrecy from Ancient Egypt to Quantum Cryptography", Author = "Simon Singh", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780385495325-L.jpg?default=false", Rating = 4.03, RatingCount = 9, Copies = 2 },
                    new Book { Id = 9, Title = "Patterns of Enterprise Application Architecture", Author = "Martin Fowler", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780321127426-L.jpg?default=false", Rating = 3.17, RatingCount = 14, Copies = 2 },
                    new Book { Id = 10, Title = "Superintelligence: Paths, Dangers, Strategies", Author = "Nick Bostrom", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780199678112-L.jpg?default=false", Rating = 4.54, RatingCount = 8, Copies = 0 },
                    new Book { Id = 11, Title = "Cracking the Coding Interview: 150 Programming Questions and Solutions", Author = "Gayle Laakmann McDowell", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780984782857-L.jpg?default=false", Rating = 3.95, RatingCount = 35, Copies = 2 },
                    new Book { Id = 12, Title = "Clean Code", Author = "Robert C. Martin", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg?default=false", Rating = null, RatingCount = 0, Copies = 2 }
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
