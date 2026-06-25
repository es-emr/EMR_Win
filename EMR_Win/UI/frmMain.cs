using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win
{
    public partial class frmMain : Form
    {
        private int childFormNumber = 0;

        bool sidebarExpand = true;
        bool homeCollapse = true;
        bool settingCollapse = true;
        bool exitCollapse = true;
        bool forcedExit = false;

        public frmMain()
        {
            InitializeComponent();

            frmMain_Refresh();

            //SetDoubleBuffered(panel1);
            //SetDoubleBuffered(panel10);
            //SetDoubleBuffered(panel11);
            //SetDoubleBuffered(panel12);
            //SetDoubleBuffered(panel13);
            //SetDoubleBuffered(panel2);
            //SetDoubleBuffered(panel3);
            //SetDoubleBuffered(panel4);
            //SetDoubleBuffered(panel5);
            //SetDoubleBuffered(panel6);
            //SetDoubleBuffered(panel7);
            //SetDoubleBuffered(panel8);
            //SetDoubleBuffered(panel9);

        }

        public void frmMain_Refresh()
        {
            Color Color1, Color2;

            //switch (UtilitySystem.Sys_ThemeColor)
            //{
            //    case 0:
            //        Color1 = Color.FromArgb(35, 40, 45);
            //        Color2 = Color.FromArgb(50, 55, 60);
            //        break;

            //    case 1:
            //        Color1 = Color.FromArgb(10, 36, 12);
            //        Color2 = Color.FromArgb(17, 59, 20);
            //        break;

            //    case 2:
            //        Color1 = Color.FromArgb(3, 16, 36);
            //        Color2 = Color.FromArgb(5, 26, 59);
            //        break;

            //    case 3:
            //        Color1 = Color.FromArgb(36, 23, 0);
            //        Color2 = Color.FromArgb(56, 36, 0);
            //        break;

            //    default:
            //        Color1 = Color.FromArgb(35, 40, 45);
            //        Color2 = Color.FromArgb(50, 55, 60);
            //        break;
            //}

            Color1 = Color.FromArgb(35, 40, 45);
            Color2 = Color.FromArgb(50, 55, 60);

            sidebar.BackColor = Color1;

            btnHome.BackColor = Color1;
            HomeContainer.BackColor = Color2;
            btnTEntry.BackColor = Color2;
            btnEnquiry.BackColor = Color2;
            btnReport.BackColor = Color2;

            btnSettings.BackColor = Color1;
            SettingsContainer.BackColor = Color2;
            btnSettingTournament.BackColor = Color2;
            btnSettingGolfClub.BackColor = Color2;
            
            btnHelp.BackColor = Color1;
            btnAbout.BackColor = Color1;
            btnExit.BackColor = Color1;
        }
        private void sidebarTimer_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                if (!homeCollapse)
                {
                    HomeTimer.Start();
                }

                if (!settingCollapse)
                {
                    SettingsTimer.Start();
                }

                if (!exitCollapse)
                {
                    ExitTimer.Start();
                }

                sidebar.Width -= 500;
                if (sidebar.Width == sidebar.MinimumSize.Width)
                {
                    sidebarExpand = false;
                    sidebarTimer.Stop();
                }
            }
            else
            {
                sidebar.Width += 500;
                if (sidebar.Width == sidebar.MaximumSize.Width)
                {
                    sidebarExpand = true;
                    sidebarTimer.Stop();
                }
            }
        }

        private void menuButton_Click(object sender, EventArgs e)
        {
            sidebarTimer.Start();

            //foreach (Form children in this.MdiChildren)
            //{
            //    if (children.Name == "frmHome")
            //    {
            //        if (sidebarExpand)
            //        {
            //            children.Padding = new Padding(50, 0, 50, 0);
            //        }
            //        else
            //        {
            //            children.Padding = new Padding(0, 0, 0, 0);
            //        }
            //        break;
            //    }
            //}
        }

        private void HomeTimer_Tick(object sender, EventArgs e)
        {
            if (homeCollapse)
            {
                HomeContainer.Height += 500;
                if (HomeContainer.Height == HomeContainer.MaximumSize.Height)
                {
                    homeCollapse = false;
                    HomeTimer.Stop();
                }
            }
            else
            {
                HomeContainer.Height -= 500;
                if (HomeContainer.Height == HomeContainer.MinimumSize.Height)
                {
                    homeCollapse = true;
                    HomeTimer.Stop();
                }
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            //if (!settingCollapse)
            //{
            //    SettingsTimer.Start();
            //}

            //if (!sidebarExpand)
            //{
            //    sidebarTimer.Start();
            //}

            //HomeTimer.Start();

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            Form ChildForm = new frmHome(this);
            ChildForm.MdiParent = this;
            ChildForm.Dock = DockStyle.Fill;
            ChildForm.Show();
            ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void SettingsTimer_Tick(object sender, EventArgs e)
        {
            if (settingCollapse)
            {
                SettingsContainer.Height += 500;
                if (SettingsContainer.Height == SettingsContainer.MaximumSize.Height)
                {
                    settingCollapse = false;
                    SettingsTimer.Stop();
                }
            }
            else
            {
                SettingsContainer.Height -= 500;
                if (SettingsContainer.Height == SettingsContainer.MinimumSize.Height)
                {
                    settingCollapse = true;
                    SettingsTimer.Stop();
                }
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }
            if (!exitCollapse)
            {
                ExitTimer.Start();
            }
            if (!sidebarExpand)
            {
                sidebarTimer.Start();
            }

            SettingsTimer.Start();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            this.toolStripStatusLabel.Text = "Login User: " + UtilitySystem.Sys_UserName + "    Login DateTime: " + UtilitySystem.LoginTime + "    Server: " + UtilitySystem.Sys_ServerName;
            if (!UtilitySystem.Sys_ServerAct)
            {
                this.panelSvrAct.Visible = true;
            }
            else
            {
                this.panelSvrAct.Visible = false;
                this.panelSvrAct.Height = 0;
            }
            btnHome_Click(null, null);
        }

        private void sidebar_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }

            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }
        }

        private void frmMain_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }

            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }
        }

        private void btnSettingTournament_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmTournamentSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;

            //Form ChildForm = new frmTournamentSetup();
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.ShowDialog();
            //ChildForm.WindowState = FormWindowState.Normal;
        }

        private void btnSettingGolfClub_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmGolfClubSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;

            //Form ChildForm = new frmGolfClubSetup();
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.ShowDialog();
            //ChildForm.WindowState = FormWindowState.Normal;
        }

        private void btnSettingTType_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmTournamentTypeSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnSettingUser_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            Form ChildForm = new EMR_Win.UI.Setting.Setting_User();
            ChildForm.MdiParent = this;
            ChildForm.Dock = DockStyle.Fill;
            ChildForm.Show();
            ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmAbout();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;

            //Form ChildForm = new frmAbout();
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.ShowDialog();
            //ChildForm.WindowState = FormWindowState.Normal;
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmHelp(this);
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnTEntry_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }

            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmTournamentEntry();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        public void Load_Tournament_Entry(int TID, int RoundID)
        {
            try
            {
                if (!homeCollapse)
                {
                    HomeTimer.Start();
                }

                if (!settingCollapse)
                {
                    SettingsTimer.Start();
                }

                if (sidebarExpand)
                {
                    sidebarTimer.Start();
                }

                foreach (Form children in this.MdiChildren)
                {
                    children.Close();
                }
                //Form ChildForm = new frmTournamentEntry(TID, RoundID);
                //ChildForm.MdiParent = this;
                //ChildForm.Dock = DockStyle.Fill;
                //ChildForm.Show();
                //ChildForm.WindowState = FormWindowState.Maximized;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void btnEnquiry_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }

            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmEnquiry(this);
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }

            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            Form ChildForm = new EMR_Win.UI.frmReport(this);
            ChildForm.MdiParent = this;
            ChildForm.Dock = DockStyle.Fill;
            ChildForm.Show();
            ChildForm.WindowState = FormWindowState.Maximized;
        }

        #region .. Double Buffered function ..
        public static void SetDoubleBuffered(System.Windows.Forms.Control c)
        {
            if (System.Windows.Forms.SystemInformation.TerminalServerSession)
                return;
            System.Reflection.PropertyInfo aProp = typeof(System.Windows.Forms.Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            aProp.SetValue(c, true, null);
        }

        #endregion


        #region .. code for Flickering ..

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        #endregion

        private void btnSettingHandicapRange_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmHandicapRangeSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnSettingAgeRange_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmAgeRangeSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnSettingMemberGuest_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmMemberGuestSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void btnSettingTeam_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }

            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmTeamSetup();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;

            //Form ChildForm = new frmTeamSetup();
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.ShowDialog();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (forcedExit)
            {
                Application.Exit();
            }
            else
            {
                base.OnFormClosing(e);
                Form frm = new frmLogin();
                frm.Show();
            }
        }

        private void btnEntry_Click(object sender, EventArgs e)
        {
            if (!settingCollapse)
            {
                SettingsTimer.Start();
            }
            if (!exitCollapse)
            {
                ExitTimer.Start();
            }
            if (sidebarExpand)
            {
                sidebarTimer.Start();
            }

            foreach (Form children in this.MdiChildren)
            {
                children.Close();
            }
            //Form ChildForm = new frmTournamentEntry();
            //ChildForm.MdiParent = this;
            //ChildForm.Dock = DockStyle.Fill;
            //ChildForm.Show();
            //ChildForm.WindowState = FormWindowState.Maximized;
        }

        private void ExitTimer_Tick(object sender, EventArgs e)
        {
            if (exitCollapse)
            {
                ExitContainer.Height += 500;
                if (ExitContainer.Height == ExitContainer.MaximumSize.Height)
                {
                    exitCollapse = false;
                    ExitTimer.Stop();
                }
            }
            else
            {
                ExitContainer.Height -= 500;
                if (ExitContainer.Height == ExitContainer.MinimumSize.Height)
                {
                    exitCollapse = true;
                    ExitTimer.Stop();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (!homeCollapse)
            {
                HomeTimer.Start();
            }
            if (!exitCollapse)
            {
                ExitTimer.Start();
            }
            if (!sidebarExpand)
            {
                sidebarTimer.Start();
            }

            ExitTimer.Start();            
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UtilitySql.ExecSql_UnLock("Update User_Status Set Status = 0, Remark = null Where UserID = " + UtilitySystem.Sys_UserID + " Commit Tran");
            this.Close();
        }

        private void btnIExit_Click(object sender, EventArgs e)
        {
            UtilitySql.ExecSql_UnLock("Update User_Status Set Status = 0, Remark = null Where UserID = " + UtilitySystem.Sys_UserID + " Commit Tran");
            forcedExit = true;
            this.Close();
        }
    }
}
