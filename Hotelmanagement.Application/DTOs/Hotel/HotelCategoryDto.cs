using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.DTOs.Hotel
{
    public class HotelCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int HotelCount { get; set; } // Useful for dashboard stats
    }

    public class HotelCategoryCreateDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
