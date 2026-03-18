using Hotelmanagement.Domain.Entities.Rooms;

namespace Hotelmanagement.Domain.Repositories.Hotels
{
    public interface IRoomCategoryRepository : IGenericRepository<RoomCategory>
    {
        Task<(List<RoomCategory> Items, int TotalCount)> GetAllAsync(
            int pageNumber, int pageSize, string sortColumn, string? sortColumnDirection, string? search = "",
            int? hotelId = null, CancellationToken cancellationToken = default);
        Task<RoomCategory?> GetDetailsByIdAsync(int id);
    }
}
