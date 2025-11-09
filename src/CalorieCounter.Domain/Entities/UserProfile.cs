namespace CalorieCounter.Domain.Entities
{
    public class UserProfile
    {
        public string Name { get; set; } = "Пользователь";
        public int Age { get; set; } = 25;
        public string Gender { get; set; } = "Мужской";
        public double Height { get; set; } = 175;
        public double Weight { get; set; } = 70;
        public string ActivityLevel { get; set; } = "Умеренный";
        public string Goal { get; set; } = "Поддержание";
        public double TargetCalories { get; set; } = 2000;
        public double TargetProtein { get; set; } = 150;
        public double TargetFat { get; set; } = 70;
        public double TargetCarbs { get; set; } = 250;

        public void CalculateTargets()
        {
            // Формула Миффлина-Сан Жеора для расчёта базового метаболизма
            double bmr = Gender == "Мужской"
                ? 10 * Weight + 6.25 * Height - 5 * Age + 5
                : 10 * Weight + 6.25 * Height - 5 * Age - 161;

            // Умножаем на коэффициент активности
            double activityMultiplier = ActivityLevel switch
            {
                "Сидячий" => 1.2,
                "Умеренный" => 1.375,
                "Активный" => 1.55,
                _ => 1.375
            };

            double maintenanceCalories = bmr * activityMultiplier;

            // Корректируем в зависимости от цели
            TargetCalories = Goal switch
            {
                "Похудение" => maintenanceCalories - 500,
                "Набор массы" => maintenanceCalories + 500,
                _ => maintenanceCalories
            };

            // Рассчитываем БЖУ
            TargetProtein = Math.Round(TargetCalories * 0.3 / 4);
            TargetFat = Math.Round(TargetCalories * 0.25 / 9);
            TargetCarbs = Math.Round(TargetCalories * 0.45 / 4);
        }
    }
}