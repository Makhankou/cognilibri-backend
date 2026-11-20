using LibraryApp.Api.Data;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Helpers;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Extensions;

namespace LibraryApp.Api.Services
{
    // Comments on a book: the text of check-in reviews (ReservationId set) and
    // comments posted from the book or book item page (ReservationId null).
    // Rating-only reviews have no text and are left out.
    public class BookCommentService : IBookCommentService
    {
        private static readonly string[] AllowedSorts = ["newest", "oldest"];

        // For reviews saved before AuthorName existed.
        private const string UnknownAuthor = "Library member";

        private readonly LibraryAppDbContext _db;

        // Same as the BookReviews.Comment column and CreateBookCommentRequest.Text.
        private const int MaxCommentLength = 1000;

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

        public async Task<ServiceResult<BookCommentDto>> CreateAsync(
            int bookId,
            string text,
            string userId,
            string? authorName,
            CancellationToken cancellationToken)
        {
            var clean = text.ToPlainText();
            if (clean is null)
            {
                return ServiceResult<BookCommentDto>.Failure(new ServiceError(
                    ServiceErrorType.Validation,
                    "Empty comment",
                    "Write something before posting."));
            }

            if (clean.Length > MaxCommentLength)
            {
                return ServiceResult<BookCommentDto>.Failure(new ServiceError(
                    ServiceErrorType.Validation,
                    "Comment too long",
                    $"A comment can be at most {MaxCommentLength} characters."));
            }

            if (!await _db.Books.AnyAsync(b => b.Id == bookId, cancellationToken))
            {
                return ServiceResult<BookCommentDto>.Failure(new ServiceError(
                    ServiceErrorType.NotFound,
                    "Book not found",
                    "This book doesn't exist or has been removed."));
            }

            // A posted comment: no reservation and no rating (the check constraints enforce both).
            var comment = new BookReview
            {
                BookId = bookId,            // AC 3: the correct book
                ReservationId = null,
                UserId = userId,            // AC 3: the logged-in user
                AuthorName = authorName,
                Rating = null,
                Comment = clean,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            _db.BookReviews.Add(comment);
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult<BookCommentDto>.Success(new BookCommentDto(
                comment.Id,
                comment.AuthorName ?? UnknownAuthor,
                null,
                comment.CreatedAt,
                comment.Comment));
        }
    }
}
