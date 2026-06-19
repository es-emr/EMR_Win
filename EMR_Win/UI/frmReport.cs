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

namespace EMR_Win
{
    public partial class frmReport : Form
    {
        frmMain _parent;

        BindingSource bsReport;
        System.Data.DataTable dtReport;

        public frmReport()
        {
            InitializeComponent();
        }

        public frmReport(frmMain parent)
        {
            InitializeComponent();
            _parent = parent;
        }

        private void frmReport_Load(object sender, EventArgs e)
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

            this.cboDate.SelectedValue = "-16";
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

            dtReport = UtilitySql.GetDataTable("Select * From Web_Report Order By Rpt_Module, RptSort_ID", fillOptions.normal);
            bsReport.DataSource = dtReport;
            dgvReport.DataSource = bsReport;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.cboBranch.Text = "";
            this.cboDepartment.Text = "";
            this.cboDoctor.Text = "";
            this.cboEndoscopist.Text = "";
            this.cboAssistant.Text = "";
            this.cboMO.Text = "";
            this.cboTechnician.Text = "";
            this.cboCategory.Text = "";
            this.cboProcedure.Text = "";
            this.cboAge.Text = "";
            this.cboGender.Text = "";
            this.txtRegNo.Text = "";
            this.txtPatientName.Text = "";
            this.txtPhone.Text = "";
            this.txtDiagnosis.Text = "";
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

