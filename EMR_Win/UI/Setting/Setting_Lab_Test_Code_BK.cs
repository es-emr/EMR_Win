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
    public partial class Setting_Lab_Test_Code_BK : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_Lab_Test_Code_BK()
        {
            InitializeComponent();
        }

        private void Setting_Lab_Test_Code_Load(object sender, EventArgs e)
        {
            Load_Default();
            Bind_Data();
        }

        private void Load_Default()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From Lab_Test_Code_Tmp Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
        }

        private void Bind_Data()
        {
            this.txtLabNameID.DataBindings.Add("Text", bsSetup, "Lab_Name_ID", true);
            this.txtLabTestCode.DataBindings.Add("Text", bsSetup, "LAB_TEST_CODE", true);
            this.txtSortOrder.DataBindings.Add("Text", bsSetup, "SORT_ORDER", true);
            this.txtDescription.DataBindings.Add("Text", bsSetup, "LAB_TEST_DESP", true);
            this.cboLabTestClass.DataBindings.Add("SelectedValue", bsSetup, "LAB_CLASS_ID", true);
            this.cboDepartment.DataBindings.Add("SelectedValue", bsSetup, "DEPT_ID", true);
            this.txtNormal.DataBindings.Add("Text", bsSetup, "NORMAL", true);
            this.txtRelationCode.DataBindings.Add("Text", bsSetup, "RELATION_CODE", true);
            this.txtFees.DataBindings.Add("Text", bsSetup, "FEES", true);
            this.cboAccount.DataBindings.Add("SelectedValue", bsSetup, "ACCOUNT_ID", true);
            this.txtRefFixAmt.DataBindings.Add("Text", bsSetup, "REF_FIX_AMT", true);
            this.txtPercent.DataBindings.Add("Text", bsSetup, "REF_PERCENT", true);
            this.txtValue.DataBindings.Add("Text", bsSetup, "REF_VAL", true);
        }
    }
}
