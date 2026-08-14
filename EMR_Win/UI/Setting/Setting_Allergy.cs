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
    public partial class Setting_Allergy : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Allergy()
        {
            InitializeComponent();
        }

        private void Setting_Allergy_Load(object sender, EventArgs e)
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

            UtilitySql.FillDgvCombo(this.dgvCboAllergyCategory, "AllergyCategoryID", "AllergyCategoryName", "Select AllergyCategoryID, AllergyCategoryName From Allergy_Category Order By AllergyCategoryName");

        UtilitySql.ExecSql("Delete From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Allergy_Tmp(AllergyID,AllergyName,AllergyCategoryID,UserID,Updated) " +
                            " Select AllergyID,AllergyName,AllergyCategoryID," + UtilitySystem.Sys_UserID + ",0 From Allergy");

            dtSetup = UtilitySql.GetDataTable("Select * From Allergy_Tmp Where AllergyID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By AllergyName", fillOptions.normal);
            bsSetup = new BindingSource();

            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Allergy_Tmp Where AllergyID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By AllergyName", fillOptions.normal);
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
                MessageBox.Show("Pls, select allergy first!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you sure to delete this allergy?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Allergy Where AllergyID=" + vID);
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

        private void Setting_Allergy_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select count(*) From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And isnull(Updated,0)<>0")) > 0)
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
                Object[] param = { "AllergyID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());

                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[3, e.RowIndex].Value = 1;
                dgvSetup[4, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[5, e.RowIndex].Value = 1;
            }
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[4, e.RowIndex].Value = 1;
        }  

        private void gPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();

            UtilitySql.ExecSql("Delete Allergy From Allergy aa Join Allergy_Tmp aat ON aa.AllergyID=aat.AllergyID Where aat.UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Allergy(AllergyID,AllergyName,AllergyCategoryID) " +
                            " Select AllergyID,AllergyName,AllergyCategoryID From Allergy_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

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

