using System.Linq.Expressions;
using Hotelmanagement.Domain.Entities;

namespace Hotelmanagement.Domain.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(T entity);

        Task<T> GetByIdAsync(int id);
        //Task<IEnumerable<T>> GetAllAsync();
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> filter);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> filter);

        Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? filter);
        IQueryable<T> FindBy(Expression<Func<T, bool>> predicate);
        IQueryable<T> FindBy(Expression<Func<T, bool>> predicate, string include);
        Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);
    }
}
