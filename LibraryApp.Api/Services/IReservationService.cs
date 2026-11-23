using LibraryApp.Api.Dtos;
using LibraryApp.Api.Requests;

namespace LibraryApp.Api.Services
{
    public interface IReservationService
    {
        Task<ServiceResult<PagedResultDto<ReservationListItemDto>>> GetForUserAsync(
            string userId,
            int page,
            int pageSize,
            string sort,
            string? status,
            CancellationToken cancellationToken);

        Task<ReservationSummaryDto> GetSummaryAsync(string userId, CancellationToken cancellationToken);

        Task<ReadingStatsDto> GetReadingStatsAsync(string userId, CancellationToken cancellationToken);

        Task<ServiceResult<ReservationDto>> CreateAsync(
            CreateReservationRequest request,
            string userId,
            string? userEmail,
            string? userName,
            CancellationToken cancellationToken);

        Task<ServiceResult<ReservationListItemDto>> UpdateAsync(
            int id,
            UpdateReservationRequest request,
            string userId,
            CancellationToken cancellationToken);

        Task<ServiceResult<ReservationListItemDto>> CheckInAsync(
            int id,
            CheckInReservationRequest request,
            string userId,
            string? authorName,
            CancellationToken cancellationToken);
    }
}
