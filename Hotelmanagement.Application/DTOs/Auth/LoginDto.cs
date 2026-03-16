using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.DTOs.Auth
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string UserName { get; set; } = null!;
        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "The password must be between 6 and 30 characters long.")]
        [MaxLength(30, ErrorMessage = "The password must be between 6 and 30 characters long.")]
        public string Password { get; set; } = null!;
    }

    public class ResendVerificationEmailDto
    {
        [EmailAddress]
        public required string Email { get; set; }
    }
}
