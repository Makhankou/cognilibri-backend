using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Api.Extensions;

namespace LibraryApp.Api.Services
{
    public class ReservationService : IReservationService
    {
        // Must match maxLoanDays in the frontend's Check out modal.
        private const int MaxLoanDays = 30;
        // "Due soon" on the Dashboard. Must match the frontend's "within 3 days" caption.
        private const int DueSoonDays = 3;
        private const int MonthsInYear = 12;
        private const int TopCategoryCount = 5;
        // The only status filter: the Dashboard's My reservations card lists books not yet returned.
        private const string BorrowedStatus = "borrowed";
        private static readonly string[] AllowedSorts = ["recent", "oldest", "title", "return-date"];

        // "Today" for the return date: the frontend sends the user's local date,
        // and the server runs in UTC. The offices are in Lithuania and Poland.
        private static readonly TimeZoneInfo OfficeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Vilnius");

        private readonly LibraryAppDbContext _db;

        public ReservationService(LibraryAppDbContext db)
        {
            _db = db;
        }

        public async Task<ServiceResult<PagedResultDto<ReservationListItemDto>>> GetForUserAsync(
            string userId,
            int page,
            int pageSize,
            string sort,
            string? status,
            CancellationToken cancellationToken)
        {
            var pagingError = Paging.Validate(page, pageSize);
            if (pagingError is not null)
            {
                return ServiceResult<PagedResultDto<ReservationListItemDto>>.Failure(pagingError);
            }

            var normalizedSort = sort.Trim().ToLowerInvariant();
            if (!AllowedSorts.Contains(normalizedSort))
            {
                return ServiceResult<PagedResultDto<ReservationListItemDto>>.Failure(new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid sort",
                    $"sort must be one of: {string.Join(", ", AllowedSorts)}."));
            }

            var normalizedStatus = status?.Trim().ToLowerInvariant();
            if (normalizedStatus is not null && normalizedStatus != BorrowedStatus)
            {
                return ServiceResult<PagedResultDto<ReservationListItemDto>>.Failure(new ServiceError(
                    ServiceErrorType.Validation,
                    "Invalid status",
                    $"status must be: {BorrowedStatus}."));
            }

            var reservations = _db.Reservations
                .AsNoTracking()
                .Where(r => r.UserId == userId);

            if (normalizedStatus == BorrowedStatus)
            {
                reservations = reservations.Where(r => r.ReturnedAt == null);
            }

            var totalCount = await reservations.CountAsync(cancellationToken);

            // Sorted on the entity, before the projection: EF can't sort on a record's
            // constructor arguments. Id is the final tiebreaker so pages don't overlap.
            var sorted = normalizedSort switch
            {
                "oldest" => reservations
                    .OrderBy(r => r.ReservedAt)
                    .ThenBy(r => r.Id),
                "title" => reservations
                    .OrderBy(r => r.BookItem.Book.Title)
                    .ThenBy(r => r.Id),
                "return-date" => reservations
                    .OrderBy(r => r.PlannedReturnDate)
                    .ThenBy(r => r.BookItem.Book.Title)
                    .ThenBy(r => r.Id),
                _ => reservations // recent
                    .OrderByDescending(r => r.ReservedAt)
                    .ThenByDescending(r => r.Id)
            };

            var rows = await SelectRows(sorted
                    .Skip(Paging.Skip(page, pageSize))
                    .Take(pageSize))
                .ToListAsync(cancellationToken);

            return ServiceResult<PagedResultDto<ReservationListItemDto>>.Success(
                Paging.Create(rows.Select(ToListItem).ToList(), totalCount, page, pageSize));
        }

        // The Dashboard's tiles and due banner.
        public async Task<ReservationSummaryDto> GetSummaryAsync(string userId, CancellationToken cancellationToken)
        {
            var today = ToOfficeDate(DateTimeOffset.UtcNow);

            // A user has only a few borrowed books, so they are counted in memory.
            var borrowed = await _db.Reservations
                .AsNoTracking()
                .Where(r => r.UserId == userId && r.ReturnedAt == null)
                .OrderBy(r => r.PlannedReturnDate)
                .ThenBy(r => r.Id)
                .Select(r => new { r.BookItem.Book.Title, r.PlannedReturnDate })
                .ToListAsync(cancellationToken);

            var loans = borrowed
                .Select(r => new DueLoanDto(r.Title, r.PlannedReturnDate.DayNumber - today.DayNumber))
                .ToList();

            var mostUrgent = loans.FirstOrDefault();
            var isUrgent = mostUrgent is not null && mostUrgent.DaysLeft <= DueSoonDays;

            var thisYearStart = OfficeYearStart(today.Year);
            var lastYearStart = OfficeYearStart(today.Year - 1);
            var returned = _db.Reservations
                .AsNoTracking()
                .Where(r => r.UserId == userId && r.ReturnedAt != null);

            var readThisYear = await returned.CountAsync(r => r.ReturnedAt >= thisYearStart, cancellationToken);
            var readLastYear = await returned.CountAsync(
                r => r.ReturnedAt >= lastYearStart && r.ReturnedAt < thisYearStart,
                cancellationToken);

            return new ReservationSummaryDto(
                loans.Count,
                loans.Count(l => l.DaysLeft >= 0 && l.DaysLeft <= DueSoonDays),
                loans.Count(l => l.DaysLeft < 0),
                readThisYear,
                readLastYear,
                isUrgent ? mostUrgent : null);
        }

