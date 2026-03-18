using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Entities.Restaurants
{
    public sealed class RestaurantTable
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string TableNumber { get; set; } = null!;
        public int Capacity { get; set; }
        public TableStatus Status { get; set; } // Available, Occupied, Reserved, Dirty
        public bool IsOccupied { get; set; }
    }
}
