using Xunit;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Domain;

public class CalorieCalculatorTests
{
    [Theory]
    [InlineData("Похудение", 2000, 1600, 2000)]      // -20%, 0%
    [InlineData("Поддержание", 2000, 1800, 2200)]    // -10%, +10%  
    [InlineData("Набор массы", 2000, 2000, 2400)]    // 0%, +20%
    public void CalculateCalorieRange_ShouldReturnCorrectRanges(string goal, double target, double expectedMin, double expectedMax)
    {
        // Act
        var result = CalorieCalculator.CalculateCalorieRange(target, goal);

        // Assert
        Assert.Equal(expectedMin, result.min);
        Assert.Equal(expectedMax, result.max);
        Assert.Equal(goal, result.status);
    }

    [Theory]
    [InlineData(1500, 2000, "Похудение", "Недобор")]    // ниже минимума
    [InlineData(2100, 2000, "Похудение", "Перебор")]    // выше максимума  
    [InlineData(1800, 2000, "Похудение", "В норме")]    // в диапазоне
    public void GetCalorieStatus_ShouldReturnCorrectStatus(double current, double target, string goal, string expectedStatus)
    {
        // Act
        var status = CalorieCalculator.GetCalorieStatus(current, target, goal);

        // Assert
        Assert.Equal(expectedStatus, status);
    }
}