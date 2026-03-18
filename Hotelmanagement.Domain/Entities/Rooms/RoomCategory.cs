
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotelmanagement.Domain.Entities.Rooms
{
    public class RoomCategory : BaseEntity
    {
        [Required(ErrorMessage = "Property/Hotel selection is required")]
        public int HotelId { get; set; }            // Linked to Property
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 50 characters")]
        public string Name { get; set; } = null!;   // e.g., "Deluxe", "Presidential Suite"
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [Range(0.01, 1000000.00, ErrorMessage = "Base price must be a positive value")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }
        [Required]
        [Range(1, 20, ErrorMessage = "Max guests must be between 1 and 20")]
        public int MaxGuests { get; set; }

        // Navigation Properties
        [ForeignKey("HotelId")]
        public virtual Properties.Hotel? Hotel { get; set; }
        public virtual ICollection<Room> Rooms { get; set; } = new HashSet<Room>();

    }
}
