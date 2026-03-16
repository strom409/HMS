namespace Hotelmanagement.Application.DTOs.User
{
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string UserRole { get; set; } = null!;
        public string ContactNumber { get; set; } = null!; 
        public string? AlternativeContactNumber { get; set; }
        // public string PasswordSalt { get; set; } = null!;
        // public string PasswordHash { get; set; } = null!;

        public string Gender { get; set; } = null!;
        public DateOnly BirthDate { get; set; }

        public string? Address { get; set; }
        public string? ProfilePic { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsVerified { get; set; }

    }

    public class EmployeeDrowdownDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
