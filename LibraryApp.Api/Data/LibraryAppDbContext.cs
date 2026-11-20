using LibraryApp.Api.Data.Models;
using Microsoft.EntityFrameworkCore;


namespace LibraryApp.Api.Data
{
    public class LibraryAppDbContext : DbContext
    {

        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookItem> BookItems { get; set; }
        public DbSet<BookCover> BookCovers { get; set; }
        public DbSet<WishlistRequest> WishlistRequests { get; set; }
        public DbSet<WishlistVote> WishlistVotes { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<BookReview> BookReviews { get; set; }
        public DbSet<UserSetting> UserSettings {  get; set; }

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

                entity.Property(location => location.Address)
                    .HasMaxLength(200);

                entity.HasIndex(location => location.Name)
                    .IsUnique();

                entity.HasData(
                    new Location { Id = 1, Name = "Vilnius" },
                    new Location { Id = 2, Name = "Kaunas" },
                    new Location { Id = 3, Name = "Klaipėda" },
                    new Location { Id = 4, Name = "Warsaw" }
                );
            });

            // HasData needs a fixed value; the books were first seeded on this day (PSF2F-40).
            var seededAt = new DateTimeOffset(2026, 10, 12, 0, 0, 0, TimeSpan.Zero);

            modelBuilder.Entity<Book>(entity =>
            {
                // Store the format as text ("Paperback") so it's readable in the database.
                entity.Property(b => b.Format).HasConversion<string>().HasMaxLength(20);

                // UTC (+00:00) by the ticket; SYSDATETIMEOFFSET() would use the server's time zone.
                entity.Property(b => b.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                // SQL Server only enforces this for non-null ISBNs (EF adds the filter).
                entity.HasIndex(b => b.Isbn).IsUnique();

                entity.HasOne(b => b.Cover)
                    .WithOne()
                    .HasForeignKey<BookCover>(c => c.BookId)
                    .OnDelete(DeleteBehavior.Cascade);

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
                    new Book { Id = 1, Title = "The Annotated Turing: A Guided Tour Through Alan Turing's Historic Paper on Computability and the Turing Machine", Author = "Charles Petzold", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780470229057-L.jpg?default=false", Description = "Mathematician Alan Turing invented an imaginary computer known as the Turing Machine; in an age before computers, he explored the concept of what it meant to be \"computable,\" creating the field of computability theory in the process, a foundation of present-day computer programming.\n\nThe book expands Turing's original 36-page paper with additional background chapters and extensive annotations; the author elaborates on and clarifies many of Turing's statements, making the original difficult-to-read document accessible to present day programmers, computer science majors, math geeks, and others.\n\nInterwoven into the narrative are the highlights of Turing's own life: his years at Cambridge and Princeton, his secret work in cryptanalysis during World War II, his involvement in seminal computer projects, his speculations about artificial intelligence, his arrest and prosecution for the crime of \"gross indecency,\" and his early death by apparent suicide at the age of 41.", Isbn = "9780470229057", Rating = 4.22, RatingCount = 18, CreatedAt = seededAt },
                    new Book { Id = 2, Title = "Algorithms", Author = "Robert Sedgewick, Kevin Wayne", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780321573513-L.jpg?default=false", Description = "A survey of the most important algorithms and data structures in use today, from sorting and searching to graph processing and string algorithms, with implementations in Java.", Isbn = "9780321573513", Rating = 4.22, RatingCount = 31, CreatedAt = seededAt },
                    new Book { Id = 3, Title = "The Pragmatic Programmer", Author = "Andy Hunt, Dave Thomas", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg?default=false", Description = "Practical advice for software developers on writing flexible, maintainable code, from personal responsibility and career growth to architecture, testing and automation.", Isbn = "9780201616224", Rating = 4.22, RatingCount = 42, CreatedAt = seededAt },
                    new Book { Id = 4, Title = "Don't Make Me Think, Revisited", Author = "Steve Krug", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780321965516-L.jpg?default=false", Description = "A short, illustrated guide to web and mobile usability: how to design pages people understand at a glance, and how to run simple usability tests on your own.", Isbn = "9780321965516", Rating = 4.25, RatingCount = 27, CreatedAt = seededAt },
                    new Book { Id = 5, Title = "Made to Stick", Author = "Chip Heath, Dan Heath", CoverUrl = "https://covers.openlibrary.org/b/isbn/9781400064281-L.jpg?default=false", Description = "Why some ideas survive and others die. The authors describe six principles (simplicity, unexpectedness, concreteness, credibility, emotions and stories) that make ideas memorable.", Isbn = "9781400064281", Rating = 3.95, RatingCount = 12, CreatedAt = seededAt },
                    new Book { Id = 6, Title = "Hands-on Machine Learning with Scikit-Learn, Keras, and TensorFlow", Author = "Aurélien Géron", CoverUrl = "https://covers.openlibrary.org/b/isbn/9781492032649-L.jpg?default=false", Description = "A hands-on introduction to machine learning with Python, covering classic models with Scikit-Learn and deep neural networks with Keras and TensorFlow.", Isbn = "9781492032649", Rating = 4.54, RatingCount = 23, CreatedAt = seededAt },
                    new Book { Id = 7, Title = "Big Data", Author = "Brian Clegg", CoverUrl = null, Description = "A short introduction to big data: how huge amounts of information are collected and analysed, and what that means for business, science and privacy.", Rating = 3.17, RatingCount = 6, CreatedAt = seededAt },
                    new Book { Id = 8, Title = "The Code Book: The Science of Secrecy from Ancient Egypt to Quantum Cryptography", Author = "Simon Singh", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780385495325-L.jpg?default=false", Description = "The history of codes and code-breaking, from ancient Egypt and Mary Queen of Scots to the Enigma machine, public-key cryptography and quantum cryptography.", Isbn = "9780385495325", Rating = 4.03, RatingCount = 9, CreatedAt = seededAt },
                    new Book { Id = 9, Title = "Patterns of Enterprise Application Architecture", Author = "Martin Fowler", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780321127426-L.jpg?default=false", Description = "A catalogue of patterns for building enterprise applications, covering layering, domain logic, mapping objects to relational databases, web presentation and concurrency.", Isbn = "9780321127426", Rating = 3.17, RatingCount = 14, CreatedAt = seededAt },
                    new Book { Id = 10, Title = "Superintelligence: Paths, Dangers, Strategies", Author = "Nick Bostrom", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780199678112-L.jpg?default=false", Description = "What happens when machines surpass humans in general intelligence? Nick Bostrom explores the paths that could lead to superintelligence, the dangers it could bring, and the strategies that might make its arrival survivable.", Isbn = "9780199678112", Rating = 4.54, RatingCount = 8, CreatedAt = seededAt },
                    new Book { Id = 11, Title = "Cracking the Coding Interview: 150 Programming Questions and Solutions", Author = "Gayle Laakmann McDowell", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780984782857-L.jpg?default=false", Description = "Interview preparation for software engineers: 150 programming questions with detailed solutions, plus advice on how technical interviews work and how to prepare for them.", Isbn = "9780984782857", Rating = 3.95, RatingCount = 35, CreatedAt = seededAt },
                    new Book { Id = 12, Title = "Clean Code", Author = "Robert C. Martin", CoverUrl = "https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg?default=false", Description = "Principles, patterns and practices for writing clean code, illustrated with case studies that turn messy code into readable, maintainable code.", Isbn = "9780132350884", Rating = null, RatingCount = 0, CreatedAt = seededAt }
                );
            });

            modelBuilder.Entity<BookItem>(entity =>
            {
                entity.HasOne(i => i.Book)
                    .WithMany(b => b.Items)
                    .HasForeignKey(i => i.BookId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Locations are soft-deleted, so a hard delete must not take copies with it.
                entity.HasOne(i => i.Location)
                    .WithMany()
                    .HasForeignKey(i => i.LocationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(i => i.ItemCode)
                    .IsRequired()
                    .HasMaxLength(7);

                entity.HasIndex(i => i.ItemCode)
                    .IsUnique();

                // Spread over several locations so per-location counts can be checked.
                // The item codes are the id-based ones the AddBookItemCode migration
                // gave the copies that existed before codes were generated (PSF2F-71).
                // Books 3, 6 and 10 have no copies, so they show as unavailable.
                entity.HasData(
                    new BookItem { Id = 1, BookId = 1, LocationId = 2, ItemCode = "000001Y" },
                    new BookItem { Id = 2, BookId = 1, LocationId = 2, ItemCode = "000002W" },
                    new BookItem { Id = 3, BookId = 1, LocationId = 2, ItemCode = "000003T" },
                    new BookItem { Id = 4, BookId = 1, LocationId = 1, ItemCode = "000004R" },
                    new BookItem { Id = 5, BookId = 1, LocationId = 1, ItemCode = "000005P" },
                    new BookItem { Id = 6, BookId = 2, LocationId = 1, ItemCode = "000006M" },
                    new BookItem { Id = 7, BookId = 2, LocationId = 1, ItemCode = "000007J" },
                    new BookItem { Id = 8, BookId = 2, LocationId = 2, ItemCode = "000008G" },
                    new BookItem { Id = 9, BookId = 4, LocationId = 2, ItemCode = "000009E" },
                    new BookItem { Id = 10, BookId = 4, LocationId = 2, ItemCode = "00000AC" },
                    new BookItem { Id = 11, BookId = 5, LocationId = 1, ItemCode = "00000BA" },
                    new BookItem { Id = 12, BookId = 5, LocationId = 3, ItemCode = "00000C8" },
                    new BookItem { Id = 13, BookId = 7, LocationId = 4, ItemCode = "00000D6" },
                    new BookItem { Id = 14, BookId = 8, LocationId = 2, ItemCode = "00000E4" },
                    new BookItem { Id = 15, BookId = 8, LocationId = 1, ItemCode = "00000F2" },
                    new BookItem { Id = 16, BookId = 8, LocationId = 4, ItemCode = "00000GZ" },
                    new BookItem { Id = 17, BookId = 9, LocationId = 1, ItemCode = "00000HX" },
                    new BookItem { Id = 18, BookId = 9, LocationId = 1, ItemCode = "00000JV" },
                    new BookItem { Id = 19, BookId = 11, LocationId = 2, ItemCode = "00000KS" },
                    new BookItem { Id = 20, BookId = 11, LocationId = 2, ItemCode = "00000MQ" },
                    new BookItem { Id = 21, BookId = 11, LocationId = 3, ItemCode = "00000NN" },
                    new BookItem { Id = 22, BookId = 11, LocationId = 4, ItemCode = "00000PK" },
                    new BookItem { Id = 23, BookId = 12, LocationId = 2, ItemCode = "00000QH" },
                    new BookItem { Id = 24, BookId = 12, LocationId = 1, ItemCode = "00000RF" }
                );
            });

            modelBuilder.Entity<BookCover>(entity =>
            {
                entity.HasKey(c => c.BookId);
                entity.Property(c => c.Content).IsRequired();
                entity.Property(c => c.ContentType).IsRequired().HasMaxLength(50);
            });

            modelBuilder.Entity<WishlistRequest>(entity =>
            {
                entity.Property(r => r.Title).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Author).IsRequired().HasMaxLength(100);
                entity.Property(r => r.CoverUrl).HasMaxLength(500);
                entity.Property(r => r.RequestedByUserId).IsRequired().HasMaxLength(200);

                // Limit ISBN value to 50 characters, which is enough for ISBN-13 with hyphens and spaces.
                entity.Property(r => r.Isbn).HasMaxLength(50);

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

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.Property(r => r.UserId).IsRequired().HasMaxLength(200);
                // 320 is the longest valid email address.
                entity.Property(r => r.UserEmail).HasMaxLength(320);
                entity.Property(r => r.UserName).HasMaxLength(200);
                // UTC, like Book.CreatedAt.
                entity.Property(r => r.ReservedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                // Reservations are the copy's history, so a copy with any can't be deleted.
                entity.HasOne(r => r.BookItem)
                    .WithMany()
                    .HasForeignKey(r => r.BookItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                // At most one active reservation per copy. This is what makes a
                // reservation atomic: of two requests racing for the same copy,
                // the database lets only one insert through.
                entity.HasIndex(r => r.BookItemId)
                    .IsUnique()
                    .HasFilter("[ReturnedAt] IS NULL");
            });

            modelBuilder.Entity<BookReview>(entity =>
            {
                entity.Property(r => r.UserId).IsRequired().HasMaxLength(200);
                entity.Property(r => r.Comment).HasMaxLength(1000);
                entity.Property(r => r.AuthorName).HasMaxLength(200);
                entity.Property(r => r.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                entity.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_BookReviews_Rating", "[Rating] BETWEEN 1 AND 5");
                    // Only a check-in can rate: Book.Rating is updated incrementally at check-in,
                    // so a rating without a reservation would make the average wrong.
                    t.HasCheckConstraint("CK_BookReviews_RatingNeedsReservation",
                        "[ReservationId] IS NOT NULL OR [Rating] IS NULL");
                    // No empty rows: a review has a rating or a comment, a posted comment has a comment.
                    t.HasCheckConstraint("CK_BookReviews_HasContent",
                        "[Rating] IS NOT NULL OR [Comment] IS NOT NULL");
                });

                // Restrict: SQL Server rejects a second cascade path to the same table.
                entity.HasOne(r => r.Reservation).WithMany()
                    .HasForeignKey(r => r.ReservationId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);

                // Still one review per reservation. The filter is needed because SQL Server treats
                // NULLs as equal in a unique index, and many posted comments have no reservation.
                entity.HasIndex(r => r.ReservationId)
                    .IsUnique()
                    .HasFilter("[ReservationId] IS NOT NULL");
            });

            modelBuilder.Entity<UserSetting>(entity =>
            {
                entity.ToTable("UserSettings");

                entity.Property(e => e.UserId).HasMaxLength(200).IsRequired();
                entity.HasIndex(e => e.UserId).IsUnique();

                entity.Property(e => e.NotifyReturnDate).HasDefaultValue(false);
                entity.Property(e => e.NotifyWaitlistAvailable).HasDefaultValue(false);
                entity.Property(e => e.NotifyWishlistAvailable).HasDefaultValue(false);

                entity.HasOne(e => e.Location).WithMany().HasForeignKey(e => e.LocationId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
