using System.Windows;
using System.Windows.Controls;
using CalorieCounter.Application.Features.Products;

namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class AddProductPage : Page
    {
        private readonly CreateProductCommandHandler _createHandler;

        public AddProductPage(CreateProductCommandHandler createHandler)
        {
            _createHandler = createHandler;
            InitializeComponent();
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                {
                    ShowError("Введите название продукта");
                    return;
                }

                if (!double.TryParse(CaloriesTextBox.Text, out double calories) || calories < 0)
                {
                    ShowError("Введите корректное значение калорий");
                    return;
                }

                if (!double.TryParse(ProteinTextBox.Text, out double protein) || protein < 0)
                {
                    ShowError("Введите корректное значение белков");
                    return;
                }

                if (!double.TryParse(FatTextBox.Text, out double fat) || fat < 0)
                {
                    ShowError("Введите корректное значение жиров");
                    return;
                }

                if (!double.TryParse(CarbsTextBox.Text, out double carbs) || carbs < 0)
                {
                    ShowError("Введите корректное значение углеводов");
                    return;
                }

                // Создаем команду
                var command = new CreateProductCommand
                {
                    Name = NameTextBox.Text.Trim(),
                    Calories = calories,
                    Protein = protein,
                    Fat = fat,
                    Carbs = carbs
                };

                // Сохраняем продукт
                var result = await _createHandler.Handle(command);

                // Показываем сообщение об успехе
                MessageBox.Show($"Продукт '{result.Name}' успешно добавлен!", "Успех");

                // Возвращаемся к списку продуктов
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}