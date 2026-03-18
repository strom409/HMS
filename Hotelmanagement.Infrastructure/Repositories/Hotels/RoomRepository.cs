using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Enums;
using Hotelmanagement.Domain.Repositories.Hotels;
using Hotelmanagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Infrastructure.Repositories.Hotels
{
    public class RoomRepository(AppDbContext context)
        : GenericRepository<Room>(context), IRoomRepository
    {
        public async Task<(List<Room> Items, int TotalCount)> GetAllAsync(
            int pageNumber, int pageSize, string sortColumn, string? direction,
            string? search = "", int? hotelId = null, int? categoryId = null)
        {
            var query = _context.Rooms
                .Include(r => r.Category)
                .Include(r => r.Hotel)
                .Where(r => r.IsDeleted==false)
                .AsNoTracking();

            // Filters
            if (hotelId.HasValue) query = query.Where(r => r.HotelId == hotelId);
            if (categoryId.HasValue) query = query.Where(r => r.CategoryId == categoryId);

            // Search by Room Number or Category Name
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(r => r.RoomNumber.Contains(search) || r.Category.Name.Contains(search));
            }

            int totalCount = await query.CountAsync();

            // Sorting
            bool isDesc = direction?.ToLower() == "desc";
            query = sortColumn.ToLower() switch
            {
                "roomnumber" => isDesc ? query.OrderByDescending(x => x.RoomNumber) : query.OrderBy(x => x.RoomNumber),
                "price" => isDesc ? query.OrderByDescending(x => x.PricePerNight) : query.OrderBy(x => x.PricePerNight),
                "status" => isDesc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
                _ => isDesc ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id)
            };

            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }

        public async Task<Room?> GetRoomByIdAsync(int id) =>
            await _context.Rooms.Include(r => r.Category)
                .FirstOrDefaultAsync(r => r.Id == id && r.IsDeleted == false);

        public async Task<bool> IsRoomNumberDuplicateAsync(int hotelId, string roomNumber, int? excludeRoomId = null)
        {
            return await _context.Rooms.AnyAsync(r =>
                r.HotelId == hotelId &&
                r.RoomNumber == roomNumber &&
                (!excludeRoomId.HasValue || r.Id != excludeRoomId.Value) &&
                r.IsDeleted == false);
        }

        public async Task<bool> UpdateStatusAsync(int roomId, RoomStatus status)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null) return false;
            room.Status = status;
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
