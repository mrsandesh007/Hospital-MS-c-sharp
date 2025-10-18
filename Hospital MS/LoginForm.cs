using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_MS
{
    public partial class LoginForm : Form
    {
        // Default user
        private readonly string defaultUsername = "admin";
        private readonly string defaultPassword = "1234";

        public LoginForm()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true; // hide password characters

        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username == defaultUsername && password == defaultPassword)
            {
                MessageBox.Show("Login successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open next form (Dashboard or Main Form)
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();

                // Hide current form
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

        }
    }
}
