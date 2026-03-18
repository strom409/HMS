
namespace Hotelmanagement.Domain.Entities.Restaurants
{
    public class InventoryItem : BaseEntity
    {
        public string Name { get; set; } = null!;
        public decimal QuantityInStock { get; set; }
        public decimal CostPerUnit { get; set; }
    }
}
