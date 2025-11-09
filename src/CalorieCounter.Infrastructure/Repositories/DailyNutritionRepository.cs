using Microsoft.EntityFrameworkCore;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;
using CalorieCounter.Infrastructure.Data;

namespace CalorieCounter.Infrastructure.Repositories
{
    public class DailyNutritionRepository : IDailyNutritionRepository
    {
        private readonly ApplicationDbContext _context;

        public DailyNutritionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Domain.Entities.DailyNutrition?> GetByDateAsync(DateTime date)
        {
            return await _context.DailyNutrition
                .Include(d => d.Meals)
                    .ThenInclude(m => m.Items)
                        .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(d => d.Date.Date == date.Date);
        }

        public async Task<List<Domain.Entities.DailyNutrition>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.DailyNutrition
                .Include(d => d.Meals)
                    .ThenInclude(m => m.Items)
                        .ThenInclude(i => i.Product)
                .Where(d => d.Date.Date >= startDate.Date && d.Date.Date <= endDate.Date)
                .ToListAsync();
        }

        public async Task<Domain.Entities.DailyNutrition> AddAsync(Domain.Entities.DailyNutrition dailyNutrition)
        {
            _context.DailyNutrition.Add(dailyNutrition);
            await _context.SaveChangesAsync();
            return dailyNutrition;
        }

        public async Task UpdateAsync(Domain.Entities.DailyNutrition dailyNutrition)
        {
            _context.DailyNutrition.Update(dailyNutrition);
            await _context.SaveChangesAsync();
        }

        public async Task AddMealAsync(int dailyNutritionId, Meal meal)
        {
            var dailyNutrition = await _context.DailyNutrition
                .Include(d => d.Meals)
                .FirstOrDefaultAsync(d => d.Id == dailyNutritionId);

            if (dailyNutrition != null)
            {
                dailyNutrition.Meals.Add(meal);
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteMealAsync(int mealId)
        {
            var meal = await _context.Meals
                .Include(m => m.Items)
                .FirstOrDefaultAsync(m => m.Id == mealId);

            if (meal != null)
            {
                // Удаляем связанные MealItems
                _context.MealItems.RemoveRange(meal.Items);
                _context.Meals.Remove(meal);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<Meal?> GetMealByIdAsync(int mealId)
        {
            return await _context.Meals
                .Include(m => m.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(m => m.Id == mealId);
        }
        public async Task UpdateMealAsync(Meal meal)
        {
            _context.Meals.Update(meal);
            await _context.SaveChangesAsync();
        }

        public async Task AddMealItemAsync(int mealId, MealItem mealItem)
        {
            var meal = await _context.Meals
                .Include(m => m.Items)
                .FirstOrDefaultAsync(m => m.Id == mealId);

            if (meal != null)
            {
                meal.Items.Add(mealItem);
                await _context.SaveChangesAsync();
            }
        }
    }
}