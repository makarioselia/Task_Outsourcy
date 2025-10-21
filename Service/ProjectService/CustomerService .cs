using AutoMapper;
using DTOS;
using Models;
using Repository;

namespace Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        // GET /customers
        public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CustomerDto>>(customers);
        }

        // GET /customers/{id}
        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                return null;

            return _mapper.Map<CustomerDto>(customer);
        }

        // POST /customers
        public async Task<CustomerDto> CreateCustomerAsync(CustomerCreateDto dto)
        {
            // ✅ Validation logic
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new ArgumentException("Customer name is required.");

            if (string.IsNullOrWhiteSpace(dto.EmailAddress))
                throw new ArgumentException("Email is required.");

            if (!IsValidEmail(dto.EmailAddress))
                throw new ArgumentException("Invalid email format.");

            // Mapping and creation
            var customer = _mapper.Map<Customer>(dto);

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveAsync();

            return _mapper.Map<CustomerDto>(customer);
        }

        // method for email validation
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
