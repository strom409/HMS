using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Domain.Enums
{
    public enum UserRoleEnum
    {
        [Display(Name = "SuperAdmin")]
        SuperAdmin = 1,
        [Display(Name = "Admin")]
        Admin = 2,
        [Display(Name = "Employee")]
        Employee = 3,
        [Display(Name = "Customer")]
        Customer = 4
    }

    public enum GenderEnum
    {
        [Display(Name = "Male")]
        Male = 1,
        [Display(Name = "Female")]
        Female = 2,
        [Display(Name = "Other")]
        Other = 3
    }

    //enum('Active','Inactive','Resigned','Terminated')
    public enum EmployeeStatusEnum
    {
        [Display(Name = "Active")]
        Active = 1,
        [Display(Name = "Inactive")]
        Inactive = 2,
        [Display(Name = "Resigned")]
        Resigned = 3,
        [Display(Name = "Terminated")]
        Terminated = 4
    }


}
