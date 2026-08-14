using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace EMR_Win.UI.Setting
{
    public partial class Setting_User : Form
    {
        BindingSource bsUser;
        DataTable dtUser;

        public Setting_User()
        {
            InitializeComponent();
        }

        private void Setting_User_Load(object sender, EventArgs e)
        {
            dgvUser.AutoGenerateColumns = false;
            dgvUser.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvUser.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvUser.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUser.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            UtilitySql.AppendProcedure("Users_EditInsert", UtilitySystem.Sys_UserID);

            //       UtilitySql.FillDgvCombo(
            //    dgvUserCboUserLevelID,
            //    "UserGroupID",
            //    "Name",
            //    "SELECT CAST(UserGroupID AS INT) AS UserGroupID, Name FROM User_Group ORDER BY UserGroupID"
            //);

            DataTable dtUserGroup = UtilitySql.GetDataTable(
                                    "SELECT CAST(UserGroupID AS INT) AS UserGroupID, Name FROM User_Group ORDER BY Name",
                                    fillOptions.normal
                                     );

            dgvUserCboUserLevelID.ValueMember = "UserGroupID";
            dgvUserCboUserLevelID.DisplayMember = "Name";
            dgvUserCboUserLevelID.DataPropertyName = "UserGroupID";
            dgvUserCboUserLevelID.DataSource = dtUserGroup;

            bsUser = new BindingSource();

            Reload_Data();
            Btn_Reset(true, false);
            Set_Enable(true);
        }

        private void Btn_Reset(bool vSave, bool vDelete)
        {
            this.btnSave.Enabled = vSave;
            //if (this.btnSave.Enabled == true) { this.btnSave.ForeColor = Color.White; } else { this.btnSave.ForeColor = Color.Gray; }

            this.btnDelete.Enabled = vDelete;
            //if (this.btnDelete.Enabled == true) { this.btnDelete.ForeColor = Color.White; } else { this.btnDelete.ForeColor = Color.Gray; }
        }

        private void Set_Enable(bool vEnable)
        {
            this.dgvUser.Enabled = vEnable;
        }

        private void Reload_Data()
        {
            //dtUser = UtilitySql.GetDataTable("Select * From Users_Tmp Where EditUserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            //bsUser.DataSource = dtUser;
            //dgvUser.DataSource = bsUser;

            //this.txtID.Text = "";
            string sql = @"SELECT AutoID, ChkEdit, ChkEntry, ChkSetup, CurrentTime, DeptID, Password, 
                          CAST(UserGroupID AS INT) AS UserGroupID, Userid, Username, Usershort, 
                          ChkMobile, Active, GenderID, EditUserID, Updated 
                   FROM Users_Tmp WHERE Userid>0 And EditUserID = " + UtilitySystem.Sys_UserID;

            dtUser = UtilitySql.GetDataTable(sql, fillOptions.normal);
            bsUser.DataSource = dtUser;
            dgvUser.DataSource = bsUser;

            this.lbRows.Text = dtUser.Rows.Count.ToString() + " Row(s).";
        }

        private void dgvUser_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Ignore column header clicks

            string userId = Convert.ToString(dgvUser[0, e.RowIndex].Value);
            if (!string.IsNullOrEmpty(userId))
            {
                this.txtID.Text = userId;
                Btn_Reset(true, true);
            }
            else
            {
                this.txtID.Text = "";
                Btn_Reset(true, false);
            }
        }

        private void dgvUser_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string cellValue = Convert.ToString(dgvUser[0, e.RowIndex].Value);
            if (string.IsNullOrEmpty(cellValue) || cellValue == "0")
            {
                Object[] param = { "UserID", 0 };
                UtilitySql.ReturnProcedure("GetLastID", param);

                // Read the updated output parameter returned by GetLastID
                int vNewID = Convert.ToInt32(param[1]);
                if (vNewID == 0) vNewID = 1; // Fallback if table is empty

                dgvUser[0, e.RowIndex].Value = vNewID;
                this.txtID.Text = vNewID.ToString();
            }

            dgvUser["dgvUserChkUpdated", e.RowIndex].Value = true;
            dgvUser["dgvUserTxtEditUserID", e.RowIndex].Value = UtilitySystem.Sys_UserID;

            this.chkUpdated.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //this.Validate();

            this.Validate();
            dgvUser.EndEdit(); // Commit active cell typing
            bsUser.EndEdit();  // Commit BindingSource changes to DataTable

            UtilitySql.SaveData("SELECT * FROM Users_Tmp WHERE EditUserID = " + UtilitySystem.Sys_UserID, dtUser);

            UtilitySql.AppendProcedure("Users_Confirm", UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Reload_Data(); // Refresh UI from DB
            Btn_Reset(true, false);
            Set_Enable(true);

            this.chkUpdated.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (this.txtID.Text == UtilitySystem.Sys_UserID.ToString())
            {
                MessageBox.Show("Can't delete current using user!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this user?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Users Where UserID=" + txtID.Text);
                    UtilitySql.ExecSql("Delete From User_Status Where UserID=" + txtID.Text);

                    UtilitySql.ExecSql("Delete From Users_Tmp Where UserID=" + txtID.Text + " And EditUserID=" + UtilitySystem.Sys_UserID);
                }
            }

            Reload_Data();

            Btn_Reset(true, false);
            //Set_Enable(false);
        }

        private void Setting_User_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.chkUpdated.Checked == true)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvUser_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvUser.CurrentCell.ColumnIndex == dgvUser.Columns["dgvUserTxtUserPwd"].Index)
            {
                if (e.Control is TextBox txt)
                {
                    txt.UseSystemPasswordChar = true;
                }
            }
        }

        private void dgvUser_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUser.Columns[e.ColumnIndex].Name == "dgvUserTxtUserPwd" && e.Value != null)
            {
                dgvUser.Rows[e.RowIndex].Tag = e.Value;
                e.Value = new String('*', e.Value.ToString().Length);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            UtilitySql.AppendProcedure("Users_Fill", UtilitySystem.Sys_UserID);
            Reload_Data();
        }
    }
}
