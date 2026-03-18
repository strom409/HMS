using Hotelmanagement.Domain.Repositories.Hotels;
using Hotelmanagement.Domain.Entities.Properties;
using Hotelmanagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Infrastructure.Repositories.Hotels
{
    public class HotelRepository(AppDbContext context)
        : GenericRepository<Hotel>(context), IHotelRepository
    {
        public async Task<(List<Hotel>, int TotalCount)> GetAllAsync(int pageNumber,
            int pageSize, string sortColumn, string? sortColumnDirection, string? search = "",
            CancellationToken cancellationToken = default)
        {
            var query = _context.Hotels
                            .Include(x => x.Categories)
                            .Where(t1 => t1.IsDeleted == false);

            if (!string.IsNullOrEmpty(search) &&
                !search.Equals("null", StringComparison.CurrentCultureIgnoreCase))
            {
                query = query.Where(s => s.Name.Contains(search) ||
                                        s.Code.Contains(search) ||
                                        s.Categories.Any(c => c.Name.Contains(search)));
            }

            int totalCount = await query.CountAsync(cancellationToken);

            bool isDescending = !string.IsNullOrEmpty(sortColumnDirection) &&
                   sortColumnDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);

            // Normalize the column name to handle different casing from the UI
            string column = sortColumn?.ToLower() ?? "id";
            if (isDescending)
            {
                query = column switch
                {
                    "id" => query.OrderByDescending(s => s.Id),
                    "name" => query.OrderByDescending(s => s.Name),
                    "code" => query.OrderByDescending(s => s.Code),
                    "city" => query.OrderByDescending(s => s.City),
                    "address" => query.OrderByDescending(s => s.Address),
                    "status" => query.OrderByDescending(s => s.IsActive),
                    _ => query.OrderByDescending(s => s.Id) // Fallback
                };
            }
            else
            {
                query = column switch
                {
                    "id" => query.OrderBy(s => s.Id),
                    "name" => query.OrderBy(s => s.Name),
                    "code" => query.OrderBy(s => s.Code),
                    "city" => query.OrderBy(s => s.City),
                    "address" => query.OrderBy(s => s.Address),
                    "status" => query.OrderBy(s => s.IsActive),
                    _ => query.OrderBy(s => s.Id) // Fallback
                };
            }

            var records = await query.AsNoTracking()
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync(cancellationToken);
            return (records, totalCount);
        }
        public async Task<int> CountAsync(string? search = "", CancellationToken cancellationToken = default)
        {
            var query = _context.Hotels
                            .Include(x => x.Categories)
                            .Where(t1 => t1.IsDeleted == false);

            if (!string.IsNullOrEmpty(search) &&
                !search.Equals("null", StringComparison.CurrentCultureIgnoreCase))
            {
                query = query.Where(s => s.Name.Contains(search) ||
                                        s.Code.Contains(search) ||
                                        s.Categories.Any(c => c.Name.Contains(search)));
            }
            return await query.CountAsync(cancellationToken);

        }

        public async Task<Hotel?> GetDetailsByIdAsync(int id)
        {
            return await _context.Hotels
                            .Include(x => x.Categories)
                            .FirstOrDefaultAsync(t1 => t1.Id == id && t1.IsDeleted == false);

        }
        public async Task<string> GenerateHotelCodeAsync(string city)
        {
            // 1. Get Prefix (First 3 letters of city, Uppercase)
            string prefix = city.Length >= 3
                ? city.Substring(0, 3).ToUpper()
                : city.PadRight(3, 'X').ToUpper();

            string year = DateTime.Now.Year.ToString();
            string pattern = $"{prefix}-{year}";

            // 2. Find the last code generated for this prefix/year
            var lastCode = await _context.Hotels
                .Where(h => h.Code.StartsWith(pattern))
                .OrderByDescending(h => h.Code)
                .Select(h => h.Code)
                .FirstOrDefaultAsync();

            int nextSequence = 1;
            if (!string.IsNullOrEmpty(lastCode))
            {
                // Extract the number after the pattern (e.g., from SGR-2026001 extract 001)
                string numericPart = lastCode.Substring(pattern.Length);
                if (int.TryParse(numericPart, out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }

            // 3. Return formatted code: SGR-2026001
            return $"{pattern}{nextSequence.ToString("D3")}";
        }

    }
}
