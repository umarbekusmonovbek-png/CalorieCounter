using Xunit;
using Moq;
using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Interfaces;

namespace CalorieCounter.UnitTests.Application;

public class DeleteMealCommandTests
{
    [Fact]
    public async Task Handle_WithValidMealId_ShouldDeleteMeal()
    {
        // Arrange
        var mockRepo = new Mock<IDailyNutritionRepository>();
        
        // FIX: Настраиваем мок чтобы не возвращал null
        mockRepo.Setup(repo => repo.DeleteMealAsync(It.IsAny<int>()))
               .Returns(Task.CompletedTask);

        var handler = new DeleteMealCommandHandler(mockRepo.Object);
        var command = new DeleteMealCommand { MealId = 1 };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.True(result.Success);
        Assert.Contains("успешно удален", result.Message);
        mockRepo.Verify(repo => repo.DeleteMealAsync(1), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrowsException_ShouldReturnFailure()
    {
        // Arrange
        var mockRepo = new Mock<IDailyNutritionRepository>();
        mockRepo.Setup(repo => repo.DeleteMealAsync(It.IsAny<int>()))
               .ThrowsAsync(new Exception("Database error"));

        var handler = new DeleteMealCommandHandler(mockRepo.Object);
        var command = new DeleteMealCommand { MealId = 1 };

        // Act
        var result = await handler.Handle(command);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Ошибка", result.Message);
    }
}