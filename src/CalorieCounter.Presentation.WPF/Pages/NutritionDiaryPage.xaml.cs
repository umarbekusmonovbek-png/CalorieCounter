using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using CalorieCounter.Application.Features.Products;
using System.Linq;

namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class NutritionDiaryPage : Page
    {
        private readonly IServiceProvider _serviceProvider;

        public NutritionDiaryPage(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void ShowCalendar_Click(object sender, RoutedEventArgs e)
        {
            // ИСПРАВЛЕНО: используем NavigationService для навигации между страницами
            var calendarPage = _serviceProvider.GetRequiredService<CalendarPage>();
            this.NavigationService?.Navigate(calendarPage);
        }

        private void ShowDailyNutrition_Click(object sender, RoutedEventArgs e)
        {
            // ИСПРАВЛЕНО: используем NavigationService для навигации между страницами
            var dailyNutritionPage = _serviceProvider.GetRequiredService<DailyNutritionPage>();
            this.NavigationService?.Navigate(dailyNutritionPage);
        }
        private void ShowSimpleMessage(string title, string description)
        {
            var panel = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            panel.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkSlateGray,
                Margin = new Thickness(0, 0, 0, 20)
            });

            panel.Children.Add(new TextBlock
            {
                Text = description,
                FontSize = 16,
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                MaxWidth = 400
            });

            ContentArea.Content = panel;
        }
    }
}