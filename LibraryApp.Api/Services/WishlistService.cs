using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using LibraryApp.Api.Helpers;
using LibraryApp.Api.Requests;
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

        public async Task<ServiceResult<WishlistItemDto>> CreateWishlistRequestAsync(
            CreateWishlistRequest request,
            string userId,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.Isbn))
            {
                var cleanIsbn = request.Isbn.Replace("-", "").Replace(" ", "").ToLowerInvariant();
                var duplicateExists = await _db.WishlistRequests
                    .AnyAsync(r => r.RequestedByUserId == userId &&
                                   r.Status == WishlistRequestStatus.Open &&
                                   r.Isbn != null &&
                                   r.Isbn.Replace("-", "").Replace(" ", "").ToLower() == cleanIsbn,
                              cancellationToken);

                if (duplicateExists)
                {
                    return ServiceResult<WishlistItemDto>.Failure(new ServiceError(
                        ServiceErrorType.Conflict,
                        "Already in the Wishlist",
                        $"A book with ISBN '{request.Isbn}' already exists in your wishlist."));
                }
            }

            var newRequest = new WishlistRequest
            {
                Title = request.Title.Trim(),
                Author = request.Author.Trim(),
                Isbn = string.IsNullOrWhiteSpace(request.Isbn) ? null : request.Isbn.Trim(),
                CoverUrl = null,
                Status = WishlistRequestStatus.Open,
                RequestedAt = DateTimeOffset.UtcNow,
                RequestedByUserId = userId
            };

            _db.WishlistRequests.Add(newRequest);
            await _db.SaveChangesAsync(cancellationToken);

            var createdDto = new WishlistItemDto(
                newRequest.Id,
                newRequest.Title,
                newRequest.Author,
                newRequest.CoverUrl,
                VoteCount: 0,
                HasVoted: false,
                newRequest.RequestedAt
            );

            return ServiceResult<WishlistItemDto>.Success(createdDto);
        }

        private static ServiceResult<PagedResultDto<WishlistItemDto>> Fail(ServiceError error)
        {
            return ServiceResult<PagedResultDto<WishlistItemDto>>.Failure(error);
        }

        public async Task<WishlistVoteResponseDto> ToggleVoteAsync(int wishlistRequestId, string userId, CancellationToken cancellationToken = default)
        {
            var request = await _db.WishlistRequests.AsNoTracking().FirstOrDefaultAsync(w => w.Id == wishlistRequestId, cancellationToken);

            if (request == null)
            {
                throw new KeyNotFoundException($"Could not find book request with ID of {wishlistRequestId}.");
            }

            if (request.Status is WishlistRequestStatus.Ordered or WishlistRequestStatus.Rejected or WishlistRequestStatus.InLibrary)
            {
                throw new Exception("Voting is no longer possible for this item.");
            }

            var userVote = await _db.WishlistVotes.FirstOrDefaultAsync(v => v.WishlistRequestId == wishlistRequestId && v.UserId == userId, cancellationToken);

            bool hasVoted;

            if (userVote != null)
            {
                _db.WishlistVotes.Remove(userVote);
                hasVoted = false;
            }
            else
            {
                var createdVote = new WishlistVote
                {
                    WishlistRequestId = wishlistRequestId,
                    UserId = userId,
                    VotedAt = DateTime.UtcNow
                };

                await _db.WishlistVotes.AddAsync(createdVote, cancellationToken);
                hasVoted = true;
            }

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                _db.ChangeTracker.Clear();
                hasVoted = await _db.WishlistVotes.AnyAsync(v => v.WishlistRequestId == wishlistRequestId && v.UserId == userId, cancellationToken);
            }

            var totalVotes = await _db.WishlistVotes.CountAsync(v => v.WishlistRequestId == wishlistRequestId, cancellationToken);

            return new WishlistVoteResponseDto(wishlistRequestId, totalVotes, hasVoted);


        }
    }
}
