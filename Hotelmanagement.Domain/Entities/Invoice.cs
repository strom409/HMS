using System.ComponentModel.DataAnnotations.Schema;
using Hotelmanagement.Domain.Entities.Reservations;

namespace Hotelmanagement.Domain.Entities
{
    public sealed class Invoice
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public Reservation? Reservation { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public DateTime IssuedAt { get; set; } = DateTime.Now;
    }
}
