using Xunit;
using Moq;
using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Application;

public class GetDailyNutritionQueryTests
{
    [Fact]
    public async Task Handle_WithExistingData_ShouldReturnMappedResponse()
    {
        // Arrange
        var mockRepo = new Mock<IDailyNutritionRepository>();
        
        // FIX: Явно создаем Product
        var product = new Product { Name = "Apple", Calories = 52 };
        
        var dailyNutrition = new DailyNutrition 
        { 
            Date = DateTime.Today,
            Meals = new List<Meal>
            {
                new Meal 
                { 
                    Id = 1, 
                    Name = "Завтрак",
                    Items = new List<MealItem>
                    {
                        new MealItem 
                        { 
                            WeightInGrams = 100,
                            Product = product // FIX: используем созданный product
                        }
                    }
                }
            }
        };

        mockRepo.Setup(repo => repo.GetByDateAsync(DateTime.Today))
               .ReturnsAsync(dailyNutrition);

        var handler = new GetDailyNutritionQueryHandler(mockRepo.Object);
        var query = new GetDailyNutritionQuery { Date = DateTime.Today };

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.Equal(DateTime.Today, result.Date);
        Assert.Single(result.Meals);
        Assert.Equal("Завтрак", result.Meals[0].Name);
        Assert.Equal(1, result.Meals[0].MealId);
        Assert.Equal("Apple", result.Meals[0].Items[0].ProductName);
    }

    [Fact]
    public async Task Handle_WithNoData_ShouldReturnEmptyResponse()
    {
        // Arrange
        var mockRepo = new Mock<IDailyNutritionRepository>();
        
        // FIX: Явно указываем возвращаемый null
        mockRepo.Setup(repo => repo.GetByDateAsync(DateTime.Today))
               .ReturnsAsync((DailyNutrition?)null);

        var handler = new GetDailyNutritionQueryHandler(mockRepo.Object);
        var query = new GetDailyNutritionQuery { Date = DateTime.Today };

        // Act
        var result = await handler.Handle(query);

        // Assert
        Assert.Equal(DateTime.Today, result.Date);
        Assert.Empty(result.Meals);
        Assert.Equal(0, result.TotalCalories);
    }
}