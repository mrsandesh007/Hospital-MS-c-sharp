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
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
            "Are you sure you want to logout?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                // Show the login form again
                LoginForm loginForm = new LoginForm();
                loginForm.Show();

                // Close the current dashboard form
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PatientForm patientForm = new PatientForm();

            patientForm.Show();

            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DoctorForm doctorForm = new DoctorForm();
            doctorForm.Show();
            this.Hide();
        }
    }
}
