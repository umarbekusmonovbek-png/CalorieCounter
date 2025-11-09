using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Interfaces
{
    public interface IDailyNutritionRepository
    {
        Task<DailyNutrition?> GetByDateAsync(DateTime date);
        Task<List<DailyNutrition>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<DailyNutrition> AddAsync(DailyNutrition dailyNutrition);
        Task UpdateAsync(DailyNutrition dailyNutrition);
        Task AddMealAsync(int dailyNutritionId, Meal meal);
        Task AddMealItemAsync(int mealId, MealItem mealItem);
        Task DeleteMealAsync(int mealId);
        Task<Meal?> GetMealByIdAsync(int mealId);
        Task UpdateMealAsync(Meal meal);
    }
}