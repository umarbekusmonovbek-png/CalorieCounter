namespace CalorieCounter.Domain.Entities
{
    public class Meal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // "Завтрак", "Обед", "Ужин", "Перекус"
        public List<MealItem> Items { get; set; } = new(); // Продукты в приеме пищи

        // Totals для приема пищи
        public double TotalCalories => Items.Sum(i => i.TotalCalories);
        public double TotalProtein => Items.Sum(i => i.TotalProtein);
        public double TotalFat => Items.Sum(i => i.TotalFat);
        public double TotalCarbs => Items.Sum(i => i.TotalCarbs);
    }
}