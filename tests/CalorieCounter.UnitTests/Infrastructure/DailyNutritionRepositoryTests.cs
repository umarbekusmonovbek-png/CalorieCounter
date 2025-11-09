using Xunit;
using Microsoft.EntityFrameworkCore;
using CalorieCounter.Infrastructure.Data;
using CalorieCounter.Infrastructure.Repositories;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.UnitTests.Infrastructure;

public class DailyNutritionRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly DailyNutritionRepository _repository;

    public DailyNutritionRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new DailyNutritionRepository(_context);
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task GetByDateAsync_WithExistingDate_ShouldReturnDailyNutrition()
    {
        // Arrange
        var date = DateTime.Today;
        var dailyNutrition = new DailyNutrition { Date = date };
        _context.DailyNutrition.Add(dailyNutrition);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByDateAsync(date);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(date.Date, result.Date.Date);
    }

    [Fact]
    public async Task GetByDateAsync_WithNonExistentDate_ShouldReturnNull()
    {
        // Act
        var result = await _repository.GetByDateAsync(DateTime.Today.AddDays(-1));

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_ShouldAddDailyNutritionWithMeals()
    {
        // Arrange
        var dailyNutrition = new DailyNutrition 
        { 
            Date = DateTime.Today,
            Meals = new List<Meal>
            {
                new Meal { Name = "Breakfast" }
            }
        };

        // Act
        var result = await _repository.AddAsync(dailyNutrition);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Single(result.Meals);
        
        var saved = await _context.DailyNutrition
            .Include(d => d.Meals)
            .FirstOrDefaultAsync(d => d.Id == result.Id);
        Assert.NotNull(saved);
        Assert.Single(saved.Meals);
    }

    [Fact]
    public async Task AddMealAsync_ShouldAddMealToExistingDailyNutrition()
    {
        // Arrange
        var dailyNutrition = new DailyNutrition { Date = DateTime.Today };
        _context.DailyNutrition.Add(dailyNutrition);
        await _context.SaveChangesAsync();

        var meal = new Meal { Name = "Lunch" };

        // Act
        await _repository.AddMealAsync(dailyNutrition.Id, meal);

        // Assert
        var updated = await _context.DailyNutrition
            .Include(d => d.Meals)
            .FirstOrDefaultAsync(d => d.Id == dailyNutrition.Id);
        Assert.NotNull(updated);
        Assert.Single(updated.Meals);
        Assert.Equal("Lunch", updated.Meals[0].Name);
    }

    [Fact]
    public async Task DeleteMealAsync_ShouldRemoveMealAndItems()
    {
        // Arrange
        var meal = new Meal 
        { 
            Name = "To Delete",
            Items = new List<MealItem>
            {
                new MealItem { WeightInGrams = 100 }
            }
        };
        var dailyNutrition = new DailyNutrition { Date = DateTime.Today, Meals = new List<Meal> { meal } };
        _context.DailyNutrition.Add(dailyNutrition);
        await _context.SaveChangesAsync();

        // Act
        await _repository.DeleteMealAsync(meal.Id);

        // Assert
        var deletedMeal = await _context.Meals.FindAsync(meal.Id);
        Assert.Null(deletedMeal);
        
        var mealItems = await _context.MealItems.Where(i => i.Id == meal.Items[0].Id).ToListAsync();
        Assert.Empty(mealItems);
    }

    [Fact]
    public async Task GetMealByIdAsync_WithMealItems_ShouldReturnMealWithItems()
    {
        // Arrange
        var product = new Product { Name = "Apple", Calories = 52 };
        var mealItem = new MealItem { WeightInGrams = 100, Product = product };
        var meal = new Meal { Name = "Breakfast", Items = new List<MealItem> { mealItem } };
        var dailyNutrition = new DailyNutrition { Date = DateTime.Today, Meals = new List<Meal> { meal } };
        
        _context.DailyNutrition.Add(dailyNutrition);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetMealByIdAsync(meal.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Breakfast", result.Name);
        Assert.Single(result.Items);
        Assert.Equal(100, result.Items[0].WeightInGrams);
        Assert.NotNull(result.Items[0].Product);
        Assert.Equal("Apple", result.Items[0].Product.Name);
    }

    public void Dispose()
    {
        _context?.Database.EnsureDeleted();
        _context?.Dispose();
    }
}