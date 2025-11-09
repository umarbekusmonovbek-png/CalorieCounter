using Xunit;
using Moq;
using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Application;

public class AddMealCommandTests
{
    [Fact]
    public async Task Handle_WithNewDailyNutrition_ShouldCreateDailyAndMeal()
    {
        // Arrange
        var mockDailyRepo = new Mock<IDailyNutritionRepository>();
        var mockProductRepo = new Mock<IProductRepository>();

        // FIX: Явно указываем возвращаемое значение
        mockDailyRepo.Setup(repo => repo.GetByDateAsync(It.IsAny<DateTime>()))
                    .ReturnsAsync((DailyNutrition?)null);
        
        mockDailyRepo.Setup(repo => repo.AddAsync(It.IsAny<DailyNutrition>()))
                    .ReturnsAsync((DailyNutrition daily) => daily);

        // FIX: Явно создаем Product
        var product = new Product { Id = 1, Name = "Apple", Calories = 52 };
        mockProductRepo.Setup(repo => repo.GetByIdAsync(1))
                      .ReturnsAsync(product);

        var handler = new AddMealCommandHandler(mockDailyRepo.Object, mockProductRepo.Object);
        var command = new AddMealCommand
        {
            Date = DateTime.Today,
            MealName = "Завтрак",
            Items = new List<MealItemDto> { new() { ProductId = 1, WeightInGrams = 100 } }
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.Success);
        Assert.Contains("успешно добавлен", result.Message);
        mockDailyRepo.Verify(repo => repo.AddAsync(It.IsAny<DailyNutrition>()), Times.Once);
        mockDailyRepo.Verify(repo => repo.UpdateAsync(It.IsAny<DailyNutrition>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingDailyNutrition_ShouldAddMealToExisting()
    {
        // Arrange
        var mockDailyRepo = new Mock<IDailyNutritionRepository>();
        var mockProductRepo = new Mock<IProductRepository>();

        var existingDaily = new DailyNutrition { Id = 1, Date = DateTime.Today, Meals = new List<Meal>() };
        
        mockDailyRepo.Setup(repo => repo.GetByDateAsync(It.IsAny<DateTime>()))
                    .ReturnsAsync(existingDaily);

        // FIX: Явно создаем Product
        var product = new Product { Id = 1, Name = "Apple", Calories = 52 };
        mockProductRepo.Setup(repo => repo.GetByIdAsync(1))
                      .ReturnsAsync(product);

        var handler = new AddMealCommandHandler(mockDailyRepo.Object, mockProductRepo.Object);
        var command = new AddMealCommand
        {
            Date = DateTime.Today,
            MealName = "Обед",
            Items = new List<MealItemDto> { new() { ProductId = 1, WeightInGrams = 200 } }
        };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.Success);
        mockDailyRepo.Verify(repo => repo.AddAsync(It.IsAny<DailyNutrition>()), Times.Never);
        mockDailyRepo.Verify(repo => repo.UpdateAsync(existingDaily), Times.Once);
    }
}