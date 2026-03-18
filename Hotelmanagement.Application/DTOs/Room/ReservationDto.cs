
namespace Hotelmanagement.Application.DTOs.Room
{
    public class ReservationDto
    {
        public int RoomId { get; set; }
        public string GuestName { get; set; } = null!;
        public string GuestEmail { get; set; } = null!;
        public string GuestPhone { get; set; } = null!;
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        // ✅ Guest Info
        public int Adults { get; set; }
        public int Children { get; set; }

        // ✅ Optional
        public List<int>? RequirementIds { get; set; }
    }
}
