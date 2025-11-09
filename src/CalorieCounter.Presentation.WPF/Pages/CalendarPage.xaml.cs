using CalorieCounter.Application.Features.DailyNutrition;
using CalorieCounter.Domain.Entities;
using CalorieCounter.Presentation.WPF.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Navigation;

namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class CalendarPage : Page
    {
        private readonly GetDailyNutritionQueryHandler _getNutritionHandler;
        private DateTime _currentMonth;
        private List<DayInfo> _dayInfos = new();

        public CalendarPage(GetDailyNutritionQueryHandler getNutritionHandler)
        {
            _getNutritionHandler = getNutritionHandler;
            _currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            InitializeComponent();
            LoadCalendarData();
        }

        private async void LoadCalendarData()
        {
            try
            {
                _dayInfos = new List<DayInfo>();

                var daysInMonth = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);

                for (int day = 1; day <= daysInMonth; day++)
                {
                    var date = new DateTime(_currentMonth.Year, _currentMonth.Month, day);
                    var nutrition = await _getNutritionHandler.Handle(new GetDailyNutritionQuery { Date = date });

                    _dayInfos.Add(new DayInfo
                    {
                        Date = date,
                        DayNumber = day,
                        TotalCalories = nutrition.TotalCalories,
                        HasData = nutrition.Meals.Any(),
                        IsToday = date.Date == DateTime.Today,
                        IsCurrentMonth = true
                    });
                }

                // Добавляем пустые дни в начале месяца
                var firstDayOfMonth = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
                var firstDayWeek = (int)firstDayOfMonth.DayOfWeek;
                firstDayWeek = firstDayWeek == 0 ? 6 : firstDayWeek - 1;

                for (int i = 0; i < firstDayWeek; i++)
                {
                    _dayInfos.Insert(0, new DayInfo { IsCurrentMonth = false });
                }

                // Добавляем пустые дни в конце месяца
                var totalCells = 42;
                while (_dayInfos.Count < totalCells)
                {
                    _dayInfos.Add(new DayInfo { IsCurrentMonth = false });
                }

                UpdateCalendarUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке календаря: {ex.Message}", "Ошибка");
            }
        }

        private void UpdateCalendarUI()
        {
            var culture = new CultureInfo("ru-RU");
            MonthYearTextBlock.Text = _currentMonth.ToString("MMMM yyyy", culture).ToUpper();

            CalendarItemsControl.ItemsSource = null;
            CalendarItemsControl.ItemsSource = _dayInfos;
        }

        private void PreviousMonth_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(-1);
            LoadCalendarData();
        }

        private void NextMonth_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = _currentMonth.AddMonths(1);
            LoadCalendarData();
        }

        private void Today_Click(object sender, RoutedEventArgs e)
        {
            _currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            LoadCalendarData();
        }

        private async void DayButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is DayInfo dayInfo && dayInfo.IsCurrentMonth)
            {
                try
                {
                    var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();
                    var getNutritionHandler = serviceProvider.GetRequiredService<GetDailyNutritionQueryHandler>();

                    var dailyNutritionPage = new DailyNutritionPage(getNutritionHandler, dayInfo.Date);

                    NavigationService?.Navigate(dailyNutritionPage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при переходе: {ex.Message}", "Ошибка");
                }
            }
        }
    }

    public class DayInfo
    {
        public DateTime Date { get; set; }
        public int DayNumber { get; set; }
        public double TotalCalories { get; set; }
        public bool HasData { get; set; }
        public bool IsToday { get; set; }
        public bool IsCurrentMonth { get; set; }

        public string CaloriesText => HasData ? $"{TotalCalories:0} ккал" : "";

        public string Indicator
        {
            get
            {
                if (!HasData) return "";

                double targetCalories = 2000;
                string goal = "Поддержание";

                var (emoji, _) = CalorieCalculator.GetCalorieIndicator(TotalCalories, targetCalories, goal);
                return emoji;
            }
        }

        public SolidColorBrush BackgroundColor
        {
            get
            {
                if (!IsCurrentMonth) return ColorHelper.GetTransparentBrush();
                if (IsToday) return ColorHelper.GetTodayBrush();
                if (HasData)
                {
                    double targetCalories = 2000;
                    string goal = "Поддержание";

                    var (_, colorName) = CalorieCalculator.GetCalorieIndicator(TotalCalories, targetCalories, goal);
                    return ColorHelper.GetBrushFromName(colorName);
                }
                return ColorHelper.GetDefaultBrush();
            }
        }

        public SolidColorBrush DayNumberColor => IsCurrentMonth ?
            ColorHelper.GetDarkSlateGrayBrush() :
            ColorHelper.GetLightGrayBrush();

        public SolidColorBrush CaloriesColor
        {
            get
            {
                if (!HasData) return ColorHelper.GetTransparentBrush();
                return new SolidColorBrush(Colors.White);
            }
        }
    }
}