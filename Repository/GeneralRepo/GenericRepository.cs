using Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // ----- READ -----
        public virtual async Task<IEnumerable<T>> GetAllAsync()
            => await _dbSet.AsNoTracking().ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int id)
            => await _dbSet.FindAsync(id);

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await _dbSet.Where(predicate).AsNoTracking().ToListAsync();

        // ----- CREATE -----
        public virtual async Task AddAsync(T entity)
            => await _dbSet.AddAsync(entity);

        public virtual async Task AddRangeAsync(IEnumerable<T> entities)
            => await _dbSet.AddRangeAsync(entities);

        // ----- UPDATE -----
        public virtual void Update(T entity)
            => _dbSet.Update(entity);

        public virtual void UpdateRange(IEnumerable<T> entities)
            => _dbSet.UpdateRange(entities);

        // ----- DELETE -----
        public virtual void Delete(T entity)
            => _dbSet.Remove(entity);

        public virtual void DeleteRange(IEnumerable<T> entities)
            => _dbSet.RemoveRange(entities);

        // ----- SAVE -----
        public async Task<int> SaveAsync()
            => await _context.SaveChangesAsync();
    }
}
