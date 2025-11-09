using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Infrastructure.Data;
using CalorieCounter.Infrastructure.Repositories;

namespace CalorieCounter.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            // Регистрируем DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));

            // Регистрируем репозитории
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IDailyNutritionRepository, DailyNutritionRepository>();

            return services;
        }
    }
}