using CalorieCounter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalorieCounter.Infrastructure.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Проверяем и добавляем тестовые продукты, если их нет
            if (!context.Products.Any())
            {
                var products = new List<Product>
                {
                    new Product { Name = "Куриная грудка", Calories = 165, Protein = 31, Fat = 3.6, Carbs = 0 },
                    new Product { Name = "Гречка", Calories = 343, Protein = 13, Fat = 3.4, Carbs = 72 },
                    new Product { Name = "Рис", Calories = 130, Protein = 2.7, Fat = 0.3, Carbs = 28 },
                    new Product { Name = "Яблоко", Calories = 52, Protein = 0.3, Fat = 0.2, Carbs = 14 },
                    new Product { Name = "Банан", Calories = 89, Protein = 1.1, Fat = 0.3, Carbs = 23 },
                    new Product { Name = "Творог 5%", Calories = 121, Protein = 17, Fat = 5, Carbs = 1.8 },
                    new Product { Name = "Яйцо куриное", Calories = 155, Protein = 13, Fat = 11, Carbs = 1.1 },
                    new Product { Name = "Овсянка", Calories = 68, Protein = 2.4, Fat = 1.4, Carbs = 12 },
                    new Product { Name = "Молоко 2.5%", Calories = 52, Protein = 2.8, Fat = 2.5, Carbs = 4.7 },
                    new Product { Name = "Лосось", Calories = 208, Protein = 20, Fat = 13, Carbs = 0 }
                };

                context.Products.AddRange(products);
                context.SaveChanges();
            }
        }
    }
}