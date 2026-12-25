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
    public partial class Patient_Browser : Form
    {
        BindingSource bsPatient;
        DataTable dtPatient;

        public Patient_Browser()
        {
            InitializeComponent();
        }

        public void Customize_Theme()
        {
            try
            {
                // panelTop
                panelTop.Color1 = Color.CadetBlue; //Color.FromArgb(75, 178, 249);   // #4BB2F9
                panelTop.Color2 = Color.Azure; //Color.FromArgb(255, 255, 255);  // #82DCD4
                panelTop.Angle = 260f;

                // panelBody
                panelBody.Color1 = Color.Azure;
                panelBody.Color2 = Color.CadetBlue;
                panelBody.Angle = 90f;

                // panelBottom
                panelBottom.Color1 = Color.Azure;
                panelBottom.Color2 = Color.CadetBlue;
                panelBottom.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            UtilitySystem.ChkSkip = true;
            this.Close();
        }

        private void Patient_Browser_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load()
        {
            UtilitySystem.ChkSkip = true;

            this.dtpStartDate.Value = DateTime.Today;
            this.dtpEndDate.Value = DateTime.Today;

            this.cboFilDepartment.DataSource = UtilitySql.GetDataTable("Select * From Department Order By Name", 0);
            this.cboFilDepartment.ValueMember = "DeptID";
            this.cboFilDepartment.DisplayMember = "Name";

            this.cboFilAge.DataSource = UtilitySql.GetDataTable("Select AgeRangeID, Desp From Age_Range Order By AgeRangeID", 0);
            this.cboFilAge.ValueMember = "AgeRangeID";
            this.cboFilAge.DisplayMember = "Desp";

            this.cboFilDoctor.DataSource = UtilitySql.GetDataTable("Select 0 As Person_ID, '' As Person_Name Union All Select Person_ID, Person_Name From Person Where isnull(Is_Endoscopist,0)<>0 And isnull(Active,0)<>0 Order By Person_Name", 0);
            this.cboFilDoctor.ValueMember = "Person_ID";
            this.cboFilDoctor.DisplayMember = "Person_Name";

            this.cboFilProcedure.DataSource = UtilitySql.GetDataTable("Select 0 As Procedure_ID, '' As Procedure_Name Union All Select Procedure_ID, Procedure_Name From [Procedures] Where isnull(Active,0)<>0 Order By Procedure_Name", 0);
            this.cboFilProcedure.ValueMember = "Procedure_ID";
            this.cboFilProcedure.DisplayMember = "Procedure_Name";

            this.dgvPatient.AutoGenerateColumns = false;

            bsPatient = new BindingSource();
            dtPatient = new DataTable();

            UtilitySql.ExecSql("Delete From Patient_List_Tmp Where User_ID = " + UtilitySystem.Sys_UserID);

            //dtPatient = UtilitySql.GetDataTable("Select * From Patient_List_Tmp Where User_ID = " + UtilitySystem.Sys_UserID + " Order By Reg_Date, RegNo, Patient_Name", fillOptions.normal);
            //bsPatient.DataSource = dtPatient;
            //dgvPatient.DataSource = bsPatient;

            chkAll_CheckedChanged(null, null);

            btnSearch_Click(null, null);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string vStart = dtpStartDate.Value.ToString("dd-MMM-yyyy");
            string vEnd = dtpEndDate.Value.ToString("dd-MMM-yyyy");
            string vRegNo = (this.txtFilRegNo.Text.Trim() != "") ? this.txtFilRegNo.Text.Trim() : "";
            string vAdmNo = (this.txtFilAdmNo.Text.Trim() != "") ? this.txtFilAdmNo.Text.Trim() : "";
            string vName = (this.txtFilPatientName.Text.Trim() != "") ? this.txtFilPatientName.Text.Trim() : "";
            string vAge = (this.cboFilAge.Text.Trim() != "") ? this.cboFilAge.SelectedValue.ToString() : "-9";
            string vPhone = (this.txtFilPhone.Text.Trim() != "") ? this.txtFilPhone.Text.Trim() : "";
            string vDoctor = (this.cboFilDoctor.Text.Trim() != "") ? this.cboFilDoctor.SelectedValue.ToString() : "-9";
            string vProcedure = (this.cboFilProcedure.Text.Trim() != "") ? this.cboFilProcedure.SelectedValue.ToString() : "-9";
            string vDept = (this.cboFilDepartment.Text.Trim() != "") ? this.cboFilDepartment.Text.Trim() : "-9";
            
            UtilitySql.AppendProcedure("Patient_List_Search", vStart, vEnd, vRegNo, vAdmNo, vName, vAge, vPhone, vDoctor, vProcedure, "", -9, -9, UtilitySystem.Sys_UserID, vDept, "", "", -9, -9, "");

            dtPatient = UtilitySql.GetDataTable("Select * From Patient_List_Tmp Where User_ID = " + UtilitySystem.Sys_UserID + " Order By Reg_Date, RegNo, Patient_Name", fillOptions.normal);
            bsPatient.DataSource = dtPatient;
            dgvPatient.DataSource = bsPatient;
            dgvPatient.Invalidate();
            dgvPatient.Refresh();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtFilRegNo.Text = "";
            this.txtFilAdmNo.Text = "";
            this.txtFilPatientName.Text = "";
            this.txtFilPhone.Text = "";
            this.cboFilDepartment.Text = "";
            this.cboFilProcedure.Text = "";
            this.cboFilAge.Text = "";
            this.cboFilDoctor.Text = "";
        }

        private void dgvPatient_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.txtPatientID.Text = dgvPatient[0, e.RowIndex].Value.ToString();
            }
        }

        private void dgvPatient_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSelect_Click(null, null);
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if ((this.txtPatientID.Text == "") || (this.txtPatientID.Text == "0"))
            {
                MessageBox.Show("You've to select patient first!", UtilitySystem.Msg_Title);
                return;
            }

            UtilitySystem.ChkSkip = false;
            UtilitySystem.Sys_PatientID = Convert.ToInt32(this.txtPatientID.Text);
            this.Close();
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkAll.Checked)
            {
                this.dtpStartDate.Value = Convert.ToDateTime("01-Jan-2000");
                this.dtpEndDate.Value = Convert.ToDateTime("31-Dec-" + DateTime.Today.Year.ToString());
            }
            else
            {
                this.dtpStartDate.Value = DateTime.Today;
                this.dtpEndDate.Value = DateTime.Today;
            }
        }
    }
}
