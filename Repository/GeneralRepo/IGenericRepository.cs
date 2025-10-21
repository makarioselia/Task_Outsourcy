using System.Linq.Expressions;

namespace Repository
{
    public interface IGenericRepository<T> where T : class
    {
        // ----- READ OPERATIONS -----
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // ----- CREATE OPERATIONS -----
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // ----- UPDATE OPERATIONS -----
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);

        // ----- DELETE OPERATIONS -----
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);

        // ----- SAVE -----
        Task<int> SaveAsync();
    }
}
