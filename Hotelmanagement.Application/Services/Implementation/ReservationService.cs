using AutoMapper;
using Hotelmanagement.Application.DTOs.Reservation;
using Hotelmanagement.Application.Services.Interface;
using Hotelmanagement.Domain.Entities.Reservations;
using Hotelmanagement.Domain.Repositories.Hotels;

namespace Hotelmanagement.Application.Services.Implementation
{
    public sealed class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IMapper _mapper;

        public ReservationService(IReservationRepository reservationRepository, IMapper mapper)
        {
            _reservationRepository = reservationRepository;
            _mapper = mapper;
        }

        public async Task<ReservationReadDto> CreateAsync(ReservationCreateDto dto, CancellationToken cancellationToken = default)
        {
            var entity = _mapper.Map<Reservation>(dto);
            entity.Code = $"BK-{Guid.NewGuid():N}".ToUpperInvariant();
            var created = await _reservationRepository.AddAsync(entity, cancellationToken).ConfigureAwait(false);
            return _mapper.Map<ReservationReadDto>(created);
        }

        public async Task<ReservationReadDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var r = await _reservationRepository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            return r is null ? null : _mapper.Map<ReservationReadDto>(r);
        }

        public async Task<IEnumerable<ReservationReadDto>> GetByGuestAsync(int guestId, CancellationToken cancellationToken = default)
        {
            var list = await _reservationRepository.GetByGuestAsync(guestId, cancellationToken).ConfigureAwait(false);
            return list.Select(r => _mapper.Map<ReservationReadDto>(r));
        }

        public async Task<bool> CancelAsync(string code, CancellationToken cancellationToken = default)
        {
            var existing = await _reservationRepository.GetByCodeAsync(code, cancellationToken).ConfigureAwait(false);
            if (existing is null) return false;
            existing.IsCancelled = true;
            await _reservationRepository.UpdateAsync(existing, cancellationToken).ConfigureAwait(false);
            return true;
        }
    }
}
