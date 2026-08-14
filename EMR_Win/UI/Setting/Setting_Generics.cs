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
    public partial class Setting_Generics : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Generics()
        {
            InitializeComponent();
        }

        private void Setting_Generics_Load(object sender, EventArgs e)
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

            UtilitySql.ExecSql("Delete From Generic_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Generic_Tmp(Generic_id,Generic_name,User_ID,Updated) " +
                            " Select Generic_id,Generic_name," + UtilitySystem.Sys_UserID + ",0 From Generic");

            dtSetup = UtilitySql.GetDataTable("Select * From Generic_Tmp Where Generic_id>0 And User_ID=" + UtilitySystem.Sys_UserID + " Order By Generic_name", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Generic_Tmp Where Generic_id>0 And User_ID=" + UtilitySystem.Sys_UserID + " Order By Generic_name", fillOptions.normal);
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
                MessageBox.Show("Pls, select generic first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this generic?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Generic Where Generic_id=" + vID);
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

        private void Setting_Generics_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Generic_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Generic_Tmp Where User_ID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSaveGenerics_Click(null, null);
                }
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() == "")
            {
                int newID = 0;
                Object[] param = { "Generic_id", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[2, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[3, e.RowIndex].Value = 1;
            }
        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[3, e.RowIndex].Value = 1;
        }

        private void dgvSetup_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int newID = 0;
            Object[] param = { "Generic_id", newID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            newID = Convert.ToInt32(param[1].ToString());

            int rIndex = dgvSetup.CurrentRow.Index;

            dgvSetup[0, rIndex].Value = newID;
            dgvSetup[2, rIndex].Value = UtilitySystem.Sys_UserID;
            dgvSetup[3, rIndex].Value = 1;
        }

        private void btnDelGenerics_Click(object sender, EventArgs e)
        {
            Delete_Action();
        }

        private void btnSaveGenerics_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Generic_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Generic From Generic g Join Generic_Tmp gt ON g.Generic_id=gt.Generic_id Where gt.User_ID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Generic(Generic_id,Generic_name) " +
                            " Select Generic_id,Generic_name From Generic_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
