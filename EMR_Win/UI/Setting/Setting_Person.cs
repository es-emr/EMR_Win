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
    public partial class Setting_Person : Form
    {
        BindingSource bsSetup;
        DataTable dtSetup;
        public Setting_Person()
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
                gPanelFill.Color1 = Color.Azure;
                gPanelFill.Color2 = Color.CadetBlue;
                gPanelFill.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Setting_Person_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
            Load_Browser();
        }

        private void Default_Load()
        {

            //dgvSetup.AutoGenerateColumns = false;

            //UtilitySql.FillDgvCombo(this.dgvBrandName, "Brand_Id", "Brand_Name", "Select CAST(Brand_Id AS INT) AS Brand_Id, Brand_Name From Medicine_Brand Order By Brand_Name");
            //UtilitySql.FillDgvCombo(this.dgvChemicalName, "Chemical_id", "Chemical_name", "Select CAST(Chemical_id AS INT) AS Chemical_id, Chemical_name From Medicine_Chemical Order By Chemical_name");
            //UtilitySql.FillDgvCombo(this.dgvCountry, "Country_id", "Country_name", "Select CAST(Country_id AS INT) AS Country_id, Country_name From Country Order By Country_name");
            //UtilitySql.FillDgvCombo(this.Generic_Name, "Generic_id", "Generic_name", "Select CAST(Generic_id AS INT) AS Generic_id, Generic_name From Generic Order By Generic_name");
            //UtilitySql.FillDgvCombo(this.dgvType, "Type_id", "Type_Name", "Select CAST(Type_id AS INT) AS Type_id, Type_Name From Medicine_Type Order By Type_Name");

            //UtilitySql.ExecSql("Delete From Medicine_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            //// Added necessary spaces between SQL keywords
            //UtilitySql.ExecSql("Insert Into Medicine_Tmp(Medicine_ID,Code,Medicine_Name,Chemical_id,Brand_Id,Generic_id,Country_id," +
            //            " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type_id,Active,UserID) " +
            //            "Select Medicine_ID,Code,Medicine_Name,Chemical_id,Brand_Id,Generic_id,Country_id," +
            //            " Def_Bd,Def_Dose,Def_Frequency,Def_Frequency_Unit,Def_NumOfDay,Def_Od,Def_Specification,Type_id,Active," + UtilitySystem.Sys_UserID + " From Medicine");

            //Reload_Data();
        }

        private void Bind_Data()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Person_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;

            this.txtID.DataBindings.Add("Text", bsSetup, "Person_ID", true);
            this.txtName.DataBindings.Add("Text", bsSetup, "Person_Name", true);
            this.cboSpecial.DataBindings.Add("Text", bsSetup, "Doctor_Special_ID", true);
            this.cboGender.DataBindings.Add("Text", bsSetup, "Gender_ID", true);
            this.chkActive.DataBindings.Add("Checked", bsSetup, "Active", true);
            this.chkUpdated.DataBindings.Add("Checked", bsSetup, "Active", true);
            this.txtUserID.DataBindings.Add("Text", bsSetup, "UserID", true);
        }

        private void Load_Browser()
        {

        }

 
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
