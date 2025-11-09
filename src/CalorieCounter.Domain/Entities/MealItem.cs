namespace CalorieCounter.Domain.Entities
{
    public class MealItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; } // Навигационное свойство
        public double WeightInGrams { get; set; } // Вес продукта в граммах

        // Рассчитанные значения для этого количества продукта
        public double TotalCalories => Product?.CalculateNutritionForWeight(WeightInGrams).calories ?? 0;
        public double TotalProtein => Product?.CalculateNutritionForWeight(WeightInGrams).protein ?? 0;
        public double TotalFat => Product?.CalculateNutritionForWeight(WeightInGrams).fat ?? 0;
        public double TotalCarbs => Product?.CalculateNutritionForWeight(WeightInGrams).carbs ?? 0;
    }
}