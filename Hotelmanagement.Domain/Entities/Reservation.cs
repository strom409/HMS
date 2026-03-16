using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities
{
    public sealed class Reservation
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; } = null!; // booking reference

        public int GuestId { get; set; }

        public Guest? Guest { get; set; }

        public int RoomId { get; set; }

        public Room? Room { get; set; }

        public DateTime CheckIn { get; set; }

        public DateTime CheckOut { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        public bool IsCancelled { get; set; }
    }
}
