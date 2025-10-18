using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_MS
{
    public partial class DoctorForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-LLESKV1\SQLEXPRESS01;Initial Catalog=HospitalDB;Integrated Security=True;";

        public DoctorForm()
        {
            InitializeComponent();
            LoadDoctors();
            txtDoctorID.ReadOnly = true;

        }

        private void LoadDoctors()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DoctorID, FullName, Specialization, Contact FROM Doctors";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dvgDoctors.DataSource = dt;
                dvgDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDoctorName.Text) ||
            string.IsNullOrWhiteSpace(txtSpeciaization.Text) ||
            string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            // Insert into database
            string query = @"
                INSERT INTO Doctors
                (FullName, Specialization, Contact)
                VALUES
                (@FullName, @Specialization, @Contact)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", txtDoctorName.Text);
                cmd.Parameters.AddWithValue("@Specialization", txtSpeciaization.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Doctor added successfully!");

            // Refresh DataGridView immediately after adding
            LoadDoctors();
            ClearForm();
        }
        private void ClearForm()
        {
            txtDoctorID.Clear();
            txtDoctorName.Clear();
            txtSpeciaization.Clear();
            txtContact.Clear();
            txtDoctorID.ReadOnly = true;
            dvgDoctors.ClearSelection();
        }

        private void dvgDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // ignore header row
            {
                DataGridViewRow row = dvgDoctors.Rows[e.RowIndex];

                // Fill textboxes with selected row values
                txtDoctorID.Text = row.Cells["DoctorID"].Value.ToString();
                txtDoctorName.Text = row.Cells["FullName"].Value.ToString();
                txtSpeciaization.Text = row.Cells["Specialization"].Value.ToString();
                txtContact.Text = row.Cells["Contact"].Value.ToString();

                txtDoctorID.ReadOnly = true; // do not allow editing ID
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (dvgDoctors.CurrentRow == null)
            {
                MessageBox.Show("Please select a doctor to delete.");
                return;
            }

            int doctorId = Convert.ToInt32(dvgDoctors.CurrentRow.Cells["DoctorID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check if any patients have this doctor
                string checkQuery = "SELECT COUNT(*) FROM Patients WHERE DoctorID = @DoctorID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@DoctorID", doctorId);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Cannot delete doctor. There are patients assigned to this doctor.");
                    return;
                }

                // Proceed to delete
                string deleteQuery = "DELETE FROM Doctors WHERE DoctorID = @DoctorID";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                deleteCmd.Parameters.AddWithValue("@DoctorID", doctorId);
                deleteCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Doctor deleted successfully!");
            LoadDoctors();
            ClearForm();
        }
    }
}
