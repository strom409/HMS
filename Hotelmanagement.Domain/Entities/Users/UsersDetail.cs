namespace Hotelmanagement.Domain.Entities.Users;

public partial class UsersDetail : BaseEntity
{
    public int UserId { get; set; }
    public string Gender { get; set; } = null!;
    public DateOnly BirthDate { get; set; }
    public string? AlternativeContactNumber { get; set; }
    public string? Address { get; set; }

    public virtual User? CreatedByNavigation { get; set; }
    public virtual User User { get; set; } = null!;
}
