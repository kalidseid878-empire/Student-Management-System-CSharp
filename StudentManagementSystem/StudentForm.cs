using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem
{
    public partial class StudentForm : Form
    {
        // SQL connection string for XAMPP
        private string connectionString =
"Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SMS_DB;Integrated Security=True;";

        public StudentForm()
        {
            InitializeComponent();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            // Fill Gender ComboBox
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.SelectedIndex = -1; // No selection by default
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int age;
            bool validAge = int.TryParse(txtAge.Text.Trim(), out age);

            Student s = new Student
            {
                FullName = txtFullName.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString(),
                Age = age,
                Department = txtDepartment.Text.Trim()
            };

            if (string.IsNullOrEmpty(s.FullName) || string.IsNullOrEmpty(s.Gender) || !validAge || s.Age <= 0)
            {
                MessageBox.Show("Please enter Full Name, Gender, and a valid Age.");
                return;
            }

            StudentDAL dal = new StudentDAL();
            dal.AddStudent(s);

            dgvStudents.DataSource = dal.GetStudents();
        }

        private void DgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: handle DataGridView clicks if needed
        }

        private void TxtName_TextChanged(object sender, EventArgs e)
        {
            // Optional: handle text changed event
        }

        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to update.");
                return;
            }

            // Get StudentId from selected row
            int studentId = Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentId"].Value);

            // Parse Age properly
            int age;
            bool validAge = int.TryParse(txtAge.Text.Trim(), out age);

            // Create Student object with updated info
            Student s = new Student
            {
                StudentId = studentId,
                FullName = txtFullName.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString(),
                Age = age,
                Department = txtDepartment.Text.Trim()
            };

            // Validation
            if (string.IsNullOrEmpty(s.FullName) || string.IsNullOrEmpty(s.Gender) || !validAge || s.Age <= 0)
            {
                MessageBox.Show("Please enter Full Name, Gender, and a valid Age.");
                return;
            }

            // Update using DAL
            StudentDAL dal = new StudentDAL();
            dal.UpdateStudent(s);

            // Refresh DataGridView
            dgvStudents.DataSource = dal.GetStudents();
        }

        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                MessageBox.Show("Please select a student to delete.");
                return;
            }

            // Get StudentId from the selected row
            int studentId = Convert.ToInt32(dgvStudents.CurrentRow.Cells["StudentId"].Value);

            // Confirm deletion
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                StudentDAL dal = new StudentDAL();
                dal.DeleteStudent(studentId);

                // Refresh DataGridView
                dgvStudents.DataSource = dal.GetStudents();
            }
        }
    }
}
