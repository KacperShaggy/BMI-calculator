using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace BMI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateBMI_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(WeightInput.Text, out double weight))
            {
                MessageBox.Show("Nieprawidłowa wartość wagi. Używaj tylko liczb.");
                return;
            }

            if (!double.TryParse(HeightInput.Text, out double height))
            {
                MessageBox.Show("Nieprawidłowa wartość wzrostu. Używaj tylko liczb.");
                return;
            }

            string weightUnit = ((ComboBoxItem)WeightUnit.SelectedItem).Content.ToString();
            string heightUnit = ((ComboBoxItem)HeightUnit.SelectedItem).Content.ToString();

            if (weightUnit == "lbs")
            {
                weight *= 0.453592;
            }

            if (heightUnit == "ft")
            {
                height *= 30.48;
            }

            if (weight < 25 || weight > 200)
            {
                MessageBox.Show("Waga musi być w zakresie 25 - 200 kg.");
                return;
            }

            if (height < 100 || height > 250)
            {
                MessageBox.Show("Wzrost musi być w zakresie 100 - 250 cm.");
                return;
            }

            double heightInMeters = height / 100.0;
            double bmi = weight / (heightInMeters * heightInMeters);
            bmi = Math.Round(bmi, 2);

            BMIResult.Text = $"Twoje BMI: {bmi}";

            string category;
            string suggestion;

            if (bmi < 18.5)
            {
                category = "Niedowaga";
                suggestion = "Zwiększ kaloryczność posiłków i skonsultuj się z dietetykiem.";
            }
            else if (bmi < 25)
            {
                category = "Waga prawidłowa";
                suggestion = "Gratulacje! Utrzymuj zdrowy styl życia.";
            }
            else if (bmi < 30)
            {
                category = "Nadwaga";
                suggestion = "Wprowadź więcej aktywności fizycznej i zbilansowaną dietę.";
            }
            else
            {
                category = "Otyłość";
                suggestion = "Skontaktuj się z lekarzem i rozpocznij plan redukcji masy ciała.";
            }

            BMICategory.Text = $"Stan BMI: {category}";
            BMISuggestion.Text = $"Sugestia: {suggestion}";
        }
    }
}