        // The Dashboard's Books read per month and Favorite categories charts.
        public async Task<ReadingStatsDto> GetReadingStatsAsync(string userId, CancellationToken cancellationToken)
        {
            var year = ToOfficeDate(DateTimeOffset.UtcNow).Year;
            var yearStart = OfficeYearStart(year);
            var returnedThisYear = _db.Reservations
                .AsNoTracking()
                .Where(r => r.UserId == userId && r.ReturnedAt >= yearStart);

            // Grouped in memory because the month must be the office month, which
            // SQL can't work out from a UTC time. A user returns only a few books a year.
            var returnDates = await returnedThisYear
                .Select(r => r.ReturnedAt!.Value)
                .ToListAsync(cancellationToken);

            var booksPerMonth = new int[MonthsInYear];
            foreach (var returnedAt in returnDates)
            {
                booksPerMonth[ToOfficeDate(returnedAt).Month - 1]++;
            }

            var topCategories = await returnedThisYear
                .SelectMany(r => r.BookItem.Book.Categories)
                .GroupBy(c => c.Name)
                // Sorted before mapping to the DTO: EF can't order by a record's constructor arguments.
                .Select(g => new { Name = g.Key, BookCount = g.Count() })
                .OrderByDescending(c => c.BookCount)
                .ThenBy(c => c.Name)
                .Take(TopCategoryCount)
                .Select(c => new CategoryCountDto(c.Name, c.BookCount))
                .ToListAsync(cancellationToken);

            return new ReadingStatsDto(year, booksPerMonth, topCategories);
        }

        public async Task<ServiceResult<ReservationDto>> CreateAsync(
            CreateReservationRequest request,
            string userId,
            CancellationToken cancellationToken)
        {
            var itemCode = ItemCode.Normalize(request.ItemCode);

            if (itemCode is null)
            {
                return Invalid("Enter the item serial number as it is on the label, e.g. K7M-2X9R.");
            }

            if (!ItemCode.HasValidCheckCharacter(itemCode))
            {
                return Invalid("This item serial number isn't valid. Check it for typos.");
            }

            // [Required] on the request guarantees these values.
            var bookId = request.BookId!.Value;
            var locationId = request.LocationId!.Value;
            var plannedReturnDate = request.PlannedReturnDate!.Value;

            var dateError = CheckPlannedReturnDate(plannedReturnDate);
            if (dateError is not null)
            {
                return ServiceResult<ReservationDto>.Failure(dateError);
            }

            if (!await _db.Books.AnyAsync(b => b.Id == bookId, cancellationToken))
            {
                return NotFound("Book not found", "This book doesn't exist or has been removed.");
            }

            if (!await _db.Locations.AnyAsync(l => l.Id == locationId && !l.IsDeleted, cancellationToken))
            {
                return NotFound("Office not found", "This office doesn't exist or has been removed.");
            }

            var item = await _db.BookItems
                .AsNoTracking()
                .Where(i => i.ItemCode == itemCode)
                .Select(i => new { i.Id, i.BookId, i.LocationId, LocationName = i.Location.Name })
                .FirstOrDefaultAsync(cancellationToken);

            if (item is null)
            {
                return NotFound("Copy not found", "No copy has this item serial number. Check it for typos.");
            }

            if (item.BookId != bookId)
            {
                return Invalid("This item serial number belongs to a copy of another book.");
            }

            if (item.LocationId != locationId)
            {
                return Invalid($"This copy is kept at the {item.LocationName} office. Reserve it there.");
            }

            if (await IsReservedAsync(item.Id, cancellationToken))
            {
                return AlreadyReserved();
            }

            var reservation = new Reservation
            {
                BookItemId = item.Id,
                UserId = userId,
                PlannedReturnDate = plannedReturnDate
            };
            _db.Reservations.Add(reservation);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Rare case: someone reserved the same copy at the same moment,
                // and the unique index on active reservations blocked this insert.
                if (await IsReservedAsync(item.Id, cancellationToken))
                {
                    return AlreadyReserved();
                }

                throw;
            }

