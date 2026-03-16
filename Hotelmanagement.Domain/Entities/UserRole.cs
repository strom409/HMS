
namespace Hotelmanagement.Domain.Entities;

public partial class UserRole : BaseEntity
{
    public string RoleName { get; set; } = null!;
    public bool? IsActive { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
