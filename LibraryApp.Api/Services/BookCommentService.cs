using LibraryApp.Api.Data;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Helpers;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    // Comments are the text part of check-in reviews (BookReview.Comment).
    // Rating-only reviews have no text and are left out.
    public class BookCommentService : IBookCommentService
    {
        private static readonly string[] AllowedSorts = ["newest", "oldest"];

        // For reviews saved before AuthorName existed.
        private const string UnknownAuthor = "Library member";

        private readonly LibraryAppDbContext _db;

        public BookCommentService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<PagedResultDto<BookCommentDto>>> GetForBookAsync(
            int bookId,
            int page,
            int pageSize,
            string sort,
            CancellationToken cancellationToken)
        {
            var pagingError = Paging.Validate(page, pageSize);
            if (pagingError is not null)
            {
                return Fail(pagingError);
            }

            var normalizedSort = sort.Trim().ToLowerInvariant();
            if (!AllowedSorts.Contains(normalizedSort))
            {
                return Fail(new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid sort",
                    $"sort must be one of: {string.Join(", ", AllowedSorts)}."));
            }

            if (!await _db.Books.AnyAsync(b => b.Id == bookId, cancellationToken))
            {
                return Fail(new ServiceError(
                    ServiceErrorType.NotFound,
                    "Book not found",
                    "This book doesn't exist or has been removed."));
            }

            var comments = _db.BookReviews
                .AsNoTracking()
                .Where(r => r.BookId == bookId && r.Comment != null);

            var totalCount = await comments.CountAsync(cancellationToken);

            // Id breaks ties, so two comments saved in the same instant
            // never swap places between pages.
            var sorted = normalizedSort == "oldest"
                ? comments.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
                : comments.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);

            var items = await sorted
                .Skip(Paging.Skip(page, pageSize))
                .Take(pageSize)
                .Select(r => new BookCommentDto(
                    r.Id,
                    r.AuthorName ?? UnknownAuthor,
                    null,
                    r.CreatedAt,
                    r.Comment!))
                .ToListAsync(cancellationToken);

            return ServiceResult<PagedResultDto<BookCommentDto>>.Success(
                Paging.Create(items, totalCount, page, pageSize));
        }

        private static ServiceResult<PagedResultDto<BookCommentDto>> Fail(ServiceError error)
        {
            return ServiceResult<PagedResultDto<BookCommentDto>>.Failure(error);
        }
    }
}
