using Hotelmanagement.Domain.Entities.Properties;

namespace Hotelmanagement.Domain.Repositories.Hotels
{
    public interface IHotelRepository : IGenericRepository<Hotel>
    {
        Task<(List<Hotel>, int TotalCount)> GetAllAsync(int pageNumber,
            int pageSize, string sortColumn, string? sortColumnDirection, string? search = "",
            CancellationToken cancellationToken = default);

        Task<Hotel?> GetDetailsByIdAsync(int id);
        Task<string> GenerateHotelCodeAsync(string city);
    }
}
