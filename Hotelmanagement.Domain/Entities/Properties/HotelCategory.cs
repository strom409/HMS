using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Entities.Properties
{
    public class HotelCategory : BaseEntity
    {
        [Required(ErrorMessage = "Category name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 50 characters")]
        public string Name { get; set; } = null!;   // e.g., "5-Star", "Heritage", "Houseboat"

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        // --- Navigation Properties ---

        /// <summary>
        /// One Category can have many Hotels (e.g., many hotels can be '3-Star')
        /// </summary>
        public virtual ICollection<Hotel> Hotels { get; set; } = new HashSet<Hotel>();
    }
}
