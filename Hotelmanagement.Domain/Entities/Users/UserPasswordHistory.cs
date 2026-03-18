using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Entities.Users;

public partial class UserPasswordHistory
{
    public int Id { get; set; }
    [Required]
    public int UserId { get; set; }
    public string PasswordHash { get; set; } = null!;
    public string PasswordSalt { get; set; } = null!;
    public DateTime? CreatedDate { get; set; }

    public virtual User User { get; set; } = null!;
}
