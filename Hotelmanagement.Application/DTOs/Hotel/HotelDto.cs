namespace Hotelmanagement.Application.DTOs.Hotel
{
    public class HotelDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public int CategoryId { get; set; }
        public string? Category { get; set; }

        public string Address { get; set; } = null!;
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
