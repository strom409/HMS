using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Common
{
    internal class EnumHelper
    {
    }
    public enum UserRoleEnum
    {
        [Display(Name = "SuperAdmin")]
        SuperAdmin = 1,
        [Display(Name = "Admin")]
        Admin = 2,
        [Display(Name = "HR")]
        HR = 3,
        [Display(Name = "Employee")]
        Employee = 4,
        [Display(Name = "Client")]
        Client = 5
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

    public enum FilterTypeEnum
    {
        [Display(Name = "This Month")]
        ThisMonth = 1,
        [Display(Name = "Last Month")]
        LastMonth = 2,
        [Display(Name = "This Year")]
        ThisYear = 3,
        [Display(Name = "Last Year")]
        LastYear = 4,
        Custom = 5
    }
    //public enum FilterTypeEnum
    //{
    //    [Display(Name = "Today")]
    //    Today = 1,
    //    [Display(Name = "Current Week")]
    //    CurrentWeek = 2,
    //    [Display(Name = "Current Month")]
    //    CurrentMonth = 3,
    //    [Display(Name = "Current Year")]
    //    CurrentYear = 4,
    //    [Display(Name = "Last Week")]
    //    LastWeek = 5,
    //    [Display(Name = "Last Month")]
    //    LastMonth = 6,
    //    [Display(Name = "All")]
    //    All = 7
    //}

    //public static class FilterTypes
    //{
    //    public const string ThisMonth = "ThisMonth";
    //    public const string LastMonth = "LastMonth";
    //    public const string ThisYear = "ThisYear";
    //    public const string LastYear = "LastYear";
    //    public const string Custom = "Custom";
    //}

}
