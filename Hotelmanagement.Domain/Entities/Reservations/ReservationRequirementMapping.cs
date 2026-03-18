namespace Hotelmanagement.Domain.Entities.Reservations
{
    public class ReservationRequirementMapping
    {
        public int Id { get; set; }

        public int ReservationId { get; set; }
        public int RequirementId { get; set; }
        public DateTime? CreatedDate { get; set; }


        public Reservation Reservation { get; set; } = null!;
        public ReservationAdditionalRequirement Requirement { get; set; } = null!;
    }
}
