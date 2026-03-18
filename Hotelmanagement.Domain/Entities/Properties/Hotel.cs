using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hotelmanagement.Domain.Entities.Rooms;

namespace Hotelmanagement.Domain.Entities.Properties
{
    public class Hotel : BaseEntity
    {
        [Required(ErrorMessage = "Hotel Code is required")]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "Code must be between 3-10 characters")]
        [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Code must be Alphanumeric Uppercase")]
        public string Code { get; set; } = null!;          // Unique (HOTEL01)
        [Required(ErrorMessage = "Hotel Name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = null!;          // e.g., "Grand Plaza New York"
        [Required]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(500, ErrorMessage = "Address is too long")]
        public string Address { get; set; } = null!;
        [Required(ErrorMessage = "City is required")]
        [StringLength(100)]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "State is required")]
        [StringLength(100)]
        public string State { get; set; } = null!;
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [StringLength(20)]
        public string? ContactNumber { get; set; }
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(150)]
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;


        // Navigation
        // In Hotel.cs
        [ForeignKey("CategoryId")]
        public virtual HotelCategory? HotelCategory { get; set; }
        public virtual ICollection<RoomCategory> Categories { get; set; } = new HashSet<RoomCategory>();
        public virtual ICollection<Room> Rooms { get; set; } = new HashSet<Room>();
    }
}
