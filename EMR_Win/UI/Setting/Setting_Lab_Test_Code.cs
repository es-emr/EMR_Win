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
    public partial class Setting_Lab_Test_Code : Form
    {
        BindingSource bsSetup;
        DataTable dtSetup;

        public Setting_Lab_Test_Code()
        {
            InitializeComponent();
        }

        private void Setting_Lab_Test_Code_Load(object sender, EventArgs e)
        {
            dgvSetup.AutoGenerateColumns = false;
            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            //Btn_Reset(true, false, false);
            //Set_Enable(false);

            UtilitySql.AppendProcedure("Lab_Test_Code_EditInsert", UtilitySystem.Sys_UserID);

            UtilitySql.FillDgvCombo(dgvCboLabClassID, "LAB_CLASS_ID", "LAB_CLASS_DESP", "Select LAB_CLASS_ID, LAB_CLASS_DESP From Lab_Test_Class Order By LAB_CLASS_DESP");
            UtilitySql.FillDgvCombo(dgvCboType1, "Type", "Type", "Select 'AMT' As Type Union Select '%' As Type");
            UtilitySql.FillDgvCombo(dgvCboType2, "Type", "Type", "Select 'U' As Type Union Select 'S' As Type Union Select 'P' As Type");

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
            dtSetup = UtilitySql.GetDataTable("Select * From Lab_Test_Code_Tmp Where LAB_TEST_CODE<>'' And User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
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

            if (dgvSetup[0, e.RowIndex].Value.ToString() == "")
            {
                int vNewID = 0;

                Object[] param = { "LAB_TEST_CODE", vNewID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                
                dgvSetup[2, e.RowIndex].Value = vNewID;
                this.txtID.Text = vNewID.ToString();
                dgvSetup[18, e.RowIndex].Value = true;
                dgvSetup[19, e.RowIndex].Value = true;
                dgvSetup[20, e.RowIndex].Value = UtilitySystem.Sys_UserID;
            }

            this.chkUpdated.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //this.Validate();

            bsSetup.EndEdit();
            UtilitySql.SaveData("SELECT * FROM Lab_Test_Code_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtSetup);

            UtilitySql.AppendProcedure("Lab_Test_Code_Confirm", UtilitySystem.Sys_UserID);

            this.Invalidate();

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Btn_Reset(true, false);
            Set_Enable(true);

            this.chkUpdated.Checked = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.txtID.Text == "" || this.txtID.Text == "0") { return; }

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From LAB_TEST_HIS Where LAB_TEST_CODE='" + this.txtID.Text + "'")) > 0)
            {
                MessageBox.Show("Can't delete! Related Transaction Found!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this Lab Test Code?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From LAB_TEST_CODE Where LAB_TEST_CODE='" + txtID.Text + "'");
                    UtilitySql.ExecSql("Delete From LAB_TEST_CODE_Tmp Where LAB_TEST_CODE='" + txtID.Text + "' And User_ID=" + UtilitySystem.Sys_UserID);
                }
            }

            Reload_Data();

            Btn_Reset(true, false);
            //Set_Enable(false);
        }

        private void Setting_Lab_Test_Code_FormClosing(object sender, FormClosingEventArgs e)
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

        private void btnClass_Click(object sender, EventArgs e)
        {
            Form frmPopup = new Form();
            frmPopup.ShowDialog();
        }
    }
}
