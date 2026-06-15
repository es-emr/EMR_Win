using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace EMR_Win
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                panelTop.Angle = 90f;

                // panelBody
                panelBody.Color1 = Color.Azure;
                panelBody.Color2 = Color.CadetBlue;
                panelBody.Angle = 90f;

                // panelBottom same as Top
                panelBottom.Color1 = Color.FromArgb(75, 178, 249);
                panelBottom.Color2 = Color.FromArgb(130, 220, 212);
                panelBottom.Angle = 90f;

                //PrivateFontCollection pfcBold = new PrivateFontCollection();
                //pfcBold.AddFontFile(Application.StartupPath + @"\Fonts\PYIDAUNGSU-1.8.3_BOLD.ttf");

                //PrivateFontCollection pfc = new PrivateFontCollection();
                //pfc.AddFontFile(Application.StartupPath + @"\Fonts\PYIDAUNGSU-1.8.3_REGULAR.ttf");

                ////Label clbTitle = (Label)this.Controls.Find($"lblTitle", true).FirstOrDefault();
                ////clbTitle.Font = new Font(pfcBold.Families[0], 18, FontStyle.Bold);
                ////clbTitle.BackColor = Color.Transparent;
                ////clbTitle.ForeColor = Color.Gray;

                //lblTitle.Font = new Font(pfcBold.Families[0], 18, FontStyle.Bold);
                //lblTitle.BackColor = Color.Transparent;
                //lblTitle.ForeColor = Color.Gray;

                //lbUser.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                //lbUser.BackColor = Color.Transparent;
                //lbUser.ForeColor = Color.Gray;

                //cboUser.Font = new Font(pfcBold.Families[0], 14, FontStyle.Regular);
                //cboUser.ForeColor = Color.Gray;

                //lbPassword.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                //lbPassword.BackColor = Color.Transparent;
                //lbPassword.ForeColor = Color.Gray;

                //txtPWD.Font = new Font(pfcBold.Families[0], 14, FontStyle.Regular);
                //txtPWD.ForeColor = Color.Gray;

                //panelTop.BackColor = Color.FromArgb(35, 40, 45);
                //panelBottom.BackColor = Color.FromArgb(35, 40, 45);
                //panelBody.BackColor = Color.FromArgb(50, 55, 60);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        //public void Customize_Theme_2()
        //{
        //    try
        //    {
        //        PrivateFontCollection pfcBold = new PrivateFontCollection();
        //        pfcBold.AddFontFile(Application.StartupPath + @"\Fonts\PYIDAUNGSU-1.8.3_BOLD.ttf");

        //        PrivateFontCollection pfc = new PrivateFontCollection();
        //        pfc.AddFontFile(Application.StartupPath + @"\Fonts\PYIDAUNGSU-1.8.3_REGULAR.ttf");

        //        lblTitle.Font = new Font(pfcBold.Families[0], 18, FontStyle.Bold);
        //        lblTitle.BackColor = Color.Transparent;
        //        lblTitle.ForeColor = Color.DarkSlateGray;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
        //    }

        //}

        private void Startup_Load(object sender, EventArgs e)
        {
            Customize_Theme();

            this.lblTitle.Text = UtilitySql.fExecSql("Select Title From System_Setting");
            this.cboUser.DataSource = UtilitySql.GetDataTable("Select UserID, UserName From Users Order By UserName", 0);
            this.cboUser.ValueMember = "UserID";
            this.cboUser.DisplayMember = "UserName";
            this.cboUser.Focus();

            this.cboDepartment.DataSource = UtilitySql.GetDataTable("Select DeptID, Name From Department Order By Name", 0);
            this.cboDepartment.ValueMember = "DeptID";
            this.cboDepartment.DisplayMember = "Name";

            if (UtilitySystem.Sys_LastUserID != 0)
            {
                this.cboUser.SelectedValue = UtilitySystem.Sys_LastUserID;
                this.txtPWD.Text = UtilitySystem.Sys_LastUserPWD;
                this.cboDepartment.SelectedValue = UtilitySystem.Sys_LastDeptID;
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if (UserCheck())
            {                
                UtilitySystem.vUserID = Convert.ToInt32(cboUser.SelectedValue);
                UtilitySystem.Sys_LastUserID = Convert.ToInt32(cboUser.SelectedValue);
                UtilitySystem.Sys_DeptID = Convert.ToInt32(cboDepartment.SelectedValue);
                UtilitySystem.Sys_BranchID = Convert.ToInt32(UtilitySql.fExecSql("Select BranchID From Department Where DeptID=" + UtilitySystem.Sys_DeptID));
                UtilitySystem.Sys_UserID = Convert.ToInt32(cboUser.SelectedValue);
                UtilitySystem.Sys_UserName = Convert.ToString(cboUser.Text);
                UtilitySystem.LoginTime = DateTime.Now.ToShortTimeString();
                UtilitySystem.Sys_Date = DateTime.Today.ToShortDateString();
                //UtilitySystem.Sys_DateFormat_Int = Convert.ToInt32(UtilitySql.fExecSql("select DateFormat from System_Setting"));
                UtilitySystem.Sys_DateFormat = "dd-MMM-yyyy";
                UtilitySystem.Sys_UserGroup = Convert.ToInt32(UtilitySql.fExecSql("select UserGroupID from Users Where UserID = " + UtilitySystem.Sys_UserID));                
                UtilitySystem.Sys_Short = UtilitySql.fExecSql("select OrgShort from System_Setting");

                //if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From User_Theme Where UserID=" + UtilitySystem.Sys_UserID)) > 0)
                //{
                //    UtilitySystem.Sys_UseDarkMode = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(UseDarkMode,0) From User_Theme Where UserID=" + UtilitySystem.Sys_UserID));
                //    UtilitySystem.Sys_ThemeColor = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(ThemeColor,0) From User_Theme Where UserID=" + UtilitySystem.Sys_UserID));
                //}
                UtilitySystem.Sys_UseDarkMode = 0;
                UtilitySystem.Sys_ThemeColor = 1;

                if (File.Exists(Application.StartupPath + "\\User.DB") == true)
                {
                    File.Delete(Application.StartupPath + "\\User.DB");
                }

                StreamWriter strWriter = new StreamWriter("User.DB");
                strWriter.Write(cboUser.SelectedValue.ToString());
                strWriter.Write(",");
                strWriter.Write(this.txtPWD.Text);
                strWriter.Write(",");
                strWriter.Write(cboDepartment.SelectedValue.ToString());
                strWriter.Write(",");
                strWriter.Write(UtilitySystem.Sys_UseDarkMode.ToString());
                strWriter.Write(",");
                strWriter.Write(UtilitySystem.Sys_ThemeColor.ToString());
                strWriter.Close();

                this.Hide();

                if (this.cboDepartment.SelectedValue.ToString() == "1")
                {
                    Form Main = new EMR_Win.UI.frmHomeGI();
                    Main.Show();
                }
                else if (this.cboDepartment.SelectedValue.ToString() == "2")
                {
                    Form Main = new EMR_Win.UI.frmHomeImaging();
                    Main.Show();
                }
                else
                {
                    Form Main = new EMR_Win.UI.frmMedicalRecord();
                    Main.Show();
                }                
            }
        }

        private bool UserCheck()
        {
            string GetPwd;

            if (this.cboUser.SelectedIndex == -1)
            {
                MessageBox.Show("User can't be blank!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (this.cboDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Department can't be blank!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            GetPwd = UtilitySql.fExecSql("Select Password From Users Where UserID = " + this.cboUser.SelectedValue);
            if (this.txtPWD.Text == null)
            {
                this.txtPWD.Text = "";
            }

            if (this.txtPWD.Text != GetPwd)
            {
                txtPWD.Focus();
                MessageBox.Show("Incorrect Password!", "LogIn");
                return false;
            }
            else
            {
                try
                {
                    string vStr = UtilitySql.fExecSql_CheckTimeOut("Select count(*) From User_Status With (NoLock) Where UserID = " + this.cboUser.SelectedValue);

                    if (vStr == "1")
                    {
                        vStr = UtilitySql.fExecSql("Select Remark From User_Status With (NoLock) Where UserID = " + this.cboUser.SelectedValue);

                        if (vStr != "" && vStr != UtilitySystem.CurrentComputerName)
                        {
                            MessageBox.Show("This User Is Already Logged In Using Computer Name - " + vStr + "!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return false;
                        }
                        else if (vStr == "" || vStr == UtilitySystem.CurrentComputerName)
                        {
                            UtilitySql.ExecSql_UnLock("Update User_Status Set Status = 0, Remark = null Where UserID = " + this.cboUser.SelectedValue + " Commit Tran");                            
                        }
                        else
                        {
                            MessageBox.Show("This User Is Already Logged In! Pls Contact your Administrator!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return false;
                        }
                    }

                    UtilitySql.ExecSql_Lock("Begin Tran Update User_Status Set Status = 1, Remark = '" + UtilitySystem.CurrentComputerName + "' Where UserID = " + this.cboUser.SelectedValue);

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "LogIn");
                    return false;
                }
            }
            return true;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        //private void cboUser_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //        SendKeys.Send("{Tab}");
        //}

        //private void txtPWD_KeyUp(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //        SendKeys.Send("{Tab}");
        //}
    }
}
