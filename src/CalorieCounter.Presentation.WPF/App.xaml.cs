using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Features.Products;
using CalorieCounter.Application.Services;
using CalorieCounter.Infrastructure;
using CalorieCounter.Infrastructure.Data;
using CalorieCounter.Presentation.WPF.Pages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Windows;

namespace CalorieCounter.Presentation.WPF
{
    public partial class App : System.Windows.Application
    {
        private IHost? _host;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                _host = Host.CreateDefaultBuilder()
                    .ConfigureServices((context, services) =>
                    {
                        var connectionString = "Data Source=calories.db";
                        services.AddInfrastructure(connectionString);

                        // Регистрация handlers
                        services.AddTransient<CalculateProductCaloriesQueryHandler>();
                        services.AddTransient<CreateProductCommandHandler>();
                        services.AddTransient<GetAllProductsQueryHandler>();
                        services.AddTransient<GetDailyNutritionQueryHandler>();
                        services.AddTransient<AddMealCommandHandler>();
                        services.AddTransient<DeleteMealCommandHandler>();
                        services.AddTransient<EditMealCommandHandler>();

                        // Регистрация страниц
                        services.AddTransient<ProductsPage>(provider =>
                            new ProductsPage(
                                provider.GetRequiredService<GetAllProductsQueryHandler>(),
                                provider));
                        services.AddTransient<AddProductPage>(provider =>
                            new AddProductPage(
                                provider.GetRequiredService<CreateProductCommandHandler>()));
                        services.AddTransient<DailyNutritionPage>(provider =>
                            new DailyNutritionPage(
                                provider.GetRequiredService<GetDailyNutritionQueryHandler>()));
                        services.AddTransient<AddMealPage>(provider =>
                        {
                            var productsHandler = provider.GetRequiredService<GetAllProductsQueryHandler>();
                            var addMealHandler = provider.GetRequiredService<AddMealCommandHandler>();
                            return new AddMealPage(productsHandler, addMealHandler, DateTime.Today);
                        });
                        services.AddTransient<Func<DateTime, AddMealPage>>(provider => date =>
                        {
                            var productsHandler = provider.GetRequiredService<GetAllProductsQueryHandler>();
                            var addMealHandler = provider.GetRequiredService<AddMealCommandHandler>();
                            return new AddMealPage(productsHandler, addMealHandler, date);
                        });
                        services.AddTransient<NutritionDiaryPage>(provider =>
                            new NutritionDiaryPage(provider));
                        services.AddTransient<CalendarPage>(provider =>
                            new CalendarPage(
                                provider.GetRequiredService<GetDailyNutritionQueryHandler>()));
                        services.AddTransient<SettingsPage>();
                        services.AddTransient<MainWindow>();
                        services.AddSingleton<UserSettingsService>();
                    })
                    .Build();

                // Инициализация базы данных
                using (var scope = _host.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    context.Database.EnsureCreated();
                    DatabaseSeeder.Seed(context);
                }

                // СОЗДАЁМ окно через сервис провайдер
                var mainWindow = _host.Services.GetRequiredService<MainWindow>();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске: {ex.Message}", "Ошибка");
                Shutdown();
            }
        }

        public IServiceProvider GetServiceProvider()
        {
            return _host?.Services ?? throw new InvalidOperationException("Service provider is not available");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host?.Dispose();
            base.OnExit(e);
        }
    }
}