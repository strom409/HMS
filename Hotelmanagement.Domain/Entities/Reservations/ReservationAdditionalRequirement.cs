namespace Hotelmanagement.Domain.Entities.Reservations
{
    public class ReservationAdditionalRequirement
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!; // Heater, Extra Bed, Food, etc.
        public bool IsActive { get; set; } = true; // For soft deletion and management of requirements
    }
}
