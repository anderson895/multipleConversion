using BCrypt.Net;
using MySql.Data.MySqlClient;

namespace ConversionApp
{
    public partial class Form1 : Form
    {

        private int failedAttempts = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            string connStr = "Server=127.0.0.1;Database=conversionApp;User ID=root;Password=;SslMode=None;";
            string query = "SELECT account_id, account_password FROM account WHERE account_username = @username LIMIT 1";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);

                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32("account_id");
                            string storedHash = reader.GetString("account_password");

                            if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                            {
                                MessageBox.Show("Login successful!");

                                // Reset failed attempts
                                failedAttempts = 0;

                                // Pass user_id to dashboard
                                home Home = new home(userId);
                                Home.Show();
                                this.Hide();
                            }
                            else
                            {
                                HandleFailedAttempt();
                            }
                        }
                        else
                        {
                            HandleFailedAttempt();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }


        }

        private void HandleFailedAttempt()
        {
            failedAttempts++;
            int remaining = 3 - failedAttempts;

            if (remaining > 0)
            {
                MessageBox.Show($"Invalid username or password.\nRemaining attempts: {remaining}");
            }
            else
            {
                MessageBox.Show("3 failed attempts reached. Program will now close.");
                Application.Exit();
            }
        }
    }
}
