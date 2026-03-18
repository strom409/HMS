using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Entities.Users;

public partial class UserRole
{
    [Key]
    public int RoleId { get; set; }

    [StringLength(50)]
    public string RoleName { get; set; } = null!;
    public bool? IsActive { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
