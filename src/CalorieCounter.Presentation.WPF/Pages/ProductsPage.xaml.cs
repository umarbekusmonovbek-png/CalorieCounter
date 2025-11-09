using System.Windows;
using System.Windows.Controls;
using CalorieCounter.Application.Features.Products;
using Microsoft.Extensions.DependencyInjection;

namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class ProductsPage : Page
    {
        private readonly GetAllProductsQueryHandler _productsHandler;
        private readonly IServiceProvider _serviceProvider;

        public ProductsPage(GetAllProductsQueryHandler productsHandler, IServiceProvider serviceProvider)
        {
            _productsHandler = productsHandler;
            _serviceProvider = serviceProvider;
            InitializeComponent();
            LoadProducts();
        }

        private async void LoadProducts()
        {
            try
            {
                var response = await _productsHandler.Handle();
                ProductsGrid.ItemsSource = response.Products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке продуктов: {ex.Message}", "Ошибка");
            }
        }

        private void RefreshProducts_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var addProductPage = _serviceProvider.GetRequiredService<AddProductPage>();
            NavigationService?.Navigate(addProductPage);
        }

        private async void TestCalculation_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var calculateHandler = _serviceProvider.GetRequiredService<CalculateProductCaloriesQueryHandler>();

                // Тестовый расчет для первого продукта (200 грамм)
                var products = await _productsHandler.Handle();
                if (products.Products.Any())
                {
                    var firstProduct = products.Products.First();
                    var query = new CalculateProductCaloriesQuery
                    {
                        ProductId = firstProduct.Id,
                        WeightInGrams = 200
                    };

                    var result = await calculateHandler.Handle(query);

                    MessageBox.Show(
                        $"Тестовый расчет для {result.ProductName}:\n" +
                        $"Вес: {result.WeightInGrams}г\n" +
                        $"Калории: {result.TotalCalories} ккал\n" +
                        $"Белки: {result.TotalProtein}г\n" +
                        $"Жиры: {result.TotalFat}г\n" +
                        $"Углеводы: {result.TotalCarbs}г",
                        "Тест расчета калорий");
                }
                else
                {
                    MessageBox.Show("Нет продуктов для тестирования", "Информация");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при тестировании: {ex.Message}", "Ошибка");
            }
        }
    }
}