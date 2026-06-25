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
    public partial class Setting_System : Form
    {
        DataTable dtSetup;
        BindingSource bsSetup;

        public Setting_System()
        {
            InitializeComponent();
        }

        private void btnClearDB_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, UtilitySystem.Sys_UserID);
                MessageBox.Show("Complete.", UtilitySystem.Msg_Title);
            }
        }

        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, UtilitySystem.Sys_UserID);
                MessageBox.Show("Complete.", UtilitySystem.Msg_Title);
            }
        }

        private void btnClearSetting_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.AppendProcedure("Utility_Delete_Admin_Tools", 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, UtilitySystem.Sys_UserID);
                MessageBox.Show("Complete.", UtilitySystem.Msg_Title);
            }
        }

        private void btnUpdateLastID_Click(object sender, EventArgs e)
        {
            UtilitySql.AppendProcedure("Utility_UpdateLastID", UtilitySystem.Sys_UserID);
            MessageBox.Show("Complete.", UtilitySystem.Msg_Title);
        }

        private void Setting_System_Load(object sender, EventArgs e)
        {
            Default_Load();
            Bind_Data();
        }

        private void Default_Load()
        {
            dtSetup = UtilitySql.GetDataTable("Select * From System_Setting", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
        }

        private void Bind_Data()
        {
            this.txtTitle.DataBindings.Add("Text", bsSetup, "Title", true);
            this.txtOrgName.DataBindings.Add("Text", bsSetup, "OrgName", true);
            this.txtOrgShort.DataBindings.Add("Text", bsSetup, "OrgShort", true);
            this.txtAddress.DataBindings.Add("Text", bsSetup, "Address", true);
            this.txtPhone.DataBindings.Add("Text", bsSetup, "Phone", true);
            this.txtEmail.DataBindings.Add("Text", bsSetup, "Email", true);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bsSetup.EndEdit();
            UtilitySql.SaveData("SELECT * FROM System_Setting", dtSetup);

            this.Invalidate();

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
