using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Entities
{
    public sealed class Hotel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
