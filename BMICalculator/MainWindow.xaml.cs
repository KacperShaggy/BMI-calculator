using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace BMICalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            // Wprowadź dane użytkownika
            if (ValidateInput())
            {
                double weight = Convert.ToDouble(WeightTextBox.Text);
                double height = Convert.ToDouble(HeightTextBox.Text) / 100; // przekształcamy na metry
                int age = Convert.ToInt32(AgeTextBox.Text);
                string gender = ((ComboBoxItem)GenderComboBox.SelectedItem).Content.ToString();
                double waist = Convert.ToDouble(WaistTextBox.Text);
                double hip = Convert.ToDouble(HipTextBox.Text);

                // Oblicz BMI
                double bmi = weight / (height * height);
                BmiResultText.Text = bmi.ToString("F2");

                // Określenie kategorii BMI
                string category = GetCategory(bmi);
                CategoryText.Text = category;

                // Oblicz WHR (Waist-to-Hip Ratio)
                double whr = waist / hip;
                WhrResultText.Text = whr.ToString("F2");

                // Oblicz BMR (Basal Metabolic Rate)
                double bmr = CalculateBMR(weight, height, age, gender);
                BmrResultText.Text = bmr.ToString("F2");

                // Zapisz dane do historii pomiarów
                HistoryDataGrid.Items.Add(new { ID = UserIdTextBox.Text, BMI = bmi, Category = category, WHR = whr, BMR = bmr });
            }
        }

        private bool ValidateInput()
        {
            // Sprawdzanie, czy wszystkie pola zostały wypełnione
            if (string.IsNullOrEmpty(WeightTextBox.Text) ||
                string.IsNullOrEmpty(HeightTextBox.Text) ||
                string.IsNullOrEmpty(AgeTextBox.Text) ||
                GenderComboBox.SelectedItem == null ||
                string.IsNullOrEmpty(WaistTextBox.Text) ||
                string.IsNullOrEmpty(HipTextBox.Text))
            {
                MessageBox.Show("Proszę wypełnić wszystkie pola.");
                return false;
            }
            return true;
        }

        private string GetCategory(double bmi)
        {
            if (bmi < 18.5) return "Niedowaga";
            if (bmi < 24.9) return "Prawidłowa masa ciała";
            if (bmi < 29.9) return "Nadwaga";
            return "Otyłość";
        }

        private double CalculateBMR(double weight, double height, int age, string gender)
        {
            double bmr;
            if (gender == "Mężczyzna")
            {
                bmr = 10 * weight + 6.25 * height * 100 - 5 * age + 5; // Mężczyzna
            }
            else
            {
                bmr = 10 * weight + 6.25 * height * 100 - 5 * age - 161; // Kobieta
            }
            return bmr;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Zapisz dane do pliku tekstowego
            string result = $"ID użytkownika: {UserIdTextBox.Text}\nWynik BMI: {BmiResultText.Text}\nKategoria: {CategoryText.Text}\nWHR: {WhrResultText.Text}\nBMR: {BmrResultText.Text}";
            string filePath = $"{UserIdTextBox.Text}_wynik.txt";
            File.WriteAllText(filePath, result);
            MessageBox.Show($"Wyniki zapisano do pliku: {filePath}");
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            // Eksportuj do pliku CSV
            string csvData = $"ID użytkownika,BMI,Kategoria,WHR,BMR\n{UserIdTextBox.Text},{BmiResultText.Text},{CategoryText.Text},{WhrResultText.Text},{BmrResultText.Text}";
            string filePath = $"{UserIdTextBox.Text}_wyniki.csv";
            File.WriteAllText(filePath, csvData);
            MessageBox.Show($"Wyniki zapisano do pliku CSV: {filePath}");
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            // Wyczyść wszystkie pola
            UserIdTextBox.Clear();
            WeightTextBox.Clear();
            HeightTextBox.Clear();
            AgeTextBox.Clear();
            WaistTextBox.Clear();
            HipTextBox.Clear();
            BmiResultText.Clear();
            CategoryText.Clear();
            WhrResultText.Clear();
            BmrResultText.Clear();
        }
    }
}
