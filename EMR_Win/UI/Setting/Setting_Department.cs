 using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI.Setting
{
    public partial class Setting_Department : Form
    {
        public Setting_Department()
        {
            InitializeComponent();
        }


        DataTable dtSetup;
        BindingSource bsSetup;


        private void Setting_Department_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            dgvSetup.AutoGenerateColumns = false;
            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            UtilitySql.FillDgvCombo(this.dgvCboBranchID, "BranchID", "BranchName", "Select BranchID, BranchName From Branch Order By BranchName");

            UtilitySql.ExecSql("Delete From Department_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("INSERT INTO Department_Tmp (DeptID,CreateDT, CreateUser, DefConsultType,EditUser, EditDT, Name, ParentID, Short, BranchID, Main, Active, UserID, Updated) " +
                                 "SELECT DeptID,CreateDT,CreateUser,DefConsultType,EditUser,EditDT,Name,ParentID,Short,BranchID,Main,Active, " +UtilitySystem.Sys_UserID + ", 0 FROM Department");
            dtSetup = UtilitySql.GetDataTable("Select * From Department_Tmp Where DeptID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Name", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Department_Tmp Where DeptID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Name", fillOptions.normal);
            dgvSetup.DataSource = bsSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
        }


        private void dgvSetup_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!Delete_Action())
            {
                e.Cancel = true;
            }
        }

        private bool Delete_Action()
        {
            int rIndex = dgvSetup.CurrentRow.Index;
            int vID = dgvSetup[0, rIndex].Value.ToString() != "" ? Convert.ToInt32(dgvSetup[0, rIndex].Value) : 0;
            if (vID == 0)
            {
                MessageBox.Show("Pls, select Department first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Department?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Department Where DeptID=" + vID);
                    bsSetup.RemoveCurrent();
                    //Reload_Data();
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private void Setting_Branch_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Department_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Department_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() == "")
            {
                int newID = 0;
                Object[] param = { "DeptID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());
                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[9, e.RowIndex].Value = 1;
                dgvSetup[12, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[13, e.RowIndex].Value = 1;

            }
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[13, e.RowIndex].Value = 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Department_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Department From Department b Join Department_Tmp bt ON b.DeptID=bt.DeptID Where bt.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Department(CreateDT,CreateUser,DefConsultType,DeptID,EditUser,EditDT,Name,ParentID,Short,BranchID,Main,Active) " +
                            " Select CreateDT,CreateUser,DefConsultType,DeptID,EditUser,EditDT,Name,ParentID,Short,BranchID,Main,Active From Department_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete_Action();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}