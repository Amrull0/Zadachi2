using System;
using System.Linq;
using System.Windows.Forms;

namespace SuperOptima3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Задача 1: Калькулятор скидок
        private void btnDiscount_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Введите сумму покупки");
                return;
            }

            if (decimal.TryParse(txtAmount.Text, out decimal amount) && amount > 0)
            {
                decimal result = CalculateDiscount(amount);
                lblDiscountResult.Text = $"Сумма со скидкой: {result} руб.";
            }
            else
            {
                MessageBox.Show("Введите корректное число");
            }
        }

        private decimal CalculateDiscount(decimal amount)
        {
            if (amount < 1000)
                return amount;
            else if (amount <= 5000)
                return amount * 0.95m; // скидка 5%
            else
                return amount * 0.90m; // скидка 10%
        }

        // Задача 2: Проверка пароля
        private void btnCheckPassword_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            string strength = CheckPasswordStrength(password);
            lblPasswordResult.Text = $"Надежность пароля: {strength}";
        }

        private string CheckPasswordStrength(string password)
        {
            bool hasLength = password.Length >= 8;
            bool hasDigit = password.Any(char.IsDigit);

            if (hasLength && hasDigit)
                return "Надёжный";
            else if (hasLength || hasDigit)
                return "Средний";
            else
                return "Слабый";
        }

        // Задача 3: Конвертер температуры
        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtCelsius.Text, out double celsius))
            {
                double fahrenheit = celsius * 9 / 5 + 32;
                lblTempResult.Text = $"{celsius}°C = {fahrenheit:F1}°F";
            }
            else
            {
                MessageBox.Show("Введите корректную температуру в °C");
            }
        }

        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtFahrenheit.Text, out double fahrenheit))
            {
                double celsius = (fahrenheit - 32) * 5 / 9;
                lblTempResult.Text = $"{fahrenheit}°F = {celsius:F1}°C";
            }
            else
            {
                MessageBox.Show("Введите корректную температуру в °F");
            }
        }
    }
}