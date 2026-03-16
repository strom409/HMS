namespace Hotelmanagement.Application.DTOs.User
{
    public class UserProfileDto
    {
        public int UserId { get; set; }  // For update
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        //public required string Gender { get; set; }
        public required string ContactNumber { get; set; }
        public string? AlternativeContactNumber { get; set; }
        public DateOnly? BirthDate { get; set; }        
        public string? Address { get; set; }
        public string? ProfilePic { get; set; }
    }

}
