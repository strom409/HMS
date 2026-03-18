using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hotelmanagement.Domain.Entities.Guests;
using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Entities.Reservations
{
    public sealed class Reservation : BaseEntity
    {
        [Required]
        public string Code { get; set; } = null!;   // booking reference
        public int RoomId { get; set; }

        // Guest Info
        public int GuestId { get; set; }            // Link to Guest (The person who booked)
        //public string GuestName { get; set; } = null!;
        //public string GuestEmail { get; set; } = null!;
        //public string GuestPhone { get; set; } = null!;
        public int Adults { get; set; }
        public int Children { get; set; }

        [NotMapped]
        public int TotalGuests => Adults + Children;

        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; } // Pending, Confirmed, CheckedOut, Cancelled
        public bool IsCancelled { get; set; }

        // ✅ Group support
        public int? ReservationGroupId { get; set; }
        public ReservationGroup? ReservationGroup { get; set; }


        public Room? Room { get; set; }
        public Guest Guest { get; set; } = null!;

    }
}
