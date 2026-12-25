using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            UtilitySystem.Set_Default_Value();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ApplicationExit += Application_ApplicationExit;

            Application.Run(new MyApplicationContext());
        }

        private static void Application_ApplicationExit(object sender, EventArgs e)
        {
            UtilitySql.Unlock_User();
        }
    }

    public class MyApplicationContext : ApplicationContext
    {
        private Login loginForm;

        public MyApplicationContext()
        {
            loginForm = new Login();

            loginForm.LoginSuccessful += LoginForm_LoginSuccessful;

            loginForm.FormClosed += LoginForm_FormClosed;

            loginForm.Show();
        }

        private void LoginForm_LoginSuccessful(object sender, int departmentID)
        {
            Form mainForm;

            if (departmentID == 1)
            {
                mainForm = new EMR_Win.UI.Home_GI();
            }
            else if ((departmentID == 2) || (departmentID == 5) || (departmentID == 6))
            {
                mainForm = new EMR_Win.UI.Home();
            }
            else if (departmentID == 4)
            {
                mainForm = new EMR_Win.UI.Medical_Record_EyesCare();
            }
            else
            {
                mainForm = new EMR_Win.UI.Medical_Record();
            }

            mainForm.FormClosed += MainForm_FormClosed;

            mainForm.Show();

            loginForm.Hide();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.ExitThread();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // If login form is closed without successful login,
            // exit the application.
            if (MainForm == null)
            {
                Application.ExitThread();
            }
        }
    }
}
