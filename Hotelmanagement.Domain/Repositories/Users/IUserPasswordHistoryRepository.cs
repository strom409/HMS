using Hotelmanagement.Domain.Entities.Users;

namespace Hotelmanagement.Domain.Repositories.Users
{
    public interface IUserPasswordHistoryRepository
    {
        Task<List<UserPasswordHistory>> GetLastPasswordsAsync(int userId, int count);
        Task AddAsync(UserPasswordHistory entity);
        Task DeleteAsync(UserPasswordHistory entity);
    }
}
