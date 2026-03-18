
namespace Hotelmanagement.Application.DTOs.Order
{
    public class TableDto
    {
        public string TableNumber { get; set; } = null!;
        public int Capacity { get; set; }
    }

    public class MenuItemDto
    {
        public string Name { get; set; } = null!;
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
    }
}
