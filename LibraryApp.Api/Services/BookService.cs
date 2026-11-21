using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Helpers;
using LibraryApp.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class BookService : IBookService
    {
        // The Author column holds all authors joined with ", ".
        private const int MaxAuthorsLength = 100;
        private const int MaxCoverBytes = 2 * 1024 * 1024;

        private readonly LibraryAppDbContext _db;
        private readonly IGoogleBooksService _googleService;

        public BookService(LibraryAppDbContext db, IGoogleBooksService googleService)
        {
            _db = db;
            _googleService = googleService;
        }

        public async Task<ServiceResult<PagedResultDto<BookCatalogDto>>> GetCatalogAsync(
            int? categoryId,
            string? search,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var pagingError = Paging.Validate(page, pageSize);
            if (pagingError is not null)
            {
                return Fail(pagingError);
            }

            if (categoryId.HasValue && categoryId.Value <= 0)
            {
                return Fail(new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid categoryId",
                    "categoryId must be a positive integer."));
            }

            if (categoryId.HasValue)
            {
                var categoryExists = await _db.Categories
                    .AnyAsync(c => c.Id == categoryId.Value, cancellationToken);

                if (!categoryExists)
                {
                    return Fail(new ServiceError(
                        ServiceErrorType.NotFound,
                        "Category not found",
                        "Category not found."));
                }
            }

            var query = _db.Books
                .AsNoTracking()
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.Categories.Any(c => c.Id == categoryId.Value));
            }

            var trimmedSearch = search?.Trim();
            if (!string.IsNullOrEmpty(trimmedSearch))
            {
                var normalizedSearch = trimmedSearch.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(normalizedSearch) || (b.Author != null && b.Author.ToLower().Contains(normalizedSearch)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(b => b.Title.ToLower())
                .ThenBy(b => b.Id)
                .Skip(Paging.Skip(page, pageSize))
                .Take(pageSize)
                .Select(b => new BookCatalogDto(
                    b.Id,
                    b.Title,
                    b.Author,
                    // An uploaded cover wins over a stored external URL.
                    b.Cover != null ? "/api/books/" + b.Id + "/cover" : b.CoverUrl,
                    b.RatingCount > 0 ? b.Rating : null,
                    b.RatingCount,
                    // Available while a copy at an active location has no active reservation.
                    // Copies at a deleted location can't be borrowed.
                    b.Items.Any(i => !i.Location.IsDeleted
                        && !_db.Reservations.Any(r => r.BookItemId == i.Id && r.ReturnedAt == null))
                        ? "Available"
                        : "Unavailable",
                    b.Categories
                        .Select(c => c.Id)
                        .OrderBy(id => id)
                        .ToList()
                ))
                .ToListAsync(cancellationToken);

            return ServiceResult<PagedResultDto<BookCatalogDto>>.Success(
                Paging.Create(items, totalCount, page, pageSize));
        }

        public async Task<ServiceResult<BookDetailsDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var book = await _db.Books
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new BookDetailsDto(
                    b.Id,
                    b.Title,
                    b.Author,
                    b.Cover != null ? "/api/books/" + b.Id + "/cover" : b.CoverUrl,
                    b.RatingCount > 0 ? b.Rating : null,
                    b.RatingCount,
                    // Same rule as the catalog, so the card and the page agree.
                    b.Items.Any(i => !i.Location.IsDeleted
                        && !_db.Reservations.Any(r => r.BookItemId == i.Id && r.ReturnedAt == null))
                        ? "Available"
                        : "Unavailable",
                    b.Description,
                    b.Categories
                        .OrderBy(c => c.Name)
                        .Select(c => new CategoryDto(c.Id, c.Name))
                        .ToList(),
                    b.Isbn,
                    b.Format,
                    b.PageCount,
                    b.PublicationDate,
                    b.Publisher,
                    b.EditionLanguage,
                    b.Series,
                    _db.Locations
                        .Where(l => !l.IsDeleted)
                        .OrderBy(l => l.Name)
                        .Select(l => new LocationCopiesDto(
                            l.Id,
                            l.Name,
                            l.Address,
                            // Counted from the rows, never stored: a reservation takes a
                            // copy out, and its return (ReturnedAt) puts it back.
                            b.Items.Count(i => i.LocationId == l.Id
                                && !_db.Reservations.Any(r => r.BookItemId == i.Id && r.ReturnedAt == null)),
                            b.Items
                                .Where(i => i.LocationId == l.Id)
                                .OrderBy(i => i.ItemCode)
                                .Select(i => ItemCode.Format(i.ItemCode))
                                .ToList()))
                        .ToList()
                ))
                .FirstOrDefaultAsync(cancellationToken);

            if (book is null)
            {
                return ServiceResult<BookDetailsDto>.Failure(new ServiceError(
                    ServiceErrorType.NotFound,
                    "Book not found",
                    "This book doesn't exist or has been removed."));
            }

            return ServiceResult<BookDetailsDto>.Success(book);
        }

        // A copy of another book is "not found" too, so the page's URL must match.
        // Copies at a deleted office are left out, like everywhere else.
        public async Task<ServiceResult<BookItemDto>> GetItemAsync(
            int bookId,
            int itemId,
            string userId,
            CancellationToken cancellationToken)
        {
            var item = await _db.BookItems
                .AsNoTracking()
                .Where(i => i.Id == itemId && i.BookId == bookId && !i.Location.IsDeleted)
                .Select(i => new
                {
                    i.Id,
                    i.BookId,
                    i.ItemCode,
                    i.LocationId,
                    LocationName = i.Location.Name,
                    // At most one: a unique index allows one active reservation per copy.
                    ActiveReservation = _db.Reservations
                        .Where(r => r.BookItemId == i.Id && r.ReturnedAt == null)
                        .Select(r => new { r.Id, r.UserId, r.PlannedReturnDate })
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (item is null)
            {
                return ServiceResult<BookItemDto>.Failure(new ServiceError(
                    ServiceErrorType.NotFound,
                    "Copy not found",
                    "This copy doesn't exist or has been removed."));
            }

            var reservation = item.ActiveReservation;
            var borrowedByYou = reservation is not null && reservation.UserId == userId;
            var status = reservation switch
            {
                null => "Available",
                _ when borrowedByYou => "BorrowedByYou",
                _ => "Unavailable"
            };

            return ServiceResult<BookItemDto>.Success(new BookItemDto(
                item.Id,
                item.BookId,
                ItemCode.Format(item.ItemCode),
                item.LocationId,
                item.LocationName,
                status,
                // Someone else's return date and reservation stay hidden along with who has the copy.
                borrowedByYou ? reservation!.PlannedReturnDate : null,
                borrowedByYou ? reservation!.Id : null));
        }

// Finds the copy a QR label points to (the label's URL ends with its item code).
// The code arrives as printed, "K7M-2X9R", but lowercase or mistyped I/L/O work too.
public async Task<ServiceResult<BookItemLocatorDto>> FindItemByCodeAsync(
    string code,
    CancellationToken cancellationToken)
{
    // 1. Turn the URL text into the stored form ("K7M2X9R").
    var itemCode = ItemCode.Normalize(code);

    // 2. A code that can't exist is treated like an unknown code: the story wants a 404.
    if (itemCode is null || !ItemCode.HasValidCheckCharacter(itemCode))
    {
        return ItemCodeNotFound();
    }

    // 3. Look up the copy. ItemCode has a unique index, so this is one index seek.
    var item = await _db.BookItems
        .AsNoTracking()
        .Where(i => i.ItemCode == itemCode && !i.Location.IsDeleted)
        .Select(i => new BookItemLocatorDto(i.BookId, i.Id))
        .FirstOrDefaultAsync(cancellationToken);

    // 4. No match → 404; otherwise the frontend redirects to /books/{BookId}/items/{ItemId}.
    return item is null
        ? ItemCodeNotFound()
        : ServiceResult<BookItemLocatorDto>.Success(item);
}

        public async Task<ServiceResult<BookDetailsDto>> CreateAsync(
            CreateBookRequest request,
            string userId,
            CancellationToken cancellationToken)
        {
            var authors = request.Authors
                .Select(a => a.Trim())
                .Where(a => a.Length > 0)
                .ToList();

            if (authors.Count == 0)
            {
                return Invalid("Add at least one author.");
            }

            var author = string.Join(", ", authors);

            if (author.Length > MaxAuthorsLength)
            {
                return Invalid($"The authors can be at most {MaxAuthorsLength} characters together.");
            }

            var isbn = NormalizeIsbn(request.Isbn);

            if (isbn is null)
            {
                return Invalid("Enter a valid ISBN-10 or ISBN-13.");
            }

            if (request.Copies.DistinctBy(c => c.LocationId).Count() != request.Copies.Count)
            {
                return Invalid("Each location can be listed only once.");
            }

            var copies = request.Copies.Where(c => c.Count > 0).ToList();

            if (copies.Count == 0)
            {
                return Invalid("At least one location must have one or more copies.");
            }

            var locationIds = copies.Select(c => c.LocationId).ToList();
            var activeLocationCount = await _db.Locations
                .CountAsync(l => locationIds.Contains(l.Id) && !l.IsDeleted, cancellationToken);

            if (activeLocationCount != locationIds.Count)
            {
                return Invalid("One or more of the locations don't exist.");
            }

            // Loaded tracked, because the new book links to them.
            var categoryIds = request.CategoryIds.Distinct().ToList();
            var categories = await _db.Categories
                .Where(c => categoryIds.Contains(c.Id))
                .ToListAsync(cancellationToken);

            if (categories.Count != categoryIds.Count)
            {
                return Invalid("One or more of the categories don't exist.");
            }

            BookCover? cover = null;

            if (!string.IsNullOrEmpty(request.Cover))
            {
                cover = ParseCover(request.Cover);

                if (cover is null)
                {
                    return Invalid("The cover must be a JPG, PNG or WebP image of at most 2 MB.");
                }
            }

            if (await IsbnExistsAsync(isbn, cancellationToken))
            {
                return ServiceResult<BookDetailsDto>.Failure(DuplicateIsbn());
            }

            var itemCodes = await GenerateItemCodesAsync(copies.Sum(c => c.Count), cancellationToken);

            var book = new Book
            {
                Title = request.Title.Trim(),
                Author = author,
                Description = TrimToNull(request.Description),
                Isbn = isbn,
                Format = request.Format,
                PageCount = request.PageCount,
                PublicationDate = request.PublicationDate,
                Publisher = TrimToNull(request.Publisher),
                EditionLanguage = TrimToNull(request.EditionLanguage),
                Series = TrimToNull(request.Series),
                CreatedByUserId = userId,
                Categories = categories,
                Cover = cover,
                // One row per physical copy, each with its own code.
                Items = copies
                    .SelectMany(c => Enumerable.Repeat(c.LocationId, c.Count))
                    .Select((locationId, index) => new BookItem { LocationId = locationId, ItemCode = itemCodes[index] })
                    .ToList()
            };

            _db.Books.Add(book);

            // One SaveChanges is one transaction: the book, its copies, categories
            // and cover are saved together or not at all.
            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone registered the same ISBN at the same moment,
                // and the unique index on Isbn blocked this insert.
                if (await IsbnExistsAsync(isbn, cancellationToken))
                {
                    return ServiceResult<BookDetailsDto>.Failure(DuplicateIsbn());
                }

                throw;
            }

            return await GetByIdAsync(book.Id, cancellationToken);
        }

        public async Task<ServiceResult<BookCoverDto>> GetCoverAsync(int bookId, CancellationToken cancellationToken)
        {
            var cover = await _db.BookCovers
                .AsNoTracking()
                .Where(c => c.BookId == bookId)
                .Select(c => new BookCoverDto(c.Content, c.ContentType))
                .FirstOrDefaultAsync(cancellationToken);

            if (cover is null)
            {
                return ServiceResult<BookCoverDto>.Failure(new ServiceError(
                    ServiceErrorType.NotFound,
                    "Cover not found",
                    "This book has no uploaded cover."));
            }

            return ServiceResult<BookCoverDto>.Success(cover);
        }

        private Task<bool> IsbnExistsAsync(string isbn, CancellationToken cancellationToken)
        {
            return _db.Books.AnyAsync(b => b.Isbn == isbn, cancellationToken);
        }

        // Random codes can repeat (about 1 in a billion per copy), so a batch with a
        // repeat or a code already in use is drawn again. The unique index on
        // ItemCode still guards two registrations saving the same code at once.
        private async Task<List<string>> GenerateItemCodesAsync(int count, CancellationToken cancellationToken)
        {
            while (true)
            {
                var codes = Enumerable.Range(0, count).Select(_ => ItemCode.Generate()).ToList();

                if (codes.Distinct().Count() == count
                    && !await _db.BookItems.AnyAsync(i => codes.Contains(i.ItemCode), cancellationToken))
                {
                    return codes;
                }
            }
        }

        // Returns the ISBN without hyphens and spaces (ISBN-10 may end in X), or
        // null when it isn't a valid ISBN-10 or ISBN-13 (wrong length or check digit).
        private static string? NormalizeIsbn(string input)
        {
            var isbn = input.Replace("-", "").Replace(" ", "").ToUpperInvariant();

            return isbn.Length switch
            {
                10 when IsValidIsbn10(isbn) => isbn,
                13 when IsValidIsbn13(isbn) => isbn,
                _ => null
            };
        }

        // Weights 10 down to 1; the sum must divide by 11. X stands for 10 in the last place.
        private static bool IsValidIsbn10(string isbn)
        {
            var sum = 0;

            for (var i = 0; i < 10; i++)
            {
                int digit;

                if (i == 9 && isbn[i] == 'X')
                {
                    digit = 10;
                }
                else if (char.IsAsciiDigit(isbn[i]))
                {
                    digit = isbn[i] - '0';
                }
                else
                {
                    return false;
                }

                sum += digit * (10 - i);
            }

            return sum % 11 == 0;
        }

        // Weights alternate 1 and 3; the sum must divide by 10.
        private static bool IsValidIsbn13(string isbn)
        {
            if (!isbn.All(char.IsAsciiDigit))
            {
                return false;
            }

            var sum = 0;

            for (var i = 0; i < 13; i++)
            {
                sum += (isbn[i] - '0') * (i % 2 == 0 ? 1 : 3);
            }

            return sum % 10 == 0;
        }

        // Expects "data:<type>;base64,<data>". The declared type is ignored: the
        // file's first bytes decide, so a renamed file of another type is rejected.
        private static BookCover? ParseCover(string dataUrl)
        {
            var comma = dataUrl.IndexOf(',');

            if (!dataUrl.StartsWith("data:") || comma < 0 || !dataUrl[..comma].EndsWith(";base64"))
            {
                return null;
            }

            var base64 = dataUrl[(comma + 1)..];

            // Checked before decoding, so an oversized upload isn't decoded at all.
            if (base64.Length > (MaxCoverBytes + 2) / 3 * 4)
            {
                return null;
            }

            byte[] content;

            try
            {
                content = Convert.FromBase64String(base64);
            }
            catch (FormatException)
            {
                return null;
            }

            var contentType = DetectImageType(content);

            return content.Length <= MaxCoverBytes && contentType is not null
                ? new BookCover { Content = content, ContentType = contentType }
                : null;
        }

        private static string? DetectImageType(byte[] content)
        {
            var bytes = content.AsSpan();

            if (bytes.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
            {
                return "image/jpeg";
            }

            if (bytes.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
            {
                return "image/png";
            }

            if (bytes.Length >= 12 && bytes[..4].SequenceEqual("RIFF"u8) && bytes[8..12].SequenceEqual("WEBP"u8))
            {
                return "image/webp";
            }

            return null;
        }

        private static string? TrimToNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static ServiceResult<BookDetailsDto> Invalid(string detail)
        {
            return ServiceResult<BookDetailsDto>.Failure(new ServiceError(
                ServiceErrorType.Validation,
                "Invalid book",
                detail));
        }

        private static ServiceError DuplicateIsbn() => new(
            ServiceErrorType.Conflict,
            "Book already exists",
            "A book with this ISBN already exists.");

        private static ServiceResult<PagedResultDto<BookCatalogDto>> Fail(ServiceError error)
        {
            return ServiceResult<PagedResultDto<BookCatalogDto>>.Failure(error);
        }

        private static ServiceResult<BookItemLocatorDto> ItemCodeNotFound()
        {
            return ServiceResult<BookItemLocatorDto>.Failure(new ServiceError(
                ServiceErrorType.NotFound,
                "Copy not found",
                "No copy has this item code."));
        }

        public async Task<ServiceResult<BookExternalDetailsDto?>> GetExternalBook(string isbn, CancellationToken cancellationToken)
        {
            var result = await _googleService.FindByIsbnAsync(isbn, cancellationToken);
            return ServiceResult<BookExternalDetailsDto?>.Success(result);
        }
    }
}
