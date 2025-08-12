using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Logging;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;


namespace ConversionApp
{
    public partial class home : Form
    {

        private int _userId;

        public home(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void btnTemperature_Click(object sender, EventArgs e)
        {
            temperature Temperature = new temperature();
            Temperature.Show();
        }

        private void btnCurrency_Click(object sender, EventArgs e)
        {
            currency Currency = new currency();
            Currency.Show();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            users Users = new users();
            Users.Show();
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            calculator Calculator = new calculator();
            Calculator.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 Login = new Form1();
            Login.Show();
            this.Hide();
        }

        private void btnEncryptDecrypt_Click(object sender, EventArgs e)
        {
            encryptAndDecrypt encrdcrypt = new encryptAndDecrypt();
            encrdcrypt.Show();
        }
    }
}
