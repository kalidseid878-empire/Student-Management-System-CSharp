using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public class LoginForm : Form
    {
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private ProgressBar progressBar;
        private Timer loginTimer;

        public LoginForm()
        {
            InitializeLoginUI();
        }

        private void InitializeLoginUI()
        {
            this.Text = "Student Management System - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(420, 360);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblTitle = new Label
            {
                Text = "Student Management System",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(40, 20)
            };

            lblUsername = new Label
            {
                Text = "Username",
                Location = new Point(50, 90)
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 115),
                Size = new Size(300, 25)
            };

            lblPassword = new Label
            {
                Text = "Password",
                Location = new Point(50, 150)
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 175),
                Size = new Size(300, 25),
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(50, 215),
                Size = new Size(300, 35),
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;

            progressBar = new ProgressBar
            {
                Location = new Point(50, 265),
                Size = new Size(300, 15),
                Visible = false
            };

            loginTimer = new Timer { Interval = 30 };
            loginTimer.Tick += LoginTimer_Tick;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblUsername, txtUsername,
                lblPassword, txtPassword,
                btnLogin, progressBar
            });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            if (txtUsername.Text == "admin" && txtPassword.Text == "admin")
            {
                progressBar.Visible = true;
                progressBar.Value = 0;
                btnLogin.Enabled = false;
                loginTimer.Start();
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }

        private void LoginTimer_Tick(object sender, EventArgs e)
        {
            progressBar.Value += 2;
            if (progressBar.Value >= 100)
            {
                loginTimer.Stop();
                new AdminDashboard().Show();
                this.Hide();
            }
        }
    }
}
