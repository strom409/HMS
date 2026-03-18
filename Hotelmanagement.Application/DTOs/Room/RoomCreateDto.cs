using System.ComponentModel.DataAnnotations;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Application.DTOs.Room
{
    public class RoomCreateDto
    {
        [Required]
        [MaxLength(20)]
        public string RoomNumber { get; set; } = null!;
        [Required]
        public int HotelId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        [Range(1, 100000)]
        public decimal PricePerNight { get; set; }
        [MaxLength(500)]
        public string? SetupDetails { get; set; }
        public RoomStatus Status { get; set; } = RoomStatus.Available;
    }

    public class RoomUpdateDto : RoomCreateDto
    {
        public int Id { get; set; }
    }
}
