
using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Enums;

namespace Hotelmanagement.Domain.Repositories.Hotels
{
    public interface IRoomRepository : IGenericRepository<Room>
    {
        Task<(List<Room> Items, int TotalCount)> GetAllAsync(
            int pageNumber, int pageSize, string sortColumn, string? direction,
            string? search = "", int? hotelId = null, int? categoryId = null);
        Task<Room?> GetRoomByIdAsync(int id);
        Task<bool> IsRoomNumberDuplicateAsync(int hotelId, string roomNumber, int? excludeRoomId = null);
        Task<bool> UpdateStatusAsync(int roomId, RoomStatus status);
    }
}
