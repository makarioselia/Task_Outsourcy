using AutoMapper;
using DTOS;
using FluentAssertions;
using Models;
using Moq;
using Repository.CustomerRepo;
using Service.Implementation;
using Xunit;

namespace Tests.ServiceTests
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _customerRepoMock;
        private readonly IMapper _mapper;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            // 🔹 Mock Repository
            _customerRepoMock = new Mock<ICustomerRepository>();

            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<CustomerDto>(It.IsAny<Customer>()))
                .Returns((Customer c) => new CustomerDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    EmailAddress = c.EmailAddress,
                    PhoneNumber = c.PhoneNumber
                });
            mapperMock.Setup(m => m.Map<Customer>(It.IsAny<CustomerCreateDto>()))
                .Returns((CustomerCreateDto dto) => new Customer
                {
                    FullName = dto.FullName,
                    EmailAddress = dto.EmailAddress,
                    PhoneNumber = dto.PhoneNumber
                });

            _service = new CustomerService(_customerRepoMock.Object, mapperMock.Object);

        }

        // ✅ Test: GetAllCustomersAsync
        [Fact]
        public async Task GetAllCustomersAsync_ShouldReturnAllCustomers()
        {
            // Arrange
            var customers = new List<Customer>
            {
                new() { Id = 1, FullName = "John", EmailAddress = "john@test.com", PhoneNumber = "01010101010" },
                new() { Id = 2, FullName = "Jane", EmailAddress = "jane@test.com", PhoneNumber = "01111111111" }
            };

            _customerRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(customers);

            // Act
            var result = await _service.GetAllCustomersAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Should().ContainSingle(c => c.FullName == "John");
        }

        // ✅ Test: GetCustomerByIdAsync (Found)
        [Fact]
        public async Task GetCustomerByIdAsync_WhenCustomerExists_ShouldReturnCustomer()
        {
            // Arrange
            var customer = new Customer { Id = 5, FullName = "Mark", EmailAddress = "mark@test.com", PhoneNumber = "0123456789" };
            _customerRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(customer);

            // Act
            var result = await _service.GetCustomerByIdAsync(5);

            // Assert
            result.Should().NotBeNull();
            result!.FullName.Should().Be("Mark");
        }

        // ✅ Test: GetCustomerByIdAsync (Not Found)
        [Fact]
        public async Task GetCustomerByIdAsync_WhenCustomerDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            _customerRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Customer?)null);

            // Act
            var result = await _service.GetCustomerByIdAsync(100);

            // Assert
            result.Should().BeNull();
        }

        // ✅ Test: CreateCustomerAsync (Valid)
        [Fact]
        public async Task CreateCustomerAsync_ShouldCreateCustomerSuccessfully()
        {
            // Arrange
            var createDto = new CustomerCreateDto
            {
                FullName = "Alex",
                EmailAddress = "alex@test.com",
                PhoneNumber = "+200122222222222"
            };

            _customerRepoMock.Setup(r => r.AddAsync(It.IsAny<Customer>())).Returns(Task.CompletedTask);
            _customerRepoMock.Setup(r => r.SaveAsync()).ReturnsAsync(1);

            // Act
            var result = await _service.CreateCustomerAsync(createDto);

            // Assert
            result.Should().NotBeNull();
            result.FullName.Should().Be("Alex");
            _customerRepoMock.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
            _customerRepoMock.Verify(r => r.SaveAsync(), Times.Once);
        }

        // ❌ Test: CreateCustomerAsync (Invalid Email)
        [Fact]
        public async Task CreateCustomerAsync_WhenEmailIsInvalid_ShouldThrowArgumentException()
        {
            // Arrange
            var dto = new CustomerCreateDto
            {
                FullName = "Alex",
                EmailAddress = "invalidemail",
                PhoneNumber = "01555555555"
            };

            // Act
            var act = async () => await _service.CreateCustomerAsync(dto);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("Invalid email format.");
        }
    }
}
