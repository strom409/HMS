using System.Linq.Expressions;
using Hotelmanagement.Domain.Entities;
using Hotelmanagement.Domain.Repositories;
using Hotelmanagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotelmanagement.Infrastructure.Repositories
{
    public class GenericRepository<T>(AppDbContext context) 
        : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context = context;

        public async Task<T> AddAsync(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            //_context.Entry(entity).State = EntityState.Modified;
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.Set<T>()
                        .AsNoTracking()
                        .SingleOrDefaultAsync(e => e.Id == id && e.IsDeleted == false);
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> filter)
        {
            var query = _context.Set<T>().AsNoTracking().AsQueryable();

            if (filter != null)
                query = query.Where(filter);

#pragma warning disable CS8603 // Possible null reference return.
            return await query.FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }
        public async Task<bool> ExistsAsync(Expression<Func<T, bool>> filter)
        {
            var query = _context.Set<T>().AsNoTracking().AsQueryable();

            if (filter != null)
                query = query.Where(filter);
             
            return await query.AnyAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? filter)
        {
            var query = _context.Set<T>().AsNoTracking().AsQueryable();

            if (filter != null)
                query = query.Where(filter);

            return await query.ToListAsync();
        }
        public IQueryable<T> FindBy(Expression<Func<T, bool>> predicate)
        {
            return _context.Set<T>().Where(predicate);
        }

        public IQueryable<T> FindBy(Expression<Func<T, bool>> predicate, string include)
        {
            return FindBy(predicate).Include(include);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? filter = null)
        {
            // Start with DbSet<T>
            IQueryable<T> query = _context.Set<T>().Where(t1 => t1.IsDeleted == false);
            if (filter != null)
            {
                query = query.Where(filter); // Apply filter if provided
            }

            return await query.CountAsync(); // Count directly on the IQueryable
        }
    }
}
