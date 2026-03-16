namespace Hotelmanagement.Domain.Entities
{
    public sealed class Channel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!; // Booking.com, Expedia, etc.

        public string? ConfigurationJson { get; set; }
    }
}
