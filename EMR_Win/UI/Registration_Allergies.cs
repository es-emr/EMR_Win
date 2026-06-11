using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class Registration_Allergies : Form
    {
        DataTable dtReaction;
        BindingSource bsReaction;

        DataTable dtADrug;
        BindingSource bsADrug;

        DataTable dtAFood;
        BindingSource bsAFood;

        DataTable dtAOther;
        BindingSource bsAOther;

        public Registration_Allergies()
        {
            InitializeComponent();
        }

        private void Registration_Allergies_Load(object sender, EventArgs e)
        {
            Default_Load();
        }

        private void Default_Load()
        {
            this.txtPatientID.Text = UtilitySystem.Sys_PatientID.ToString();

            UtilitySql.ExecSql("Delete From Patient_Reaction_Tmp Where UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(" Insert Into Patient_Reaction_Tmp ([PatientID],[ReactionID],[ReactionName],[Selected],[Updated],[UserID]) " +
                            " Select " + this.txtPatientID.Text + ",[ReactionID],isnull([ReactionName], ''), 0, 0, " + UtilitySystem.Sys_UserID +
                            " From Reaction Order By ReactionName");

            UtilitySql.ExecSql("Update Patient_Reaction_Tmp Set Selected=1 From Patient_Reaction_Tmp tmp Join Patient_Allergy_Detail rfd On tmp.PatientID=rfd.PatientID And tmp.ReactionID=rfd.ReactionID " +
                            " Where tmp.PatientID=" + this.txtPatientID.Text + " And UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql("Delete From Patient_Allergy_Detail_Tmp Where UserID = " + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(" Insert Into Patient_Allergy_Detail_Tmp (P_Allergy_ID,[PatientID],[AllergyCategoryID],[AllergyID],[AllergyName],[Selected],[Updated],[UserID]) " +
                            " Select 0," + this.txtPatientID.Text + ",AllergyCategoryID,[AllergyID],isnull([AllergyName], ''), 0, 0, " + UtilitySystem.Sys_UserID +
                            " From Allergy Order By AllergyName");

            UtilitySql.ExecSql("Update Patient_Allergy_Detail_Tmp Set Selected=1 From Patient_Allergy_Detail_Tmp tmp Join Patient_Allergy_Detail rfd On tmp.PatientID=rfd.PatientID And tmp.AllergyID=rfd.AllergyID " +
                            " Where tmp.PatientID=" + this.txtPatientID.Text + " And UserID=" + UtilitySystem.Sys_UserID);

            dtReaction = UtilitySql.GetDataTable("Select * From Patient_Reaction_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " Order By ReactionName", fillOptions.normal);
            bsReaction = new BindingSource();
            bsReaction.DataSource = dtReaction;

            dtADrug = UtilitySql.GetDataTable("Select * From Patient_Allergy_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And AllergyCategoryID=1 Order By AllergyName", fillOptions.normal);
            bsADrug = new BindingSource();
            bsADrug.DataSource = dtADrug;

            dtAFood = UtilitySql.GetDataTable("Select * From Patient_Allergy_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And AllergyCategoryID=2 Order By AllergyName", fillOptions.normal);
            bsAFood = new BindingSource();
            bsAFood.DataSource = dtAFood;

            dtAOther = UtilitySql.GetDataTable("Select * From Patient_Allergy_Detail_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And AllergyCategoryID=3 Order By AllergyName", fillOptions.normal);
            bsAOther = new BindingSource();
            bsAOther.DataSource = dtAOther;

            this.checkedListBoxReaction.DataSource = bsReaction;
            this.checkedListBoxReaction.DisplayMember = "ReactionName";
            this.checkedListBoxReaction.ValueMember = "Selected";
            this.checkedListBoxReaction.Refresh();

            this.checkedListBoxDrug.DataSource = bsADrug;
            this.checkedListBoxDrug.DisplayMember = "AllergyName";
            this.checkedListBoxDrug.ValueMember = "Selected";
            this.checkedListBoxDrug.Refresh();

            this.checkedListBoxFood.DataSource = bsAFood;
            this.checkedListBoxFood.DisplayMember = "AllergyName";
            this.checkedListBoxFood.ValueMember = "Selected";
            this.checkedListBoxFood.Refresh();

            this.checkedListBoxOther.DataSource = bsAOther;
            this.checkedListBoxOther.DisplayMember = "AllergyName";
            this.checkedListBoxOther.ValueMember = "Selected";
            this.checkedListBoxOther.Refresh();
        }
    }
}
