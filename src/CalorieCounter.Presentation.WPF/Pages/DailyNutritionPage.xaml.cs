using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Application.Interfaces;
using CalorieCounter.Application.Services;
using CalorieCounter.Domain.Entities;
using CalorieCounter.Presentation.WPF.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;



namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class DailyNutritionPage : Page
    {
        private readonly GetDailyNutritionQueryHandler _getNutritionHandler;
        private DateTime _currentDate;

        // ДОБАВЛЯЕМ ПОЛЯ ДЛЯ ЦЕЛЕВЫХ ПОКАЗАТЕЛЕЙ
        private double _targetCalories = 2000;
        private double _targetProtein = 150;
        private double _targetFat = 70;
        private double _targetCarbs = 250;
        private string _goal = "Поддержание"; // ДОБАВЛЯЕМ ПОЛЕ ДЛЯ ЦЕЛИ

        public DailyNutritionPage(GetDailyNutritionQueryHandler getNutritionHandler)
        {
            _getNutritionHandler = getNutritionHandler;
            _currentDate = DateTime.Today;
            InitializeComponent();
            LoadDailyNutrition();
        }

        public DailyNutritionPage(GetDailyNutritionQueryHandler getNutritionHandler, DateTime specificDate)
        {
            _getNutritionHandler = getNutritionHandler;
            _currentDate = specificDate;
            InitializeComponent();
            LoadDailyNutrition();
        }

        public void RefreshData()
        {
            LoadDailyNutrition();
        }

        public void SetDate(DateTime newDate)
        {
            _currentDate = newDate;
            LoadDailyNutrition();
        }

        private async void LoadDailyNutrition()
        {
            try
            {
                await LoadTargetsFromSettings();

                var query = new GetDailyNutritionQuery { Date = _currentDate };
                var response = await _getNutritionHandler.Handle(query);

                UpdateUI(response);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке рациона: {ex.Message}", "Ошибка");
            }
        }

        private async Task LoadTargetsFromSettings()
        {
            try
            {
                var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();
                var settingsService = serviceProvider.GetRequiredService<UserSettingsService>();
                var userProfile = settingsService.GetUserProfile();

                _targetCalories = userProfile.TargetCalories;
                _targetProtein = userProfile.TargetProtein;
                _targetFat = userProfile.TargetFat;
                _targetCarbs = userProfile.TargetCarbs;
                _goal = userProfile.Goal;
            }
            catch (Exception ex)
            {
                // Используем значения по умолчанию при ошибке
                _targetCalories = 2000;
                _targetProtein = 150;
                _targetFat = 70;
                _targetCarbs = 250;
                _goal = "Поддержание";
            }
        }

        private void EditMeal_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MealResponse meal)
            {
                try
                {
                    var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();

                    var addMealPageFactory = serviceProvider.GetRequiredService<Func<DateTime, AddMealPage>>();
                    var addMealPage = addMealPageFactory(_currentDate);

                    addMealPage.SetMealForEditing(meal, _currentDate);
                    addMealPage.MealAdded += OnMealAdded;

                    NavigationService?.Navigate(addMealPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при переходе к редактированию: {ex.Message}", "Ошибка");
                }
            }
        }

        private async void DeleteMeal_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is MealResponse meal)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить прием пищи \"{meal.Name}\"?\n\n" +
                                            $"Это действие нельзя отменить.",
                                            "Подтверждение удаления",
                                            MessageBoxButton.YesNo,
                                            MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();
                        var repository = serviceProvider.GetRequiredService<IDailyNutritionRepository>();

                        await repository.DeleteMealAsync(meal.MealId);
                        LoadDailyNutrition();

                        MessageBox.Show($"Прием пищи \"{meal.Name}\" удален", "Успех");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка");
                    }
                }
            }
        }

        private void UpdateUI(DailyNutritionResponse response)
        {
            DateTextBlock.Text = _currentDate.ToString("dd.MM.yyyy");

            TotalCaloriesText.Text = response.TotalCalories.ToString("0");
            TotalProteinText.Text = $"{response.TotalProtein:0.#}г";
            TotalFatText.Text = $"{response.TotalFat:0.#}г";
            TotalCarbsText.Text = $"{response.TotalCarbs:0.#}г";

            UpdateProgressBars(response.TotalCalories, response.TotalProtein, response.TotalFat, response.TotalCarbs);

            MealsContainer.Children.Clear();

            foreach (var meal in response.Meals)
            {
                var mealControl = CreateMealControl(meal);
                MealsContainer.Children.Add(mealControl);
            }

            if (response.Meals.Count == 0)
            {
                var emptyMessage = new TextBlock
                {
                    Text = "🍽️ Приемы пищи не добавлены\nНажмите 'Добавить прием пищи' чтобы начать",
                    FontSize = 16,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 50, 0, 0)
                };
                MealsContainer.Children.Add(emptyMessage);
            }
        }

        private void UpdateProgressBars(double currentCalories, double currentProtein, double currentFat, double currentCarbs)
        {
            // Рассчитываем диапазон для прогресс-бара
            var (minCalories, maxCalories, _) = CalorieCalculator.CalculateCalorieRange(_targetCalories, _goal);

            // Прогресс калорий (показываем от 0 до max)
            double caloriesPercent = maxCalories > 0 ? (currentCalories / maxCalories) * 100 : 0;
            CaloriesProgressBar.Value = Math.Min(caloriesPercent, 100);

            // Получаем статус и индикатор
            var (emoji, colorName) = CalorieCalculator.GetCalorieIndicator(currentCalories, _targetCalories, _goal);
            var status = CalorieCalculator.GetCalorieStatus(currentCalories, _targetCalories, _goal);

            string statusText = status switch
            {
                "Недобор" => $"🟠 Недобор: {currentCalories:0} / {_targetCalories:0} ккал",
                "Перебор" => $"🔴 Перебор: {currentCalories:0} / {_targetCalories:0} ккал",
                "В норме" => $"🟢 В норме: {currentCalories:0} / {_targetCalories:0} ккал",
                _ => $"{currentCalories:0} / {_targetCalories:0} ккал"
            };

            CaloriesProgressText.Text = statusText;

            // Устанавливаем цвет прогресс-бара
            var brush = ColorHelper.GetBrushFromName(colorName);
            CaloriesProgressBar.Foreground = brush;

            // Прогресс БЖУ
            ProteinProgressText.Text = $"Б: {currentProtein:0}/{_targetProtein:0}г";
            FatProgressText.Text = $"Ж: {currentFat:0}/{_targetFat:0}г";
            CarbsProgressText.Text = $"У: {currentCarbs:0}/{_targetCarbs:0}г";

            // Добавляем информацию о цели
            CaloriesProgressText.ToolTip = $"Цель: {_goal}\nДиапазон: {minCalories:0} - {maxCalories:0} ккал\nТекущее: {currentCalories:0} ккал";
        }

        private Border CreateMealControl(MealResponse meal)
        {
            var border = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Margin = new Thickness(0, 0, 0, 10),
                Padding = new Thickness(15)
            };

            var stackPanel = new StackPanel();

            var headerGrid = new Grid();
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var mealEmoji = new TextBlock
            {
                Text = GetMealEmoji(meal.Name),
                FontSize = 16,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 5, 0)
            };
            Grid.SetColumn(mealEmoji, 0);

            var mealName = new TextBlock
            {
                Text = meal.Name,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkSlateGray,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(mealName, 1);

            var mealCalories = new TextBlock
            {
                Text = $"{meal.TotalCalories:0} ккал",
                FontSize = 14,
                Foreground = Brushes.DarkRed,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 0, 0)
            };
            Grid.SetColumn(mealCalories, 2);

            var buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 0, 0)
            };

            var editButton = new Button
            {
                Content = "✏️",
                ToolTip = "Редактировать",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(5, 2, 5, 2),
                FontSize = 12,
                Margin = new Thickness(0, 0, 5, 0),
                Tag = meal
            };
            editButton.Click += EditMeal_Click;

            var deleteButton = new Button
            {
                Content = "🗑️",
                ToolTip = "Удалить",
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(5, 2, 5, 2),
                FontSize = 12,
                Tag = meal
            };
            deleteButton.Click += DeleteMeal_Click;

            buttonsPanel.Children.Add(editButton);
            buttonsPanel.Children.Add(deleteButton);
            Grid.SetColumn(buttonsPanel, 3);

            headerGrid.Children.Add(mealEmoji);
            headerGrid.Children.Add(mealName);
            headerGrid.Children.Add(mealCalories);
            headerGrid.Children.Add(buttonsPanel);
            stackPanel.Children.Add(headerGrid);

            if (meal.Items.Count > 0)
            {
                var itemsStack = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };

                foreach (var item in meal.Items)
                {
                    var itemGrid = new Grid { Margin = new Thickness(0, 5, 0, 0) };
                    itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    itemGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                    var productInfo = new TextBlock
                    {
                        Text = $"{item.ProductName} - {item.WeightInGrams}г",
                        FontSize = 14,
                        Foreground = Brushes.DimGray
                    };
                    Grid.SetColumn(productInfo, 0);

                    var itemCalories = new TextBlock
                    {
                        Text = $"{item.TotalCalories:0} ккал",
                        FontSize = 12,
                        Foreground = Brushes.Gray
                    };
                    Grid.SetColumn(itemCalories, 1);

                    itemGrid.Children.Add(productInfo);
                    itemGrid.Children.Add(itemCalories);
                    itemsStack.Children.Add(itemGrid);
                }

                stackPanel.Children.Add(itemsStack);
            }
            else
            {
                var emptyText = new TextBlock
                {
                    Text = "Продукты не добавлены",
                    FontSize = 12,
                    Foreground = Brushes.LightGray,
                    FontStyle = FontStyles.Italic,
                    Margin = new Thickness(0, 10, 0, 0)
                };
                stackPanel.Children.Add(emptyText);
            }

            var nutritionStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 10, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            nutritionStack.Children.Add(CreateNutritionBadge("Б", meal.TotalProtein));
            nutritionStack.Children.Add(CreateNutritionBadge("Ж", meal.TotalFat));
            nutritionStack.Children.Add(CreateNutritionBadge("У", meal.TotalCarbs));

            stackPanel.Children.Add(nutritionStack);

            border.Child = stackPanel;
            return border;
        }

        private string GetMealEmoji(string mealName)
        {
            return mealName.ToLower() switch
            {
                "завтрак" => "🍳",
                "обед" => "🍲",
                "ужин" => "🍛",
                "перекус" => "🥛",
                "протеиновый коктейль" => "💪",
                _ => "🍽️"
            };
        }

        private Border CreateNutritionBadge(string label, double value)
        {
            return new Border
            {
                Background = Brushes.LightGray,
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8, 3, 8, 3),
                Margin = new Thickness(5, 0, 5, 0),
                Child = new TextBlock
                {
                    Text = $"{label}: {value:0.#}г",
                    FontSize = 11,
                    Foreground = Brushes.DarkSlateGray
                }
            };
        }

        private void PreviousDay_Click(object sender, RoutedEventArgs e)
        {
            _currentDate = _currentDate.AddDays(-1);
            LoadDailyNutrition();
        }

        private void NextDay_Click(object sender, RoutedEventArgs e)
        {
            _currentDate = _currentDate.AddDays(1);
            LoadDailyNutrition();
        }

        private void AddMeal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();

                var addMealPageFactory = serviceProvider.GetRequiredService<Func<DateTime, AddMealPage>>();
                var addMealPage = addMealPageFactory(_currentDate);

                addMealPage.MealAdded += OnMealAdded;
                NavigationService?.Navigate(addMealPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии страницы добавления: {ex.Message}", "Ошибка");
            }
        }

        private void OnMealAdded(object sender, EventArgs e)
        {
            LoadDailyNutrition();
        }
    }
}