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
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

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
            Bind_Data();
        }

        private void Default_Load()
        {
            //UtilitySql.FillDgvCombo(this.dgvCboType, "Type_ID", "Type_Name", "Select Type_ID, Type_Name From Medicine_Type Order By Type_Name");
            //UtilitySql.FillCombo(this.cboType, "Type_ID", "Type_Name", "Select Type_ID, Type_Name From Medicine_Type Order By Type_Name");
            //UtilitySql.FillCombo(this.cboBrand, "Brand_Name", "Brand_Name", "Select Brand_Name From Medicine_Brand Order By Brand_Name");
            //UtilitySql.FillCombo(this.cboChemical, "Chemical_Name", "Chemical_Name", "Select Chemical_Name From Medicine_Chemical Order By Chemical_Name");
            //UtilitySql.FillCombo(this.cboGeneric, "Generic_Name", "Generic_Name", "Select Generic_Name From Generic Order By Generic_Name");
            //UtilitySql.FillCombo(this.cboCountry, "Nationality", "Nationality", "Select Nationality From Nation Order By Nationality");

            //UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            //bsLeft = new BindingSource();
            //bsTmp = new BindingSource();
            dgvSetup.AutoGenerateColumns = false;

            //UtilitySql.FillDgvCombo(this.dgvBrandName, "Brand_Id", "Brand_Name", "Select Brand_Id, Brand_Name From Medicine_Brand Order By Brand_Type");
            UtilitySql.FillDgvCombo(this.dgvChemicalName, "Chemical_id", "Chemical_name", "Select Chemical_id, Chemical_name From Medicine_Chemical Order By Chemical_name");
            UtilitySql.FillDgvCombo(this.dgvCountry, "Country_id", "Country_name", "Select Country_id, Country_name From Country Order By Country_name");
            UtilitySql.FillDgvCombo(this.Generic_Name, "Generic_id", "Generic_name", "Select Generic_id, Generic_name From Generic Order By Generic_name");
            UtilitySql.FillDgvCombo(this.dgvType, "Type_id", "Type_Name", "Select Type_id, Type_Name From Medicine_Type Order By Type_Name");



            UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Insert Into Medicine_Tmp(Medicine_ID,Code,Medicine_Name,Chemical_Name,Brand_Name,Generic_Name,Country," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type,Active,UserID )" + "Select Medicine_ID,Code,Medicine_Name,Chemical_Name,Brand_Name,Generic_Name,Country," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type,Active," + UtilitySystem.Sys_UserID + "From Medicine");

            dtSetup = UtilitySql.GetDataTable("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "Order By Medicine_ID", fillOptions.normal);

            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvSetup.DataSource = bsSetup;
        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * from Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By Medicine_ID", fillOptions.normal);
            dgvSetup.DataSource = dtSetup;
        }

        private void Bind_Data()
        {
            //dtTmp = UtilitySql.GetDataTable("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            //ClearBindings();
            //if (bsTmp == null) bsTmp = new BindingSource();
            //bsTmp.DataSource = dtTmp;

            //this.txtID.DataBindings.Add("Text", bsTmp, "Medicine_ID", true);
            //this.txtName.DataBindings.Add("Text", bsTmp, "Medicine_Name", true);
            //this.txtCode.DataBindings.Add("Text", bsTmp, "Code", true);
            //this.cboChemical.DataBindings.Add("SelectedValue", bsTmp, "Chemical_Name", true);
            //this.cboBrand.DataBindings.Add("SelectedValue", bsTmp, "Brand_Name", true);
            //this.cboGeneric.DataBindings.Add("SelectedValue", bsTmp, "Generic_Name", true);
            //this.cboCountry.DataBindings.Add("SelectedValue", bsTmp, "Country", true);
            //this.txtSpecification.DataBindings.Add("Text", bsTmp, "Def_Specification", true);
            //this.cboType.DataBindings.Add("SelectedValue", bsTmp, "Type", true);
            //this.txtDose.DataBindings.Add("Text", bsTmp, "Def_Dose", true);
            //this.txtBD.DataBindings.Add("Text", bsTmp, "Def_BD", true);
            //this.txtOD.DataBindings.Add("Text", bsTmp, "Def_OD", true);
            //this.txtFrequency.DataBindings.Add("Text", bsTmp, "Def_Frequency", true);
            //this.cboFUnit.DataBindings.Add("Text", bsTmp, "Def_Frequency_Unit", true);
            //this.txtUserID.DataBindings.Add("Text", bsTmp, "UserID", true);
            //this.chkUpdated.DataBindings.Add("Checked", bsTmp, "Updated", true);
            //this.chkActive.DataBindings.Add("Checked", bsTmp, "Active", true);
        }

        // Helper method to safely clear bindings
        private void ClearBindings()
        {
            //this.txtID.DataBindings.Clear();
            //this.txtName.DataBindings.Clear();
            //this.txtCode.DataBindings.Clear();
            //this.cboChemical.DataBindings.Clear();
            //this.cboBrand.DataBindings.Clear();
            //this.cboGeneric.DataBindings.Clear();
            //this.cboCountry.DataBindings.Clear();
            //this.txtSpecification.DataBindings.Clear();
            //this.cboType.DataBindings.Clear();
            //this.txtDose.DataBindings.Clear();
            //this.txtBD.DataBindings.Clear();
            //this.txtOD.DataBindings.Clear();
            //this.txtFrequency.DataBindings.Clear();
            //this.cboFUnit.DataBindings.Clear();
            //this.txtUserID.DataBindings.Clear();
            //this.chkUpdated.DataBindings.Clear();
            //this.chkActive.DataBindings.Clear();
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

        //private  void btnAdd_Click(object sender, EventArgs e)
        //{
        //    try
        //    //{
        //    //    if ((bsTmp.Count > 0) && (this.chkUpdated.Checked == true))
        //    //    {
        //    //        if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        //    //        {
        //    //            btnSave_Click(null, null);
        //    //        }
        //    //    }
        //        int vNewID = 0;
        //        {
        //            //bsTmp.AddNew();
        //            //Object[] param = { "Medicine_ID", vNewID};
        //            //UtilitySql.ReturnProcedure("GetLastID", param);
        //            //vNewID = Convert.ToInt32(param[1].ToString());

        //            //UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
        //            //UtilitySql.ExecSql("Insert Into Medicine_Tmp (Medicine_ID,UserID,Active,Updated)" +
        //            //                    " Values(" + vNewID + ", " + UtilitySystem.Sys_UserID + ", 1, 1)");

        //            //Load_Entry();

        //            //this.txtID.Text = vNewID.ToString();
        //            //this.txtUserID.Text = UtilitySystem.Sys_UserID.ToString();
        //            //this.chkUpdated.Checked = true;
        //            //this.chkActive.Checked = true;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
        //    }
        //}

        private void btnSave_Click(object sender, EventArgs e)
        {
            //bsTmp.EndEdit();
            //UtilitySql.SaveData("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtTmp);
            //this.Invalidate();
            //UtilitySql.AppendProcedure("Medicine_Confirm", this.txtID.Text, UtilitySystem.Sys_UserID);
            //Load_Browser();
            //MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title);

            bsTmp.EndEdit();
            UtilitySql.SaveData("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtTmp);
            this.Invalidate();
            UtilitySql.ExecSql("Delete Medicine From Medicine md Join Medicine_Tmp mdt ON md.Medicine_ID=mdt.Medicine_ID Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Insert Into Medicine (Medicine_ID,Code,Medicine_Name,Chemical_Name,Brand_Name,Generic_Name,Country," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type,Active ) " + "Select Medicine_ID,Code,Medicine_Name,Chemical_Name,Brand_Name,Generic_Name,Country," +
                        " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type,Active From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete");
        }

        private void dgvLeft_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try { 
            //{
            //    if ((bsTmp.Count > 0) && (this.chkUpdated.Checked == true))
            //    {
            //        if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //        {
            //            btnSave_Click(null, null);
            //        }
            //    }
            //    int tid = Convert.ToInt32(dgvLeft[0, e.RowIndex].Value.ToString());
            //    UtilitySql.AppendProcedure("Medicine_EditInsert", tid, UtilitySystem.Sys_UserID);
            //    Load_Entry();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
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

        private void btnChemical_Click(object sender, EventArgs e)
        {
            Form frmPopup = new EMR_Win.UI.Setting.Setting_Chemical();
            frmPopup.ShowDialog();
        }

        private void btnBrand_Click(object sender, EventArgs e)
        {
            Form frmPopup = new EMR_Win.UI.Setting.Setting_Medicine_Brand();
            frmPopup.ShowDialog();
        }

        private void cboBrand_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboChemical_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Setting_Medicine_FormClosing(object sender, FormClosingEventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("Select * From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID, dtSetup);

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID + "And isnull(Updated,0)<>0")) > 0)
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
                Object[] param = { "Medicine_ID", newID };
                UtilitySql.ReturnProcedure("GetLastID", param);
                newID = Convert.ToInt32(param[1].ToString());
                dgvSetup[0, e.RowIndex].Value = newID;
                dgvSetup[15, e.RowIndex].Value = 1;
                dgvSetup[4, e.RowIndex].Value = UtilitySystem.Sys_UserID;
                dgvSetup[18, e.RowIndex].Value = 1;

            }
        }

        private void dgvSetup_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSetup[18, e.RowIndex].Value = 1;
        }
    }
}