            return ServiceResult<ReservationDto>.Success(new ReservationDto(reservation.Id));
        }

        // Changes the planned return date, under the same rules as a new reservation.
        public async Task<ServiceResult<ReservationListItemDto>> UpdateAsync(
            int id,
            UpdateReservationRequest request,
            string userId,
            CancellationToken cancellationToken)
        {
            var reservation = await FindOwnAsync(id, userId, cancellationToken);
            if (reservation is null)
            {
                return ReservationNotFound();
            }

            if (reservation.ReturnedAt is not null)
            {
                return AlreadyReturned();
            }

            // [Required] on the request guarantees the value.
            var plannedReturnDate = request.PlannedReturnDate!.Value;

            var dateError = CheckPlannedReturnDate(plannedReturnDate);
            if (dateError is not null)
            {
                return ServiceResult<ReservationListItemDto>.Failure(dateError);
            }

            reservation.PlannedReturnDate = plannedReturnDate;
            await _db.SaveChangesAsync(cancellationToken);

            return ServiceResult<ReservationListItemDto>.Success(await GetListItemAsync(id, cancellationToken));
        }

        // Another user's reservation is "not found" too, so ids don't reveal
        // whether someone else has one.
        private Task<Reservation?> FindOwnAsync(int id, string userId, CancellationToken cancellationToken)
        {
            return _db.Reservations.FirstOrDefaultAsync(
                r => r.Id == id && r.UserId == userId,
                cancellationToken);
        }

        private async Task<ReservationListItemDto> GetListItemAsync(int id, CancellationToken cancellationToken)
        {
            var row = await SelectRows(_db.Reservations.AsNoTracking().Where(r => r.Id == id))
                .SingleAsync(cancellationToken);

            return ToListItem(row);
        }

        // Confirm in the Check in modal: returns the copy and saves the rating and review.
        public async Task<ServiceResult<ReservationListItemDto>> CheckInAsync(
            int id,
            CheckInReservationRequest request,
            string userId,
            string? authorName,
            CancellationToken cancellationToken)
        {
            var rating = request.Rating;
            var review = request.Review.ToPlainText();

            // EnableRetryOnFailure (Program.cs) refuses a user transaction unless the
            // whole unit runs through the execution strategy, so it retries as one.
            var strategy = _db.Database.CreateExecutionStrategy();
            var error = await strategy.ExecuteAsync<ServiceError?>(async () =>
            {
                // A retry starts clean, so the review isn't added twice.
                _db.ChangeTracker.Clear();
                await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

                // The WHERE makes it atomic: of two Confirms racing, only one still
                // finds ReturnedAt null, so the rating is counted once.
                var checkedIn = await _db.Reservations
                    .Where(r => r.Id == id && r.UserId == userId && r.ReturnedAt == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReturnedAt, DateTimeOffset.UtcNow),
                        cancellationToken);

                if (checkedIn == 0)
                {
                    var exists = await _db.Reservations
                        .AnyAsync(r => r.Id == id && r.UserId == userId, cancellationToken);
                    return exists ? AlreadyReturned().Error : ReservationNotFound().Error;
                }

                var bookId = await _db.Reservations
                    .Where(r => r.Id == id)
                    .Select(r => r.BookItem.BookId)
                    .SingleAsync(cancellationToken);

                if (rating is not null || review is not null)
                {
                    _db.BookReviews.Add(new BookReview
                    {
                        BookId = bookId,
                        ReservationId = id,
                        UserId = userId,
                        AuthorName = authorName,
                        Rating = rating,
                        Comment = review
                    });
                    await _db.SaveChangesAsync(cancellationToken);
                }

                if (rating is int value)
                {
                    // Book.Rating is a stored average (seeded books have no review rows),
                    // so it is updated incrementally, in SQL, to survive concurrent check-ins.
                    await _db.Books
                        .Where(b => b.Id == bookId)
                        .ExecuteUpdateAsync(s => s
                            .SetProperty(b => b.Rating,
                                b => ((b.Rating ?? 0) * b.RatingCount + value) / (b.RatingCount + 1))
                            .SetProperty(b => b.RatingCount, b => b.RatingCount + 1),
                            cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
                return null;
            });

            return error is not null
                ? ServiceResult<ReservationListItemDto>.Failure(error)
                : ServiceResult<ReservationListItemDto>.Success(await GetListItemAsync(id, cancellationToken));
        }

        // What a list row needs, loaded in one query. The status and return date
        // are worked out afterwards in ToListItem.
        private static IQueryable<ReservationRow> SelectRows(IQueryable<Reservation> reservations)
        {
            return reservations.Select(r => new ReservationRow(
                r.Id,
                r.BookItem.BookId,
                r.BookItem.Book.Title,
                r.BookItem.Book.Author,
                // An uploaded cover wins over a stored external URL.
                r.BookItem.Book.Cover != null
                    ? "/api/books/" + r.BookItem.BookId + "/cover"
                    : r.BookItem.Book.CoverUrl,
                r.BookItem.Book.RatingCount > 0 ? r.BookItem.Book.Rating : null,
                r.BookItem.Location.Name,
                r.ReservedAt,
                r.PlannedReturnDate,
                r.ReturnedAt));
        }

        // Runs in memory: converting ReturnedAt to an office date can't be translated to SQL.
        private static ReservationListItemDto ToListItem(ReservationRow row)
        {
            return new ReservationListItemDto(
                row.Id,
                row.BookId,
                row.Title,
                row.Authors,
                row.CoverUrl,
                row.Rating,
                row.Office,
                row.ReturnedAt is null ? "Borrowed" : "Returned",
                row.ReservedAt,
                row.ReturnedAt is null ? row.PlannedReturnDate : ToOfficeDate(row.ReturnedAt.Value));
        }

        private static ServiceError? CheckPlannedReturnDate(DateOnly plannedReturnDate)
        {
            var today = ToOfficeDate(DateTimeOffset.UtcNow);

            if (plannedReturnDate < today)
            {
                return InvalidError("The planned return date can't be in the past.");
            }

            if (plannedReturnDate > today.AddDays(MaxLoanDays))
            {
                return InvalidError($"The planned return date can be at most {MaxLoanDays} days from today.");
            }

            return null;
        }

        private static DateOnly ToOfficeDate(DateTimeOffset moment)
        {
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, OfficeTimeZone).DateTime);
        }

        // 1 January 00:00 in office time, so a book returned just after midnight
        // on New Year's Day counts for the new year.
        private static DateTimeOffset OfficeYearStart(int year)
        {
            var midnight = new DateTime(year, 1, 1);
            return new DateTimeOffset(midnight, OfficeTimeZone.GetUtcOffset(midnight));
        }

        // Reserved or borrowed: both are a reservation that hasn't been returned.
        private Task<bool> IsReservedAsync(int bookItemId, CancellationToken cancellationToken)
        {
            return _db.Reservations.AnyAsync(
                r => r.BookItemId == bookItemId && r.ReturnedAt == null,
                cancellationToken);
        }

        private static ServiceResult<ReservationDto> Invalid(string detail)
        {
            return ServiceResult<ReservationDto>.Failure(InvalidError(detail));
        }

        private static ServiceError InvalidError(string detail)
        {
            return new ServiceError(ServiceErrorType.Validation, "Invalid reservation", detail);
        }

        private static ServiceResult<ReservationDto> NotFound(string title, string detail)
        {
            return ServiceResult<ReservationDto>.Failure(new ServiceError(ServiceErrorType.NotFound, title, detail));
        }

        private static ServiceResult<ReservationDto> AlreadyReserved()
        {
            return ServiceResult<ReservationDto>.Failure(new ServiceError(
                ServiceErrorType.Conflict,
                "Copy not available",
                "This copy is already reserved or borrowed."));
        }

        private static ServiceResult<ReservationListItemDto> ReservationNotFound()
        {
            return ServiceResult<ReservationListItemDto>.Failure(new ServiceError(
                ServiceErrorType.NotFound,
                "Reservation not found",
                "This reservation doesn't exist."));
        }

        private static ServiceResult<ReservationListItemDto> AlreadyReturned()
        {
            return ServiceResult<ReservationListItemDto>.Failure(new ServiceError(
                ServiceErrorType.Conflict,
                "Already returned",
                "This book has already been returned."));
        }

        private sealed record ReservationRow(
            int Id,
            int BookId,
            string Title,
            string Authors,
            string? CoverUrl,
            double? Rating,
            string Office,
            DateTimeOffset ReservedAt,
            DateOnly PlannedReturnDate,
            DateTimeOffset? ReturnedAt);
    }
}
