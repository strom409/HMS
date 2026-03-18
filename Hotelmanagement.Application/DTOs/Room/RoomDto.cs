
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Application.DTOs.Room
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = null!;
        public int CategoryId { get; set; }
        public bool IsAvailable { get; set; } = true;   // For quick status checks
        public string? SetupDetails { get; set; }       // e.g., "King Bed, City View"
    }

    public class RoomDetailsDto : RoomDto
    {
        public string CategoryName { get; set; } = null!;
        public string? CategoryDescription { get; set; }
        public decimal BasePrice { get; set; }
    }

}
