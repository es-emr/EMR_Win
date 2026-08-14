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
    public partial class Setting_Branch : Form
    {
        public Setting_Branch()
        {
            InitializeComponent();
        }


        DataTable dtSetup;
        BindingSource bsSetup;


        private void Setting_Branch_Load(object sender, EventArgs e)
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

            UtilitySql.ExecSql("Delete From Branch_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("INSERT INTO Branch_Tmp (BranchID, BranchName, BranchShort, HO,Active, UserID, Updated) " +
                                 "SELECT BranchID, BranchName, BranchShort, HO, Active , " + UtilitySystem.Sys_UserID + ", 0 FROM Branch");
            dtSetup = UtilitySql.GetDataTable("Select * From Branch_Tmp Where BranchID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By BranchName", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Branch_Tmp Where BranchID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By BranchName", fillOptions.normal);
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
                MessageBox.Show("Pls, select branch first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this branch?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Branch Where BranchID=" + vID);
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
            UtilitySql.SaveData("Select * From Branch_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Branch_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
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
                Object[] param = { "BranchID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[4, e.RowIndex].Value = 1;
                dgvSetup[5, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[6, e.RowIndex].Value = 1;
            }
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[6, e.RowIndex].Value = 1;
        }

       


        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Branch_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Branch From Branch b Join Branch_Tmp bt ON b.BranchID=bt.BranchID Where bt.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Branch(BranchID,BranchName,BranchShort,HO,Active) " +
                            " Select BranchID,BranchName , BranchShort , HO , Active From Branch_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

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
