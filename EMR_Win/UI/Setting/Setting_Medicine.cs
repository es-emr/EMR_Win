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
    public partial class Setting_Medicine : Form
    {
        DataTable dtTmp;
        BindingSource bsTmp;

        DataTable dtLeft;
        BindingSource bsLeft;

        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Medicine()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                panelTop.Angle = 90f;

                // panelFill
                //gPanelFill.Color1 = Color.Azure;
                //gPanelFill.Color2 = Color.CadetBlue;
                //gPanelFill.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Setting_Medicine_Load(object sender, EventArgs e)
        {
            //this.dgvLeft.AutoGenerateColumns = false;
            Customize_Theme();
            Default_Load();
            Load_Browser();
      
        }

        private void Default_Load()
        {
            dgvSetup.AutoGenerateColumns = false;
            dgvSetup.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvSetup.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvSetup.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvSetup.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            UtilitySql.FillDgvCombo(this.dgvBrandName, "Brand_Id", "Brand_Name", "Select CAST(Brand_Id AS INT) AS Brand_Id, Brand_Name From Medicine_Brand Order By Brand_Name");
            UtilitySql.FillDgvCombo(this.dgvChemicalName, "Chemical_id", "Chemical_name", "Select CAST(Chemical_id AS INT) AS Chemical_id, Chemical_name From Medicine_Chemical Order By Chemical_name");
            UtilitySql.FillDgvCombo(this.dgvCountry, "Country_id", "Country_name", "Select CAST(Country_id AS INT) AS Country_id, Country_name From Country Order By Country_name");
            UtilitySql.FillDgvCombo(this.Generic_Name, "Generic_id", "Generic_name", "Select CAST(Generic_id AS INT) AS Generic_id, Generic_name From Generic Order By Generic_name");
            UtilitySql.FillDgvCombo(this.dgvType, "Type_id", "Type_Name", "Select CAST(Type_id AS INT) AS Type_id, Type_Name From Medicine_Type Order By Type_Name");

            UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            // Added necessary spaces between SQL keywords
            UtilitySql.ExecSql("Insert Into Medicine_Tmp(Medicine_ID,Code,Medicine_Name,Chemical_id,Brand_Id,Generic_id,Country_id," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type_id,Active,UserID) " +
                        "Select Medicine_ID,Code,Medicine_Name,Chemical_id,Brand_Id,Generic_id,Country_id," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type_id,Active," + UtilitySystem.Sys_UserID + " From Medicine");

            Reload_Data();


        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Medicine_Tmp Where Medicine_ID>0 And UserID=" + UtilitySystem.Sys_UserID + " Order By Medicine_ID", fillOptions.normal);
            bsSetup = new BindingSource ();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
        }





        private void Load_Browser()
        {
            //dtLeft = UtilitySql.GetDataTable("Select * From Medicine Order By Code, Medicine_Name", fillOptions.normal);
            //bsLeft.DataSource = dtLeft;
            //dgvLeft.DataSource = bsLeft;
        }

        private void Load_Entry()
        {
            //dtTmp = UtilitySql.GetDataTable("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            //bsTmp.DataSource = dtTmp;
        }
        private bool Delete_Action()
        {
            int rIndex = dgvSetup.CurrentRow.Index;
            int vID = dgvSetup[0, rIndex].Value.ToString() != "" ? Convert.ToInt32(dgvSetup[0, rIndex].Value) : 0;

            if (vID == 0)
            {
                MessageBox.Show("Pls Select Medicine First!", UtilitySystem.Msg_Title);
                return false;
            }
            else
            {
                if (MessageBox.Show("Are you Sure to delete this Medicine?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    UtilitySql.ExecSql("Delete From Medicine Where Medicine_ID=" + vID);

                    bsSetup.RemoveCurrent();
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

       

        private void btnSave_Click(object sender, EventArgs e)
        {

            this.Validate();
            dgvSetup.EndEdit(); // Commit active cell typing
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);
            this.Invalidate();
            UtilitySql.ExecSql("Delete Medicine From Medicine md Join Medicine_Tmp mdt ON md.Medicine_ID=mdt.Medicine_ID Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Medicine (Medicine_ID,Code,Medicine_Name,Chemical_id,Brand_Id,Generic_id,Country_id," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type_id,Active ) " + "Select Medicine_ID,Code,Medicine_Name,Chemical_id,Brand_Id,Generic_id,Country_id," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type_id,Active From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete");
        }

       

        private void gPanelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvLeft_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gPanelFill_Paint(object sender, PaintEventArgs e)
        {

        }

      

        private void cboBrand_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboChemical_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Setting_Medicine_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Validate();
            dgvSetup.EndEdit();
            bsSetup.EndEdit();

            UtilitySql.SaveData("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            // Fixed SQL spacing before 'And'
            int updatedCount = Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And ISNULL(Updated,0)<>0"));

            if (updatedCount > 0)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void dgvSetup_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {

            var cellVal = dgvSetup[0, e.RowIndex].Value;

            // Null-safe check for new row
            if (cellVal == null || string.IsNullOrWhiteSpace(cellVal.ToString()) || cellVal.ToString() == "0")
            {
                Object[] param = { "Medicine_ID", 0 };
                UtilitySql.ReturnProcedure("GetLastID", param);
                int newID = Convert.ToInt32(param[1]);
                if (newID == 0) newID = 1;

                dgvSetup.Rows[e.RowIndex].Cells["dgvMedicineID"].Value = newID;
                dgvSetup.Rows[e.RowIndex].Cells["dgvActive"].Value = 1;
                dgvSetup.Rows[e.RowIndex].Cells["dgvUserID"].Value = UtilitySystem.Sys_UserID;
            }

            dgvSetup.Rows[e.RowIndex].Cells["dgvUpdated"].Value = 1;
        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[18, e.RowIndex].Value = 1;
        }

        private void dgvSetup_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.ThrowException = false;
        }

        private void dgvSetup_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int newID = 0;
            Object[] param = { "Medicine_ID", newID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            newID = Convert.ToInt32(param[1].ToString());

            int rIndex = dgvSetup.CurrentRow.Index;

            dgvSetup[16, e.RowIndex].Value = newID;
            dgvSetup[15, e.RowIndex].Value = 1;
            dgvSetup[17, e.RowIndex].Value = UtilitySystem.Sys_UserID;
            dgvSetup[18, e.RowIndex].Value = 1;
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
