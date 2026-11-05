using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class WishlistService : IWishlistService
    {
        private static readonly string[] AllowedSorts = ["recommended", "title", "newest"];

        private readonly LibraryAppDbContext _db;

        public WishlistService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<PagedResultDto<WishlistItemDto>>> GetWishlistAsync(
            string userId,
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

            var openRequests = _db.WishlistRequests
                .AsNoTracking()
                .Where(r => r.Status == WishlistRequestStatus.Open);

            var totalCount = await openRequests.CountAsync(cancellationToken);

            var rows = openRequests.Select(r => new
            {
                r.Id,
                r.Title,
                r.Author,
                r.CoverUrl,
                r.RequestedAt,
                VoteCount = r.Votes.Count(),
                HasVoted = r.Votes.Any(v => v.UserId == userId)
            });

            // Sorting happens in the database, before Skip/Take, with Id as the final tiebreaker.
            var sorted = normalizedSort switch
            {
                "title" => rows
                    .OrderBy(x => x.Title.ToLower())
                    .ThenBy(x => x.Id),
                "newest" => rows
                    .OrderByDescending(x => x.RequestedAt)
                    .ThenBy(x => x.Id),
                _ => rows // recommended
                    .OrderByDescending(x => x.VoteCount)
                    .ThenBy(x => x.Title.ToLower())
                    .ThenBy(x => x.Id)
            };

            var items = await sorted
                .Skip(Paging.Skip(page, pageSize))
                .Take(pageSize)
                .Select(x => new WishlistItemDto(
                    x.Id,
                    x.Title,
                    x.Author,
                    x.CoverUrl,
                    x.VoteCount,
                    x.HasVoted,
                    x.RequestedAt))
                .ToListAsync(cancellationToken);

            return ServiceResult<PagedResultDto<WishlistItemDto>>.Success(
                Paging.Create(items, totalCount, page, pageSize));
        }

        private static ServiceResult<PagedResultDto<WishlistItemDto>> Fail(ServiceError error)
        {
            return ServiceResult<PagedResultDto<WishlistItemDto>>.Failure(error);
        }
    }
}
