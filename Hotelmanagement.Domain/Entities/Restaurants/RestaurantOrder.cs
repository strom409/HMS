using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities.Restaurants
{
    public sealed class RestaurantOrder
    {
        public int Id { get; set; }
        public int? ReservationId { get; set; }
        public int TableId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
    }
}
