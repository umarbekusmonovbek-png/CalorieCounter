using Xunit;
using Moq;
using CalorieCounter.Application.Features.Products;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Application;

public class GetAllProductsQueryTests
{
    [Fact]
    public async Task Handle_WithProducts_ShouldReturnAllProducts()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Apple", Calories = 52, Protein = 0.3, Fat = 0.2, Carbs = 14.0 },
            new Product { Id = 2, Name = "Banana", Calories = 89, Protein = 1.1, Fat = 0.3, Carbs = 22.8 }
        };

        mockRepo.Setup(repo => repo.GetAllAsync())
               .ReturnsAsync(products);

        var handler = new GetAllProductsQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle();

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Products.Count);
        
        var apple = result.Products.First(p => p.Id == 1);
        Assert.Equal("Apple", apple.Name);
        Assert.Equal(52, apple.Calories);
        Assert.Equal(0.3, apple.Protein);
        
        var banana = result.Products.First(p => p.Id == 2);
        Assert.Equal("Banana", banana.Name);
        Assert.Equal(89, banana.Calories);
    }

    [Fact]
    public async Task Handle_WithNoProducts_ShouldReturnEmptyList()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(repo => repo.GetAllAsync())
               .ReturnsAsync(new List<Product>());

        var handler = new GetAllProductsQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle();

        // Assert
        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Products);
    }

    [Fact]
    public async Task Handle_ShouldMapAllPropertiesCorrectly()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var product = new Product 
        { 
            Id = 1, 
            Name = "Test Product", 
            Calories = 100, 
            Protein = 10, 
            Fat = 5, 
            Carbs = 15 
        };

        mockRepo.Setup(repo => repo.GetAllAsync())
               .ReturnsAsync(new List<Product> { product });

        var handler = new GetAllProductsQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.Handle();

        // Assert
        var dto = result.Products[0];
        Assert.Equal(1, dto.Id);
        Assert.Equal("Test Product", dto.Name);
        Assert.Equal(100, dto.Calories);
        Assert.Equal(10, dto.Protein);
        Assert.Equal(5, dto.Fat);
        Assert.Equal(15, dto.Carbs);
    }
}