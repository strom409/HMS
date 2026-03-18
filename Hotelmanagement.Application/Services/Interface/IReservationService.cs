using Hotelmanagement.Application.DTOs.Reservation;

namespace Hotelmanagement.Application.Services.Interface
{
    public interface IReservationService
    {
        Task<ReservationReadDto> CreateAsync(ReservationCreateDto dto, CancellationToken cancellationToken = default);
        Task<ReservationReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<ReservationReadDto>> GetByGuestAsync(int guestId, CancellationToken cancellationToken = default);
        Task<bool> CancelAsync(string code, CancellationToken cancellationToken = default);
    }
}
