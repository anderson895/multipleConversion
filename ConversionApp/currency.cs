using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConversionApp
{
    public partial class currency : Form
    {
        // Hardcoded exchange rates relative to USD
        private Dictionary<string, double> exchangeRates = new Dictionary<string, double>()
        {
            {"USD", 1.0},
            {"EUR", 0.91},
            {"GBP", 0.78},
            {"JPY", 144.23},
            {"AUD", 1.46},
            {"CAD", 1.35},
            {"INR", 82.73},
            {"CNY", 6.94},
            {"PHP", 56.00}  // Added Philippine Peso
        };

        public currency()
        {
            InitializeComponent();
            InitializeCurrencyConverter();
        }

        private void InitializeCurrencyConverter()
        {
            // Populate combo boxes with currency codes
            var currencies = exchangeRates.Keys;
            comboBoxFrom.Items.AddRange(currencies.ToArray());
            comboBoxTo.Items.AddRange(currencies.ToArray());

            // Default selections
            comboBoxFrom.SelectedItem = "USD";
            comboBoxTo.SelectedItem = "EUR";

            buttonConvert.Click += ButtonConvert_Click;
        }

        private void ButtonConvert_Click(object sender, EventArgs e)
        {
            // Validate input amount
            if (!double.TryParse(textBoxAmount.Text, out double amount) || amount < 0)
            {
                MessageBox.Show("Please enter a valid positive number for amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxFrom.SelectedItem == null || comboBoxTo.SelectedItem == null)
            {
                MessageBox.Show("Please select both source and target currencies.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromCurrency = comboBoxFrom.SelectedItem.ToString();
            string toCurrency = comboBoxTo.SelectedItem.ToString();

            double fromRate = exchangeRates[fromCurrency];
            double toRate = exchangeRates[toCurrency];

            // Convert amount to USD then to target currency
            double amountInUSD = amount / fromRate;
            double convertedAmount = amountInUSD * toRate;

            labelResult.Text = $"{amount} {fromCurrency} = {convertedAmount:F4} {toCurrency}";
        }
    }
}
