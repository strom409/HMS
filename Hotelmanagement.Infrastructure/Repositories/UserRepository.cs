using Hotelmanagement.Common;
using Hotelmanagement.Domain.Entities;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Hotelmanagement.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext context) 
        : GenericRepository<User>(context), IUserRepository
    {
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await FirstOrDefaultAsync(x => x.EmailAddress.Equals(email, StringComparison.CurrentCultureIgnoreCase)
                && x.IsDeleted == false);
        }

        public async Task<User?> GetByEmailWithRoleAsync(string email)
        {
            return await _context.Users
                        .Include(x => x.UserRoleType)
                        .FirstOrDefaultAsync(u => u.EmailAddress.Equals(email, StringComparison.CurrentCultureIgnoreCase)
                            && u.IsDeleted == false);
        }
        public async Task<List<User>> GetAllEmployeeList(List<int>? employeeIds = null)
        {
            var query = _context.Users
                .Include(x => x.UsersDetails)
                .Where(t1 => t1.IsDeleted == false &&
                    (t1.UserRole == (int)UserRoleEnum.Employee ||
                     t1.UserRole == (int)UserRoleEnum.HR));

            // Add filtering if specific employee IDs are provided
            if (employeeIds != null && employeeIds.Count != 0)
            {
                query = query.Where(u => employeeIds.Contains(u.Id));
            }

            return await query.ToListAsync();
        }

        public async Task<List<User>> GetUserList(int pageNo, int pageSize,
            string sortColumn, string? sortColumnDirection, string? search = "")
        {
            var query = _context.Users
                .Include(x => x.UsersDetails)
                .Where(t1 => t1.IsDeleted == false &&
                    (t1.UserRole != (int)UserRoleEnum.SuperAdmin));


            if (!string.IsNullOrEmpty(search) &&
                !search.Equals("null", StringComparison.CurrentCultureIgnoreCase))
            {
                query = query.Where(s => (s.FirstName + " " + s.LastName).Contains(search) ||
                                       s.EmailAddress.Contains(search));
            }
            if (!string.IsNullOrEmpty(sortColumnDirection) && sortColumnDirection.Equals("desc"))
            {
                query = sortColumn.ToLower() switch
                {
                    "id" => query.OrderByDescending(s => s.Id),
                    "firstname" => query.OrderByDescending(s => s.FirstName),
                    "lastname" => query.OrderByDescending(s => s.LastName),
                    "email" => query.OrderByDescending(s => s.EmailAddress),
                    "contactnumber" => query.OrderByDescending(s => s.ContactNumber),
                    _ => query.OrderByDescending(s => s.Id),
                };
            }
            else
            {
                query = sortColumn.ToLower() switch
                {
                    "id" => query.OrderBy(s => s.Id),
                    "firstname" => query.OrderBy(s => s.FirstName),
                    "lastname" => query.OrderBy(s => s.LastName),
                    "email" => query.OrderBy(s => s.EmailAddress),
                    "contactnumber" => query.OrderBy(s => s.ContactNumber),
                    _ => query.OrderBy(s => s.Id),
                };
            }
            var records = await query.AsNoTracking()
                            .Skip((pageNo - 1) * pageSize)
                            .Take(pageSize).ToListAsync();
            return records;
        }
        public async Task<User?> GetUserDetails(int id)
        {
            return await _context.Users
                .Include(u => u.UserRoleType)
                .Include(u => u.UsersDetails)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted == false);
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

    }
}
