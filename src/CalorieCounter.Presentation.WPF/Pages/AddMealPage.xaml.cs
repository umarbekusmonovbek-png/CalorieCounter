using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Features.Products;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Presentation.WPF.Dialogs;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class AddMealPage : Page
    {
        private readonly GetAllProductsQueryHandler _productsHandler;
        private readonly AddMealCommandHandler _addMealHandler;
        private readonly List<MealItemResponse> _mealItems = new();
        private DateTime _currentDate;

        // ПОЛЯ ДЛЯ РЕДАКТИРОВАНИЯ
        private bool _isEditingMode = false;
        private int _editingMealId = 0;

        // СОБЫТИЕ для уведомления о добавлении приема пищи
        public event EventHandler MealAdded;

        // ОБНОВЛЕННЫЙ КОНСТРУКТОР - принимает дату
        
        private async void InitializeAvailableMealTypes()
        {
            try
            {
                var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();
                var getNutritionHandler = serviceProvider.GetRequiredService<GetDailyNutritionQueryHandler>();

                var existingNutrition = await getNutritionHandler.Handle(new GetDailyNutritionQuery { Date = _currentDate });
                var existingMealTypes = existingNutrition.Meals.Select(m => m.Name).ToList();

                // Все возможные типы приёмов пищи
                var allMealTypes = new List<string>
        {
            "🍳 Завтрак",
            "🍲 Обед",
            "🍛 Ужин",
            "🥛 Перекус",
            "💪 Протеиновый коктейль"
        };

                // Очищаем ComboBox
                MealTypeComboBox.Items.Clear();

                // Добавляем только те приёмы пищи, которых ещё нет
                foreach (var mealType in allMealTypes)
                {
                    var cleanMealType = GetCleanMealName(mealType);
                    var exists = existingMealTypes.Any(existing =>
                        GetCleanMealName(existing) == cleanMealType);

                    if (!exists)
                    {
                        MealTypeComboBox.Items.Add(new ComboBoxItem { Content = mealType });
                    }
                }

                // Выбираем первый доступный элемент
                if (MealTypeComboBox.Items.Count > 0)
                {
                    MealTypeComboBox.SelectedIndex = 0;
                }
                else
                {
                    // Если все приёмы пищи уже добавлены, показываем сообщение
                    MessageBox.Show(
                        "Все возможные приёмы пищи уже добавлены на эту дату.\n" +
                        "Вы можете редактировать существующие приёмы пищи.",
                        "Все приёмы пищи добавлены",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                // В случае ошибки загружаем все типы по умолчанию
                LoadDefaultMealTypes();
                MessageBox.Show($"Ошибка при загрузке типов приёмов пищи: {ex.Message}", "Ошибка");
            }
        }
        public AddMealPage(GetAllProductsQueryHandler productsHandler, AddMealCommandHandler addMealHandler, DateTime date)
        {
            _productsHandler = productsHandler;
            _addMealHandler = addMealHandler;
            _currentDate = date; // Сохраняем переданную дату
            InitializeComponent();
            InitializeAvailableMealTypes();
            UpdateTotals();

            TitleTextBlock.Text = $"➕ Добавить прием пищи на {_currentDate:dd.MM.yyyy}";
        }
        private void LoadDefaultMealTypes()
        {
            MealTypeComboBox.Items.Clear();
            MealTypeComboBox.Items.Add(new ComboBoxItem { Content = "🍳 Завтрак", IsSelected = true });
            MealTypeComboBox.Items.Add(new ComboBoxItem { Content = "🍲 Обед" });
            MealTypeComboBox.Items.Add(new ComboBoxItem { Content = "🍛 Ужин" });
            MealTypeComboBox.Items.Add(new ComboBoxItem { Content = "🥛 Перекус" });
            MealTypeComboBox.Items.Add(new ComboBoxItem { Content = "💪 Протеиновый коктейль" });
        }
        // ДОБАВЛЯЕМ недостающий метод UpdateTotals
        private void UpdateTotals()
        {
            var totalCalories = _mealItems.Sum(item => item.TotalCalories);
            var totalProtein = _mealItems.Sum(item => item.TotalProtein);
            var totalFat = _mealItems.Sum(item => item.TotalFat);
            var totalCarbs = _mealItems.Sum(item => item.TotalCarbs);

            TotalCaloriesText.Text = $"{totalCalories:0} ккал";
            TotalProteinText.Text = $"Б: {totalProtein:0.#}г";
            TotalFatText.Text = $"Ж: {totalFat:0.#}г";
            TotalCarbsText.Text = $"У: {totalCarbs:0.#}г";

            NoProductsText.Visibility = _mealItems.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            MealItemsContainer.ItemsSource = null;
            MealItemsContainer.ItemsSource = _mealItems;
        }

        private async void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var productsResponse = await _productsHandler.Handle();
                var products = productsResponse.Products;

                if (!products.Any())
                {
                    MessageBox.Show("Нет доступных продуктов. Сначала добавьте продукты в базу.", "Информация");
                    return;
                }

                var dialog = new SelectProductDialog(products);
                if (dialog.ShowDialog() == true)
                {
                    var selectedProduct = dialog.SelectedProduct;
                    var weight = dialog.SelectedWeight;

                    _mealItems.Add(new MealItemResponse
                    {
                        ProductName = selectedProduct.Name,
                        WeightInGrams = weight,
                        TotalCalories = selectedProduct.Calories * weight / 100.0,
                        TotalProtein = selectedProduct.Protein * weight / 100.0,
                        TotalFat = selectedProduct.Fat * weight / 100.0,
                        TotalCarbs = selectedProduct.Carbs * weight / 100.0
                    });

                    UpdateTotals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении продукта: {ex.Message}", "Ошибка");
            }
        }

        // МЕТОД ДЛЯ УДАЛЕНИЯ ПРОДУКТА ИЗ СПИСКА
        private void RemoveProduct_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is MealItemResponse item)
            {
                _mealItems.Remove(item);
                UpdateTotals();
            }
        }

        // МЕТОД ДЛЯ РЕДАКТИРОВАНИЯ ПРИЁМА ПИЩИ
        public void SetMealForEditing(MealResponse meal, DateTime date)
        {
            _isEditingMode = true;
            _editingMealId = meal.MealId;
            _currentDate = date;

            // Очищаем и загружаем все типы для редактирования
            LoadDefaultMealTypes();

            // Заполняем название приёма пищи
            var mealTypeItem = MealTypeComboBox.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(item => GetCleanMealName(item.Content.ToString()) == GetCleanMealName(meal.Name));

            if (mealTypeItem != null)
            {
                MealTypeComboBox.SelectedItem = mealTypeItem;
            }

            // Очищаем существующие продукты
            _mealItems.Clear();

            // Добавляем продукты из редактируемого приёма пищи
            foreach (var item in meal.Items)
            {
                _mealItems.Add(new MealItemResponse
                {
                    ProductName = item.ProductName,
                    WeightInGrams = item.WeightInGrams,
                    TotalCalories = item.TotalCalories,
                    TotalProtein = item.TotalProtein,
                    TotalFat = item.TotalFat,
                    TotalCarbs = item.TotalCarbs
                });
            }

            // Обновляем интерфейс
            UpdateTotals();

            // Меняем заголовок
            TitleTextBlock.Text = "✏️ Редактирование приёма пищи";
        }

        // ОБНОВЛЁННЫЙ МЕТОД СОХРАНЕНИЯ
        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_mealItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один продукт в прием пищи", "Информация");
                return;
            }

            try
            {
                var mealType = (MealTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Прием пищи";

                // Получаем список продуктов для поиска ID
                var productsResponse = await _productsHandler.Handle();
                var products = productsResponse.Products;

                if (_isEditingMode)
                {
                    // РЕЖИМ РЕДАКТИРОВАНИЯ
                    await SaveEditedMeal(mealType, products);
                }
                else
                {
                    // РЕЖИМ ДОБАВЛЕНИЯ
                    await SaveNewMeal(mealType, products);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка");
            }
        }

        // СОХРАНЕНИЕ НОВОГО ПРИЁМА ПИЩИ
        private async Task SaveNewMeal(string mealType, List<ProductDto> products)
        {
            // ПРОВЕРКА НА ДУБЛИРОВАНИЕ
            var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();
            var getNutritionHandler = serviceProvider.GetRequiredService<GetDailyNutritionQueryHandler>();

            var existingNutrition = await getNutritionHandler.Handle(new GetDailyNutritionQuery { Date = _currentDate });
            var existingMeal = existingNutrition.Meals.FirstOrDefault(m => m.Name == mealType);

            if (existingMeal != null)
            {
                // Получаем "чистое" название приёма пищи (без эмодзи)
                var cleanMealName = GetCleanMealName(mealType);

                MessageBox.Show(
                    $"Приём пищи '{cleanMealName}' уже существует на эту дату.\n\n" +
                    $"В один день можно добавить только один завтрак, один обед и т.д.\n" +
                    $"Вы можете отредактировать существующий приём пищи или выбрать другой тип.",
                    "Приём пищи уже существует",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var command = new AddMealCommand
            {
                Date = _currentDate,
                MealName = mealType,
                Items = new List<MealItemDto>()
            };

            // Конвертируем MealItemResponse в MealItemDto
            foreach (var mealItem in _mealItems)
            {
                var product = products.FirstOrDefault(p => p.Name == mealItem.ProductName);
                if (product != null)
                {
                    command.Items.Add(new MealItemDto
                    {
                        ProductId = product.Id,
                        WeightInGrams = mealItem.WeightInGrams
                    });
                }
            }

            var addResult = await _addMealHandler.Handle(command);

            if (addResult.Success)
            {
                MessageBox.Show(addResult.Message, "Успех");
                MealAdded?.Invoke(this, EventArgs.Empty);
                NavigationService?.GoBack();
            }
            else
            {
                MessageBox.Show(addResult.Message, "Ошибка");
            }
        }
        private string GetCleanMealName(string mealTypeWithEmoji)
        {
            // Убираем эмодзи и лишние пробелы
            var cleanName = mealTypeWithEmoji
                .Replace("🍳", "").Replace("🍲", "").Replace("🍛", "")
                .Replace("🥛", "").Replace("💪", "").Replace("➕", "")
                .Trim();

            return string.IsNullOrEmpty(cleanName) ? mealTypeWithEmoji : cleanName;
        }

        // СОХРАНЕНИЕ ОТРЕДАКТИРОВАННОГО ПРИЁМА ПИЩИ
        private async Task SaveEditedMeal(string mealType, List<ProductDto> products)
        {
            var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();

            // ВРЕМЕННОЕ РЕШЕНИЕ - удаляем старый и создаём новый
            // (пока нет EditMealCommandHandler)
            var repository = serviceProvider.GetRequiredService<IDailyNutritionRepository>();
            var getNutritionHandler = serviceProvider.GetRequiredService<GetDailyNutritionQueryHandler>();

            // Удаляем старый приём пищи
            await repository.DeleteMealAsync(_editingMealId);

            // Создаём новый с обновлёнными данными
            var command = new AddMealCommand
            {
                Date = _currentDate,
                MealName = mealType,
                Items = new List<MealItemDto>()
            };

            // Конвертируем MealItemResponse в MealItemDto
            foreach (var mealItem in _mealItems)
            {
                var product = products.FirstOrDefault(p => p.Name == mealItem.ProductName);
                if (product != null)
                {
                    command.Items.Add(new MealItemDto
                    {
                        ProductId = product.Id,
                        WeightInGrams = mealItem.WeightInGrams
                    });
                }
            }

            var addResult = await _addMealHandler.Handle(command);

            if (addResult.Success)
            {
                MessageBox.Show("Приём пищи успешно обновлён", "Успех");
                MealAdded?.Invoke(this, EventArgs.Empty);
                NavigationService?.GoBack();
            }
            else
            {
                MessageBox.Show(addResult.Message, "Ошибка");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}