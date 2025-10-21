using Models;

namespace Repository
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetOrderDetailsAsync(int orderId);
    }
}
