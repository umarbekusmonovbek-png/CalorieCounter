using CalorieCounter.Application.Interfaces;

namespace CalorieCounter.Application.Features.DailyNutrition
{
    public class DeleteMealCommand
    {
        public int MealId { get; set; }
    }

    public class DeleteMealResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class DeleteMealCommandHandler
    {
        private readonly IDailyNutritionRepository _repository;

        public DeleteMealCommandHandler(IDailyNutritionRepository repository)
        {
            _repository = repository;
        }

        public async Task<DeleteMealResponse> Handle(DeleteMealCommand command)
        {
            try
            {
                await _repository.DeleteMealAsync(command.MealId);

                return new DeleteMealResponse
                {
                    Success = true,
                    Message = "Прием пищи успешно удален"
                };
            }
            catch (Exception ex)
            {
                return new DeleteMealResponse
                {
                    Success = false,
                    Message = $"Ошибка при удалении приема пищи: {ex.Message}"
                };
            }
        }
    }
}