using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repository.ProductRepo
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await _context.Products
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsInStockAsync()
        {
            return await _context.Products
                .Where(p => p.Stock > 0)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
