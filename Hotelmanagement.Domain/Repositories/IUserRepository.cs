using Hotelmanagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Hotelmanagement.Domain.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByEmailWithRoleAsync(string email);
        Task<List<User>> GetAllEmployeeList(List<int>? employeeIds = null);
        Task<List<User>> GetUserList(int pageNo, int pageSize,
            string sortColumn, string? sortColumnDirection, string? search = "");
        Task<User?> GetUserDetails(int id);
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
