using StudentManagementSystem.DAL;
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
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            cmbReportType.Items.Add("Students");
            cmbReportType.Items.Add("Attendance");
            cmbReportType.SelectedIndex = 0; // default
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedItem.ToString() == "Students")
            {
                StudentDAL studentDAL = new StudentDAL();
                dgvReport.DataSource = studentDAL.GetStudents();
            }
            else if (cmbReportType.SelectedItem.ToString() == "Attendance")
            {
                AttendanceDAL attendanceDAL = new AttendanceDAL();
                dgvReport.DataSource = attendanceDAL.GetAttendance();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedItem.ToString() == "Students")
            {
                StudentDAL studentDAL = new StudentDAL();
                dgvReport.DataSource = studentDAL.GetStudents();
            }
            else if (cmbReportType.SelectedItem.ToString() == "Attendance")
            {
                AttendanceDAL attendanceDAL = new AttendanceDAL();
                dgvReport.DataSource = attendanceDAL.GetAttendance();
            }
        }
    }
}
