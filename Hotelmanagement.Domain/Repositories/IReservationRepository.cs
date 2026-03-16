using Hotelmanagement.Domain.Entities;

namespace Hotelmanagement.Domain.Repositories
{
    public interface IReservationRepository
    {
        Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<Reservation>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Reservation> AddAsync(Reservation entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(Reservation entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(Reservation entity, CancellationToken cancellationToken = default);
        Task<Reservation?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
        Task<IEnumerable<Reservation>> GetByGuestAsync(int guestId, CancellationToken cancellationToken = default);
    }
}
