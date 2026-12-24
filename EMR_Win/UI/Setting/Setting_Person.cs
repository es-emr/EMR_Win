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
            dgvLeft.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvLeft.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvLeft.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLeft.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            // Load master data into temp table for editing (EditInsert procedure)
            UtilitySql.AppendProcedure("Person_EditInsert", UtilitySystem.Sys_UserID);

            bsSetup = new BindingSource();

            Load_ComboBoxes();
            Bind_Data();
            Reload_Data();

            Btn_Reset(true, false);
            Set_Enable(true);
        }

        private void Btn_Reset(bool vSave, bool vDelete)
        {
            this.btnSave.Enabled = vSave;
            this.btnDelete.Enabled = vDelete;
        }

        private void Set_Enable(bool vEnable)
        {
            this.txtName.Enabled = vEnable;
            this.cboSpecial.Enabled = vEnable;
            this.cboGender.Enabled = vEnable;
            this.txtEmail.Enabled = vEnable;
            this.txtAddress.Enabled = vEnable;
            this.txtPcount.Enabled = vEnable;
            this.txtSama.Enabled = vEnable;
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
            this.chkIsNurse.Enabled = vEnable;
            this.chkIsUser.Enabled = vEnable;
        }

        private void Default_Load()
        {
            dgvLeft.AutoGenerateColumns = false;
            dgvLeft.ColumnHeadersDefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Regular);
            dgvLeft.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkCyan;
            dgvLeft.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLeft.DefaultCellStyle.Font = new Font("Pyidaungsu", 10, FontStyle.Bold);

            dtSetup = UtilitySql.GetDataTable("Select * From Person_Tmp Where Person_ID>0 And User_ID=" + UtilitySystem.Sys_UserID + " Order By Person_Name", fillOptions.normal);
            bsSetup = new BindingSource();
            bsSetup.DataSource = dtSetup;
            dgvLeft.DataSource = bsSetup;

            

        }
        private void Load_ComboBoxes()
        {
            this.cboInitial.DataSource = UtilitySql.GetDataTable("Select CAST(Doctor_initial_id AS INT) AS Doctor_initial_id, Doctor_initial_name From Doctor_Initial Order By Doctor_initial_name", fillOptions.normal);
            this.cboInitial.ValueMember = "Doctor_initial_id";
            this.cboInitial.DisplayMember = "Doctor_initial_name";

            this.cboSpecial.DataSource = UtilitySql.GetDataTable("Select CAST(Doctor_Special_ID AS INT) AS Doctor_Special_ID, Doctor_Special_Name From Doctor_Special Order By Doctor_Special_Name", fillOptions.normal);
            this.cboSpecial.ValueMember = "Doctor_Special_ID";
            this.cboSpecial.DisplayMember = "Doctor_Special_Name";

            this.cboGender.DataSource = UtilitySql.GetDataTable("Select GenderID, GenderName From Gender Order By GenderName", fillOptions.normal);
            this.cboGender.ValueMember = "GenderID";
            this.cboGender.DisplayMember = "GenderName";

            this.cboDept.DataSource = UtilitySql.GetDataTable("Select DeptID, Name From Department Order By Name", fillOptions.normal);
            this.cboDept.ValueMember = "DeptID";
            this.cboDept.DisplayMember = "Name";
        }

        private void Bind_Data()
        {
            dtSetup = UtilitySql.GetDataTable("SELECT * FROM Person_Tmp WHERE Person_ID>0 And User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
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
            this.txtPcount.DataBindings.Clear();
            this.chkIsDoctor.DataBindings.Clear();
            this.chkIsEndo.DataBindings.Clear();
            this.chkIsAnesthetist.DataBindings.Clear();
            this.chkIsAssistant.DataBindings.Clear();
            this.chkIsMOfficer.DataBindings.Clear();
            this.chkIsTechnician.DataBindings.Clear();
            this.chkIsNurse.DataBindings.Clear();
            this.chkIsUser.DataBindings.Clear();
            this.chkActive.DataBindings.Clear();
            this.chkUpdated.DataBindings.Clear();
            this.txtUserID.DataBindings.Clear();

            this.txtID.DataBindings.Add("Text", bsSetup, "Person_ID", true);
            this.txtName.DataBindings.Add("Text", bsSetup, "Person_Name", true);
            this.cboSpecial.DataBindings.Add("SelectedValue", bsSetup, "Doctor_Special_ID", true);
            this.cboGender.DataBindings.Add("SelectedValue", bsSetup, "Gender_ID", true);
            this.txtCode.DataBindings.Add("Text", bsSetup, "Code_No", true);
            this.cboInitial.DataBindings.Add("SelectedValue", bsSetup, "Doctor_initial_id", true);
            this.cboDept.DataBindings.Add("SelectedValue", bsSetup, "Dept_ID", true);
            this.txtPh.DataBindings.Add("Text", bsSetup, "Phone", true);
            this.txtEmail.DataBindings.Add("Text", bsSetup, "Email", true);
            this.txtAddress.DataBindings.Add("Text", bsSetup, "Address", true);
            this.txtSama.DataBindings.Add("Text", bsSetup, "Sama", true);
            this.txtPcount.DataBindings.Add("Text", bsSetup, "Daily_PCount", true);

            this.chkIsDoctor.DataBindings.Add("Checked", bsSetup, "Is_Doctor", true);
            this.chkIsEndo.DataBindings.Add("Checked", bsSetup, "Is_Endoscopist", true);
            this.chkIsAnesthetist.DataBindings.Add("Checked", bsSetup, "Is_Anesthetist", true);
            this.chkIsAssistant.DataBindings.Add("Checked", bsSetup, "Is_Assistant", true);
            this.chkIsMOfficer.DataBindings.Add("Checked", bsSetup, "Is_MOfficer", true);
            this.chkIsTechnician.DataBindings.Add("Checked", bsSetup, "Is_Technician", true);
            this.chkIsNurse.DataBindings.Add("Checked", bsSetup, "Is_Nurse", true);
            this.chkIsUser.DataBindings.Add("Checked", bsSetup, "Is_User", true);

            this.chkActive.DataBindings.Add("Checked", bsSetup, "Active", true);
            this.chkUpdated.DataBindings.Add("Checked", bsSetup, "Updated", true);
            this.txtUserID.DataBindings.Add("Text", bsSetup, "User_ID", true);

        }

        private void Reload_Data()
        {
            dtSetup = UtilitySql.GetDataTable("SELECT * FROM Person_Tmp WHERE Person_ID>0 And User_ID=" + UtilitySystem.Sys_UserID + " ORDER BY Person_Name", fillOptions.normal);
            bsSetup.DataSource = dtSetup;
            dgvLeft.DataSource = bsSetup;
            this.lbRows.Text = dtSetup.Rows.Count.ToString() + " Row(s).";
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

            UtilitySql.SaveData("SELECT * FROM Person_Tmp WHERE User_ID = " + UtilitySystem.Sys_UserID, dtSetup);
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

            Object[] param = { "Person_ID", 0 };
            UtilitySql.ReturnProcedure("GetLastID", param);
            int vNewID = Convert.ToInt32(param[1]);
            if (vNewID == 0) vNewID = 1;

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
