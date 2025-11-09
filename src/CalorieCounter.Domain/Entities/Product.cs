namespace CalorieCounter.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Calories { get; set; } // Ккал на 100 грамм
        public double Protein { get; set; } // Белки на 100г
        public double Fat { get; set; }     // Жиры на 100г
        public double Carbs { get; set; }   // Углеводы на 100г

        public (double calories, double protein, double fat, double carbs) CalculateNutritionForWeight(double weightInGrams)
        {
            var ratio = weightInGrams / 100.0;
            return (
                calories: Math.Round(Calories * ratio, 2),
                protein: Math.Round(Protein * ratio, 2),
                fat: Math.Round(Fat * ratio, 2),
                carbs: Math.Round(Carbs * ratio, 2)
            );
        }
    }
}