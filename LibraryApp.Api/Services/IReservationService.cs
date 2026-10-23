using LibraryApp.Api.Dtos;

namespace LibraryApp.Api.Services
{
    public interface IReservationService
    {
        Task<ServiceResult<ReservationDto>> CreateAsync(
            CreateReservationRequest request,
            string userId,
            CancellationToken cancellationToken);
    }
}
