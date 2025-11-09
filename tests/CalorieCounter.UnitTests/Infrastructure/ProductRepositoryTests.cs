using Xunit;
using Microsoft.EntityFrameworkCore;
using CalorieCounter.Infrastructure.Data;
using CalorieCounter.Infrastructure.Repositories;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Infrastructure;

public class ProductRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        // Используем InMemory базу для тестов
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new ProductRepository(_context);
        
        // Обеспечиваем создание базы
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task AddAsync_ShouldAddProductToDatabase()
    {
        // Arrange
        var product = new Product 
        { 
            Name = "Test Product", 
            Calories = 100, 
            Protein = 10, 
            Fat = 5, 
            Carbs = 15 
        };

        // Act
        var result = await _repository.AddAsync(product);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Product", result.Name);
        Assert.True(result.Id > 0); // ID должен быть присвоен
        
        // Проверяем что продукт действительно сохранен в БД
        var savedProduct = await _context.Products.FindAsync(result.Id);
        Assert.NotNull(savedProduct);
        Assert.Equal("Test Product", savedProduct.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingProduct_ShouldReturnProduct()
    {
        // Arrange
        var product = new Product { Name = "Apple", Calories = 52 };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByIdAsync(product.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Apple", result.Name);
        Assert.Equal(52, result.Calories);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistentProduct_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        // Arrange
        _context.Products.AddRange(
            new Product { Name = "Product 1", Calories = 100 },
            new Product { Name = "Product 2", Calories = 200 }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.Name == "Product 1");
        Assert.Contains(result, p => p.Name == "Product 2");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct()
    {
        // Arrange
        var product = new Product { Name = "Old Name", Calories = 100 };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Act
        product.Name = "New Name";
        product.Calories = 200;
        await _repository.UpdateAsync(product);

        // Assert
        var updatedProduct = await _context.Products.FindAsync(product.Id);
        Assert.NotNull(updatedProduct);
        Assert.Equal("New Name", updatedProduct.Name);
        Assert.Equal(200, updatedProduct.Calories);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveProduct()
    {
        // Arrange
        var product = new Product { Name = "To Delete", Calories = 100 };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteAsync(product);

        // Assert
        var deletedProduct = await _context.Products.FindAsync(product.Id);
        Assert.Null(deletedProduct);
    }

    public void Dispose()
    {
        _context?.Database.EnsureDeleted();
        _context?.Dispose();
    }
}