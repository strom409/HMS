
namespace HRMS.BLL.Models.User
{
    public class UserRoleDto
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = null!;
        public bool? IsActive { get; set; }
    }
}