        private void dgvReport_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvReport[0, e.RowIndex].Value.ToString() != "")
            {
                txtID.Text = dgvReport[0, e.RowIndex].Value.ToString();
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if ((this.txtID.Text=="") || (this.txtID.Text == "0"))
            {
                MessageBox.Show("You've to select report to export excel!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string vWhere = " Where 1=1 ";
            string strFrom = "", strTo = "", strBranchID = "-9", strDeptID = "-9", strDoctorID = "-9", strEndoscopistID = "-9", strAssistantID = "-9", strMO = "-9", strTechnician = "-9";
            string strCategoryID="-9", strProcedureID="-9", strAgeRangeID="-9", strGenderID="-9", strRegNo="", strPatientName="", strPhone="", strDiagnosis="",strConsultNo="",strUserID="",strDocNo="";

            if ((this.dtpFrom.Value.ToString() != "") && (this.dtpFrom.Value.ToString() != ""))
            {
                vWhere += " And pd.DocDate Between '" + this.dtpFrom.Value.ToString("dd-MMM-yyyy") + "' And '" + this.dtpTo.Value.ToString("dd-MMM-yyyy") + "'";
                strFrom = this.dtpFrom.Value.ToString("dd-MMM-yyyy");
                strTo = this.dtpTo.Value.ToString("dd-MMM-yyyy");
            }

            if (this.cboBranch.Text != "")
            {
                vWhere += " And pd.Branch_ID=" + this.cboBranch.SelectedValue.ToString();
                strBranchID = this.cboBranch.SelectedValue.ToString();
            }

            if (this.cboDepartment.Text != "")
            {
                vWhere += " And pd.Dept_ID=" + this.cboDepartment.SelectedValue.ToString();
                strDeptID = this.cboDepartment.SelectedValue.ToString();
            }

            if (this.cboDoctor.Text != "")
            {
                vWhere += " And pd.Doctor_ID=" + this.cboDoctor.SelectedValue.ToString();
                strDoctorID = this.cboDoctor.SelectedValue.ToString();
            }

            if (this.txtRegNo.Text != "")
            {
                vWhere += " And pd.RegNo='" + this.txtRegNo.Text + "'";
                strRegNo = this.txtRegNo.Text;
            }

            if (this.txtPatientName.Text != "")
            {
                vWhere += " And pd.Patient_Name Like N'%" + this.txtPatientName.Text + "%'";
                strPatientName = this.txtPatientName.Text;
            }

            if (this.txtPhone.Text != "")
            {
                vWhere += " And pd.Phone Like N'%" + this.txtPhone.Text + "%'";
                strPhone = this.txtPhone.Text;
            }

            if (this.txtDiagnosis.Text != "")
            {
                vWhere += " And pd.Diagnosis Like N'%" + this.txtDiagnosis.Text + "%'";
                strDiagnosis = this.txtDiagnosis.Text;
            }

            switch (this.txtID.Text)
            {
                case "1":
                    break;

                case "13":
                    UtilitySql.AppendProcedure("Insert_Xls_MedicalDischargeRecord", strFrom, strTo,strConsultNo,strDocNo,strUserID,UtilitySystem.Sys_UserID);
                    break;



                default:
                    break;
            }
        }

        private void Xls_Excel(string vWhere)
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application excel;
                Workbook excelworkBook;
                Worksheet excelSheet;
                Range excelCellrange;
                Microsoft.Office.Interop.Excel.Borders border;

                string worksheetName = "Tournament Round Storkes";

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select Distinct tr.ClubID, tr.TID, tr.RoundID From Tournament_Round tr Join Tournament_Player tp On tr.TID=tp.TID " + vWhere, fillOptions.normal);

                string CurGender = "", PrevGender = "";

                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                excelworkBook = excel.Workbooks.Add(Type.Missing);
                excelSheet = (Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = worksheetName;

                excelSheet.Range["A1"].Value = "Rpt Title";
                var fontrange = excelSheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                excelSheet.Range["A1:D1"].Merge();

                int RowSr = 1, sr = 0;

                foreach (DataRow drReport in dtReport.Rows)
                {
                    sr = 0;

                    RowSr++; RowSr++;

                    excelSheet.Range["A" + RowSr].Value = "";
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();
                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = "";
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();

                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = "";
                    excelSheet.Range["B" + RowSr].Value = "";
                    excelSheet.Range["B" + RowSr].NumberFormat = "dd/MM/yyyy";
                    excelSheet.Range["B" + RowSr + ":C" + RowSr].Merge();

                    CurGender = ""; PrevGender = "";

                    System.Data.DataTable table = UtilitySql.GetDataTable(" Select * From PD Where User_ID=" + UtilitySystem.Sys_UserID + " Order By Patient_Name", fillOptions.normal);

                    foreach (DataRow row in table.Rows)
                    {
                        CurGender = row["Gender"].ToString();
                        if (CurGender != PrevGender)
                        {
                            sr = 0;

                            RowSr++;

                            excelSheet.Range["A" + RowSr].Value = CurGender;
                            fontrange = excelSheet.Range["A" + RowSr];
                            fontrange.Cells.Font.Name = "Pyidaungsu";
                            fontrange.Cells.Font.Bold = true;

                            RowSr++;

                            fontrange = excelSheet.Range["A" + RowSr + ":Z" + RowSr];

                            border = fontrange.Borders;
                            border[XlBordersIndex.xlEdgeTop].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border.Color = Color.Aquamarine;
                            fontrange.Interior.Color = Color.Aquamarine;

                            excelSheet.Range["A" + RowSr].Value = "";
                            excelSheet.Range["B" + RowSr].Value = "";
                            excelSheet.Range["U" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;
                            
                            fontrange = excelSheet.Range["A" + RowSr + ":Z" + RowSr];
                            fontrange.Style.Font.Name = "Pyidaungsu";
                            fontrange.Style.Font.Bold = true;

                            RowSr++;

                            excelSheet.Range["C" + RowSr].Value = "";
                            
                            fontrange = excelSheet.Range["A" + RowSr + ":Z" + RowSr];
                            fontrange.Style.Font.Name = "Pyidaungsu";
                            fontrange.Style.Font.Bold = true;

                            border = fontrange.Borders;
                            border[XlBordersIndex.xlEdgeBottom].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border.Color = Color.Aquamarine;
                            fontrange.Interior.Color = Color.Aquamarine;

                            PrevGender = CurGender;
                        }

                        sr++;
                        RowSr++;

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Patient_Name"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu";
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");
                    }
                }

                excelworkBook.SaveAs(System.Windows.Forms.Application.StartupPath + @"\Tournament_Round_Strokes.xlsx");
                //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
                //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
                //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

                if (File.Exists(System.Windows.Forms.Application.StartupPath + @"\Tournament_Round_Strokes.xlsx"))
                {
                    //File.Open(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx", FileMode.Open);
                    System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath + @"\Tournament_Round_Strokes.xlsx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }



        private void Xls_Excel_MedicalDischargeRecord(string vWhere)
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application excel;
                Workbook excelworkBook;
                Worksheet excelSheet;
                Range excelCellrange;
                Microsoft.Office.Interop.Excel.Borders border;

                string worksheetName = "Medical Discharge Record";

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select DeptID,BranchID,DocID,DocTypeID,DocNo,PatientID,RoomNo,MachineNo ,WardID,WardName,Consultant" +
                                                                          ",DocDate,DocTime,RN,PatientName,Age,Address,PhNum,SpecGeneralMedicalText,SpecGeneralSurgicalText,SpecObstetricText" +
                                                                          ",SpecPaediatricText,SpecOthersText,Consultant,DOA,DOD,TypeDC,TypeDR,TypeTransferredText,DCRecoveredText " +
                                                                          ",DCImprovedText,DCNotImprovedText,DCDiedText,PrincipleDiagnosis,InvestOtherText,InvestSSCText,ImageOtherText,ImageSSCText,TypeOfOperationText" +
                                                                          ",DateOfOperation,BiopsyResults,ObstericsAndGynecology,NeonateAndPaediatric,FirstDrug,SecondDrug,ThirdDrug" +
                                                                          ",FourthDrug,FifthDrug,SixthDrug,SeventhDrug,FirstInjection,SecondInjection,ThirdInjection,FourthInjection,FifthInjection" +
                                                                          ",SixthInjection,FirstBloodTransfusion,SecondBloodTransfusion,ThirdBloodTransfusion,CaseSummary,DischargeMONameText,Sama" +
                                                                          ",ExpiredDate,ExpiredTime,CauseOfDeath,CertifiedDoctorNameText,CertifiedDoctorSama From Xls_MedicalDischargeRecord " + vWhere, fillOptions.normal);

                

                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                excelworkBook = excel.Workbooks.Add(Type.Missing);
                excelSheet = (Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = worksheetName;

                excelSheet.Range["A1"].Value = "Rpt Title";
                var fontrange = excelSheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                excelSheet.Range["A1:D1"].Merge();

                int RowSr = 1, sr = 0;

                foreach (DataRow drReport in dtReport.Rows)
                {
                    sr = 0;

                    RowSr++; RowSr++;

                    excelSheet.Range["A" + RowSr].Value = "";
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();
                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = "";
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();

                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = "";
                    excelSheet.Range["B" + RowSr].Value = "";
                    excelSheet.Range["B" + RowSr].NumberFormat = "dd/MM/yyyy";
                    excelSheet.Range["B" + RowSr + ":C" + RowSr].Merge();

                   

                    System.Data.DataTable table = UtilitySql.GetDataTable(" Select * From Xls_MedicalDischargeRecord Where User_ID=" + UtilitySystem.Sys_UserID + " Order By Patient_Name", fillOptions.normal);

                    foreach (DataRow row in table.Rows)
                    {
                       

                        sr++;
                        RowSr++;

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Patient_Name"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["RN"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Age"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Address"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["RoomNo"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["PhNum"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SpecGeneralMedicalText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SpecGeneralSurgicalText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");


                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SpecObstetricText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");


                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SpecPaediatricText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");


                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SpecOthersText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Consultant"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");


                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DOA"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DOD"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["TypeDCText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");


                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["TypeDRText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["TypeTransferredText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");


                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DCRecoveredText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DCImprovedText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DCNotImprovedText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DCDiedText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["PrincipleDiagnosis"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["InvestOtherText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["InvestSSCText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ImageOtherText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ImageSSCText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Wingdings"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["TypeOfOperationText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DateOfOperation"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["BiopsyResults"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ObstericsAndGynecology"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["NeonateAndPaediatric"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FirstDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SecondDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ThirdDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FourthDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FifthDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SixthDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SeventhDrug"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FirstInjection"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SecondInjection"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ThirdInjection"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FourthInjection"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FifthInjection"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SixthInjection"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["FirstBloodTransfusion"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["SecondBloodTransfusion"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ThirdBloodTransfusion"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["CaseSummary"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["DischargeMONameText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Sama"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ExpiredDate"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["ExpiredTime"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["CauseOfDeath"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["CertifiedDoctorNameText"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["CertifiedDoctorSama"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["Signature"].ToString();

                        fontrange = excelSheet.Range["U" + RowSr + ":Z" + RowSr];
                        fontrange.Style.Font.Name = "Pyidaungsu"; //Wingdings
                        fontrange.Style.Font.Bold = true;
                        fontrange.Style.BackgroundColor = ColorTranslator.FromHtml("#e8f6fa");










                    }
                }

                excelworkBook.SaveAs(System.Windows.Forms.Application.StartupPath + @"\Medical_Record_Discharge.xlsx");
                //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
                //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
                //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

                if (File.Exists(System.Windows.Forms.Application.StartupPath + @"\Medical_Record_Discharge.xlsx"))
                {
                    //File.Open(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx", FileMode.Open);
                    System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath + @"\Medical_Record_Discharge.xlsx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void dgvReport_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnExcel_Click(null, null);
        }

    }
}
