using Xunit;
using Moq;
using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Application;

public class EditMealCommandTests
{
    [Fact]
    public async Task Handle_WithExistingMeal_ShouldUpdateMeal()
    {
        // Arrange
        var mockDailyRepo = new Mock<IDailyNutritionRepository>();
        var mockProductRepo = new Mock<IProductRepository>();

        var existingMeal = new Meal { Id = 1, Name = "Старое название", Items = new List<MealItem>() };
        
        mockDailyRepo.Setup(repo => repo.GetMealByIdAsync(1))
                    .ReturnsAsync(existingMeal);

        // FIX: Явно создаем Product
        var product = new Product { Id = 1, Name = "Apple", Calories = 52 };
        mockProductRepo.Setup(repo => repo.GetByIdAsync(1))
                      .ReturnsAsync(product);

        var handler = new EditMealCommandHandler(mockDailyRepo.Object, mockProductRepo.Object);
        var command = new EditMealCommand
        {
            MealId = 1,
            MealName = "Новое название",
            Items = new List<MealItemDto> { new() { ProductId = 1, WeightInGrams = 150 } }
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Новое название", existingMeal.Name);
        Assert.Single(existingMeal.Items);
        mockDailyRepo.Verify(repo => repo.UpdateMealAsync(existingMeal), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentMeal_ShouldReturnFailure()
    {
        // Arrange
        var mockDailyRepo = new Mock<IDailyNutritionRepository>();
        var mockProductRepo = new Mock<IProductRepository>();

        // FIX: Явно указываем возвращаемый null
        mockDailyRepo.Setup(repo => repo.GetMealByIdAsync(1))
                    .ReturnsAsync((Meal?)null);

        var handler = new EditMealCommandHandler(mockDailyRepo.Object, mockProductRepo.Object);
        var command = new EditMealCommand { MealId = 1 };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("не найден", result.Message);
    }
}