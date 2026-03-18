
namespace Hotelmanagement.Domain.Entities.Orders
{
    public class KitchenOrderTicket : BaseEntity
    {
        public int OrderId { get; set; }
        public int KotNumber { get; set; } // Auto-incrementing per day
        public DateTime? PrintedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsPrepared { get; set; }

        public ICollection<KotItem> Items { get; set; } = new List<KotItem>();
    }

    public class KotItem
    {
        public int Id { get; set; }
        public int KitchenOrderTicketId { get; set; }
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public bool IsPrepared { get; set; }

        public OrderItem OrderItem { get; set; } = null!;
    }
}
