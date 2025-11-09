namespace CalorieCounter.Domain.Entities
{
    public static class CalorieCalculator
    {
        public static (double min, double max, string status) CalculateCalorieRange(double targetCalories, string goal)
        {
            return goal switch
            {
                "Похудение" => (
                    targetCalories * 0.8,    // -20% от цели
                    targetCalories * 1.0,    // ровно цель
                    "Похудение"
                ),
                "Поддержание" => (
                    targetCalories * 0.9,    // -10% от цели
                    targetCalories * 1.1,    // +10% от цели
                    "Поддержание"
                ),
                "Набор массы" => (
                    targetCalories * 1.0,    // ровно цель
                    targetCalories * 1.2,    // +20% от цели
                    "Набор массы"
                ),
                _ => (
                    targetCalories * 0.9,
                    targetCalories * 1.1,
                    "Поддержание"
                )
            };
        }

        public static string GetCalorieStatus(double currentCalories, double targetCalories, string goal)
        {
            var (min, max, _) = CalculateCalorieRange(targetCalories, goal);

            if (currentCalories < min)
                return "Недобор";
            else if (currentCalories > max)
                return "Перебор";
            else
                return "В норме";
        }

        public static (string emoji, string colorName) GetCalorieIndicator(double currentCalories, double targetCalories, string goal)
        {
            var status = GetCalorieStatus(currentCalories, targetCalories, goal);

            return status switch
            {
                "Недобор" => ("🟠", "Orange"),
                "Перебор" => ("🔴", "Red"),
                "В норме" => ("🟢", "Green"),
                _ => ("⚪", "Gray")
            };
        }
    }
}