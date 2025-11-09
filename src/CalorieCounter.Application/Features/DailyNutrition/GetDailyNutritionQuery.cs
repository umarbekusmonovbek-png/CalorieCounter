using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Features.DailyNutrition
{
    public class GetDailyNutritionQuery
    {
        public DateTime Date { get; set; }
    }

    public class DailyNutritionResponse
    {
        public DateTime Date { get; set; }
        public List<MealResponse> Meals { get; set; } = new();
        public double TotalCalories { get; set; }
        public double TotalProtein { get; set; }
        public double TotalFat { get; set; }
        public double TotalCarbs { get; set; }
    }

    public class MealResponse
    {
        public int MealId { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<MealItemResponse> Items { get; set; } = new();
        public double TotalCalories { get; set; }
        public double TotalProtein { get; set; }
        public double TotalFat { get; set; }
        public double TotalCarbs { get; set; }
    }

    public class MealItemResponse
    {
        public string ProductName { get; set; } = string.Empty;
        public double WeightInGrams { get; set; }
        public double TotalCalories { get; set; }
        public double TotalProtein { get; set; }
        public double TotalFat { get; set; }
        public double TotalCarbs { get; set; }
    }

    public class GetDailyNutritionQueryHandler
    {
        private readonly IDailyNutritionRepository _repository;

        public GetDailyNutritionQueryHandler(IDailyNutritionRepository repository)
        {
            _repository = repository;
        }

        public async Task<DailyNutritionResponse> Handle(GetDailyNutritionQuery query)
        {
            try
            {
                // ТОЛЬКО РЕАЛЬНЫЕ ДАННЫЕ ИЗ БАЗЫ
                var dailyNutrition = await _repository.GetByDateAsync(query.Date);

                if (dailyNutrition == null)
                {
                    // ✅ ТОЛЬКО ПУСТОЙ ОТВЕТ - никаких тестовых данных
                    return new DailyNutritionResponse { Date = query.Date };
                }

                return MapToResponse(dailyNutrition);
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но возвращаем пустой response вместо падения
                System.Diagnostics.Debug.WriteLine($"Database error: {ex.Message}");
                return new DailyNutritionResponse { Date = query.Date };
            }
        }

        private DailyNutritionResponse MapToResponse(Domain.Entities.DailyNutrition dailyNutrition)
        {
            var response = new DailyNutritionResponse
            {
                Date = dailyNutrition.Date,
                TotalCalories = dailyNutrition.TotalCalories,
                TotalProtein = dailyNutrition.TotalProtein,
                TotalFat = dailyNutrition.TotalFat,
                TotalCarbs = dailyNutrition.TotalCarbs
            };

            foreach (var meal in dailyNutrition.Meals)
            {
                var mealResponse = new MealResponse
                {
                    MealId = meal.Id, // ДОБАВЛЯЕМ ЭТУ СТРОКУ
                    Name = meal.Name,
                    TotalCalories = meal.TotalCalories,
                    TotalProtein = meal.TotalProtein,
                    TotalFat = meal.TotalFat,
                    TotalCarbs = meal.TotalCarbs
                };

                foreach (var item in meal.Items)
                {
                    mealResponse.Items.Add(new MealItemResponse
                    {
                        ProductName = item.Product?.Name ?? "Неизвестный продукт",
                        WeightInGrams = item.WeightInGrams,
                        TotalCalories = item.TotalCalories,
                        TotalProtein = item.TotalProtein,
                        TotalFat = item.TotalFat,
                        TotalCarbs = item.TotalCarbs
                    });
                }

                response.Meals.Add(mealResponse);
            }

            return response;
        }
    }
}