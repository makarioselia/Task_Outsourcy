using DTOS;

namespace Service
{
    public interface ICustomerService
    {
        // GET /customers
        Task<IEnumerable<CustomerDto>> GetAllCustomersAsync();

        // GET /customers/{id}
        Task<CustomerDto?> GetCustomerByIdAsync(int id);

        // POST /customers
        Task<CustomerDto> CreateCustomerAsync(CustomerCreateDto dto);
    }
}
