using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Entities.Orders
{
    public class Order
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public OrderType OrderType { get; set; }

        // 👤 Who ordered
        public int? ProfileId { get; set; }

        // Table (for dine-in)
        public int? TableId { get; set; }
        public int? ReservationId { get; set; } // Linked if Room Service "Bill to Room"
        public int? RoomId { get; set; }        // Room (for room service)

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
       // public ICollection<KitchenOrderTicket> Kots { get; set; } = new List<KitchenOrderTicket>();
    }
}
