using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Entities.Rooms
{
    public class Room : BaseEntity
    {
        [Required(ErrorMessage = "Room number is required")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "Room number must be between 1 and 20 characters")]
        [Display(Name = "Room Number")]
        public required string RoomNumber { get; set; }
        [Required(ErrorMessage = "Property/Hotel selection is required")]
        public int HotelId { get; set; }
        [Required(ErrorMessage = "Room Category is required")]
        public int CategoryId { get; set; }

        [StringLength(500, ErrorMessage = "Setup details cannot exceed 500 characters")]
        public string? SetupDetails { get; set; }        // e.g., "King Bed, City View"

        [Required]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be a positive value")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerNight { get; set; }
        [Required]
        public RoomStatus Status { get; set; } = RoomStatus.Available;
        // public bool IsAvailable { get; set; } = true;   // For quick status checks

        // Floor or Block identification is common in J&K resorts
        [StringLength(50)]
        public string? Floor { get; set; }

        // Navigation Properties
        [ForeignKey("CategoryId")]
        public virtual RoomCategory Category { get; set; } = null!;

        [ForeignKey("HotelId")]
        public virtual Properties.Hotel? Hotel { get; set; }
    }
}
