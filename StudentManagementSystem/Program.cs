using System;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // START APPLICATION WITH LOGIN FORM
            Application.Run(new LoginForm());
        }
    }
}
