using Microsoft.EntityFrameworkCore;
using Hotelmanagement.Infrastructure.Data;
using Hotelmanagement.Domain.Entities.Reservations;
using Hotelmanagement.Domain.Repositories.Hotels;

namespace Hotelmanagement.Infrastructure.Repositories.Hotels
{
    public sealed class ReservationRepository(AppDbContext db) : IReservationRepository
    {
        private readonly AppDbContext _db = db;

        public async Task<Reservation> AddAsync(Reservation entity, CancellationToken cancellationToken = default)
        {
            _db.Reservations.Add(entity);
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return entity;
        }

        public async Task DeleteAsync(Reservation entity, CancellationToken cancellationToken = default)
        {
            _db.Reservations.Remove(entity);
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        public async Task<IEnumerable<Reservation>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Reservations.AsNoTracking().ToListAsync(cancellationToken).ConfigureAwait(false);
        }

        public async Task<Reservation?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Reservations.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false);
        }

        public async Task<Reservation?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        {
            return await _db.Reservations.AsNoTracking().FirstOrDefaultAsync(r => r.Code == code, cancellationToken).ConfigureAwait(false);
        }

        public async Task<IEnumerable<Reservation>> GetByGuestAsync(int guestId, CancellationToken cancellationToken = default)
        {
            return await _db.Reservations.AsNoTracking().Where(r => r.GuestId == guestId).ToListAsync(cancellationToken).ConfigureAwait(false);
        }

        public async Task UpdateAsync(Reservation entity, CancellationToken cancellationToken = default)
        {
            _db.Reservations.Update(entity);
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
