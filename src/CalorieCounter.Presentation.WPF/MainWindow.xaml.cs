using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using CalorieCounter.Presentation.WPF.Pages;

namespace CalorieCounter.Presentation.WPF
{
    public partial class MainWindow : Window
    {
        private readonly IServiceProvider _serviceProvider;

        public MainWindow(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        // Обработчики для быстрого доступа (клик по блокам)
        private void QuickAccessNutrition_Click(object sender, MouseButtonEventArgs e)
        {
            ShowNutritionDiary_Click(sender, new RoutedEventArgs());
        }

        private void QuickAccessProducts_Click(object sender, MouseButtonEventArgs e)
        {
            ShowProducts_Click(sender, new RoutedEventArgs());
        }

        private void QuickAccessSettings_Click(object sender, MouseButtonEventArgs e)
        {
            ShowSettings_Click(sender, new RoutedEventArgs());
        }

        private void ShowProducts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var productsPage = _serviceProvider.GetRequiredService<ProductsPage>();
                MainFrame.Navigate(productsPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии продуктов: {ex.Message}", "Ошибка");
            }
        }

        private void ShowNutritionDiary_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var nutritionPage = _serviceProvider.GetRequiredService<NutritionDiaryPage>();
                MainFrame.Navigate(nutritionPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии рациона: {ex.Message}", "Ошибка");
            }
        }

        private void ShowSettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var settingsPage = _serviceProvider.GetRequiredService<SettingsPage>();
                MainFrame.Navigate(settingsPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии настроек: {ex.Message}", "Ошибка");
            }
        }

        private void ShowAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("CalorieCounter - Приложение для подсчёта калорий\n\n" +
                           "Функции:\n" +
                           "• Учёт дневного рациона\n" +
                           "• База продуктов\n" +
                           "• Календарь питания\n" +
                           "• Статистика и аналитика", "О программе");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}