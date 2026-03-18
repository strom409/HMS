
using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.DTOs.Hotel
{
    public class HotelCreateDto
    {
        [Required(ErrorMessage = "Hotel Name is mandatory")]
        [StringLength(200)]
        public string Name { get; set; } = null!;

        [StringLength(10, MinimumLength = 3)]
        public string? Code { get; set; }
        [Required(ErrorMessage = "Full Address is required")]
        [MaxLength(500)]
        public string? Address { get; set; }

        [Required(ErrorMessage = "City name is required")]
        public string? City { get; set; }

        [Required(ErrorMessage = "State/UT name is required")]
        public string? State { get; set; }
        public string? Country { get; set; } = "India"; // Default for J&K properties
        [Required(ErrorMessage = "Primary Contact Number is required")]
        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }

    public class HotelUpdateDto : HotelCreateDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }
}
