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
    public partial class Setting_Procedures : Form
    {
        BindingSource bsSetup;
        DataTable dtSetup;

        public Setting_Procedures()
        {
            InitializeComponent();
        }

        private void Setting_Procedures_Load(object sender, EventArgs e)
        {
            dgvSetup.AutoGenerateColumns = false;
            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            //Btn_Reset(true, false, false);
            //Set_Enable(false);

            UtilitySql.AppendProcedure("Procedures_EditInsert", UtilitySystem.Sys_UserID);

            bsSetup = new BindingSource();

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
            this.dgvSetup.Enabled = vEnable;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Procedures_Tmp Where Procedure_ID>0 And User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSetup[0, e.RowIndex].Value.ToString() != "")
            {
                this.txtID.Text = dgvSetup[0, e.RowIndex].Value.ToString();

                Btn_Reset(true, true);
            }
            else
            {
                this.txtID.Text = "";

                Btn_Reset(true, false);
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            //if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (dgvSetup[0, e.RowIndex].Value == null || string.IsNullOrEmpty(dgvSetup[0, e.RowIndex].Value.ToString()) || dgvSetup[0, e.RowIndex].Value.ToString() == "0")
            {
                Object[] param = { "Procedure_ID", 0 };
                UtilitySql.ReturnProcedure("GetLastID", param);

                // Read the updated output value back from the parameter array
                int vNewID = Convert.ToInt32(param[1]);

                dgvSetup[0, e.RowIndex].Value = vNewID;
                this.txtID.Text = vNewID.ToString();
            }

            dgvSetup[10, e.RowIndex].Value = true;
            dgvSetup[11, e.RowIndex].Value = true;
            dgvSetup[12, e.RowIndex].Value = UtilitySystem.Sys_UserID;

            this.chkUpdated.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //this.Validate();

            this.Validate();
            dgvSetup.EndEdit(); // Commit current cell edit to DataGridView
            bsSetup.EndEdit();  // Commit DataGridView changes to DataTable

            UtilitySql.SaveData("SELECT * FROM Procedures_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtSetup);
            UtilitySql.AppendProcedure("Procedures_Confirm", UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Reload_Data(); // Refresh grid from DB after confirm
            Btn_Reset(true, false);
            Set_Enable(true);

            this.chkUpdated.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Consult_His Where Procedure_ID=" + this.txtID.Text)) > 0)
            {
                MessageBox.Show("Can't delete! Related Transaction Found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Procedure?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Procedures Where Procedure_ID=" + txtID.Text);
                    UtilitySql.ExecSql("Delete From Procedures_Tmp Where Procedure_ID=" + txtID.Text + " And User_ID=" + UtilitySystem.Sys_UserID);
                }
            }

            Reload_Data();

            Btn_Reset(true, false);
            //Set_Enable(false);
        }

        private void Setting_Procedures_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.chkUpdated.Checked == true)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (dgvSetup.CurrentRow.Tag != null)
            //{
            //    e.Control.Text = dgvSetup.CurrentRow.Tag.ToString();
            //    e.Control.Text = new String('*', e.Control.Text.ToString().Length);
            //}
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[11, e.RowIndex].Value = true;
        }
    }
}
