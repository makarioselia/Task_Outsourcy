using Models;

namespace Repository
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {

        Task<Customer?> GetCustomerWithOrdersAsync(int customerId);
    }
}
