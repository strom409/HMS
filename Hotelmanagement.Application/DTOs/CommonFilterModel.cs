using System.ComponentModel.DataAnnotations;

namespace Hotelmanagement.Application.DTOs
{
    public class CommonFilterDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int PageNo { get; set; } = 1;
        [Required]
        [Range(1, int.MaxValue)]
        public int PageSize { get; set; } = 10;
        [Required]
        public string SortColumn { get; set; } = null!;
        public string? SortColumnDirection { get; set; } = string.Empty;
        public string? Search { get; set; } = string.Empty;
    }

    public class RoomCategoryFilterDto : CommonFilterDto
    {
        public int? HotelId { get; set; }
    }
    public class RoomFilterDto : RoomCategoryFilterDto
    {
        public int? CategoryId { get; set; }
    }

    public class AttendanceReportFilterDto
    {
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public string? Status { get; set; }
        public bool WeekEnd { get; set; } = false;
    }
}
