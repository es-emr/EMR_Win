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
    public partial class Setting_Village : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Village()
        {
            InitializeComponent();
        }

        private void Setting_Village_Load(object sender, EventArgs e)
        {
            Default_Load();
            Reload_Data();
        }

        private void Default_Load()
        {
            dgvSetup.AutoGenerateColumns = false;
            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            UtilitySql.ExecSql("Delete From Village_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Village_Tmp(VillageID,VillageName,UserID,Updated) " +
                            " Select VillageID,VillageName," + UtilitySystem.Sys_UserID + ",0 From Village");

            dtSetup = new DataTable();
            bsSetup = new BindingSource();
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Village_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By VillageName", fillOptions.normal);
            bsSetup.DataSource = dtSetup;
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
                MessageBox.Show("Pls, select village first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this village?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Village Where VillageID=" + vID);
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

        private void Setting_Village_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (dtSetup.Rows.Count == 0) { return; }
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Village_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Village_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() == "") {
                int newID = 0;
                Object[] param = { "VillageID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                int rIndex = dgvSetup.CurrentRow.Index;

                dgvSetup[0, rIndex].Value = newID;
                dgvSetup[2, rIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[3, rIndex].Value = 1;
            }
            

            //if (dgvSetUp[0, e.RowIndex].Value.ToString() == "")
            //{
            //    int newID = 0;
            //    Object[] param = { "NATION_ID", newID };
            //    UtilitySql.ReturnProcedure("GetLastID", param);
            //    newID = Convert.ToInt32(param[1].ToString());
            //    dgvSetUp[0, e.RowIndex].Value = newID;
            //    dgvSetUp[3, e.RowIndex].Value = 1;
            //    dgvSetUp[4, e.RowIndex].Value = UtilitySystem.Sys_UserID;
            //    dgvSetUp[5, e.RowIndex].Value = 1;

            //}
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[3, e.RowIndex].Value = 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Village_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Village From Village v Join Village_Tmp vt ON v.VillageID = vt.VillageID Where vt.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Village(VillageID,VillageName) " +
                            " Select VillageID,VillageName From Village_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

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
