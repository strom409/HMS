using Hotelmanagement.Domain.Entities.Restaurants;

namespace Hotelmanagement.Domain.Entities.Orders
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
        public string? SpecialInstructions { get; set; } // e.g., "No spicy"
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }

        public MenuItem MenuItem { get; set; } = null!;
    }
}
