using LibraryApp.Api.Data;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class BookService : IBookService
    {
        private const int MaxPageSize = 100;

        private readonly LibraryAppDbContext _db;

        public BookService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<PagedResultDto<BookCatalogDto>>> GetCatalogAsync(
            int? categoryId,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            // The checks run in the same order as before, so a request with several
            // problems still gets the same error.
            if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            {
                return Fail(new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid pagination parameters",
                    "Page must be at least 1 and pageSize must be between 1 and 100."));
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

            var offset = ((long)page - 1) * pageSize;

            if (offset > int.MaxValue)
            {
                return Fail(new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid pagination parameters",
                    "The requested page is too large."));
            }

            var query = _db.Books
                .AsNoTracking()
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(b => b.Categories.Any(c => c.Id == categoryId.Value));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var items = await query
                .OrderBy(b => b.Title.ToLower())
                .ThenBy(b => b.Id)
                .Skip((int)offset)
                .Take(pageSize)
                .Select(b => new BookCatalogDto(
                    b.Id,
                    b.Title,
                    b.Author,
                    b.CoverUrl,
                    b.RatingCount > 0 ? b.Rating : null,
                    b.RatingCount,
                    b.Copies > 0 ? "Available" : "Unavailable",
                    b.Categories
                        .Select(c => c.Id)
                        .OrderBy(id => id)
                        .ToList()
                ))
                .ToListAsync(cancellationToken);

            return ServiceResult<PagedResultDto<BookCatalogDto>>.Success(new PagedResultDto<BookCatalogDto>(
                items,
                totalCount,
                page,
                pageSize,
                totalPages));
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
                    b.CoverUrl,
                    b.Description,
                    b.Categories
                        .OrderBy(c => c.Name)
                        .Select(c => new CategoryDto(c.Id, c.Name))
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

        private static ServiceResult<PagedResultDto<BookCatalogDto>> Fail(ServiceError error)
        {
            return ServiceResult<PagedResultDto<BookCatalogDto>>.Failure(error);
        }
    }
}
