using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class AttendanceForm : Form
    {
        public AttendanceForm()
        {
            InitializeComponent();
        }

        private void btnMark_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            int studentId = Convert.ToInt32(cmbStudent.SelectedValue);
            DateTime date = dtpDate.Value.Date;

            // Check if attendance already exists for this student and date
            AttendanceDAL dal = new AttendanceDAL();
            DataTable dtCheck = dal.GetAttendance();
            bool exists = false;

            foreach (DataRow row in dtCheck.Rows)
            {
                if ((int)row["StudentId"] == studentId && ((DateTime)row["AttendanceDate"]).Date == date)
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                MessageBox.Show("Attendance already marked for this student on this date.");
                return;
            }

            // Create Attendance object
            Attendance a = new Attendance
            {
                StudentId = studentId,
                AttendanceDate = date,
                Status = cmbStatus.SelectedItem.ToString()
            };

            // Save attendance
            dal.MarkAttendance(a);

            // Refresh DataGridView
            dgvAttendance.DataSource = dal.GetAttendance();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            StudentDAL studentDAL = new StudentDAL();
            DataTable dtStudents = studentDAL.GetStudents();

            cmbStudent.DataSource = dtStudents;
            cmbStudent.DisplayMember = "FullName"; // what is shown in ComboBox
            cmbStudent.ValueMember = "StudentId";  // actual value sent to DB

        

            // 3. Load attendance records into DataGridView
            AttendanceDAL attendanceDAL = new AttendanceDAL();
            dgvAttendance.DataSource = attendanceDAL.GetAttendance();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
