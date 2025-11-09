using Xunit;
using Moq;
using CalorieCounter.Application.Features.Products;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Application;

public class CalculateProductCaloriesQueryTests
{
    [Fact]
    public async Task Handle_WithValidProduct_ShouldCalculateNutrition()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var product = new Product 
        { 
            Id = 1, 
            Name = "Apple", 
            Calories = 100, 
            Protein = 10, 
            Fat = 5, 
            Carbs = 15 
        };

        mockRepo.Setup(repo => repo.GetByIdAsync(1))
               .ReturnsAsync(product);

        var handler = new CalculateProductCaloriesQueryHandler(mockRepo.Object);
        var query = new CalculateProductCaloriesQuery { ProductId = 1, WeightInGrams = 150 };

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.Equal("Apple", result.ProductName);
        Assert.Equal(150, result.WeightInGrams);
        Assert.Equal(150, result.TotalCalories);    // 100 * 1.5
        Assert.Equal(15, result.TotalProtein);      // 10 * 1.5
        Assert.Equal(7.5, result.TotalFat);         // 5 * 1.5
        Assert.Equal(22.5, result.TotalCarbs);      // 15 * 1.5
    }

    [Fact]
    public async Task Handle_WithNonExistentProduct_ShouldThrowException()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(repo => repo.GetByIdAsync(1))
               .ReturnsAsync((Product?)null);

        var handler = new CalculateProductCaloriesQueryHandler(mockRepo.Object);
        var query = new CalculateProductCaloriesQuery { ProductId = 1, WeightInGrams = 100 };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => handler.Handle(query));
        Assert.Contains("not found", exception.Message);
    }

    [Theory]
    [InlineData(100, 100, 10, 5, 15)]    // 100g of 100 cal product = 100 cal
    [InlineData(200, 200, 20, 10, 30)]   // 200g of 100 cal product = 200 cal  ? »—œ–¿¬À≈ÕŒ
    [InlineData(50, 50, 5, 2.5, 7.5)]    // 50g of 100 cal product = 50 cal    ? »—œ–¿¬À≈ÕŒ
    public async Task Handle_WithDifferentWeights_ShouldCalculateCorrectly(
    double weight, double expectedCalories, double expectedProtein, double expectedFat, double expectedCarbs)
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var product = new Product { Id = 1, Name = "Test", Calories = 100, Protein = 10, Fat = 5, Carbs = 15 };

        mockRepo.Setup(repo => repo.GetByIdAsync(1))
               .ReturnsAsync(product);

        var handler = new CalculateProductCaloriesQueryHandler(mockRepo.Object);
        var query = new CalculateProductCaloriesQuery { ProductId = 1, WeightInGrams = weight };

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.Equal(expectedCalories, result.TotalCalories);
        Assert.Equal(expectedProtein, result.TotalProtein);
        Assert.Equal(expectedFat, result.TotalFat);
        Assert.Equal(expectedCarbs, result.TotalCarbs);
    }
}