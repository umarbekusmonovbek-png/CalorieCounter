using Xunit;
using Moq;
using CalorieCounter.Application.Features.Products;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Application;

public class CreateProductCommandTests
{
    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateProduct()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var product = new Product 
        { 
            Id = 1, 
            Name = "Apple", 
            Calories = 52, 
            Protein = 0.3, 
            Fat = 0.2, 
            Carbs = 14.0 
        };

        mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Product>()))
               .ReturnsAsync(product);

        var handler = new CreateProductCommandHandler(mockRepo.Object);
        var command = new CreateProductCommand
        {
            Name = "Apple",
            Calories = 52,
            Protein = 0.3,
            Fat = 0.2,
            Carbs = 14.0
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal("Apple", result.Name);
        mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyName_ShouldThrowException()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var handler = new CreateProductCommandHandler(mockRepo.Object);
        var command = new CreateProductCommand { Name = "" };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command));
        mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(-1, 10, 10, 10)]  // negative calories
    [InlineData(10, -1, 10, 10)]  // negative protein
    [InlineData(10, 10, -1, 10)]  // negative fat
    [InlineData(10, 10, 10, -1)]  // negative carbs
    public async Task Handle_WithNegativeNutritionValues_ShouldThrowException(
        double calories, double protein, double fat, double carbs)
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var handler = new CreateProductCommandHandler(mockRepo.Object);
        var command = new CreateProductCommand
        {
            Name = "Test",
            Calories = calories,
            Protein = protein,
            Fat = fat,
            Carbs = carbs
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command));
        mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldTrimProductName()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        var product = new Product { Id = 1, Name = "Apple" };

        mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Product>()))
               .ReturnsAsync(product);

        var handler = new CreateProductCommandHandler(mockRepo.Object);
        var command = new CreateProductCommand
        {
            Name = "  Apple  ",
            Calories = 52,
            Protein = 0.3,
            Fat = 0.2,
            Carbs = 14.0
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        mockRepo.Verify(repo => repo.AddAsync(It.Is<Product>(p => p.Name == "Apple")), Times.Once);
    }
}