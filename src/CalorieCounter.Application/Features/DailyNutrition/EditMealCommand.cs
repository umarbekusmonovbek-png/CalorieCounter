using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Features.DailyNutrition
{
    public class EditMealCommand
    {
        public int MealId { get; set; }
        public string MealName { get; set; } = string.Empty;
        public List<MealItemDto> Items { get; set; } = new();
    }

    public class EditMealResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class EditMealCommandHandler
    {
        private readonly IDailyNutritionRepository _repository;
        private readonly IProductRepository _productRepository;

        public EditMealCommandHandler(IDailyNutritionRepository repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        public async Task<EditMealResponse> Handle(EditMealCommand command)
        {
            try
            {
                // Получаем существующий приём пищи
                var existingMeal = await _repository.GetMealByIdAsync(command.MealId);

                if (existingMeal == null)
                {
                    return new EditMealResponse
                    {
                        Success = false,
                        Message = "Прием пищи не найден"
                    };
                }

                // Обновляем название
                existingMeal.Name = command.MealName;

                // Очищаем существующие продукты и добавляем новые
                existingMeal.Items.Clear();

                // Добавляем обновленные продукты
                foreach (var itemDto in command.Items)
                {
                    var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
                    if (product != null)
                    {
                        existingMeal.Items.Add(new MealItem
                        {
                            ProductId = product.Id,
                            WeightInGrams = itemDto.WeightInGrams,
                            Product = product
                        });
                    }
                }

                // Сохраняем изменения
                await _repository.UpdateMealAsync(existingMeal);

                return new EditMealResponse
                {
                    Success = true,
                    Message = $"Прием пищи '{command.MealName}' успешно обновлен"
                };
            }
            catch (Exception ex)
            {
                return new EditMealResponse
                {
                    Success = false,
                    Message = $"Ошибка при обновлении приема пищи: {ex.Message}"
                };
            }
        }
    }
}