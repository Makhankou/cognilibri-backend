using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Services;

namespace LibraryApp.Api.Services
{
    public class WishlistVoteService : IWishlistVoteService
    {
        private readonly LibraryAppDbContext _db;

        public WishlistVoteService(LibraryAppDbContext db)
        {
            this._db = db;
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
            } else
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
            } catch (DbUpdateException)
            {
                _db.ChangeTracker.Clear();
                hasVoted = await _db.WishlistVotes.AnyAsync(v => v.WishlistRequestId == wishlistRequestId && v.UserId == userId, cancellationToken);
            }

            var totalVotes = await _db.WishlistVotes.CountAsync(v => v.WishlistRequestId == wishlistRequestId, cancellationToken);

            return new WishlistVoteResponseDto(wishlistRequestId, totalVotes, hasVoted);

            
        }
    }
}
