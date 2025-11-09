using Xunit;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Domain;

public class MealTests
{
    [Fact]
    public void Meal_TotalCalories_ShouldSumAllItems()
    {
        // Arrange
        var product1 = new Product { Calories = 100 };
        var product2 = new Product { Calories = 200 };
        
        var meal = new Meal
        {
            Items = new List<MealItem>
            {
                new MealItem { Product = product1, WeightInGrams = 100 }, // 100 calories
                new MealItem { Product = product2, WeightInGrams = 100 }  // 200 calories
            }
        };

        // Act & Assert
        Assert.Equal(300, meal.TotalCalories);
    }

    [Fact] 
    public void Meal_WithoutItems_ShouldReturnZero()
    {
        // Arrange
        var meal = new Meal { Items = new List<MealItem>() };

        // Act & Assert
        Assert.Equal(0, meal.TotalCalories);
        Assert.Equal(0, meal.TotalProtein);
        Assert.Equal(0, meal.TotalFat);
        Assert.Equal(0, meal.TotalCarbs);
    }
}