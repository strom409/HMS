using Hotelmanagement.Application.Validators;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.DTOs.User
{
    public class UserRequestDto
    {
        public int UserId { get; set; }
        [MaxLength(50)]
        public required string FirstName { get; set; }
        [MaxLength(50)]
        public required string LastName { get; set; }
        [EmailAddress]
        [MaxLength(100)]
        public required string Email { get; set; }
        [Required]
        public int UserRole { get; set; }
        public required string ContactNumber { get; set; }
        public string? AlternativeContactNumber { get; set; }
        public required string Gender { get; set; }
        public DateOnly BirthDate { get; set; }
        [Required]
        public int DepartmentId { get; set; }
        public int? DesignationId { get; set; }
        [Required]
        public DateOnly? DateOfJoining { get; set; }
        public string? Status { get; set; }
        public decimal Salary { get; set; }
        public string? WorkLocation { get; set; }
        public string? Address { get; set; }


        [AllowedExtensions([".jpg", ".jpeg", ".png", ".gif"])] // Validate file extension
        [MaxFileSize(5 * 1024 * 1024)] // 5MB limit (adjust as needed)
        public IFormFile? ProfilePicture { get; set; } // For the uploaded file
        public string? ProfilePic { get; set; }

    }
}
