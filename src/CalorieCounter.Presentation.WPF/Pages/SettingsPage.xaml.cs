using System;
using System.Windows;
using System.Windows.Controls;
using CalorieCounter.Application.Services;
using CalorieCounter.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace CalorieCounter.Presentation.WPF.Pages
{
    public partial class SettingsPage : Page
    {
        private readonly UserSettingsService _settingsService;
        private UserProfile _currentProfile;

        public SettingsPage()
        {
            var serviceProvider = ((App)System.Windows.Application.Current).GetServiceProvider();
            _settingsService = serviceProvider.GetRequiredService<UserSettingsService>();
            InitializeComponent();
            LoadUserProfile();
        }

        private void LoadUserProfile()
        {
            try
            {
                _currentProfile = _settingsService.GetUserProfile();
                UpdateFormFromProfile();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке профиля: {ex.Message}", "Ошибка");
                _currentProfile = new UserProfile();
            }
        }

        private void UpdateFormFromProfile()
        {
            UserNameTextBox.Text = _currentProfile.Name;
            AgeTextBox.Text = _currentProfile.Age.ToString();

            foreach (ComboBoxItem item in GenderComboBox.Items)
            {
                if (item.Content.ToString() == _currentProfile.Gender)
                {
                    GenderComboBox.SelectedItem = item;
                    break;
                }
            }

            HeightTextBox.Text = _currentProfile.Height.ToString();
            WeightTextBox.Text = _currentProfile.Weight.ToString();

            foreach (ComboBoxItem item in ActivityComboBox.Items)
            {
                if (item.Content.ToString() == _currentProfile.ActivityLevel)
                {
                    ActivityComboBox.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboBoxItem item in GoalComboBox.Items)
            {
                if (item.Content.ToString() == _currentProfile.Goal)
                {
                    GoalComboBox.SelectedItem = item;
                    break;
                }
            }

            UpdateTargetDisplays();
        }

        private void UpdateTargetDisplays()
        {
            TargetCaloriesTextBox.Text = _currentProfile.TargetCalories.ToString("0");
            TargetProteinTextBox.Text = _currentProfile.TargetProtein.ToString("0");
            TargetFatTextBox.Text = _currentProfile.TargetFat.ToString("0");
            TargetCarbsTextBox.Text = _currentProfile.TargetCarbs.ToString("0");
        }

        private void CalculateTargets_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateProfileFromForm();
                _currentProfile.CalculateTargets();
                UpdateTargetDisplays();

                MessageBox.Show("Целевые показатели рассчитаны автоматически!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчёте: {ex.Message}", "Ошибка");
            }
        }

        private void GoalComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_currentProfile != null && IsLoaded)
            {
                CalculateTargets_Click(sender, e);
            }
        }

        private void UpdateProfileFromForm()
        {
            if (_currentProfile == null) return;

            _currentProfile.Name = UserNameTextBox.Text;
            _currentProfile.Age = int.TryParse(AgeTextBox.Text, out int age) ? age : 25;
            _currentProfile.Gender = (GenderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Мужской";
            _currentProfile.Height = double.TryParse(HeightTextBox.Text, out double height) ? height : 175;
            _currentProfile.Weight = double.TryParse(WeightTextBox.Text, out double weight) ? weight : 70;
            _currentProfile.ActivityLevel = (ActivityComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Умеренный";
            _currentProfile.Goal = (GoalComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Поддержание";
        }

        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateProfileFromForm();

                if (double.TryParse(TargetCaloriesTextBox.Text, out double calories))
                    _currentProfile.TargetCalories = calories;
                if (double.TryParse(TargetProteinTextBox.Text, out double protein))
                    _currentProfile.TargetProtein = protein;
                if (double.TryParse(TargetFatTextBox.Text, out double fat))
                    _currentProfile.TargetFat = fat;
                if (double.TryParse(TargetCarbsTextBox.Text, out double carbs))
                    _currentProfile.TargetCarbs = carbs;

                _settingsService.SaveUserProfile(_currentProfile);

                MessageBox.Show("Настройки успешно сохранены!\n\n" +
                               $"Целевые калории: {_currentProfile.TargetCalories:0}\n" +
                               $"Белки: {_currentProfile.TargetProtein:0}г\n" +
                               $"Жиры: {_currentProfile.TargetFat:0}г\n" +
                               $"Углеводы: {_currentProfile.TargetCarbs:0}г",
                               "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка");
            }
        }
    }
}