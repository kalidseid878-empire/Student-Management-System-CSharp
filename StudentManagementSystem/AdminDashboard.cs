using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManagementSystem.DAL;

namespace StudentManagementSystem
{
    public class AdminDashboard : Form
    {
        // Panels
        Panel header, sidebar, content;
        Label lblTitle, lblClock;

        // Reports panel controls
        private Panel panelReports;
        private DataGridView dgvReports;
        private ComboBox cmbReportType;
        private Button btnGenerateReport;

        public AdminDashboard()
        {
            BuildUI();
            InitializeReportsPanel();
            StartClock();
        }

        // ================= BUILD DASHBOARD =================
        private void BuildUI()
        {
            // FORM
            this.Text = "Student Management System - Admin";
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            // HEADER
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(33, 150, 243)
            };

            lblTitle = new Label
            {
                Text = "🎓 STUDENT MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };

            lblClock = new Label
            {
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - 180, 20)
            };

            header.Controls.Add(lblTitle);
            header.Controls.Add(lblClock);

            // SIDEBAR
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            sidebar.Controls.Add(CreateButton("🏠 Dashboard", 80, (s, e) => LoadHome()));
            sidebar.Controls.Add(CreateButton("🎓 Students", 135, (s, e) => LoadForm(new StudentForm())));
            sidebar.Controls.Add(CreateButton("👨‍🏫 Teachers", 190, (s, e) => LoadForm(new TeacherForm())));
            sidebar.Controls.Add(CreateButton("📝 Attendance", 245, (s, e) => LoadForm(new AttendanceForm())));
            sidebar.Controls.Add(CreateButton("📊 Reports", 300, ShowReports));
            sidebar.Controls.Add(CreateButton("🚪 Logout", 420, Logout, Color.IndianRed));

            // CONTENT
            content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke
            };

            // ADD CONTROLS TO FORM
            this.Controls.Add(content);
            this.Controls.Add(sidebar);
            this.Controls.Add(header);

            LoadHome();
        }

        // ================= CREATE NAV BUTTON =================
        private Button CreateButton(string text, int top, EventHandler click, Color? bg = null)
        {
            Button btn = new Button
            {
                Text = text,
                Width = 200,
                Height = 45,
                Location = new Point(10, top),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                BackColor = bg ?? Color.FromArgb(55, 55, 55)
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(70, 70, 70);
            btn.MouseLeave += (s, e) => btn.BackColor = bg ?? Color.FromArgb(55, 55, 55);

            return btn;
        }

        // ================= LOAD CHILD FORM =================
        private void LoadForm(Form f)
        {
            content.Controls.Clear();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            content.Controls.Add(f);
            f.Show();
        }

        // ================= HOME CARDS =================
        private void LoadHome()
        {
            content.Controls.Clear();

            content.Controls.Add(CreateCard("🎓 Students", "Manage student records", 40, 80, Color.DodgerBlue));
            content.Controls.Add(CreateCard("👨‍🏫 Teachers", "Manage teachers", 330, 80, Color.MediumSeaGreen));
            content.Controls.Add(CreateCard("📝 Attendance", "Daily attendance", 620, 80, Color.MediumPurple));
        }

        private Panel CreateCard(string title, string desc, int x, int y, Color color)
        {
            Panel card = new Panel
            {
                Size = new Size(260, 130),
                Location = new Point(x, y),
                BackColor = color
            };

            Label lbl1 = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 20),
                AutoSize = true
            };

            Label lbl2 = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(15, 60),
                AutoSize = true
            };

            card.Controls.Add(lbl1);
            card.Controls.Add(lbl2);

            card.Cursor = Cursors.Hand;
            card.Click += (s, e) =>
            {
                if (title.Contains("Student")) LoadForm(new StudentForm());
                if (title.Contains("Teacher")) LoadForm(new TeacherForm());
                if (title.Contains("Attendance")) LoadForm(new AttendanceForm());
            };

            return card;
        }

        // ================= CLOCK =================
        private void StartClock()
        {
            Timer t = new Timer();
            t.Interval = 1000;
            t.Tick += (s, e) => lblClock.Text = DateTime.Now.ToString("dd MMM yyyy  HH:mm:ss");
            t.Start();
        }

        // ================= LOGOUT =================
        private void Logout(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // AdminDashboard
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.ResumeLayout(false);

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        // ================== REPORTS PANEL ==================
        private void InitializeReportsPanel()
        {
            panelReports = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke
            };

            // ComboBox to select report
            cmbReportType = new ComboBox
            {
                Location = new Point(20, 20),
                Width = 150
            };
            cmbReportType.Items.Add("Students");
            cmbReportType.Items.Add("Attendance");
            cmbReportType.SelectedIndex = 0;
            panelReports.Controls.Add(cmbReportType);

            // Generate button
            btnGenerateReport = new Button
            {
                Text = "Generate Report",
                Location = new Point(180, 18),
                Width = 120
            };
            btnGenerateReport.Click += BtnGenerateReport_Click;
            panelReports.Controls.Add(btnGenerateReport);

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(350, 18),
                Width = 90
            };
            btnRefresh.Click += BtnRefresh_Click; // click event
            panelReports.Controls.Add(btnRefresh);

            // DataGridView to display report
            dgvReports = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(700, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            panelReports.Controls.Add(dgvReports);

        }

        private void BtnGenerateReport_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedItem.ToString() == "Students")
            {
                StudentDAL studentDAL = new StudentDAL();
                dgvReports.DataSource = studentDAL.GetStudents();
            }
            else if (cmbReportType.SelectedItem.ToString() == "Attendance")
            {
                AttendanceDAL attendanceDAL = new AttendanceDAL();
                dgvReports.DataSource = attendanceDAL.GetAttendance();
            }
        }
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            // Reload all data, ignoring filters
            if (cmbReportType.SelectedItem.ToString() == "Students")
            {
                StudentDAL studentDAL = new StudentDAL();
                dgvReports.DataSource = studentDAL.GetStudents();
            }
            else if (cmbReportType.SelectedItem.ToString() == "Attendance")
            {
                AttendanceDAL attendanceDAL = new AttendanceDAL();
                dgvReports.DataSource = attendanceDAL.GetAttendance();
            }
        }

        private void ShowReports(object sender, EventArgs e)
        {
            content.Controls.Clear();
            content.Controls.Add(panelReports);
            BtnGenerateReport_Click(null, null); // load default report immediately
        }
    }
}
