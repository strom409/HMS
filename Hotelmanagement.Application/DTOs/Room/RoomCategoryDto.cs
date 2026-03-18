using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.DTOs.Room
{
    public class RoomCategoryDto
    {
        public int Id { get; set; }
        public int HotelId { get; set; }
        public string? HotelName { get; set; } // Flattened from Hotel entity
        public required string Name { get; set; }   // e.g., Deluxe, Suite, Standard
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public int MaxGuests { get; set; }

    }

    public class RoomCategoryCreateDto
    {
        [Required(ErrorMessage = "Please select a Hotel")]
        public int HotelId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(1, 1000000)]
        public decimal BasePrice { get; set; }

        [Required]
        [Range(1, 20)]
        public int MaxGuests { get; set; }
    }

}
