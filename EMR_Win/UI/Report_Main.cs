using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;
//using IronXL;
//using IronXL.Formatting;
//using IronXL.Styles;
using System.Data.OleDb;
using System.IO;
using Microsoft.Office.Interop.Excel;
//using System.Windows.Media;
using System.Data;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace EMR_Win.UI
{
    public partial class Report_Main : Form
    {
        BindingSource bsReport;
        System.Data.DataTable dtReport;

        public Report_Main()
        {
            InitializeComponent();
        }

        private void Report_Main_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        public void Customize_Theme()
        {
            try
            {
                // gPanelTop
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);   // #4BB2F9
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);  // #82DCD4
                gPanelTop.Angle = 90f;

                // gPanelBody
                gPanelBody.Color1 = Color.Azure;
                gPanelBody.Color2 = Color.CadetBlue;
                gPanelBody.Angle = 90f;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Default_Load()
        {
            txtID.Text = "1";
            dgvReport.AutoGenerateColumns = false;
            bsReport = new BindingSource();
            dtReport = new System.Data.DataTable();

            UtilitySql.FillCombo(cboDate, "DateID", "DateType", "Select DateID, DateType From (Select -1 DateID, 'Today' DateType, 1 As Sr " +
                                " Union Select -2 DateID, 'Previous Week' DateType, 2 As Sr Union Select -3 DateID, 'This Week' DateType, 3 As Sr Union Select -4 DateID, 'Next Week' DateType, 4 As Sr " +
                                " Union Select -5 DateID, 'Previous Month' DateType, 5 As Sr Union Select -6 DateID, 'This Month' DateType, 6 As Sr Union Select -7 DateID, 'Next Month' DateType, 7 As Sr " +
                                //" Union Select 1 DateID, '1. Jan' DateType, 8 As Sr Union Select 2 DateID, '2. Feb' DateType, 9 As Sr Union Select 3 DateID, '3. Mar' DateType, 10 As Sr " +
                                //" Union Select 4 DateID, '4. Apr' DateType, 11 As Sr Union Select 5 DateID, '5. May' DateType, 12 As Sr Union Select 6 DateID, '6. Jun' DateType, 13 As Sr " +
                                //" Union Select 7 DateID, '7. Jul' DateType, 14 As Sr Union Select 8 DateID, '8. Aug' DateType, 15 As Sr Union Select 9 DateID, '9. Sep' DateType, 16 As Sr " +
                                //" Union Select 10 DateID, '10. Oct' DateType, 17 As Sr Union Select 11 DateID, '11. Nov' DateType, 18 As Sr Union Select 12 DateID, '12. Dec' DateType, 19 As Sr " +
                                " Union Select -13 DateID, 'Previous Year' DateType, 20 As Sr Union Select -14 DateID, 'This Year' DateType, 21 As Sr Union Select -15 DateID, 'Next Year' DateType, 22 As Sr " +
                                " Union Select -16 DateID, '-- All --' DateType, 23 As Sr Union Select -17 DateID, '-- Custom --' DateType, 24 As Sr) Tmp Order By Sr ");

            this.cboDate.SelectedValue = "-1";
            cboDate_SelectedIndexChanged(null, null);

            UtilitySql.FillCombo(cboBranch, "BranchID", "BranchName", "Select 0 BranchID, '' BranchName Union Select BranchID, BranchName From Branch Order By BranchName");
            UtilitySql.FillCombo(cboDepartment, "DeptID", "Name", "Select 0 DeptID, '' Name Union Select DeptID, Name From Department Order By Name");
            UtilitySql.FillCombo(cboDoctor, "Person_ID", "Person_Name", "Select 0 Person_ID, '' Person_Name Union Select Person_ID, Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(cboEndoscopist, "Person_ID", "Person_Name", "Select 0 Person_ID, '' Person_Name Union Select Person_ID, Person_Name From Person Where isnull(Is_Endoscopist,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(cboAssistant, "Person_ID", "Person_Name", "Select 0 Person_ID, '' Person_Name Union Select Person_ID, Person_Name From Person Where isnull(Is_Assistant,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(cboMO, "Person_ID", "Person_Name", "Select 0 Person_ID, '' Person_Name Union Select Person_ID, Person_Name From Person Where isnull(Is_MOfficer,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(cboTechnician, "Person_ID", "Person_Name", "Select 0 Person_ID, '' Person_Name Union Select Person_ID, Person_Name From Person Where isnull(Is_Technician,0)<>0 Order By Person_Name");
            UtilitySql.FillCombo(cboGender, "GenderID", "GenderName", "Select 0 GenderID, '' GenderName Union Select GenderID, GenderName From Gender Order By GenderID");
            UtilitySql.FillCombo(cboAge, "AgeRangeID", "Desp", "Select AgeRangeID, Desp From Age_Range Order By AgeRangeID");
            UtilitySql.FillCombo(cboCategory, "Category_ID", "CategoryDesp", "Select 0 Category_ID, '' CategoryDesp Union Select Category_ID, CategoryDesp From Category Order By CategoryDesp");
            UtilitySql.FillCombo(cboProcedure, "Procedure_ID", "Procedure_Name", "Select 0 Procedure_ID, '' Procedure_Name Union Select Procedure_ID, Procedure_Name From [Procedures] Order By Procedure_Name");
            UtilitySql.FillCombo(cboDischargeStatus, "StatusID", "StatusName", "Select 0 StatusID, '' StatusName Union Select 1 As StatusID, 'Recovered' As StatusName Union Select 2 As StatusID, 'Improved' As StatusName Union Select 3 As StatusID, 'Not Improved' As StatusName Union Select 4 As StatusID, 'Expired' As StatusName");
            UtilitySql.FillCombo(cboStateDivision, "StateDivisionID", "Name", "Select 0 StateDivisionID, '' Name Union Select StateDivisionID, Name From [State_Division] Order By Name");
            UtilitySql.FillCombo(cboTownship, "TownshipID", "Name", "Select 0 TownshipID, '' Name Union Select TownshipID, Name From [Township] Order By Name");

            dtReport = UtilitySql.GetDataTable("Select * From Web_Report Where isnull(Active,0)<>0 Order By Rpt_Module, RptSort_ID", fillOptions.normal);
            bsReport.DataSource = dtReport;
            dgvReport.DataSource = bsReport;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.rdoByDocumentDate.Checked = true;
            this.cboBranch.Text = "";
            this.cboDepartment.Text = "";
            this.cboDoctor.Text = "";
            this.cboEndoscopist.Text = "";
            this.cboAssistant.Text = "";
            this.cboMO.Text = "";
            this.cboTechnician.Text = "";
            this.cboCategory.Text = "";
            this.cboProcedure.Text = "";
            this.cboDischargeStatus.Text = "";
            this.txtICDCode.Text = "";
            this.txtVisitNo.Text = "";
            this.cboStateDivision.Text = "";
            this.cboTownship.Text = "";

            this.txtRegNo.Text = "";
            this.txtAdmissionNo.Text = "";
            this.txtPatientName.Text = "";
            this.txtPhone.Text = "";
            this.txtDiagnosis.Text = "";
            this.txtNRC.Text = "";
            
            this.txtFatherName.Text = "";
            this.cboAge.Text = "";
            this.cboGender.Text = "";
        }

        private void cboDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cboDate.SelectedIndex > 0)
            {
                if (this.cboDate.SelectedValue.ToString() == "-17")
                {
                    this.btnExcel.Focus();

                    this.lbDateFrom.Visible = true;
                    this.lbDateTo.Visible = true;
                    this.dtpFrom.Visible = true;
                    this.dtpTo.Visible = true;

                    this.cboDate.Visible = false;
                }
                else
                {
                    this.btnExcel.Focus();

                    this.lbDateFrom.Visible = false;
                    this.lbDateTo.Visible = false;
                    this.cboDate.Visible = true;
                    this.dtpFrom.Visible = false;
                    this.dtpTo.Visible = false;

                    int tmpInt;
                    DateTime dtTmp;

                    int iSelectDate = Convert.ToInt32(this.cboDate.SelectedValue.ToString());
                    string monthName = "";

                    if (iSelectDate > 0)
                    {
                        monthName = new DateTimeFormatInfo().GetMonthName(iSelectDate).Substring(0,3);
                        this.dtpFrom.Value = Convert.ToDateTime("1-" + monthName + '-' + DateTime.Today.Year);
                        this.dtpTo.Value = dtpFrom.Value.AddMonths(1).AddDays(-1);
                    }
                    else
                    {
                        switch (iSelectDate)
                        {
                            case -1: // Today
                                this.dtpFrom.Value = DateTime.Today;
                                this.dtpTo.Value = DateTime.Today;
                                break;

                            case -2: // Previous Week
                                tmpInt = Convert.ToInt32(DateTime.Today.DayOfWeek);
                                tmpInt = tmpInt - 1;

                                this.dtpFrom.Value = Convert.ToDateTime(DateTime.Today.AddDays(-(tmpInt + 7)).ToString("dd-MMM-yyyy"));
                                this.dtpTo.Value = Convert.ToDateTime(dtpFrom.Value.AddDays(7).ToString("dd-MMM-yyyy"));
                                break;

                            case -3: // This Week
                                tmpInt = Convert.ToInt32(DateTime.Today.DayOfWeek);
                                tmpInt = tmpInt - 1;

                                this.dtpFrom.Value = Convert.ToDateTime(DateTime.Today.AddDays(-tmpInt).ToString("dd-MMM-yyyy"));
                                this.dtpTo.Value = Convert.ToDateTime(dtpFrom.Value.AddDays(7).ToString("dd-MMM-yyyy"));
                                break;

                            case -4: // Next Week
                                tmpInt = Convert.ToInt32(DateTime.Today.DayOfWeek);
                                tmpInt = tmpInt - 1;

                                this.dtpFrom.Value = Convert.ToDateTime(DateTime.Today.AddDays((tmpInt + 7)).ToString("dd-MMM-yyyy"));
                                this.dtpTo.Value = Convert.ToDateTime(dtpFrom.Value.AddDays(7).ToString("dd-MMM-yyyy"));
                                break;

                            case -5: // Previous Month
                                tmpInt = Convert.ToInt32(DateTime.Today.Day);
                                tmpInt = tmpInt - 1;

                                this.dtpFrom.Value = Convert.ToDateTime(DateTime.Today.AddMonths(-1).AddDays(-tmpInt).ToString("dd-MMM-yyyy"));
                                this.dtpTo.Value = Convert.ToDateTime(dtpFrom.Value.AddMonths(1).AddDays(-1).ToString("dd-MMM-yyyy"));
                                break;

                            case -6: // This Month
                                tmpInt = Convert.ToInt32(DateTime.Today.Day);
                                tmpInt = tmpInt - 1;

                                this.dtpFrom.Value = Convert.ToDateTime(DateTime.Today.AddDays(-tmpInt).ToString("dd-MMM-yyyy"));
                                this.dtpTo.Value = Convert.ToDateTime(dtpFrom.Value.AddMonths(1).AddDays(-1).ToString("dd-MMM-yyyy"));
                                break;

                            case -7: // Next Month
                                tmpInt = Convert.ToInt32(DateTime.Today.Day);
                                tmpInt = tmpInt - 1;

                                this.dtpFrom.Value = Convert.ToDateTime(DateTime.Today.AddMonths(1).AddDays(-tmpInt).ToString("dd-MMM-yyyy"));
                                this.dtpTo.Value = Convert.ToDateTime(dtpFrom.Value.AddMonths(1).AddDays(-1).ToString("dd-MMM-yyyy"));
                                break;

                            case -13: // Pervious Year
                                this.dtpFrom.Value = Convert.ToDateTime("1-Jan-" + (DateTime.Today.Year - 1).ToString());
                                this.dtpTo.Value = Convert.ToDateTime("31-Dec-" + (DateTime.Today.Year - 1).ToString());
                                break;

                            case -14: // This Year
                                this.dtpFrom.Value = Convert.ToDateTime("1-Jan-" + (DateTime.Today.Year).ToString());
                                this.dtpTo.Value = Convert.ToDateTime("31-Dec-" + (DateTime.Today.Year).ToString());
                                break;

                            case -15: // Next Year
                                this.dtpFrom.Value = Convert.ToDateTime("1-Jan-" + (DateTime.Today.Year + 1).ToString());
                                this.dtpTo.Value = Convert.ToDateTime("31-Dec-" + (DateTime.Today.Year + 1).ToString());
                                break;

                            case -16: // All
                                this.dtpFrom.Value = Convert.ToDateTime("1-Jan-2000");
                                this.dtpTo.Value = Convert.ToDateTime("31-Dec-" + (DateTime.Today.Year + 1).ToString());
                                break;

                            case -17: // Custom
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
        }

        private void lbDate_DoubleClick(object sender, EventArgs e)
        {
            this.cboDate.Visible = true;
            this.cboDate.Focus();

            this.lbDateTo.Visible = false;
            this.dtpFrom.Visible = false;
            this.dtpTo.Visible = false;
        }

        private void dgvReport_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }

        private void Report_Filter_Status(bool bByDate, bool bBranch, bool bDept, bool bDoctor, bool bCategory, bool bDisStatus, bool bVisitNo, bool bICDCode, bool bProcedure,
            bool bDiagnosis, bool bState, bool bTownship, bool bRegNo, bool bAdmissionNo, bool bPhone, bool bName, bool bFather, bool bGender, bool bAgeRange)
        {
            if (!bByDate)
            {
                this.rdoByDocumentDate.Checked = true;
            }
            this.groupBoxByDate.Enabled = bByDate;
            this.cboBranch.Enabled = bBranch;
            this.cboDepartment.Enabled = bDept;
            this.cboDoctor.Enabled = bDoctor;
            this.cboCategory.Enabled = bCategory;
            this.cboDischargeStatus.Enabled = bDisStatus;
            this.txtVisitNo.Enabled = bVisitNo;
            this.txtICDCode.Enabled = bICDCode;
            this.cboProcedure.Enabled = bProcedure;
            this.txtDiagnosis.Enabled = bDiagnosis;

            this.cboStateDivision.Enabled = bState;
            this.cboTownship.Enabled = bTownship;
            this.txtRegNo.Enabled = bRegNo;
            this.txtAdmissionNo.Enabled = bAdmissionNo;
            this.txtPhone.Enabled = bPhone;
            this.txtPatientName.Enabled = bName;
            this.txtFatherName.Enabled = bFather;

            this.cboGender.Enabled = bGender;
            this.cboAge.Enabled = bAgeRange;
        }

        private void dgvReport_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvReport[0, e.RowIndex].Value.ToString() != "")
            {
                txtID.Text = dgvReport[0, e.RowIndex].Value.ToString();

                this.btnPrint.Focus();

                this.btnExcel.Visible = false;

                //bool bByDate, bool bBranch, bool bDept, bool bDoctor, bool bCategory, bool bDisStatus, bool bVisitNo, bool bICDCode, bool bProcedure,
                //bool bDiagnosis, bool bState, bool bTownship, bool bRegNo, bool bAdmissionNo, bool bPhone, bool bName, bool bFather, bool bGender, bool bAgeRange

                switch (this.txtID.Text)
                {
                    case "1": // Booking
                        Report_Filter_Status(false, false, false, false, false, false, false, false, false, 
                                            false, false, false, false, false, false, false, false, false, false);
                        break;

                    case "2": // Patient List
                        Report_Filter_Status(false, true, true, true, false, true, false, false, false,
                                            false, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = true;
                        break;

                    case "3": // Patient Info
                        Report_Filter_Status(false, true, true, true, false, false, false, false, false,
                                            false, true, true, true, true, true, true, true, true, true);
                        break;

                    case "4": // Visit History
                        Report_Filter_Status(false, true, true, true, false, false, true, false, true,
                                            true, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = true;
                        break;

                    case "13": // MedicalDischargeRecord
                        Report_Filter_Status(true, true, true, true, false, true, true, true, true,
                                            true, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = true;
                        break;

                    case "14": // Discharge Detail
                        Report_Filter_Status(true, true, true, true, false, true, true, true, true,
                                            true, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = false;
                        break;

                    case "15": // COD
                        Report_Filter_Status(true, true, true, true, false, true, true, true, true,
                                            true, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = false;
                        break;

                    case "16": // DC Summary
                        Report_Filter_Status(true, true, true, true, false, true, true, true, true,
                                            true, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = true;
                        break;

                    case "17": // DC Summary COD
                        Report_Filter_Status(true, true, true, true, false, true, true, true, true,
                                            true, true, true, true, true, true, true, true, true, true);
                        this.btnExcel.Visible = true;
                        break;

                    default:
                        break;
                }
            }
        }

        private void dgvReport_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnPrint_Click(null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Report_Generate(false);
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            Report_Generate(true);
        }

        private void Report_Generate(bool bXls)
        {
            if ((this.txtID.Text == "") || (this.txtID.Text == "0"))
            {
                MessageBox.Show("You've to select report to print or export excel!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string strFrom = "", strTo = "", strByDate="1", strBranchID = "-9", strDeptID = "-9", strDoctorID = "-9", strEndoscopistID = "-9", strAssistantID = "-9", strMO = "-9", strTechnician = "-9";
            string strCategoryID = "-9", strProcedureID = "-9", strAgeRangeID = "-9", strGenderID = "-9", strRegNo = "", strAdmissionNo = "", strPatientName = "", strPhone = "", strDiagnosis = "", strConsultNo = "", strUserID = "", strDocNo = "";
            string strDischargeStatus = "-9", strStateDivision = "-9", strTownship = "-9", strNRC = "", strFather = "", strICDCode="";

            if (this.rdoByAdmissionDate.Checked)
            {
                strByDate = "2";
            }
            else if (this.rdoByDischargeDate.Checked)
            {
                strByDate = "3";
            }
            else
            {
                strByDate = "1";
            }

            if ((this.dtpFrom.Value.ToString() != "") && (this.dtpFrom.Value.ToString() != ""))
            {
                strFrom = this.dtpFrom.Value.ToString("dd-MMM-yyyy");
                strTo = this.dtpTo.Value.ToString("dd-MMM-yyyy");
            }

            if (this.cboGender.Text != "")
            {
                strGenderID = this.cboGender.SelectedValue.ToString();
                strGenderID = ((strGenderID == "") || (strGenderID == "0")) ? "-9" : strGenderID;
            }

            if (this.cboAge.Text != "")
            {
                strAgeRangeID = this.cboAge.SelectedValue.ToString();
                strAgeRangeID = ((strAgeRangeID == "") || (strAgeRangeID == "0")) ? "-9" : strAgeRangeID;
            }

            if (this.cboDepartment.Text != "")
            {
                strDeptID = this.cboDepartment.SelectedValue.ToString();
                strDeptID = ((strDeptID == "") || (strDeptID == "0")) ? "-9" : strDeptID;
            }

            if (this.cboDoctor.Text != "")
            {
                strDoctorID = this.cboDoctor.SelectedValue.ToString();
                strDoctorID = ((strDoctorID == "") || (strDoctorID == "0")) ? "-9" : strDoctorID;
            }

            if (this.cboEndoscopist.Text != "")
            {
                strEndoscopistID = this.cboEndoscopist.SelectedValue.ToString();
                strEndoscopistID = ((strEndoscopistID == "") || (strEndoscopistID == "0")) ? "-9" : strEndoscopistID;
            }

            if (this.cboAssistant.Text != "")
            {
                strAssistantID = this.cboAssistant.SelectedValue.ToString();
                strAssistantID = ((strAssistantID == "") || (strAssistantID == "0")) ? "-9" : strAssistantID;
            }

            if (this.cboMO.Text != "")
            {
                strMO = this.cboMO.SelectedValue.ToString();
                strMO = ((strMO == "") || (strMO == "0")) ? "-9" : strMO;
            }

            if (this.cboTechnician.Text != "")
            {
                strTechnician = this.cboTechnician.SelectedValue.ToString();
                strTechnician = ((strTechnician == "") || (strTechnician == "0")) ? "-9" : strTechnician;
            }

            if (this.cboCategory.Text != "")
            {
                strCategoryID = this.cboCategory.SelectedValue.ToString();
                strCategoryID = ((strCategoryID == "") || (strCategoryID == "0")) ? "-9" : strCategoryID;
            }

            if (this.cboProcedure.Text != "")
            {
                strProcedureID = this.cboProcedure.SelectedValue.ToString();
                strProcedureID = ((strProcedureID == "") || (strProcedureID == "0")) ? "-9" : strProcedureID;
            }

            if (this.txtRegNo.Text != "")
            {
                strRegNo = this.txtRegNo.Text;
            }

            if (this.txtAdmissionNo.Text != "")
            {
                strAdmissionNo = this.txtAdmissionNo.Text;
            }

            if (this.txtPatientName.Text != "")
            {
                strPatientName = this.txtPatientName.Text;
            }

            if (this.txtPhone.Text != "")
            {
                strPhone = this.txtPhone.Text;
            }

            if (this.txtVisitNo.Text != "")
            {
                strConsultNo = this.txtVisitNo.Text;
            }

            if (this.txtDiagnosis.Text != "")
            {
                strDiagnosis = this.txtDiagnosis.Text;
            }

            if (this.txtICDCode.Text != "")
            {
                strICDCode = this.txtICDCode.Text;
            }

            if (this.txtNRC.Text != "")
            {
                strICDCode = this.txtNRC.Text;
            }

            if (this.txtFatherName.Text != "")
            {
                strICDCode = this.txtFatherName.Text;
            }

            if (this.cboDischargeStatus.Text != "")
            {
                strDischargeStatus = this.cboDischargeStatus.SelectedValue.ToString();
                strDischargeStatus = ((strDischargeStatus == "") || (strDischargeStatus == "0")) ? "-9" : strDischargeStatus;
            }

            if (this.cboStateDivision.Text != "")
            {
                strStateDivision = this.cboStateDivision.SelectedValue.ToString();
                strStateDivision = ((strStateDivision == "") || (strStateDivision == "0")) ? "-9" : strStateDivision;
            }

            if (this.cboTownship.Text != "")
            {
                strTownship = this.cboTownship.SelectedValue.ToString();
                strTownship = ((strTownship == "") || (strTownship == "0")) ? "-9" : strTownship;
            }

            UtilitySql.AppendProcedure("Filter_Common", strFrom, strTo, strBranchID, strDeptID, strDoctorID, strDoctorID, strAssistantID, strMO, 
                strCategoryID, strProcedureID, strAgeRangeID, strGenderID, strRegNo, strPatientName, strPhone, UtilitySystem.Sys_UserID);

            switch (this.txtID.Text)
            {
                case "1":
                    break;

                case "2":
                    UtilitySql.AppendProcedure("Insert_Rpt_Patient_List", strFrom, strTo, strGenderID, strAgeRangeID, strBranchID, strDeptID, strDoctorID, strProcedureID, strRegNo, strAdmissionNo, strPatientName, strPhone, UtilitySystem.Sys_UserID);

                    if (!bXls)
                    {
                        EMR_Win.Reports.Report_Viewer rptPrint2 = new EMR_Win.Reports.Report_Viewer("Patient_List");
                        rptPrint2.ShowDialog();
                    }
                    else
                    {
                        System.Data.DataTable dt = UtilitySql.GetDataTable(" SELECT * FROM Rpt_Patient_List where User_ID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                        for (int i = dt.Columns.Count - 1; i >= 0; i--)
                        {
                            DataColumn dc = dt.Columns[i];
                            if (dc.ColumnName.Contains("User_ID"))
                            {
                                dt.Columns.Remove("User_ID");
                            }
                            else if (dc.ColumnName.Contains("PatientID"))
                            {
                                dt.Columns.Remove("PatientID");
                            }
                            else if (dc.ColumnName.Contains("AutoID"))
                            {
                                dt.Columns.Remove("AutoID");
                            }
                            else if (dc.ColumnName.Contains("ConsultID"))
                            {
                                dt.Columns.Remove("ConsultID");
                            }
                            else if (dc.ColumnName.Contains("Doctor_ID"))
                            {
                                dt.Columns.Remove("Doctor_ID");
                            }
                            else if (dc.ColumnName.Contains("Procedure_ID"))
                            {
                                dt.Columns.Remove("Procedure_ID");
                            }
                            else if (dc.ColumnName.Contains("ProcedureID"))
                            {
                                dt.Columns.Remove("ProcedureID");
                            }
                            else if (dc.ColumnName.Contains("GenderID"))
                            {
                                dt.Columns.Remove("GenderID");
                            }
                        }
                        UtilityExcel.WriteDataTableToExcel(dt, "Patient_List", System.Windows.Forms.Application.StartupPath + "\\Patient_List.xlsx", "xlsx");

                        if (File.Exists(System.Windows.Forms.Application.StartupPath + @"\Patient_List.xlsx"))
                        {
                            MessageBox.Show("Export Excel To File - '" + System.Windows.Forms.Application.StartupPath + @"\Patient_List.xlsx" + "' Complete.", UtilitySystem.Msg_Title);
                            //File.Open(Application.StartupPath + @"\Medical_Discharge_Record.xlsx", FileMode.Open);
                            System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath + @"\Patient_List.xlsx");
                        }
                        else
                        {
                            MessageBox.Show("Export Excel Fail.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                    break;

                case "3":

                    UtilitySql.AppendProcedure("Patient_Info_Print", strFrom, strTo, strGenderID, strAgeRangeID, strBranchID, strDeptID, strDoctorID, strProcedureID, strRegNo, strAdmissionNo, strPatientName, strPhone, -9, UtilitySystem.Sys_UserID);

                    EMR_Win.Reports.Report_Viewer rptPrint3 = new EMR_Win.Reports.Report_Viewer("Patient_Info_Print");
                    rptPrint3.ShowDialog();

                    break;

                case "4":
                    UtilitySql.AppendProcedure("Insert_Rpt_Visit_History", strFrom, strTo, strGenderID, strAgeRangeID, strBranchID, strDeptID, strDoctorID, strProcedureID, strRegNo, strAdmissionNo, strPatientName, strPhone, strConsultNo, strDiagnosis, UtilitySystem.Sys_UserID);
                    if (!bXls)
                    {
                        EMR_Win.Reports.Report_Viewer rptPrint4 = new EMR_Win.Reports.Report_Viewer("Visit_History");
                        rptPrint4.ShowDialog();
                    }
                    else
                    {
                        System.Data.DataTable dt = UtilitySql.GetDataTable(" SELECT * FROM Rpt_Visit_History where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);
                        for (int i = dt.Columns.Count - 1; i >= 0; i--)
                        {
                            DataColumn dc = dt.Columns[i];
                            if (dc.ColumnName.Contains("UserID"))
                            {
                                dt.Columns.Remove("UserID");
                            }
                            else if (dc.ColumnName.Contains("PatientID"))
                            {
                                dt.Columns.Remove("PatientID");
                            }
                            else if (dc.ColumnName.Contains("AutoID"))
                            {
                                dt.Columns.Remove("AutoID");
                            }
                            else if (dc.ColumnName.Contains("ConsultID"))
                            {
                                dt.Columns.Remove("ConsultID");
                            }
                            else if (dc.ColumnName.Contains("DoctorID"))
                            {
                                dt.Columns.Remove("DoctorID");
                            }
                            else if (dc.ColumnName.Contains("ProcedureID"))
                            {
                                dt.Columns.Remove("ProcedureID");
                            }
                            else if (dc.ColumnName.Contains("Procedure_ID"))
                            {
                                dt.Columns.Remove("Procedure_ID");
                            }
                            else if (dc.ColumnName.Contains("GenderID"))
                            {
                                dt.Columns.Remove("GenderID");
                            }
                        }
                        UtilityExcel.WriteDataTableToExcel(dt,"Visit_History", System.Windows.Forms.Application.StartupPath + "\\Visit_History.xlsx", "xlsx");

                        if (File.Exists(System.Windows.Forms.Application.StartupPath + @"\Visit_History.xlsx"))
                        {
                            MessageBox.Show("Export Excel To File - '" + System.Windows.Forms.Application.StartupPath + @"\Visit_History.xlsx" + "' Complete.", UtilitySystem.Msg_Title);
                            //File.Open(Application.StartupPath + @"\Medical_Discharge_Record.xlsx", FileMode.Open);
                            System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath + @"\Visit_History.xlsx");
                        }
                        else
                        {
                            MessageBox.Show("Export Excel Fail.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                    break;

                case "13":
                    if (!bXls)
                    {
                        UtilitySql.AppendProcedure("Insert_Rpt_MedicalDischargeRecord_Print", strFrom, strTo, strConsultNo, strDocNo, UtilitySystem.Sys_UserID);
                        EMR_Win.Reports.Report_Viewer rptPrint13 = new EMR_Win.Reports.Report_Viewer("PD_MedicalDischargeRecord_Print");
                        rptPrint13.ShowDialog();
                    }
                    else
                    {
                        UtilitySql.AppendProcedure("Insert_Xls_MedicalDischargeRecord", strFrom, strTo, strConsultNo, strDocNo, UtilitySystem.Sys_UserID);
                        Xls_Excel_MedicalDischargeRecord();
                    }
                    
                    break;

                case "14":                    
                    UtilitySql.AppendProcedure("Insert_Rpt_MDR_Detail", strFrom, strTo, strConsultNo, strDocNo, UtilitySystem.Sys_UserID);
                    EMR_Win.Reports.Report_Viewer rptPrint14 = new EMR_Win.Reports.Report_Viewer("PD_Discharge_Detail_Print");
                    rptPrint14.ShowDialog();

                    break;

                case "15":
                    UtilitySql.AppendProcedure("Insert_Rpt_MDR_Detail", strFrom, strTo, strConsultNo, strDocNo, UtilitySystem.Sys_UserID);
                    EMR_Win.Reports.Report_Viewer rptPrint15 = new EMR_Win.Reports.Report_Viewer("PD_COD_Print");
                    rptPrint15.ShowDialog();

                    break;

                case "16":

                    UtilitySql.AppendProcedure("Insert_Xls_DC_Summary", strFrom, strTo, strByDate, strDocNo, strRegNo, strAdmissionNo, strPatientName, strAgeRangeID, strPhone, strFather, strNRC, strStateDivision, strTownship, strDoctorID, strProcedureID, strICDCode, strDiagnosis, strDischargeStatus, UtilitySystem.Sys_DeptID, UtilitySystem.Sys_UserID);

                    if (!bXls)
                    {
                        EMR_Win.Reports.Report_Viewer rptPrint16 = new EMR_Win.Reports.Report_Viewer("PD_DC_Summary");
                        rptPrint16.ShowDialog();
                    }
                    else
                    {
                        Xls_Excel_DC_Summary();
                    }

                    break;

                case "17":

                    UtilitySql.AppendProcedure("Insert_Xls_DC_Summary_COD", strFrom, strTo, strByDate, strDocNo, strRegNo, strAdmissionNo, strPatientName, strAgeRangeID, strPhone, strFather, strNRC, strStateDivision, strTownship, strDoctorID, strProcedureID, strICDCode, strDiagnosis, strDischargeStatus, UtilitySystem.Sys_DeptID, UtilitySystem.Sys_UserID);

                    if (!bXls)
                    {
                        EMR_Win.Reports.Report_Viewer rptPrint17 = new EMR_Win.Reports.Report_Viewer("PD_DC_Summary_COD");
                        rptPrint17.ShowDialog();
                    }
                    else
                    {
                        Xls_Excel_DC_Summary_COD();
                    }

                    break;

                default:
                    break;
            }
        }

        private void Xls_Excel_MedicalDischargeRecord()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application excel;
                Workbook excelworkBook;
                Worksheet excelSheet;
                Range excelCellrange;
                Microsoft.Office.Interop.Excel.Borders border;

                string worksheetName = "Medical Discharge Record";

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select * From Xls_MedicalDischargeRecord Where UserID=" + UtilitySystem.Sys_UserID + " Order By DocDate, RegNo, PatientName", fillOptions.normal);
                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                excelworkBook = excel.Workbooks.Add(Type.Missing);
                excelSheet = (Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = worksheetName;

                excelSheet.Range["A1"].Value = "Medical Discharge Record";
                var fontrange = excelSheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                excelSheet.Range["A1:D1"].Merge();

                excelSheet.Range["A2"].Value = "Sr";
                excelSheet.Range["B2"].Value = "Name";
                excelSheet.Range["C2"].Value = "R/N";
                excelSheet.Range["D2"].Value = "Age";
                excelSheet.Range["E2"].Value = "Address";
                excelSheet.Range["F2"].Value = "Phone Number";
                excelSheet.Range["G2"].Value = "Room Number";
                excelSheet.Range["H2"].Value = "Speciality General Medical";
                excelSheet.Range["I2"].Value = "Speciality General Surgical";
                excelSheet.Range["J2"].Value = "Obstetric";
                excelSheet.Range["K2"].Value = "Paediatric";
                excelSheet.Range["L2"].Value = "Others";
                excelSheet.Range["M2"].Value = "Consultants";
                excelSheet.Range["N2"].Value = "DOA";
                excelSheet.Range["O2"].Value = "DOD/C";
                excelSheet.Range["P2"].Value = "D/C";
                excelSheet.Range["Q2"].Value = "D/R";
                excelSheet.Range["R2"].Value = "Transferred";
                excelSheet.Range["S2"].Value = "Recovered";
                excelSheet.Range["T2"].Value = "Improved";
                excelSheet.Range["U2"].Value = "Not Improved";
                excelSheet.Range["V2"].Value = "Died";
                excelSheet.Range["W2"].Value = "Principle Diagnosis";
                excelSheet.Range["X2"].Value = "Investigation Other";
                excelSheet.Range["Y2"].Value = "Investigation SSC";
                excelSheet.Range["Z2"].Value = "Imaging Other";
                excelSheet.Range["AA2"].Value = "Imaging SSC";
                excelSheet.Range["AB2"].Value = "Type of Operation";
                excelSheet.Range["AC2"].Value = "Date of Operation";
                excelSheet.Range["AD2"].Value = "Biopsy Result";
                excelSheet.Range["AE2"].Value = "Obstetrics and Gynecology";
                excelSheet.Range["AF2"].Value = "Neonate and Paediatric";
                excelSheet.Range["AG2"].Value = "Drugs 1";
                excelSheet.Range["AH2"].Value = "Drugs 2";
                excelSheet.Range["AI2"].Value = "Drugs 3";
                excelSheet.Range["AJ2"].Value = "Drugs 4";
                excelSheet.Range["AK2"].Value = "Drugs 5";
                excelSheet.Range["AL2"].Value = "Drugs 6";
                excelSheet.Range["AM2"].Value = "Drugs 7";
                excelSheet.Range["AN2"].Value = "Injection/Infusion 1";
                excelSheet.Range["AO2"].Value = "Injection/Infusion 2";
                excelSheet.Range["AP2"].Value = "Injection/Infusion 3";
                excelSheet.Range["AQ2"].Value = "Injection/Infusion 4";
                excelSheet.Range["AR2"].Value = "Injection/Infusion 5";
                excelSheet.Range["AS2"].Value = "Injection/Infusion 6";
                excelSheet.Range["AT2"].Value = "Blood transfusion 1";
                excelSheet.Range["AU2"].Value = "Blood transfusion 2";
                excelSheet.Range["AV2"].Value = "Blood transfusion 3";
                excelSheet.Range["AW2"].Value = "Case Summary";
                excelSheet.Range["AX2"].Value = "Discharge MO Name";
                excelSheet.Range["AY2"].Value = "Discharge Sama";
                excelSheet.Range["AZ2"].Value = "Expire Date";
                excelSheet.Range["BA2"].Value = "Expire Time";
                excelSheet.Range["BB2"].Value = "Cause of Death";
                excelSheet.Range["BC2"].Value = "Certified Doctor Name";
                excelSheet.Range["BD2"].Value = "Certified Doctor Sama";

                fontrange = excelSheet.Range["A2:BD2"];
                fontrange.Style.Font.Name = "Pyidaungsu";
                fontrange.Style.Font.Bold = true;
                //fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                int RowSr = 2, sr = 0;

                foreach (DataRow row in dtReport.Rows)
                {
                    sr++;
                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = sr;
                    excelSheet.Range["B" + RowSr].Value = row["PatientName"].ToString();
                    excelSheet.Range["C" + RowSr].Value = row["RN"].ToString();
                    excelSheet.Range["D" + RowSr].Value = row["Age"].ToString();
                    excelSheet.Range["E" + RowSr].Value = row["Address"].ToString();
                    excelSheet.Range["F" + RowSr].Value = row["PhNum"].ToString();
                    excelSheet.Range["G" + RowSr].Value = row["RoomNo"].ToString();
                    excelSheet.Range["H" + RowSr].Value = row["SpecGeneralMedicalText"].ToString();
                    excelSheet.Range["I" + RowSr].Value = row["SpecGeneralSurgicalText"].ToString();
                    excelSheet.Range["J" + RowSr].Value = row["SpecObstetricText"].ToString();
                    excelSheet.Range["K" + RowSr].Value = row["SpecPaediatricText"].ToString();
                    excelSheet.Range["L" + RowSr].Value = row["SpecOthersText"].ToString();

                    excelSheet.Range["M" + RowSr].Value = row["Consultant"].ToString();
                    excelSheet.Range["N" + RowSr].Value = row["DOA"].ToString();
                    excelSheet.Range["O" + RowSr].Value = row["DOD"].ToString();

                    excelSheet.Range["P" + RowSr].Value = row["TypeDCText"].ToString();
                    excelSheet.Range["Q" + RowSr].Value = row["TypeDRText"].ToString();
                    excelSheet.Range["R" + RowSr].Value = row["TypeTransferredText"].ToString();
                    excelSheet.Range["S" + RowSr].Value = row["DCRecoveredText"].ToString();
                    excelSheet.Range["T" + RowSr].Value = row["DCImprovedText"].ToString();
                    excelSheet.Range["U" + RowSr].Value = row["DCNotImprovedText"].ToString();
                    excelSheet.Range["V" + RowSr].Value = row["DCDiedText"].ToString();

                    excelSheet.Range["W" + RowSr].Value = row["PrincipleDiagnosis"].ToString();
                    
                    excelSheet.Range["X" + RowSr].Value = row["InvestOtherText"].ToString();
                    excelSheet.Range["Y" + RowSr].Value = row["InvestSSCText"].ToString();
                    excelSheet.Range["Z" + RowSr].Value = row["ImageOtherText"].ToString();
                    excelSheet.Range["AA" + RowSr].Value = row["ImageSSCText"].ToString();

                    excelSheet.Range["AB" + RowSr].Value = row["TypeOfOperationText"].ToString();
                    excelSheet.Range["AC" + RowSr].Value = row["DateOfOperation"].ToString();
                    excelSheet.Range["AD" + RowSr].Value = row["BiopsyResults"].ToString();
                    excelSheet.Range["AE" + RowSr].Value = row["ObstericsAndGynecology"].ToString();
                    excelSheet.Range["AF" + RowSr].Value = row["NeonateAndPaediatric"].ToString();
                    
                    excelSheet.Range["AG" + RowSr].Value = row["FirstDrug"].ToString();
                    excelSheet.Range["AH" + RowSr].Value = row["SecondDrug"].ToString();
                    excelSheet.Range["AI" + RowSr].Value = row["ThirdDrug"].ToString();
                    excelSheet.Range["AJ" + RowSr].Value = row["FourthDrug"].ToString();
                    excelSheet.Range["AK" + RowSr].Value = row["FifthDrug"].ToString();
                    excelSheet.Range["AL" + RowSr].Value = row["SixthDrug"].ToString();
                    excelSheet.Range["AM" + RowSr].Value = row["SeventhDrug"].ToString();

                    excelSheet.Range["AN" + RowSr].Value = row["FirstInjection"].ToString();
                    excelSheet.Range["AO" + RowSr].Value = row["SecondInjection"].ToString();
                    excelSheet.Range["AP" + RowSr].Value = row["ThirdInjection"].ToString();
                    excelSheet.Range["AQ" + RowSr].Value = row["FourthInjection"].ToString();
                    excelSheet.Range["AR" + RowSr].Value = row["FifthInjection"].ToString();
                    excelSheet.Range["AS" + RowSr].Value = row["SixthInjection"].ToString();
                    excelSheet.Range["AT" + RowSr].Value = row["FirstBloodTransfusion"].ToString();
                    excelSheet.Range["AU" + RowSr].Value = row["SecondBloodTransfusion"].ToString();
                    excelSheet.Range["AV" + RowSr].Value = row["ThirdBloodTransfusion"].ToString();
                    excelSheet.Range["AW" + RowSr].Value = row["CaseSummary"].ToString();
                    excelSheet.Range["AX" + RowSr].Value = row["DischargeMONameText"].ToString();
                    excelSheet.Range["AY" + RowSr].Value = row["Sama"].ToString();

                    excelSheet.Range["AZ" + RowSr].Value = row["ExpiredDate"].ToString();
                    excelSheet.Range["BA" + RowSr].Value = row["ExpiredTime"].ToString();
                    excelSheet.Range["BB" + RowSr].Value = row["CauseOfDeath"].ToString();
                    excelSheet.Range["BC" + RowSr].Value = row["CertifiedDoctorNameText"].ToString();
                    excelSheet.Range["BD" + RowSr].Value = row["CertifiedDoctorSama"].ToString();

                    // Entire row
                    excelSheet.Range["A" + RowSr + ":BD" + RowSr].Font.Name = "Pyidaungsu";

                    // Checkbox columns
                    excelSheet.Range["H" + RowSr + ":L" + RowSr].Font.Name = "Wingdings";
                    excelSheet.Range["P" + RowSr + ":V" + RowSr].Font.Name = "Wingdings";
                    excelSheet.Range["X" + RowSr + ":AA" + RowSr].Font.Name = "Wingdings";
                }

                excelworkBook.SaveAs(System.Windows.Forms.Application.StartupPath + @"\Medical_Discharge_Record.xlsx");
                //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
                //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
                //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

                if (File.Exists(System.Windows.Forms.Application.StartupPath + @"\Medical_Discharge_Record.xlsx"))
                {
                    //File.Open(Application.StartupPath + @"\Medical_Discharge_Record.xlsx", FileMode.Open);
                    System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath + @"\Medical_Discharge_Record.xlsx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Xls_Excel_DC_Summary()
        {
            Microsoft.Office.Interop.Excel.Application excel = null;
            Workbook workbook = null;
            Worksheet worksheet = null;

            string filePath = Path.Combine(System.Windows.Forms.Application.StartupPath, "DC_Summary.xlsx");

            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                excel.Visible = false;
                excel.DisplayAlerts = false;

                workbook = excel.Workbooks.Add(Type.Missing);
                worksheet = (Worksheet)workbook.ActiveSheet;

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select * From Xls_DC_Summary Where User_ID=" + UtilitySystem.Sys_UserID + " Order By Sr", fillOptions.normal);
                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                workbook = excel.Workbooks.Add(Type.Missing);
                worksheet = (Worksheet)workbook.ActiveSheet;
                worksheet.Name = "In patient DC Summary";

                worksheet.Range["A1"].Value = "In patient DC Summary";
                var fontrange = worksheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                worksheet.Range["A1:G1"].Merge();

                worksheet.Range["N1"].Value = "Print Date";
                worksheet.Range["O1"].Value = DateTime.Now.ToString("dd/MM/yy hh:mm tt");
                worksheet.Range["O1:Q1"].Merge();

                worksheet.Range["A2"].Value = "No";
                worksheet.Range["B2"].Value = "H2.05 Date of Admission";
                worksheet.Range["C2"].Value = "H2.06 Date of Discharge";
                worksheet.Range["D2"].Value = "H2.02 ADMISSION NUMBER";
                worksheet.Range["E2"].Value = "Patient Name";
                worksheet.Range["F2"].Value = "Address";
                worksheet.Range["G2"].Value = "H2.03 SEX";
                worksheet.Range["H2"].Value = "H2.04 Age (Years)";
                worksheet.Range["I2"].Value = "H2.07 Principal Diagnosis";
                worksheet.Range["J2"].Value = "H2.07 Principal Diagnosis (ICD-10 Coding)";
                worksheet.Range["K2"].Value = "H2.081 Co-morbidity1";
                worksheet.Range["L2"].Value = "H2.081 Co-morbidity1 (ICD-10 Coding)";
                worksheet.Range["M2"].Value = "H2.082 Co-morbidity2";
                worksheet.Range["N2"].Value = "H2.082 Co-morbidity2 (ICD-10 Coding)";
                worksheet.Range["O2"].Value = "H2.09 Operation Performed";
                worksheet.Range["P2"].Value = "H2.11 Discharge Status";
                worksheet.Range["Q2"].Value = "H2.10 Type of Discharge";

                Range headerRange = worksheet.Range["A2:Q2"];

                foreach (Range cell in headerRange.Cells)
                {
                    cell.Interior.Color = ColorTranslator.ToOle(ColorTranslator.FromHtml("#e8f6fa"));

                    cell.Borders.LineStyle = XlLineStyle.xlContinuous;
                    cell.Borders.Weight = XlBorderWeight.xlThin;

                    cell.Font.Bold = true;
                    cell.Font.Name = "Pyidaungsu";
                    cell.WrapText = true;

                    cell.HorizontalAlignment = XlHAlign.xlHAlignCenter;
                    cell.VerticalAlignment = XlVAlign.xlVAlignCenter;
                }

                int RowSr = 2, sr = 0;

                foreach (DataRow row in dtReport.Rows)
                {
                    sr++;
                    RowSr++;

                    worksheet.Range["A" + RowSr].Value = sr;
                    worksheet.Range["B" + RowSr].Value = row["Admission_Date"] != DBNull.Value ? Convert.ToDateTime(row["Admission_Date"]).ToString("dd/MM/yyyy") : "";
                    worksheet.Range["C" + RowSr].Value = row["Discharge_Date"] != DBNull.Value ? Convert.ToDateTime(row["Discharge_Date"]).ToString("dd/MM/yyyy") : "";
                    worksheet.Range["D" + RowSr].Value = row["Admission_No"].ToString();
                    worksheet.Range["E" + RowSr].Value = row["Patient_Name"].ToString();
                    worksheet.Range["F" + RowSr].Value = row["Address"].ToString();
                    worksheet.Range["G" + RowSr].Value = row["Sex_Name"].ToString();
                    worksheet.Range["H" + RowSr].Value = row["Age"].ToString();
                    worksheet.Range["I" + RowSr].Value = row["Principal_Diagnosis"].ToString();
                    worksheet.Range["J" + RowSr].Value = row["PCode"].ToString();
                    worksheet.Range["K" + RowSr].Value = row["C1_Diagnosis"].ToString();
                    worksheet.Range["L" + RowSr].Value = row["C1_Code"].ToString();
                    worksheet.Range["M" + RowSr].Value = row["C2_Diagnosis"].ToString();

                    worksheet.Range["N" + RowSr].Value = row["C2_Code"].ToString();
                    worksheet.Range["O" + RowSr].Value = row["Operation"].ToString();
                    worksheet.Range["P" + RowSr].Value = row["Discharge_Status"].ToString();

                    worksheet.Range["Q" + RowSr].Value = row["Discharge_Type"].ToString();

                    // Entire row
                    Range rowRange = worksheet.Range["A" + RowSr + ":Q" + RowSr];

                    rowRange.Borders.LineStyle = XlLineStyle.xlContinuous;
                    rowRange.Borders.Weight = XlBorderWeight.xlThin;

                }

                workbook.SaveAs(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                UtilitySystem.Msg_Title,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            finally
            {
                // Close workbook
                if (workbook != null)
                {
                    workbook.Close(false);
                    Marshal.ReleaseComObject(workbook);
                    workbook = null;
                }

                // Quit Excel
                if (excel != null)
                {
                    excel.Quit();
                    Marshal.ReleaseComObject(excel);
                    excel = null;
                }

                // Release worksheet
                if (worksheet != null)
                {
                    Marshal.ReleaseComObject(worksheet);
                    worksheet = null;
                }

                // Force cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            // Open the exported file
            if (File.Exists(filePath))
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
        }

        private void Xls_Excel_DC_Summary_COD()
        {
            Microsoft.Office.Interop.Excel.Application excel = null;
            Workbook workbook = null;
            Worksheet worksheet = null;

            string filePath = Path.Combine(System.Windows.Forms.Application.StartupPath, "DC_Summary_COD.xlsx");

            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                excel.Visible = false;
                excel.DisplayAlerts = false;

                workbook = excel.Workbooks.Add(Type.Missing);
                worksheet = (Worksheet)workbook.ActiveSheet;

                string worksheetName = "In patient DC Summary (COD)";

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select * From Xls_DC_Summary_COD Where User_ID=" + UtilitySystem.Sys_UserID + " Order By Sr", fillOptions.normal);
                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                workbook = excel.Workbooks.Add(Type.Missing);
                worksheet = (Worksheet)workbook.ActiveSheet;
                worksheet.Name = worksheetName;

                worksheet.Range["A1"].Value = "In patient DC Summary - Medical Certificate of Cause of Death";
                var fontrange = worksheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                worksheet.Range["A1:G1"].Merge();

                worksheet.Range["R1"].Value = "Print Date";
                worksheet.Range["S1"].Value = DateTime.Now.ToString("dd/MM/yy hh:mm tt");
                worksheet.Range["S1:U1"].Merge();

                worksheet.Range["A2"].Value = "No";
                worksheet.Range["B2"].Value = "H2.05 Date of Admission";
                worksheet.Range["C2"].Value = "H2.06 Date of Discharge";
                worksheet.Range["D2"].Value = "H2.02 ADMISSION NUMBER";
                worksheet.Range["E2"].Value = "Patient Name";
                worksheet.Range["F2"].Value = "Address";
                worksheet.Range["G2"].Value = "Disease or Condition directly leading to death *";
                worksheet.Range["H2"].Value = "COD I(a) ICD-10 coding *";
                worksheet.Range["I2"].Value = "COD I(a) Time Interval";
                worksheet.Range["J2"].Value = "COD I(b) Antecedent Cause";
                worksheet.Range["K2"].Value = "COD I(b) Antecedent Cause(coding)";
                worksheet.Range["L2"].Value = "COD I(b) Time Interval";
                worksheet.Range["M2"].Value = "COD I(c) Antecedent Cause";
                worksheet.Range["N2"].Value = "COD I(c) Antecedent Cause(coding)";
                worksheet.Range["O2"].Value = "COD I(c) Time Interval";
                worksheet.Range["P2"].Value = "COD I(d) Underlying Cause of Death";
                worksheet.Range["Q2"].Value = "COD I(d) Underlying Cause of Death(coding)";
                worksheet.Range["R2"].Value = "COD I(d) Time Interval";
                worksheet.Range["S2"].Value = "COD Part II Other Significant Conditions";
                worksheet.Range["T2"].Value = "COD Part II Other Significant Conditions(coding)";
                worksheet.Range["U2"].Value = "COD Part II Time Interval";

                Range headerRange = worksheet.Range["A2:U2"];

                foreach (Range cell in headerRange.Cells)
                {
                    cell.Interior.Color = ColorTranslator.ToOle(ColorTranslator.FromHtml("#e8f6fa"));

                    cell.Borders.LineStyle = XlLineStyle.xlContinuous;
                    cell.Borders.Weight = XlBorderWeight.xlThin;

                    cell.Font.Bold = true;
                    cell.Font.Name = "Pyidaungsu";
                    cell.WrapText = true;

                    cell.HorizontalAlignment = XlHAlign.xlHAlignCenter;
                    cell.VerticalAlignment = XlVAlign.xlVAlignCenter;
                }

                int RowSr = 2, sr = 0;

                foreach (DataRow row in dtReport.Rows)
                {
                    sr++;
                    RowSr++;

                    worksheet.Range["A" + RowSr].Value = sr;
                    worksheet.Range["B" + RowSr].Value = row["Admission_Date"] != DBNull.Value ? Convert.ToDateTime(row["Admission_Date"]).ToString("dd/MM/yyyy") : "";
                    worksheet.Range["C" + RowSr].Value = row["Discharge_Date"] != DBNull.Value ? Convert.ToDateTime(row["Discharge_Date"]).ToString("dd/MM/yyyy") : "";
                    worksheet.Range["D" + RowSr].Value = row["Admission_No"].ToString();
                    worksheet.Range["E" + RowSr].Value = row["Patient_Name"].ToString();
                    worksheet.Range["F" + RowSr].Value = row["Address"].ToString();
                    worksheet.Range["G" + RowSr].Value = row["Disease_To_Death"].ToString();
                    worksheet.Range["H" + RowSr].Value = row["COD1a_Code"].ToString();
                    worksheet.Range["I" + RowSr].Value = row["COD1a_Time"].ToString();
                    worksheet.Range["J" + RowSr].Value = row["COD1b_Diagnosis"].ToString();
                    worksheet.Range["K" + RowSr].Value = row["COD1b_Code"].ToString();
                    worksheet.Range["L" + RowSr].Value = row["COD1b_Time"].ToString();
                    worksheet.Range["M" + RowSr].Value = row["COD1c_Diagnosis"].ToString();

                    worksheet.Range["N" + RowSr].Value = row["COD1c_Code"].ToString();
                    worksheet.Range["O" + RowSr].Value = row["COD1c_Time"].ToString();
                    worksheet.Range["P" + RowSr].Value = row["COD1d_Diagnosis"].ToString();

                    worksheet.Range["Q" + RowSr].Value = row["COD1d_Code"].ToString();
                    worksheet.Range["R" + RowSr].Value = row["COD1d_Time"].ToString();

                    worksheet.Range["S" + RowSr].Value = row["COD2_Diagnosis"].ToString();
                    worksheet.Range["T" + RowSr].Value = row["COD2_Code"].ToString();
                    worksheet.Range["U" + RowSr].Value = row["COD2_Time"].ToString();

                    // Entire row
                    Range rowRange = worksheet.Range["A" + RowSr + ":U" + RowSr];

                    rowRange.Borders.LineStyle = XlLineStyle.xlContinuous;
                    rowRange.Borders.Weight = XlBorderWeight.xlThin;
                }

                workbook.SaveAs(System.Windows.Forms.Application.StartupPath + @"\DC_Summary_COD.xlsx");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                UtilitySystem.Msg_Title,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            finally
            {
                // Close workbook
                if (workbook != null)
                {
                    workbook.Close(false);
                    Marshal.ReleaseComObject(workbook);
                    workbook = null;
                }

                // Quit Excel
                if (excel != null)
                {
                    excel.Quit();
                    Marshal.ReleaseComObject(excel);
                    excel = null;
                }

                // Release worksheet
                if (worksheet != null)
                {
                    Marshal.ReleaseComObject(worksheet);
                    worksheet = null;
                }

                // Force cleanup
                GC.Collect();
                GC.WaitForPendingFinalizers();

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            // Open the exported file
            if (File.Exists(filePath))
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
        }

        private void cboStateDivision_SelectedValueChanged(object sender, EventArgs e)
        {
            if ((this.cboStateDivision.Text != "0") && (this.cboStateDivision.Text != "") && (this.cboStateDivision.Text != "System.Data.DataRowView"))
            {
                this.cboTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union All Select TownshipID, Name From Township Where StateDivisionID=" + this.cboStateDivision.SelectedValue.ToString() + " Order By Name", 0);
                this.cboTownship.ValueMember = "TownshipID";
                this.cboTownship.DisplayMember = "Name";
            }
            else
            {
                this.cboTownship.DataSource = UtilitySql.GetDataTable("Select 0 As TownshipID, '' As Name Union All Select TownshipID, Name From Township Order By Name", 0);
                this.cboTownship.ValueMember = "TownshipID";
                this.cboTownship.DisplayMember = "Name";
            }
        }

        private void txtICDCode_DoubleClick(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedText = "";
            Form frmPopup = new ICD_Code_Filter();
            frmPopup.ShowDialog();
            if (UtilitySystem.Sys_SelectedText != "")
            {
                this.txtICDCode.Text = UtilitySystem.Sys_SelectedText;
                //this.txtICDCode.Text = UtilitySystem.Sys_SelectedText + " - " + UtilitySql.fExecSql("Select Description From ICD_Code Where CodeNo='" + UtilitySystem.Sys_SelectedText + "'");
                UtilitySystem.Sys_SelectedText = "";
            }
        }

        private void lbBranch_DoubleClick(object sender, EventArgs e)
        {
            this.cboBranch.Text = "";
        }

        private void lbDepartment_DoubleClick(object sender, EventArgs e)
        {
            this.cboDepartment.Text = "";
        }

        private void lbDoctor_DoubleClick(object sender, EventArgs e)
        {
            this.cboDoctor.Text = "";
        }

        private void lbDischargeStatus_DoubleClick(object sender, EventArgs e)
        {
            this.cboDischargeStatus.Text = "";
        }

        private void lbICDCode_DoubleClick(object sender, EventArgs e)
        {
            this.txtICDCode.Text = "";
        }

        private void lbProcedure_DoubleClick(object sender, EventArgs e)
        {
            this.cboProcedure.Text = "";
        }

        private void lbState_DoubleClick(object sender, EventArgs e)
        {
            this.cboStateDivision.Text = "";
        }

        private void lbTownship_DoubleClick(object sender, EventArgs e)
        {
            this.cboTownship.Text = "";
        }

        private void lbRegNo_DoubleClick(object sender, EventArgs e)
        {
            this.txtRegNo.Text = "";
        }

        private void lbPhone_DoubleClick(object sender, EventArgs e)
        {
            this.txtPhone.Text = "";
        }

        private void lbName_DoubleClick(object sender, EventArgs e)
        {
            this.txtPatientName.Text = "";
        }

        private void lbFather_DoubleClick(object sender, EventArgs e)
        {
            this.txtFatherName.Text = "";
        }

        private void lbNRC_DoubleClick(object sender, EventArgs e)
        {
            this.txtNRC.Text = "";
        }

        private void lbGender_DoubleClick(object sender, EventArgs e)
        {
            this.cboGender.Text = "";
        }

        private void lbAge_DoubleClick(object sender, EventArgs e)
        {
            this.cboAge.Text = "";
        }
    }
}
