using LibraryApp.Api.Data;
using LibraryApp.Api.Data.Models;
using LibraryApp.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Api.Services
{
    public class ReservationService : IReservationService
    {
        // Must match maxLoanDays in the frontend's Check out modal.
        private const int MaxLoanDays = 30;

        // "Today" for the return date: the frontend sends the user's local date,
        // and the server runs in UTC. The offices are in Lithuania and Poland.
        private static readonly TimeZoneInfo OfficeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Vilnius");

        private readonly LibraryAppDbContext _db;

        public ReservationService(LibraryAppDbContext db)
        {
            _db = db;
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

            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, OfficeTimeZone).DateTime);

            if (plannedReturnDate < today)
            {
                return Invalid("The planned return date can't be in the past.");
            }

            if (plannedReturnDate > today.AddDays(MaxLoanDays))
            {
                return Invalid($"The planned return date can be at most {MaxLoanDays} days from today.");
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

        // Reserved or borrowed: both are a reservation that hasn't been returned.
        private Task<bool> IsReservedAsync(int bookItemId, CancellationToken cancellationToken)
        {
            return _db.Reservations.AnyAsync(
                r => r.BookItemId == bookItemId && r.ReturnedAt == null,
                cancellationToken);
        }

        private static ServiceResult<ReservationDto> Invalid(string detail)
        {
            return ServiceResult<ReservationDto>.Failure(new ServiceError(
                ServiceErrorType.Validation,
                "Invalid reservation",
                detail));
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
    }
}
