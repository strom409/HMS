using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Application.DTOs.Order
{
    public class CreateOrderDto
    {
        public int PropertyId { get; set; }
        public OrderType Type { get; set; }
        public int? TableId { get; set; }
        public int? ReservationId { get; set; } // For Room Service
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
        public string? SpecialInstructions { get; set; }
    }

    public class PaymentDto
    {
        public int OrderId { get; set; }
        public PaymentMethod Mode { get; set; }
        public decimal Amount { get; set; }
    }
}
