using System;
using System.Windows;
using System.Windows.Controls;
using CalorieCounter.Application.Features.Products;
using System.Collections.Generic;
using System.Linq;

namespace CalorieCounter.Presentation.WPF.Dialogs
{
    public partial class SelectProductDialog : Window
    {
        public ProductDto SelectedProduct { get; private set; }
        public double SelectedWeight { get; private set; }

        public SelectProductDialog(List<ProductDto> products)
        {
            InitializeComponent();
            ProductsGrid.ItemsSource = products;

            // Выбираем первый продукт по умолчанию
            if (products.Any())
            {
                ProductsGrid.SelectedItem = products.First();
            }

            UpdateCalculation();
        }

        private void UpdateCalculation()
        {
            // Проверяем, что контролы инициализированы
            if (CalculationText == null || ProductsGrid == null || WeightTextBox == null)
                return;

            if (ProductsGrid.SelectedItem is ProductDto product &&
                double.TryParse(WeightTextBox.Text, out double weight) && weight > 0)
            {
                var calories = product.Calories * weight / 100.0;
                var protein = product.Protein * weight / 100.0;
                var fat = product.Fat * weight / 100.0;
                var carbs = product.Carbs * weight / 100.0;

                CalculationText.Text =
                    $"{product.Name} - {weight}г:\n" +
                    $"Калории: {calories:0} ккал | " +
                    $"Белки: {protein:0.#}г | " +
                    $"Жиры: {fat:0.#}г | " +
                    $"Углеводы: {carbs:0.#}г";
            }
            else
            {
                CalculationText.Text = "Выберите продукт и укажите вес";
            }
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateCalculation();
        }

        private void WeightTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateCalculation();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is not ProductDto product)
            {
                MessageBox.Show("Выберите продукт", "Ошибка");
                return;
            }

            if (!double.TryParse(WeightTextBox.Text, out double weight) || weight <= 0)
            {
                MessageBox.Show("Введите корректный вес", "Ошибка");
                return;
            }

            SelectedProduct = product;
            SelectedWeight = weight;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}