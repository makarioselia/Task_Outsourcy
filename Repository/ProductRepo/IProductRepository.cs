using Models;

namespace Repository
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsInStockAsync();
        Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids);

    }
}
