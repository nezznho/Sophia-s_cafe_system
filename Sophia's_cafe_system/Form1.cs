using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Sophia_s_cafe_system
{
    public partial class Form1 : Form
    {
        private const string ConnectionString = "server=localhost;database=sophiacafeinventory;uid=tbl_users;pwd=JOHNZENVATADASE;";

        public Form1()
        {
            InitializeComponent();
        }
        private void btnlogin_Click(object sender, EventArgs e)
        {
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text;

            if (ValidateLogin(username, password))
            {
                // Successful Login
                MessageBox.Show("Login successful! Welcome.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the main Inventory Form
                Form2 mainForm = new Form2();
                mainForm.Show();
                this.Hide(); // Hide the login form
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtpassword.Clear();
                txtpassword.Focus();
            }
        }
        private bool ValidateLogin(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConnectionString))
                {
                    conn.Open();
                    // Select the plain-text password from the database
                    // We only check for the password for the given username
                    string sql = "SELECT password FROM tbl_users WHERE username = @username AND is_active = TRUE";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@username", username);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string storedPassword = result.ToString();

                        // Direct comparison of plain-text passwords
                        return password.Equals(storedPassword);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log this for debugging, but show a generic failure message to the user
                MessageBox.Show("Login validation failed due to a database error.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Login Error: {ex.Message}");
            }

            return false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
