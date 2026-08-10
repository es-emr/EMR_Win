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
            dgvLeft.AutoGenerateColumns = false;

            // Load existing data into temp table for current user
            UtilitySql.AppendProcedure("Person_Confirm", UtilitySystem.Sys_UserID);

            bsSetup = new BindingSource();
            Bind_Data();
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
            this.txtName.Enabled = vEnable;
            this.cboSpecial.Enabled = vEnable;
            this.cboGender.Enabled = vEnable;
            this.txtEmail.Enabled = vEnable;
            this.txtName.Enabled = vEnable;
            this.txtAddress.Enabled = vEnable;
            this.cboPCount.Enabled = vEnable;
            this.txtSama.Enabled = vEnable;
            this.cboType.Enabled = vEnable;
            this.txtCode.Enabled = vEnable;
            this.cboInitial.Enabled = vEnable;
            this.cboDept.Enabled = vEnable;
            this.txtPh.Enabled = vEnable;
            this.chkIsAnesthetist.Enabled = vEnable;
            this.chkIsAssistant.Enabled = vEnable;
            this.chkIsDoctor.Enabled = vEnable;
            this.chkIsEndo.Enabled = vEnable;
            this.chkIsMOfficer.Enabled = vEnable;
            this.chkIsTechnician.Enabled = vEnable;
            this.chkIsUser.Enabled = vEnable;
        }

        private void Default_Load()
        {
            dgvLeft.AutoGenerateColumns = false;
            dtSetup = UtilitySql.GetDataTable("Select * From Person_Tmp Where User_ID=" + UtilitySystem.Sys_UserID + " Order By Person_Name", fillOptions.normal);
            bsSetup = new BindingSource();

            bsSetup.DataSource = dtSetup;
            dgvLeft.DataSource = bsSetup;
        }

        private void Bind_Data()
        {
            dtSetup = UtilitySql.GetDataTable("SELECT * FROM Person_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
            bsSetup.DataSource = dtSetup;
            dgvLeft.DataSource = bsSetup;

            this.txtID.DataBindings.Clear();
            this.txtName.DataBindings.Clear();
            this.cboSpecial.DataBindings.Clear();
            this.cboGender.DataBindings.Clear();
            this.txtCode.DataBindings.Clear();
            this.cboInitial.DataBindings.Clear();
            this.cboDept.DataBindings.Clear();
            this.txtPh.DataBindings.Clear();
            this.txtEmail.DataBindings.Clear();
            this.txtAddress.DataBindings.Clear();
            this.txtSama.DataBindings.Clear();
            this.cboPCount.DataBindings.Clear();
            this.chkIsDoctor.DataBindings.Clear();
            this.chkIsEndo.DataBindings.Clear();
            this.chkIsAnesthetist.DataBindings.Clear();
            this.chkIsAssistant.DataBindings.Clear();
            this.chkIsMOfficer.DataBindings.Clear();
            this.chkIsTechnician.DataBindings.Clear();
            this.chkIsUser.DataBindings.Clear();
            this.chkActive.DataBindings.Clear();
            this.chkUpdated.DataBindings.Clear();
            this.txtUserID.DataBindings.Clear();

            this.txtID.DataBindings.Add("Text", bsSetup, "Person_ID", true);
            this.txtName.DataBindings.Add("Text", bsSetup, "Person_Name", true);
            this.cboSpecial.DataBindings.Add("Text", bsSetup, "Doctor_Special_ID", true);
            this.cboGender.DataBindings.Add("Text", bsSetup, "Gender_ID", true);
            this.txtCode.DataBindings.Add("Text", bsSetup, "Code_No", true);
            this.cboInitial.DataBindings.Add("Text", bsSetup, "Doctor_initial_id", true);
            this.cboDept.DataBindings.Add("Text", bsSetup, "Dept_ID", true);
            this.txtPh.DataBindings.Add("Text", bsSetup, "Phone", true);
            this.txtEmail.DataBindings.Add("Text", bsSetup, "Email", true);
            this.txtAddress.DataBindings.Add("Text", bsSetup, "Address", true);
            this.txtSama.DataBindings.Add("Text", bsSetup, "Sama", true);
            this.cboPCount.DataBindings.Add("Text", bsSetup, "Daily_PCount", true);

            this.chkIsDoctor.DataBindings.Add("Checked", bsSetup, "Is_Doctor", true);
            this.chkIsEndo.DataBindings.Add("Checked", bsSetup, "Is_Endoscopist", true);
            this.chkIsAnesthetist.DataBindings.Add("Checked", bsSetup, "Is_Anesthetist", true);
            this.chkIsAssistant.DataBindings.Add("Checked", bsSetup, "Is_Assistant", true);
            this.chkIsMOfficer.DataBindings.Add("Checked", bsSetup, "Is_MOfficer", true);
            this.chkIsTechnician.DataBindings.Add("Checked", bsSetup, "Is_Technician", true);
            this.chkIsUser.DataBindings.Add("Checked", bsSetup, "Is_User", true);

            this.chkActive.DataBindings.Add("Checked", bsSetup, "Active", true);
            this.chkUpdated.DataBindings.Add("Checked", bsSetup, "Updated", true);
            this.txtUserID.DataBindings.Add("Text", bsSetup, "User_ID", true);

        }

        private void Reload_Data()
        {


            dtSetup = UtilitySql.GetDataTable("SELECT * FROM Person_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID + " ORDER BY Person_Name", fillOptions.normal);
            bsSetup.DataSource = dtSetup;
            dgvLeft.DataSource = bsSetup;
        }

       

        private void Load_Browser()
        {

        }

 
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Validate();
            bsSetup.EndEdit();

            // Save to temp table
            UtilitySql.SaveData("SELECT * FROM Person_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtSetup);

            // Execute confirm procedure (Passes only User_ID)
            UtilitySql.AppendProcedure("Person_Confirm", UtilitySystem.Sys_UserID);

            MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

            Reload_Data();
            Btn_Reset(true, false);
            Set_Enable(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtID.Text) || this.txtID.Text == "0") return;

            if (MessageBox.Show("Are you sure you want to delete this Person?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UtilitySql.ExecSql("DELETE FROM Person WHERE Person_ID = " + txtID.Text);
                UtilitySql.ExecSql("DELETE FROM Person_Tmp WHERE Person_ID = " + txtID.Text + " AND User_ID = " + UtilitySystem.Sys_UserID);

                Reload_Data();
                Btn_Reset(true, false);
            }
        }

        private void Setting_Person_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.chkUpdated.Checked)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (this.chkUpdated.Checked)
            {
                if (MessageBox.Show("Save Changes?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    btnSave_Click(null, null);
                }
            }

            // Retrieve next sequence ID
            Object[] param = { "Person_ID", 0 };
            UtilitySql.ReturnProcedure("GetLastID", param);
            int vNewID = Convert.ToInt32(param[1]);
            if (vNewID == 0) vNewID = 1;

            // Add new row to BindingSource
            DataRowView drv = (DataRowView)bsSetup.AddNew();
            drv["Person_ID"] = vNewID;
            drv["User_ID"] = UtilitySystem.Sys_UserID;
            drv["Active"] = true;
            drv["Updated"] = true;
            bsSetup.EndEdit();

            this.txtName.Focus();
            Btn_Reset(true, true);
        }
    }
}
