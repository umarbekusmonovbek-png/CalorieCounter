// CalorieCounter.Application/Interfaces/IProductRepository.cs

using CalorieCounter.Domain.Entities;

namespace CalorieCounter.Application.Interfaces
{
    // Этот интерфейс говорит: "Для работы со сценариями использования мне нужен репозиторий, который умеет делать эти операции".
    // Реализация будет в Infrastructure.
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<List<Product>> GetAllAsync();
        Task<Product> AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
    }
}