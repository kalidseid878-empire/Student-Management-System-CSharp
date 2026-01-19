using System;
using System.Windows.Forms;
using StudentManagementSystem.BLL;
using StudentManagementSystem.Models;
using System.Data.SqlClient;
using StudentManagementSystem.DAL;

namespace StudentManagementSystem
{
    public partial class TeacherForm : Form
    {
        TeacherService service = new TeacherService();
        int selectedId = 0;

        public TeacherForm()
        {
            InitializeComponent();
            LoadTeachers();
        }

        private void LoadTeachers()
        {
            dgvTeachers.DataSource = service.GetAll();
        }

        private void Clear()
        {
            txtFullName.Clear();
            cmbGender.SelectedIndex = -1;
            txtDepartment.Clear();
            txtPhone.Clear();
            selectedId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Teacher t = new Teacher
            {
                FullName = txtFullName.Text,
                Gender = cmbGender.Text,
                Department = txtDepartment.Text,
                Phone = txtPhone.Text
            };

            service.Add(t);
            LoadTeachers();
            Clear();
        }

        private void dgvTeachers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedId = Convert.ToInt32(dgvTeachers.Rows[e.RowIndex].Cells["TeacherId"].Value);
            txtFullName.Text = dgvTeachers.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
            cmbGender.Text = dgvTeachers.Rows[e.RowIndex].Cells["Gender"].Value.ToString();
            txtDepartment.Text = dgvTeachers.Rows[e.RowIndex].Cells["Department"].Value.ToString();
            txtPhone.Text = dgvTeachers.Rows[e.RowIndex].Cells["Phone"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            Teacher t = new Teacher
            {
                TeacherId = selectedId,
                FullName = txtFullName.Text,
                Gender = cmbGender.Text,
                Department = txtDepartment.Text,
                Phone = txtPhone.Text
            };

            service.Update(t);
            LoadTeachers();
            Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;

            service.Delete(selectedId);
            LoadTeachers();
            Clear();
        }

        private void TeacherForm_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            Teacher t = new Teacher
            {
                FullName = txtFullName.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString(),
                Department = txtDepartment.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };

            // Simple validation
            if (string.IsNullOrEmpty(t.FullName) || string.IsNullOrEmpty(t.Gender))
            {
                MessageBox.Show("Please enter Full Name and select Gender.");
                return;
            }

            // Create DAL object and add teacher
            TeacherDAL dal = new TeacherDAL();
            dal.AddTeacher(t);

            // Refresh DataGridView to show new teacher
            dgvTeachers.DataSource = dal.GetTeachers();
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (dgvTeachers.CurrentRow == null)
            {
                MessageBox.Show("Please select a teacher to update.");
                return;
            }

            // Get TeacherId from the selected row
            int teacherId = Convert.ToInt32(dgvTeachers.CurrentRow.Cells["TeacherId"].Value);

            // Create a Teacher object with updated info from textboxes
            Teacher t = new Teacher
            {
                TeacherId = teacherId,
                FullName = txtFullName.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString(),
                Department = txtDepartment.Text.Trim(),
                Phone = txtPhone.Text.Trim()
            };

            // Validation
            if (string.IsNullOrEmpty(t.FullName) || string.IsNullOrEmpty(t.Gender))
            {
                MessageBox.Show("Please enter Full Name and select Gender.");
                return;
            }

            // Update using DAL
            TeacherDAL dal = new TeacherDAL();
            dal.UpdateTeacher(t);

            // Refresh DataGridView
            dgvTeachers.DataSource = dal.GetTeachers();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvTeachers.CurrentRow == null)
            {
                MessageBox.Show("Please select a teacher to delete.");
                return;
            }

            // Get TeacherId from the selected row
            int teacherId = Convert.ToInt32(dgvTeachers.CurrentRow.Cells["TeacherId"].Value);

            // Confirm deletion
            DialogResult result = MessageBox.Show("Are you sure you want to delete this teacher?",
                                                  "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                TeacherDAL dal = new TeacherDAL();
                dal.DeleteTeacher(teacherId);

                // Refresh DataGridView
                dgvTeachers.DataSource = dal.GetTeachers();
            }
        }
    }
}
