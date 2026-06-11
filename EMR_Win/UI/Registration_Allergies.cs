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
        }
    }
}
