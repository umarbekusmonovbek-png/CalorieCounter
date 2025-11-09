using Xunit;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Domain;

public class DailyNutritionTests
{
    [Fact]
    public void DailyNutrition_TotalCalories_ShouldSumAllMeals()
    {
        // Arrange
        var product = new Product { Calories = 100 };
        
        var daily = new DailyNutrition
        {
            Meals = new List<Meal>
            {
                new Meal { Items = new List<MealItem> { new() { Product = product, WeightInGrams = 100 } } }, // 100
                new Meal { Items = new List<MealItem> { new() { Product = product, WeightInGrams = 200 } } }  // 200
            }
        };

        // Act & Assert
        Assert.Equal(300, daily.TotalCalories);
    }
}