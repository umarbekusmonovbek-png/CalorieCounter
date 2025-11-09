using Xunit;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Domain;

public class ProductTests
{
    [Fact]
    public void Product_CalculateNutritionForWeight_ShouldCalculateCorrectly()
    {
        // Arrange
        var product = new Product 
        { 
            Calories = 100, 
            Protein = 10, 
            Fat = 5, 
            Carbs = 15 
        };

        // Act
        var result = product.CalculateNutritionForWeight(200); // 200 грамм

        // Assert
        Assert.Equal(200, result.calories);    // 100 * 2
        Assert.Equal(20, result.protein);      // 10 * 2  
        Assert.Equal(10, result.fat);          // 5 * 2
        Assert.Equal(30, result.carbs);        // 15 * 2
    }

    [Fact]
    public void Product_CalculateNutritionForWeight_WithZeroWeight_ShouldReturnZero()
    {
        // Arrange
        var product = new Product { Calories = 100, Protein = 10, Fat = 5, Carbs = 15 };

        // Act
        var result = product.CalculateNutritionForWeight(0);

        // Assert
        Assert.Equal(0, result.calories);
        Assert.Equal(0, result.protein);
        Assert.Equal(0, result.fat);
        Assert.Equal(0, result.carbs);
    }
}