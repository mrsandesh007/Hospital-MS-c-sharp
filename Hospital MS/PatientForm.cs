using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Hospital_MS
{
    public partial class PatientForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-LLESKV1\SQLEXPRESS01;Initial Catalog=HospitalDB;Integrated Security=True;";

        public PatientForm()
        {
            InitializeComponent();
            this.Load += PatientForm_Load;

            // Make PatientID readonly
            txtPatientID.ReadOnly = true;
        }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            // Load doctors into combo box
            LoadDoctors();

            // Load patients into DataGridView
            LoadPatients();
        }

        private void LoadDoctors()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT DoctorID, FullName FROM Doctors", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDoctor.DataSource = dt;
                cmbDoctor.DisplayMember = "FullName";
                cmbDoctor.ValueMember = "DoctorID";
                cmbDoctor.SelectedIndex = -1;
            }
        }

        private void LoadPatients()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT p.PatientID, p.FullName, p.Age, p.Gender, p.Address, p.Contact, 
                   p.Disease, p.DoctorID, d.FullName AS DoctorName, 
                   p.AdmissionDate, p.Remarks
            FROM Patients p
            LEFT JOIN Doctors d ON p.DoctorID = d.DoctorID
            ORDER BY p.PatientID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPatients.DataSource = dt;

                // Hide DoctorID from grid
                dgvPatients.Columns["DoctorID"].Visible = false;
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Simple validation
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                cmbGender.SelectedIndex == -1 ||
                cmbDoctor.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            // Insert into database
            string query = @"
                INSERT INTO Patients
                (FullName, Age, Gender, Address, Contact, Disease, DoctorID, AdmissionDate, Remarks, CreatedAt)
                VALUES
                (@FullName, @Age, @Gender, @Address, @Contact, @Disease, @DoctorID, @AdmissionDate, @Remarks, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(txtAge.Text));
                cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Disease", txtDisease.Text);
                cmd.Parameters.AddWithValue("@DoctorID", Convert.ToInt32(cmbDoctor.SelectedValue));
                cmd.Parameters.AddWithValue("@AdmissionDate", dtpAdmissionDate.Value);
                cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Patient added successfully!");

            // Refresh DataGridView immediately after adding
            LoadPatients();
            ClearForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1️⃣ Make sure a row is selected
            if (dgvPatients.CurrentRow == null)
            {
                MessageBox.Show("Please select a patient to delete.");
                return;
            }

            // Get the PatientID of selected row
            int patientId = Convert.ToInt32(dgvPatients.CurrentRow.Cells["PatientID"].Value);

            // Ask for confirmation to delete data
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                // Delete data from the database
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Patients WHERE PatientID = @PatientID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", patientId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Patient deleted successfully!");

                // Refresh the table after data is aded
                LoadPatients();
                ClearForm();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvPatients.SelectedRows[0];

                txtPatientID.Text = row.Cells["PatientID"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                //cmbGender.Text = row.Cells["Gender"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
                txtContact.Text = row.Cells["Contact"].Value.ToString();
                txtDisease.Text = row.Cells["Disease"].Value.ToString();
                txtRemarks.Text = row.Cells["Remarks"].Value.ToString();
                dtpAdmissionDate.Text = row.Cells["AdmissionDate"].Value.ToString();

                // 🟢 Set Gender combo box
                if (row.Cells["Gender"].Value != null)
                {
                    cmbGender.SelectedItem = row.Cells["Gender"].Value.ToString();
                }
                else
                {
                    cmbGender.SelectedIndex = -1; // no selection
                }

                // Set Doctor dropdown (foreign key)
                if (row.Cells["DoctorID"].Value != DBNull.Value)
                    cmbDoctor.SelectedValue = Convert.ToInt32(row.Cells["DoctorID"].Value);
                else
                    cmbDoctor.SelectedIndex = -1;

                // Make PatientID read-only (don’t allow change)
                txtPatientID.ReadOnly = true;
            }
            else
            {
                MessageBox.Show("Please select a record to edit.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPatientID.Text == "")
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Patients
                         SET FullName = @FullName,
                             Age = @Age,
                             Gender = @Gender,
                             Address = @Address,
                             Contact = @Contact,
                             Disease = @Disease,
                             DoctorID = @DoctorID,
                             AdmissionDate = @AdmissionDate,
                             Remarks = @Remarks
                         WHERE PatientID = @PatientID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem?.ToString() ?? "");
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Disease", txtDisease.Text);
                cmd.Parameters.AddWithValue("@DoctorID", cmbDoctor.SelectedValue ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AdmissionDate", dtpAdmissionDate.Value);
                cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text);
                cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Record updated successfully!");

            // Refresh table
            LoadPatients();
            ClearForm();



        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientID.Clear();
            txtFullName.Clear();
            txtAge.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtDisease.Clear();
            txtRemarks.Clear();
            cmbGender.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            txtPatientID.ReadOnly = true;
        }

        private void ClearForm()
        {
            txtPatientID.Clear();
            txtFullName.Clear();
            txtAge.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtDisease.Clear();
            txtRemarks.Clear();
            cmbGender.SelectedIndex = -1;
            cmbDoctor.SelectedIndex = -1;
            txtPatientID.ReadOnly = true;
        }

    }
}
