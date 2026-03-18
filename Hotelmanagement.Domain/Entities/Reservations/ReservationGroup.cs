namespace Hotelmanagement.Domain.Entities.Reservations
{
    public class ReservationGroup : BaseEntity
    {
        public string GroupName { get; set; } = null!;  // e.g. Wedding / Company Trip

        public int? CorporateId { get; set; }
        public int? TravelAgentId { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
