// CalorieCounter.Application/Features/Products/GetAllProductsQuery.cs

using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Features.Products
{
    // DTO для отображения продукта в списке
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Fat { get; set; }
        public double Carbs { get; set; }
    }

    // Ответ со списком продуктов
    public class GetAllProductsResponse
    {
        public List<ProductDto> Products { get; set; } = new();
        public int TotalCount { get; set; }
    }

    // Обработчик запроса
    public class GetAllProductsQueryHandler
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<GetAllProductsResponse> Handle()
        {
            var products = await _productRepository.GetAllAsync();

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Calories = p.Calories,
                Protein = p.Protein,
                Fat = p.Fat,
                Carbs = p.Carbs
            }).ToList();

            return new GetAllProductsResponse
            {
                Products = productDtos,
                TotalCount = productDtos.Count
            };
        }
    }
}