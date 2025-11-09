using Xunit;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Domain;

public class MealItemTests
{
    [Fact]
    public void MealItem_TotalCalories_ShouldCalculateCorrectly()
    {
        // Arrange
        var product = new Product { Calories = 100, Protein = 10, Fat = 5, Carbs = 15 };
        var mealItem = new MealItem { Product = product, WeightInGrams = 150 };

        // Act & Assert
        Assert.Equal(150, mealItem.TotalCalories);    // 100 * 1.5
        Assert.Equal(15, mealItem.TotalProtein);      // 10 * 1.5
        Assert.Equal(7.5, mealItem.TotalFat);         // 5 * 1.5  
        Assert.Equal(22.5, mealItem.TotalCarbs);      // 15 * 1.5
    }

    [Fact]
    public void MealItem_WithoutProduct_ShouldReturnZero()
    {
        // Arrange
        var mealItem = new MealItem { WeightInGrams = 150 };

        // Act & Assert
        Assert.Equal(0, mealItem.TotalCalories);
        Assert.Equal(0, mealItem.TotalProtein);
        Assert.Equal(0, mealItem.TotalFat);
        Assert.Equal(0, mealItem.TotalCarbs);
    }
}