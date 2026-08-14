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
    public partial class Setting_Special : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Special()
        {
            InitializeComponent();
        }

        private void dgvSetup_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int newID = 0;
            Object[] param = { "Doctor_Special_ID", newID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            newID = Convert.ToInt32(param[1].ToString());

            int rIndex = dgvSetup.CurrentRow.Index;

            dgvSetup[0, rIndex].Value = newID;
            dgvSetup[2, rIndex].Value = UtilitySystem.Sys_UserID;
            dgvSetup[3, rIndex].Value = 1;
        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[3, e.RowIndex].Value = 1;
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() == "")
            {
                int newID = 0;
                Object[] param = { "Doctor_Special_ID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[2, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[3, e.RowIndex].Value = 1;
            }
        }

        private void Setting_Special_Load(object sender, EventArgs e)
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

            UtilitySql.ExecSql("Delete From Doctor_Special_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Doctor_Special_Tmp(Doctor_Special_ID,Doctor_Special_Name,User_ID,Updated) " +
                            " Select Doctor_Special_ID,Doctor_Special_Name," + UtilitySystem.Sys_UserID + ",0 From Doctor_Special");

            dtSetup = UtilitySql.GetDataTable("Select * From Doctor_Special_Tmp Where Doctor_Special_ID>0 And User_ID=" + UtilitySystem.Sys_UserID + " Order By Doctor_Special_Name", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Doctor_Special_Tmp Where Doctor_Special_ID>0 And User_ID=" + UtilitySystem.Sys_UserID + " Order By Doctor_Special_Name", fillOptions.normal);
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
                MessageBox.Show("Pls, select Special Name first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Special Name?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Doctor_Special Where Doctor_Special_ID=" + vID);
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

        private void Setting_Special_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Doctor_Special_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Doctor_Special_Tmp Where User_ID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Delete_Action();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Doctor_Special_Tmp Where User_ID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Doctor_Special From Doctor_Special s Join Doctor_Special_Tmp st ON s.Doctor_Special_ID=st.Doctor_Special_ID Where st.User_ID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Doctor_Special(Doctor_Special_ID,Doctor_Special_Name) " +
                            " Select Doctor_Special_ID,Doctor_Special_Name From Doctor_Special_Tmp Where User_ID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
