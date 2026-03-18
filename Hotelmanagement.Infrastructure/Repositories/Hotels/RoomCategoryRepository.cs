using Hotelmanagement.Domain.Entities.Rooms;
using Hotelmanagement.Domain.Repositories.Hotels;
using Hotelmanagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Infrastructure.Repositories.Hotels
{
    public class RoomCategoryRepository(AppDbContext context)
        : GenericRepository<RoomCategory>(context), IRoomCategoryRepository
    {
        public async Task<(List<RoomCategory> Items, int TotalCount)> GetAllAsync(
            int pageNumber, int pageSize, string sortColumn, string? sortColumnDirection, string? search = "",
            int? hotelId = null, CancellationToken cancellationToken = default)
        {

            // 1. Initialize query with related Hotel data
            var query = _context.RoomCategories
                .Include(rc => rc.Hotel) // Crucial for filtering by Hotel Name
                .Where(rc => rc.IsDeleted == false)
                .AsNoTracking();

            // 2. Filter by specific Hotel (if provided)
            if (hotelId.HasValue && hotelId > 0)
            {
                query = query.Where(rc => rc.HotelId == hotelId.Value);
            }

            // 3. Advanced Search (Category Name OR Hotel Name)
            if (!string.IsNullOrWhiteSpace(search) && !search.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(rc =>
                    rc.Name.Contains(search) ||
                    rc.Hotel != null && rc.Hotel.Name.Contains(search));
            }

            // 4. Get Total Count before Paging
            int totalCount = await query.CountAsync(cancellationToken);

            // 5. Dynamic Sorting
            bool isDesc = sortColumnDirection?.ToLower() == "desc";
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            query = sortColumn.ToLower() switch
            {
                "name" => isDesc ? query.OrderByDescending(rc => rc.Name) : query.OrderBy(rc => rc.Name),
                "hotel" => isDesc ? query.OrderByDescending(rc => rc.Hotel.Name) : query.OrderBy(rc => rc.Hotel.Name),
                "price" => isDesc ? query.OrderByDescending(rc => rc.BasePrice) : query.OrderBy(rc => rc.BasePrice),
                _ => isDesc ? query.OrderByDescending(rc => rc.Id) : query.OrderBy(rc => rc.Id)
            };
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            // 6. Pagination
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<RoomCategory?> GetDetailsByIdAsync(int id) =>
            await _context.RoomCategories.Include(x => x.Hotel)
                .FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted==false);
    }
}
