using CalorieCounter.Application.Interfaces;
using CalorieCounter.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CalorieCounter.Application.Features.DailyNutrition
{
    public class AddMealCommand
    {
        public DateTime Date { get; set; }
        public string MealName { get; set; } = string.Empty;
        public List<MealItemDto> Items { get; set; } = new();
    }

    public class MealItemDto
    {
        public int ProductId { get; set; }
        public double WeightInGrams { get; set; }
    }

    public class AddMealResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int MealId { get; set; }
    }

    public class AddMealCommandHandler
    {
        private readonly IDailyNutritionRepository _repository;
        private readonly IProductRepository _productRepository;

        public AddMealCommandHandler(IDailyNutritionRepository repository, IProductRepository productRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
        }

        public async Task<AddMealResponse> Handle(AddMealCommand command)
        {
            try
            {
                // ЛОГИРУЕМ начало операции
                System.Diagnostics.Debug.WriteLine($"Начало сохранения приема пищи: {command.MealName}");

                // Получаем или создаем дневной рацион на указанную дату
                var dailyNutrition = await _repository.GetByDateAsync(command.Date);

                System.Diagnostics.Debug.WriteLine($"Найден дневной рацион: {dailyNutrition != null}");

                if (dailyNutrition == null)
                {
                    dailyNutrition = new Domain.Entities.DailyNutrition
                    {
                        Date = command.Date,
                        Meals = new List<Meal>()
                    };
                    dailyNutrition = await _repository.AddAsync(dailyNutrition);
                    System.Diagnostics.Debug.WriteLine($"Создан новый дневной рацион ID: {dailyNutrition.Id}");
                }

                // Создаем прием пищи
                var meal = new Meal
                {
                    Name = command.MealName,
                    Items = new List<MealItem>()
                };

                // Добавляем продукты в прием пищи
                foreach (var itemDto in command.Items)
                {
                    var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
                    if (product != null)
                    {
                        meal.Items.Add(new MealItem
                        {
                            ProductId = product.Id,
                            WeightInGrams = itemDto.WeightInGrams,
                            Product = product
                        });
                        System.Diagnostics.Debug.WriteLine($"Добавлен продукт: {product.Name}, {itemDto.WeightInGrams}г");
                    }
                }

                // Добавляем прием пищи в дневной рацион
                dailyNutrition.Meals.Add(meal);

                // Сохраняем изменения
                await _repository.UpdateAsync(dailyNutrition);

                System.Diagnostics.Debug.WriteLine($"Прием пищи успешно сохранен. ID: {meal.Id}");

                return new AddMealResponse
                {
                    Success = true,
                    Message = $"Прием пищи '{command.MealName}' успешно добавлен",
                    MealId = meal.Id
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ОШИБКА при сохранении: {ex.Message}");
                return new AddMealResponse
                {
                    Success = false,
                    Message = $"Ошибка при добавлении приема пищи: {ex.Message}"
                };
            }
        }
    }
}