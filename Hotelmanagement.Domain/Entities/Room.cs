using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities
{
    public sealed class Room
    {
        public int Id { get; set; }

        [Required]
        public string Number { get; set; } = null!;

        public string? Type { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerNight { get; set; }

        public int HotelId { get; set; }

        public Hotel? Hotel { get; set; }
    }
}
