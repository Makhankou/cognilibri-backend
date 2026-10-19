using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;

namespace LibraryApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private const int MaxPageSize = 100;
        private static readonly string[] AllowedSorts = ["recommended", "title", "newest"];
        private readonly LibraryAppDbContext _db;

        public WishlistController(LibraryAppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<WishlistItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<PagedResultDto<WishlistItemDto>>> GetWishlist(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 23,
            [FromQuery] string sort = "recommended",
            CancellationToken cancellationToken = default)
        {
            if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid pagination parameters",
                    Detail = $"Page must be at least 1 and pageSize must be between 1 and {MaxPageSize}."
                });
            }

            var normalizedSort = sort.Trim().ToLowerInvariant();
            if (!AllowedSorts.Contains(normalizedSort))
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid sort",
                    Detail = $"sort must be one of: {string.Join(", ", AllowedSorts)}."
                });
            }

            var offset = ((long)page - 1) * pageSize;
            if (offset > int.MaxValue)
            {
                return BadRequest(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid pagination parameters",
                    Detail = "The requested page is too large."
                });
            }
            
            // The Entra object id: stable per user, unlike the email or display name.
            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var openRequests = _db.WishlistRequests
                .AsNoTracking()
                .Where(r => r.Status == WishlistRequestStatus.Open);

            var totalCount = await openRequests.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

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
                .Skip((int)offset)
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

            return Ok(new PagedResultDto<WishlistItemDto>(
                items,
                totalCount,
                page,
                pageSize,
                totalPages));
        }

        [HttpPost]
        [ProducesResponseType(typeof(WishlistItemDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Create(
            [FromBody] CreateWishlistRequest request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.GetObjectId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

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
                    return Conflict(new ProblemDetails
                    {
                        Status = StatusCodes.Status409Conflict,
                        Title = "Already in the Wishlist",
                        Detail = $"A book with ISBN '{request.Isbn}' already exists in your wishlist."
                    });
                }
            }

            var newRequest = new WishlistRequest
            {
                Title = request.Title.Trim(),
                Author = request.Author.Trim(),
                Isbn = request.Isbn?.Trim(),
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

            return CreatedAtAction(nameof(GetWishlist), new { id = newRequest.Id }, createdDto);
        }
    }
}
