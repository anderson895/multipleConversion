using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net;
using System.Text.RegularExpressions;

namespace ConversionApp
{
    public partial class users : Form
    {
        private string connectionString = "server=127.0.0.1;database=conversionapp;uid=root;pwd=;";
        private int selectedAccountId = -1;

        public users()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT account_id, account_username, account_name FROM account";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewUsers.DataSource = dt;
            }

            ClearForm();
        }

        private void ClearForm()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtName.Text = "";
            selectedAccountId = -1;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private bool IsPasswordComplex(string password)
        {
            if (password.Length < 8) return false; // Minimum length
            if (!Regex.IsMatch(password, @"[A-Z]")) return false; // Uppercase
            if (!Regex.IsMatch(password, @"[a-z]")) return false; // Lowercase
            if (!Regex.IsMatch(password, @"[0-9]")) return false; // Digit
            if (!Regex.IsMatch(password, @"[\W_]")) return false; // Special character
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!IsPasswordComplex(txtPassword.Text))
            {
                MessageBox.Show("Password must be at least 8 characters long, " +
                                "include uppercase, lowercase, number, and special character.");
                return;
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string insertQuery = "INSERT INTO account (account_username, account_password, account_name) VALUES (@username, @password, @name)";
                using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User added successfully!");
                        LoadUsers();
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show("Error adding user: " + ex.Message);
                    }
                }
            }
        }

        private void dataGridViewUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewUsers.Rows[e.RowIndex];
                selectedAccountId = Convert.ToInt32(row.Cells["account_id"].Value);
                txtUsername.Text = row.Cells["account_username"].Value.ToString();
                txtName.Text = row.Cells["account_name"].Value.ToString();
                txtPassword.Text = "";

                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAccountId == -1)
            {
                MessageBox.Show("Please select a user to update.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please fill username and name.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                if (!string.IsNullOrEmpty(txtPassword.Text))
                {
                    if (!IsPasswordComplex(txtPassword.Text))
                    {
                        MessageBox.Show("Password must be at least 8 characters long, " +
                                        "include uppercase, lowercase, number, and special character.");
                        return;
                    }

                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);
                    string updateQuery = "UPDATE account SET account_username=@username, account_password=@password, account_name=@name WHERE account_id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@id", selectedAccountId);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User updated successfully!");
                            LoadUsers();
                        }
                        catch (MySqlException ex)
                        {
                            MessageBox.Show("Error updating user: " + ex.Message);
                        }
                    }
                }
                else
                {
                    string updateQuery = "UPDATE account SET account_username=@username, account_name=@name WHERE account_id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@id", selectedAccountId);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User updated successfully!");
                            LoadUsers();
                        }
                        catch (MySqlException ex)
                        {
                            MessageBox.Show("Error updating user: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAccountId == -1)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM account WHERE account_id=@id";
                    using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedAccountId);
                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User deleted successfully!");
                            LoadUsers();
                        }
                        catch (MySqlException ex)
                        {
                            MessageBox.Show("Error deleting user: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
