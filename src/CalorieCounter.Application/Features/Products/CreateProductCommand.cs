// CalorieCounter.Application/Features/Products/CreateProductCommand.cs

using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Features.Products
{
    // Команда для создания продукта
    public class CreateProductCommand
    {
        public string Name { get; set; } = string.Empty;
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Fat { get; set; }
        public double Carbs { get; set; }
    }

    // Ответ после создания продукта
    public class CreateProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Message { get; set; } = "Product created successfully";
    }

    // Обработчик команды
    public class CreateProductCommandHandler
    {
        private readonly IProductRepository _productRepository;

        public CreateProductCommandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<CreateProductResponse> Handle(CreateProductCommand command)
        {
            // Валидация (здесь можно добавить более сложную логику)
            if (string.IsNullOrWhiteSpace(command.Name))
            {
                throw new ArgumentException("Product name cannot be empty");
            }

            if (command.Calories < 0 || command.Protein < 0 || command.Fat < 0 || command.Carbs < 0)
            {
                throw new ArgumentException("Nutrition values cannot be negative");
            }

            // Создаем новый продукт
            var product = new Product
            {
                Name = command.Name.Trim(),
                Calories = command.Calories,
                Protein = command.Protein,
                Fat = command.Fat,
                Carbs = command.Carbs
            };

            // Сохраняем в репозитории
            var createdProduct = await _productRepository.AddAsync(product);

            // Возвращаем ответ
            return new CreateProductResponse
            {
                Id = createdProduct.Id,
                Name = createdProduct.Name
            };
        }
    }
}