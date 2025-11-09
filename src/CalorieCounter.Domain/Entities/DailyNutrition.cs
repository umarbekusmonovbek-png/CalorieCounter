using System;

namespace CalorieCounter.Domain.Entities
{
    public class DailyNutrition
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } // Дата рациона
        public List<Meal> Meals { get; set; } = new(); // Приемы пищи за день

        // Рассчитанные totals
        public double TotalCalories => Meals.Sum(m => m.TotalCalories);
        public double TotalProtein => Meals.Sum(m => m.TotalProtein);
        public double TotalFat => Meals.Sum(m => m.TotalFat);
        public double TotalCarbs => Meals.Sum(m => m.TotalCarbs);
    }
}