using MySqlX.XDevAPI.Relational;
using System;
using System.Windows.Forms;

namespace ConversionApp
{
    public partial class temperature : Form
    {
        public temperature()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            double inputTemp;
            if (!double.TryParse(txtInput.Text, out inputTemp))
            {
                MessageBox.Show("Please enter a valid numeric temperature.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string inputUnit = cmbInputUnit.SelectedItem?.ToString();
            string outputUnit = cmbOutputUnit.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(inputUnit) || string.IsNullOrEmpty(outputUnit))
            {
                MessageBox.Show("Please select both input and output units.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double tempInCelsius = ToCelsius(inputTemp, inputUnit);
            double result = FromCelsius(tempInCelsius, outputUnit);

            lblResult.Text = $"{inputTemp} {inputUnit} = {result:F2} {outputUnit}";
        }

        private double ToCelsius(double temp, string unit)
        {
            switch (unit)
            {
                case "Celsius": return temp;
                case "Fahrenheit": return (temp - 32) * 5 / 9;
                case "Kelvin": return temp - 273.15;
                default: throw new ArgumentException("Unknown unit");
            }
        }

        private double FromCelsius(double tempC, string unit)
        {
            switch (unit)
            {
                case "Celsius": return tempC;
                case "Fahrenheit": return tempC * 9 / 5 + 32;
                case "Kelvin": return tempC + 273.15;
                default: throw new ArgumentException("Unknown unit");
            }
        }
    }
}
