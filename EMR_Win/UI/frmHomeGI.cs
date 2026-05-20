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
    public partial class frmHomeGI : Form
    {
        BindingSource bsDocument;
        DataTable dtDocument;
        BindingSource bsBooking;
        DataTable dtBooking;

        public frmHomeGI()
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

                // panelBody
                panelBody.Color1 = Color.Azure;
                panelBody.Color2 = Color.CadetBlue;
                panelBody.Angle = 90f;

                // panelFilter
                panelFilter.Color1 = Color.Azure;
                panelFilter.Color2 = Color.CadetBlue;
                panelFilter.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void frmHomeGI_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private void Default_Load()
        {
            this.dtpStartDate.Value = DateTime.Today;
            this.dtpEndDate.Value = DateTime.Today;

            this.lblTitle.Text = UtilitySql.fExecSql("Select Title From System_Setting");

            this.cboFilAge.DataSource = UtilitySql.GetDataTable("Select AgeRangeID, Desp From Age_Range Order By AgeRangeID", 0);
            this.cboFilAge.ValueMember = "AgeRangeID";
            this.cboFilAge.DisplayMember = "Desp";

            this.cboFilDoctor.DataSource = UtilitySql.GetDataTable("Select Person_ID, Person_Name From Person Where isnull(Is_Endoscopist,0)<>0 And isnull(Active,0)<>0 Order By Person_Name", 0);
            this.cboFilDoctor.ValueMember = "Person_ID";
            this.cboFilDoctor.DisplayMember = "Person_Name";

            this.cboFilProcedure.DataSource = UtilitySql.GetDataTable("Select Procedure_ID, Procedure_Name From [Procedures] Where isnull(Active,0)<>0 Order By Procedure_Name", 0);
            this.cboFilProcedure.ValueMember = "Procedure_ID";
            this.cboFilProcedure.DisplayMember = "Procedure_Name";

            this.dgvDocument.AutoGenerateColumns = false;

            bsDocument = new BindingSource();
            dtDocument = new DataTable();

            dtDocument = UtilitySql.GetDataTable("Select * From PD_All_List_Tmp Where UserID = " + UtilitySystem.Sys_UserID + " Order By DocDate, DocNo", fillOptions.normal);
            bsDocument.DataSource = dtDocument;
            dgvDocument.DataSource = bsDocument;

            this.dgvBooking.AutoGenerateColumns = false;

            bsBooking = new BindingSource();
            dtBooking = new DataTable();

            dtBooking = UtilitySql.GetDataTable("Select * From Booking_Tmp Where User_ID = " + UtilitySystem.Sys_UserID + " Order By Appoint_Date, BranchID, DeptID, Book_ID", fillOptions.normal);
            bsBooking.DataSource = dtBooking;
            dgvBooking.DataSource = bsBooking;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtFilPatientName.Text = "";
            this.txtFilRegNo.Text = "";
            this.txtFilDiagnosis.Text = "";
            this.cboFilAge.Text = "";
            this.cboFilDoctor.Text = "";
            this.cboFilProcedure.Text = "";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            /*
            string strWhere = "";
            
            if (rdoByDocumentDate.Checked)
            {
                strWhere = " Where DocDate Between '" + dtpStartDate.Value.ToString("dd-MMM-yyyy") + "' And '" + dtpEndDate.Value.ToString("dd-MMM-yyyy") + "'";
            }
            else
            {
                strWhere = " Where Appoint_Date Between '" + dtpStartDate.Value.ToString("dd-MMM-yyyy") + "' And '" + dtpEndDate.Value.ToString("dd-MMM-yyyy") + "'";
            }

            if (this.txtFilPatientName.Text != "")
            {
                strWhere = strWhere + " And PatientName Like N'" + txtFilPatientName.Text + "'";
            }
            if (this.txtFilRegNo.Text != "")
            {
                strWhere = strWhere + " And RegNo='" + txtFilRegNo.Text + "'";
            }
            if (this.txtFilPhone.Text != "")
            {
                strWhere = strWhere + " And Phone Like '" + txtFilPhone.Text + "'";
            }
            if (this.txtFilDiagnosis.Text != "")
            {
                strWhere = strWhere + " And Diagnosis Like '" + txtFilDiagnosis.Text + "'";
            }
            if (this.cboFilAge.Text != "")
            {
                strWhere = strWhere + " And Age_Range = " + cboFilAge.SelectedValue.ToString();
            }            
            if (this.cboFilDoctor.Text != "")
            {
                strWhere = strWhere + " And EndoscopistID = " + cboFilDoctor.SelectedValue.ToString();
            }
            if (this.cboFilProcedure.Text != "")
            {
                strWhere = strWhere + " And Procedure_ID = " + cboFilProcedure.SelectedValue.ToString();
            }
            */

            string vStart = dtpStartDate.Value.ToString("dd-MMM-yyyy");
            string vEnd = dtpEndDate.Value.ToString("dd-MMM-yyyy");
            string vRegNo = (this.txtFilRegNo.Text.Trim() != "") ? this.txtFilRegNo.Text.Trim() : "";
            string vName = (this.txtFilPatientName.Text.Trim() != "") ? this.txtFilPatientName.Text.Trim() : "";
            string vAge = (this.cboFilAge.Text.Trim() != "") ? this.cboFilAge.SelectedValue.ToString() : "-9";
            string vPhone = (this.txtFilPhone.Text.Trim() != "") ? this.txtFilPhone.Text.Trim() : "";
            string vDoctor = (this.cboFilDoctor.Text.Trim() != "") ? this.cboFilDoctor.SelectedValue.ToString() : "-9";
            string vProcedure = (this.cboFilProcedure.Text.Trim() != "") ? this.cboFilProcedure.SelectedValue.ToString() : "-9";            
            string vDiagnosis = (this.txtFilDiagnosis.Text.Trim() != "") ? this.txtFilDiagnosis.Text.Trim() : "";
            string vStatus = "-9";
            string vDeleted = "0";
            
            if (rdoByDocumentDate.Checked)
            {
                UtilitySql.AppendProcedure("Document_Search", vStart, vEnd, vRegNo, vName, vAge, vPhone, vDoctor, vProcedure, vDiagnosis, vStatus, UtilitySystem.Sys_UserID);

                dtDocument = UtilitySql.GetDataTable("Select * From Booking_Tmp Where User_ID = " + UtilitySystem.Sys_UserID + " Order By Appoint_Date, BranchID, DeptID, Book_ID", fillOptions.normal);
                bsDocument.DataSource = dtDocument;
                dgvDocument.DataSource = bsDocument;
                dgvDocument.Invalidate();
                dgvDocument.Refresh();
            }
            else
            {
                if (this.rdoNew.Checked)
                {
                    vStatus = "0";
                }
                else if (this.rdoRegistered.Checked)
                {
                    vStatus = "1";
                }
                else if (this.rdoAll.Checked)
                {
                    vStatus = "-9";
                }

                UtilitySql.AppendProcedure("Booking_EditInsert", vStart, vEnd, vName, vDoctor, vProcedure, vDiagnosis, vDeleted, vStatus, UtilitySystem.Sys_UserID);

                dtBooking = UtilitySql.GetDataTable("Select * From PD_All_List_Tmp Where UserID = " + UtilitySystem.Sys_UserID + " Order By DocDate, DocNo", fillOptions.normal);
                bsBooking.DataSource = dtBooking;
                dgvBooking.DataSource = bsBooking;
                dgvBooking.Invalidate();
                dgvBooking.Refresh();
            }
        }

        private void gboxByType_Validated(object sender, EventArgs e)
        {
            btnSearch.Focus();
            if (rdoByDocumentDate.Checked)
            {
                this.lblRegNo.Visible = true;
                this.txtFilRegNo.Visible = true;
                this.gboxStatus.Visible = false;
            }
            else
            {
                this.lblRegNo.Visible = false;
                this.txtFilRegNo.Visible = false;
                this.gboxStatus.Visible = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frmMain = new EMR_Win.UI.frmMedicalRecordGI();
            frmMain.Show();
        }
    }
}
