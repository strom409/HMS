using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Extensions
{
    public static class FilterTypeExtensions
    {
        public static DateTime GetStartDate(this FilterTypeEnum filterType)
        {
            DateTime now = DateTime.Now;
            return filterType switch
            {
                FilterTypeEnum.ThisMonth => new DateTime(now.Year, now.Month, 1),
                FilterTypeEnum.LastMonth => new DateTime(now.Year, now.Month, 1).AddMonths(-1),
                FilterTypeEnum.ThisYear => new DateTime(now.Year, 1, 1),
                FilterTypeEnum.LastYear => new DateTime(now.Year - 1, 1, 1),
                FilterTypeEnum.Custom => throw new InvalidOperationException("Custom range requires explicit dates"),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public static DateTime GetEndDate(this FilterTypeEnum filterType)
        {
            DateTime now = DateTime.Now;
            return filterType switch
            {
                FilterTypeEnum.ThisMonth => new DateTime(now.Year, now.Month, 1).AddMonths(1).AddDays(-1),
                FilterTypeEnum.LastMonth => new DateTime(now.Year, now.Month, 1).AddDays(-1),
                FilterTypeEnum.ThisYear => new DateTime(now.Year, 12, 31),
                FilterTypeEnum.LastYear => new DateTime(now.Year - 1, 12, 31),
                FilterTypeEnum.Custom => throw new InvalidOperationException("Custom range requires explicit dates"),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

    }
}
