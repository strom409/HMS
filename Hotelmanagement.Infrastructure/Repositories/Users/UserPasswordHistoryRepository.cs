using Hotelmanagement.Domain.Entities.Users;
using Hotelmanagement.Domain.Repositories.Users;
using Hotelmanagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Infrastructure.Repositories.Users
{
    public class UserPasswordHistoryRepository(AppDbContext context) : IUserPasswordHistoryRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<List<UserPasswordHistory>> GetLastPasswordsAsync(int userId, int count)
        {
            return await _context.UserPasswordHistories
                .Where(ph => ph.UserId == userId)
                .OrderByDescending(ph => ph.CreatedDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task AddAsync(UserPasswordHistory entity)
        {
            await _context.UserPasswordHistories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(UserPasswordHistory entity)
        {
            _context.UserPasswordHistories.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
