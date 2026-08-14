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
    public partial class Setting_Infection : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Infection()
        {
            InitializeComponent();
        }

        private void Setting_Infection_Load(object sender, EventArgs e)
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

            UtilitySql.ExecSql("Delete From Infection_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Infection_Tmp(InfectionID,Name,UserID,Updated) " +
                            " Select InfectionID,Name," + UtilitySystem.Sys_UserID + ",0 From Infection");

            dtSetup = UtilitySql.GetDataTable("Select * From Infection_Tmp Where InfectionID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Name", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Infection_Tmp Where InfectionID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Name", fillOptions.normal);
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
                MessageBox.Show("Pls, select infection first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Infection?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Infection Where InfectionID=" + vID);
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

        private void Setting_Infection_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Infection_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Infection_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value?.ToString() == "" || dgvSetup[0, e.RowIndex].Value == null)
            {
                int newID = 0;
                Object[] param = { "InfectionID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[2, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[3, e.RowIndex].Value = 1;
            }
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[3, e.RowIndex].Value = 1;
        }

       

        

        private void Setting_Infection_AutoSizeChanged(object sender, EventArgs e)
        {

        }

       
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvSetup_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Infection_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Infection From Infection mc Join Infection_Tmp mct ON mc.InfectionID=mct.InfectionID Where mct.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Infection(InfectionID,Name) " +
                            " Select InfectionID,Name From Infection_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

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