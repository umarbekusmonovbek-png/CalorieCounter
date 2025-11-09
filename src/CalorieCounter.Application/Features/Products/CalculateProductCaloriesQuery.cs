// CalorieCounter.Application/Features/Products/CalculateProductCaloriesQuery.cs

using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Features.Products
{
    // Это DTO (Data Transfer Object) для запроса. Он содержит все входные данные.
    public class CalculateProductCaloriesQuery
    {
        public int ProductId { get; set; }
        public double WeightInGrams { get; set; }
    }

    // Это DTO для ответа. Он содержит все выходные данные.
    public class CalculatedCaloriesResponse
    {
        public string ProductName { get; set; } = string.Empty;
        public double WeightInGrams { get; set; }
        public double TotalCalories { get; set; }
        public double TotalProtein { get; set; }
        public double TotalFat { get; set; }
        public double TotalCarbs { get; set; }
    }

    // Обработчик запроса. Это и есть Use Case.
    // Он координирует: получает продукт из репозитория и применяет к нему доменную логику.
    public class CalculateProductCaloriesQueryHandler
    {
        private readonly IProductRepository _productRepository;

        // Внедрение зависимости от интерфейса репозитория, а не от реализации!
        public CalculateProductCaloriesQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<CalculatedCaloriesResponse> Handle(CalculateProductCaloriesQuery query)
        {
            // 1. Получить продукт из базы данных (через интерфейс)
            var product = await _productRepository.GetByIdAsync(query.ProductId);
            if (product == null)
            {
                throw new Exception($"Product with ID {query.ProductId} not found.");
            }

            // 2. Использовать доменную логику для расчёта
            var (calories, protein, fat, carbs) = product.CalculateNutritionForWeight(query.WeightInGrams);

            // 3. Вернуть DTO-ответ
            return new CalculatedCaloriesResponse
            {
                ProductName = product.Name,
                WeightInGrams = query.WeightInGrams,
                TotalCalories = calories,
                TotalProtein = protein,
                TotalFat = fat,
                TotalCarbs = carbs
            };
        }
    }
}