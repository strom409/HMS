namespace Hotelmanagement.Application.DTOs
{
    public class Pagination<T> where T : class
    {
        public Pagination(int pageIndex, int pageSize, int count, IReadOnlyList<T> data)
        {
            Data = data;
            Meta = new Meta
            {
                TotalRecords = count,
                PageSize = pageSize,
                CurrentPage = pageIndex,
            };
        }
        public Meta Meta { get; private set; }
        public IReadOnlyList<T> Data { get; set; }
    }
    public class Meta
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int DefaultPageSize { get; set; } = 10;
        // TotalPages is calculated based on TotalRecords and PageSize
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalRecords / PageSize) : 0;
        public int TotalRecords { get; set; } = 0;
    }

}
