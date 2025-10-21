using Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Models;
using Repository.ProductRepo;
using Xunit;

namespace Tests.RepositoryTests
{
    public class ProductRepositoryTests
    {
        private readonly AppDbContext _context;
        private readonly ProductRepository _repository;

        public ProductRepositoryTests()
        {
            // Use in-memory database
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _repository = new ProductRepository(_context);
        }

        [Fact]
        public async Task AddAsync_ShouldAddProduct()
        {
            // Arrange
            var product = new Product { Name = "Test Product", Description = "Desc", Price = 100, Stock = 10 };

            // Act
            await _repository.AddAsync(product);
            await _repository.SaveAsync();

            // Assert
            _context.Products.Count().Should().Be(1);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectProduct()
        {
            // Arrange
            var product = new Product { Name = "P1", Description = "Desc", Price = 50, Stock = 5 };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetByIdAsync(product.Id);

            // Assert
            result.Should().NotBeNull();
            result!.Name.Should().Be("P1");
        }

        [Fact]
        public async Task Delete_ShouldRemoveProduct()
        {
            // Arrange
            var product = new Product { Name = "Delete Me", Description = "Desc", Price = 10, Stock = 2 };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Act
            _repository.Delete(product);
            await _repository.SaveAsync();

            // Assert
            _context.Products.Count().Should().Be(0);
        }
    }
}
