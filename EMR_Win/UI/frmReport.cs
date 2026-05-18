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

            UtilitySql.FillCombo(cboGolfClub, "ClubID", "ClubName", "Select 0 ClubID, '' ClubName Union Select ClubID, ClubName From Golf_Club Order By ClubName");
            UtilitySql.FillCombo(cboTournament, "TID", "Title", "Select 0 TID, '' Title Union Select TID, Title From Tournament Order By Title");
            UtilitySql.FillCombo(cboRound, "RoundID", "RoundName", "Select 0 RoundID, '' RoundName Union Select RoundID, RoundName From RoundName Order By RoundName");

            dtReport = UtilitySql.GetDataTable("Select * From Report_Name Order By ReportName", fillOptions.normal);
            bsReport.DataSource = dtReport;
            dgvReport.DataSource = bsReport;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.cboGolfClub.SelectedIndex = -1;
            this.cboTournament.SelectedIndex = -1;
            this.cboRound.SelectedIndex = -1;
            this.txtPlayerName.Text = "";

            UtilitySql.FillCombo(cboGolfClub, "ClubID", "ClubName", "Select 0 ClubID, '' ClubName Union Select ClubID, ClubName From Golf_Club Order By ClubName");
            UtilitySql.FillCombo(cboTournament, "TID", "Title", "Select 0 TID, '' Title Union Select TID, Title From Tournament Order By Title");
            UtilitySql.FillCombo(cboRound, "RoundID", "RoundName", "Select 0 RoundID, '' RoundName Union Select RoundID, RoundName From RoundName Order By RoundName");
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

        private void cboGolfClub_SelectedValueChanged(object sender, EventArgs e)
        {
            //if (this.cboGolfClub.SelectedValue == DBNull.Value || (this.cboGolfClub.SelectedValue.GetType() == typeof(System.Data.DataRowView))) { return; }
            if ((this.cboGolfClub.Text == "") || (this.cboGolfClub.Text == "0") || (this.cboGolfClub.SelectedValue == DBNull.Value) || ((this.cboGolfClub.SelectedValue.GetType() == typeof(System.Data.DataRowView))))
            {
                UtilitySql.FillCombo(cboTournament, "TID", "Title", "Select 0 TID, '' Title Union Select TID, Title From Tournament Order By Title");
            }
            else
            {
                UtilitySql.FillCombo(cboTournament, "TID", "Title", "Select 0 TID, '' Title Union Select t.TID, t.Title From Tournament t Left Join Tournament_Round tr On t.TID=tr.TID Where tr.ClubID = " + this.cboGolfClub.SelectedValue.ToString() + " Order By Title");
            }
        }

        private void cboTournament_SelectedValueChanged(object sender, EventArgs e)
        {
            int vRound = 1;
            //if (this.cboTournament.SelectedValue == DBNull.Value || this.cboTournament.SelectedValue.ToString() == "0" || (this.cboTournament.SelectedValue.GetType() == typeof(System.Data.DataRowView))) { return; }
            if ((this.cboTournament.Text == "") || (this.cboTournament.Text == "0") || (this.cboTournament.SelectedValue == DBNull.Value || this.cboTournament.SelectedValue.ToString() == "0" || (this.cboTournament.SelectedValue.GetType() == typeof(System.Data.DataRowView))))
            {
                UtilitySql.FillCombo(cboRound, "RoundID", "RoundName", "Select 0 RoundID, '' RoundName Union Select RoundID, RoundName From RoundName Order By RoundName");
            }
            else
            {
                vRound = Convert.ToInt32(UtilitySql.fExecSql("Select IsNull(Total_Round, 1) From Tournament Where TID = " + this.cboTournament.SelectedValue.ToString()));
                UtilitySql.FillCombo(cboRound, "RoundID", "RoundName", "Select 0 RoundID, '' RoundName Union Select RoundID, RoundName From RoundName Where RoundID <= " + vRound + " Order By RoundName");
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
            string strFrom="", strTo = "", strClubID="-9", strTID="-9", strRoundID="-9", strPlayerName="";

            if ((this.dtpFrom.Value.ToString() != "") && (this.dtpFrom.Value.ToString() != ""))
            {
                vWhere += " And tr.TDate Between '" + this.dtpFrom.Value.ToString("dd-MMM-yyyy") + "' And '" + this.dtpTo.Value.ToString("dd-MMM-yyyy") + "'";
                strFrom = this.dtpFrom.Value.ToString("dd-MMM-yyyy");
                strTo = this.dtpTo.Value.ToString("dd-MMM-yyyy");
            }

            if (this.cboGolfClub.Text != "")
            {
                vWhere += " And tr.ClubID=" + this.cboGolfClub.SelectedValue.ToString();
                strClubID = this.cboGolfClub.SelectedValue.ToString();
            }

            if (this.cboTournament.Text != "")
            {
                vWhere += " And tr.TID=" + this.cboTournament.SelectedValue.ToString();
                strTID = this.cboTournament.SelectedValue.ToString();
            }

            if (this.cboRound.Text != "")
            {
                vWhere += " And tr.RoundID=" + this.cboRound.SelectedValue.ToString();
                strRoundID = this.cboRound.SelectedValue.ToString();
            }

            if (this.txtPlayerName.Text != "")
            {
                vWhere += " And tp.PlayerName Like N'%" + this.txtPlayerName.Text + "%'";
                strPlayerName = this.txtPlayerName.Text;
            }

            switch (this.txtID.Text)
            {
                case "1":
                    Tournament_Round_Strokes_Excel(vWhere);
                    break;

                case "2":
                    UtilitySql.AppendProcedure("Insert_Xls_Tournament_Summary", strFrom, strTo, strClubID, strTID, strRoundID, strPlayerName, UtilitySystem.Sys_UserID);
                    Tournament_Summary_Leader_Board_Excel();
                    break;

                default:
                    break;
            }
        }

        private void Tournament_Round_Strokes_Excel(string vWhere)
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

                int ClubID = 0, TID = 0, RoundID = 0;
                string ClubName = "", TournamentName = "";
                string CurGender = "", PrevGender = "";

                int H1, H2, H3, H4, H5, H6, H7, H8, H9, H10, H11, H12, H13, H14, H15, H16, H17, H18, PlusMinus, HCap, TPar, TBirdie, TEagle, TBogey;
                int H1Par, H2Par, H3Par, H4Par, H5Par, H6Par, H7Par, H8Par, H9Par, H10Par, H11Par, H12Par, H13Par, H14Par, H15Par, H16Par, H17Par, H18Par;

                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                excelworkBook = excel.Workbooks.Add(Type.Missing);
                excelSheet = (Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = worksheetName;

                excelSheet.Range["A1"].Value = "Tournament Round Storkes";
                var fontrange = excelSheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                excelSheet.Range["A1:D1"].Merge();

                int RowSr = 1, sr = 0;

                foreach (DataRow drReport in dtReport.Rows)
                {
                    sr = 0;

                    ClubID = Convert.ToInt32(drReport["ClubID"]);
                    TID = Convert.ToInt32(drReport["TID"]);
                    RoundID = Convert.ToInt32(drReport["RoundID"]);

                    ClubName = UtilitySql.fExecSql("Select ClubName From Golf_Club Where ClubID=" + ClubID);
                    TournamentName = UtilitySql.fExecSql("Select Title From Tournament Where TID=" + TID);

                    RowSr++; RowSr++;

                    excelSheet.Range["A" + RowSr].Value = ClubName;
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();
                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = TournamentName;
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();

                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = UtilitySql.fExecSql("Select RoundName From RoundName Where RoundID=" + RoundID);
                    excelSheet.Range["B" + RowSr].Value = UtilitySql.fExecSql("Select TDate From Tournament_Round Where TID=" + TID + " And RoundID=" + RoundID);
                    excelSheet.Range["B" + RowSr].NumberFormat = "dd/MM/yyyy";
                    excelSheet.Range["B" + RowSr + ":C" + RowSr].Merge();

                    H1Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=1 And ClubID=" + ClubID));
                    H2Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=2 And ClubID=" + ClubID));
                    H3Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=3 And ClubID=" + ClubID));
                    H4Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=4 And ClubID=" + ClubID));
                    H5Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=5 And ClubID=" + ClubID));
                    H6Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=6 And ClubID=" + ClubID));
                    H7Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=7 And ClubID=" + ClubID));
                    H8Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=8 And ClubID=" + ClubID));
                    H9Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=9 And ClubID=" + ClubID));
                    H10Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=10 And ClubID=" + ClubID));
                    H11Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=11 And ClubID=" + ClubID));
                    H12Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=12 And ClubID=" + ClubID));
                    H13Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=13 And ClubID=" + ClubID));
                    H14Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=14 And ClubID=" + ClubID));
                    H15Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=15 And ClubID=" + ClubID));
                    H16Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=16 And ClubID=" + ClubID));
                    H17Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=17 And ClubID=" + ClubID));
                    H18Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=18 And ClubID=" + ClubID));

                    CurGender = ""; PrevGender = "";

                    System.Data.DataTable table = UtilitySql.GetDataTable(" Select tp.PlayerName, g.Gender, ts.Hole1, ts.Hole2, ts.Hole3, ts.Hole4, ts.Hole5, ts.Hole6, ts.Hole7, ts.Hole8, ts.Hole9,  " +
                                                            " ts.Hole10, ts.Hole11, ts.Hole12, ts.Hole13, ts.Hole14, ts.Hole15, ts.Hole16, ts.Hole17, ts.Hole18, ts.TotalIn, ts.TotalOut, ts.Total, ts.HCap, ts.Net, ts.PlusMinus, ts.HCap, ts.Total_Par, ts.Total_Birdie, ts.Total_Bogey, ts.Total_Eagle " +
                                                            " From Tournament_Strokes ts Join Tournament_Player tp On ts.TID=tp.TID And ts.PlayerID=tp.PlayerID Left Join Gender g On tp.GenderID=g.GenderID " +
                                                            " Where ts.TID=" + TID + " And ts.RoundID= " + RoundID + " And isnull(ts.TotalIn,0) > 0 And isnull(ts.TotalOut,0) > 0" +
                                                            " And tp.PlayerID In (Select tp.PlayerID From Tournament_Round tr Join Tournament_Player tp On tr.TID=tp.TID " + vWhere + ")" +
                                                            " Order By ts.PlusMinus, ts.Tie_9, ts.Tie_6, ts.Tie_3, ts.Tie_1, tp.PlayerName", fillOptions.normal);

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

                            excelSheet.Range["A" + RowSr].Value = "Pos.";
                            excelSheet.Range["B" + RowSr].Value = "Player";
                            excelSheet.Range["C" + RowSr].Value = 1;
                            excelSheet.Range["D" + RowSr].Value = 2;
                            excelSheet.Range["E" + RowSr].Value = 3;
                            excelSheet.Range["F" + RowSr].Value = 4;
                            excelSheet.Range["G" + RowSr].Value = 5;
                            excelSheet.Range["H" + RowSr].Value = 6;
                            excelSheet.Range["I" + RowSr].Value = 7;
                            excelSheet.Range["J" + RowSr].Value = 8;
                            excelSheet.Range["K" + RowSr].Value = 9;
                            excelSheet.Range["L" + RowSr].Value = 10;
                            excelSheet.Range["M" + RowSr].Value = 11;
                            excelSheet.Range["N" + RowSr].Value = 12;
                            excelSheet.Range["O" + RowSr].Value = 13;
                            excelSheet.Range["P" + RowSr].Value = 14;
                            excelSheet.Range["Q" + RowSr].Value = 15;
                            excelSheet.Range["R" + RowSr].Value = 16;
                            excelSheet.Range["S" + RowSr].Value = 17;
                            excelSheet.Range["T" + RowSr].Value = 18;
                            excelSheet.Range["U" + RowSr].Value = "+/-";
                            excelSheet.Range["U" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;
                            excelSheet.Range["V" + RowSr].Value = "H'Cap";
                            excelSheet.Range["V" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;
                            excelSheet.Range["W" + RowSr].Value = "Par";
                            excelSheet.Range["W" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;
                            excelSheet.Range["X" + RowSr].Value = "Birdie";
                            excelSheet.Range["X" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;
                            excelSheet.Range["Y" + RowSr].Value = "Bogey";
                            excelSheet.Range["Y" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;
                            excelSheet.Range["Z" + RowSr].Value = "Eagle";
                            excelSheet.Range["Z" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Right;

                            fontrange = excelSheet.Range["A" + RowSr + ":Z" + RowSr];
                            fontrange.Style.Font.Name = "Pyidaungsu";
                            fontrange.Style.Font.Bold = true;

                            RowSr++;

                            excelSheet.Range["C" + RowSr].Value = H1Par;
                            excelSheet.Range["D" + RowSr].Value = H2Par;
                            excelSheet.Range["E" + RowSr].Value = H3Par;
                            excelSheet.Range["F" + RowSr].Value = H4Par;
                            excelSheet.Range["G" + RowSr].Value = H5Par;
                            excelSheet.Range["H" + RowSr].Value = H6Par;
                            excelSheet.Range["I" + RowSr].Value = H7Par;
                            excelSheet.Range["J" + RowSr].Value = H8Par;
                            excelSheet.Range["K" + RowSr].Value = H9Par;
                            excelSheet.Range["L" + RowSr].Value = H10Par;
                            excelSheet.Range["M" + RowSr].Value = H11Par;
                            excelSheet.Range["N" + RowSr].Value = H12Par;
                            excelSheet.Range["O" + RowSr].Value = H13Par;
                            excelSheet.Range["P" + RowSr].Value = H14Par;
                            excelSheet.Range["Q" + RowSr].Value = H15Par;
                            excelSheet.Range["R" + RowSr].Value = H16Par;
                            excelSheet.Range["S" + RowSr].Value = H17Par;
                            excelSheet.Range["T" + RowSr].Value = H18Par;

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
                        excelSheet.Range["B" + RowSr].Value = row["PlayerName"].ToString();

                        if (row["Hole1"] != DBNull.Value)
                        {
                            H1 = Convert.ToInt32(row["Hole1"].ToString());
                            excelSheet.Range["C" + RowSr].Value = H1;
                            fontrange = excelSheet.Range["C" + RowSr];
                            if ((H1 - H1Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H1 - H1Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole2"] != DBNull.Value)
                        {
                            H2 = Convert.ToInt32(row["Hole2"].ToString());
                            excelSheet.Range["D" + RowSr].Value = H2;
                            fontrange = excelSheet.Range["D" + RowSr];
                            if ((H2 - H2Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H2 - H2Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole3"] != DBNull.Value)
                        {
                            H3 = Convert.ToInt32(row["Hole3"].ToString());
                            excelSheet.Range["E" + RowSr].Value = H3;
                            fontrange = excelSheet.Range["E" + RowSr];
                            if ((H3 - H3Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H3 - H3Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole4"] != DBNull.Value)
                        {
                            H4 = Convert.ToInt32(row["Hole4"].ToString());
                            excelSheet.Range["F" + RowSr].Value = H4;
                            fontrange = excelSheet.Range["F" + RowSr];
                            if ((H4 - H4Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H4 - H4Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole5"] != DBNull.Value)
                        {
                            H5 = Convert.ToInt32(row["Hole5"].ToString());
                            excelSheet.Range["G" + RowSr].Value = H5;
                            fontrange = excelSheet.Range["G" + RowSr];
                            if ((H5 - H5Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H5 - H5Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole6"] != DBNull.Value)
                        {
                            H6 = Convert.ToInt32(row["Hole6"].ToString());
                            excelSheet.Range["H" + RowSr].Value = H6;
                            fontrange = excelSheet.Range["H" + RowSr];
                            if ((H6 - H6Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H6 - H6Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole7"] != DBNull.Value)
                        {
                            H7 = Convert.ToInt32(row["Hole7"].ToString());
                            excelSheet.Range["I" + RowSr].Value = H7;
                            fontrange = excelSheet.Range["I" + RowSr];
                            if ((H7 - H7Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H7 - H7Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole8"] != DBNull.Value)
                        {
                            H8 = Convert.ToInt32(row["Hole8"].ToString());
                            excelSheet.Range["J" + RowSr].Value = H8;
                            fontrange = excelSheet.Range["J" + RowSr];
                            if ((H8 - H8Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H8 - H8Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole9"] != DBNull.Value)
                        {
                            H9 = Convert.ToInt32(row["Hole9"].ToString());
                            excelSheet.Range["K" + RowSr].Value = H9;
                            fontrange = excelSheet.Range["K" + RowSr];
                            if ((H9 - H9Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H9 - H9Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole10"] != DBNull.Value)
                        {
                            H10 = Convert.ToInt32(row["Hole10"].ToString());
                            excelSheet.Range["L" + RowSr].Value = H10;
                            fontrange = excelSheet.Range["L" + RowSr];
                            if ((H10 - H10Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H10 - H10Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole11"] != DBNull.Value)
                        {
                            H11 = Convert.ToInt32(row["Hole11"].ToString());
                            excelSheet.Range["M" + RowSr].Value = H11;
                            fontrange = excelSheet.Range["M" + RowSr];
                            if ((H11 - H11Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H11 - H11Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole12"] != DBNull.Value)
                        {
                            H12 = Convert.ToInt32(row["Hole12"].ToString());
                            excelSheet.Range["N" + RowSr].Value = H12;
                            fontrange = excelSheet.Range["N" + RowSr];
                            if ((H12 - H12Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H12 - H12Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole13"] != DBNull.Value)
                        {
                            H13 = Convert.ToInt32(row["Hole13"].ToString());
                            excelSheet.Range["O" + RowSr].Value = H13;
                            fontrange = excelSheet.Range["O" + RowSr];
                            if ((H13 - H13Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H13 - H13Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole14"] != DBNull.Value)
                        {
                            H14 = Convert.ToInt32(row["Hole14"].ToString());
                            excelSheet.Range["P" + RowSr].Value = H14;
                            fontrange = excelSheet.Range["P" + RowSr];
                            if ((H14 - H14Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H14 - H14Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole15"] != DBNull.Value)
                        {
                            H15 = Convert.ToInt32(row["Hole15"].ToString());
                            excelSheet.Range["Q" + RowSr].Value = H15;
                            fontrange = excelSheet.Range["Q" + RowSr];
                            if ((H15 - H15Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H15 - H15Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole16"] != DBNull.Value)
                        {
                            H16 = Convert.ToInt32(row["Hole16"].ToString());
                            excelSheet.Range["R" + RowSr].Value = H16;
                            fontrange = excelSheet.Range["R" + RowSr];
                            if ((H16 - H16Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H16 - H16Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole17"] != DBNull.Value)
                        {
                            H17 = Convert.ToInt32(row["Hole17"].ToString());
                            excelSheet.Range["S" + RowSr].Value = H17;
                            fontrange = excelSheet.Range["S" + RowSr];
                            if ((H17 - H17Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H17 - H17Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["Hole18"] != DBNull.Value)
                        {
                            H18 = Convert.ToInt32(row["Hole18"].ToString());
                            excelSheet.Range["T" + RowSr].Value = H18;
                            fontrange = excelSheet.Range["T" + RowSr];
                            if ((H18 - H18Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H18 - H18Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        if (row["PlusMinus"] != DBNull.Value)
                        {
                            PlusMinus = Convert.ToInt32(Convert.ToDecimal(row["PlusMinus"].ToString()));
                            excelSheet.Range["U" + RowSr].Value = PlusMinus;
                            fontrange = excelSheet.Range["U" + RowSr];
                            if ((PlusMinus - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((PlusMinus - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        HCap = row["HCap"] != DBNull.Value ? Convert.ToInt32(row["HCap"].ToString()) : 0;
                        excelSheet.Range["V" + RowSr].Value = HCap;

                        TPar = row["Total_Par"] != DBNull.Value ? Convert.ToInt32(row["Total_Par"].ToString()) : 0;
                        excelSheet.Range["W" + RowSr].Value = TPar;

                        TBirdie = row["Total_Birdie"] != DBNull.Value ? Convert.ToInt32(row["Total_Birdie"].ToString()) : 0;
                        excelSheet.Range["X" + RowSr].Value = TBirdie;

                        TBogey = row["Total_Bogey"] != DBNull.Value ? Convert.ToInt32(row["Total_Bogey"].ToString()) : 0;
                        excelSheet.Range["Y" + RowSr].Value = TBogey;

                        TEagle = row["Total_Eagle"] != DBNull.Value ? Convert.ToInt32(row["Total_Eagle"].ToString()) : 0;
                        excelSheet.Range["Z" + RowSr].Value = TEagle;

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

        private void Tournament_Summary_Leader_Board_Excel()
        {
            try
            {
                Microsoft.Office.Interop.Excel.Application excel;
                Workbook excelworkBook;
                Worksheet excelSheet;
                Range excelCellrange;
                Microsoft.Office.Interop.Excel.Borders border;

                string worksheetName = "Tournament Leader Board";

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select Distinct ClubID, TID, RoundID From Xls_Tournament_Summary Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);

                int ClubID = 0, TID = 0, RoundID = 0;
                string ClubName = "", TournamentName = "";
                string CurGender = "", PrevGender = "";

                int H1, H2, H3, H4, H5, H6, H7, H8, H9, H10, H11, H12, H13, H14, H15, H16, H17, H18, R1, R2, R3, R4, Total;
                int H1Par, H2Par, H3Par, H4Par, H5Par, H6Par, H7Par, H8Par, H9Par, H10Par, H11Par, H12Par, H13Par, H14Par, H15Par, H16Par, H17Par, H18Par;

                excel = new Microsoft.Office.Interop.Excel.Application();

                excel.Visible = false;
                excel.DisplayAlerts = false;
                excelworkBook = excel.Workbooks.Add(Type.Missing);
                excelSheet = (Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = worksheetName;

                excelSheet.Range["A1"].Value = "Tournament Summary (Leader Board)";
                var fontrange = excelSheet.Range["A1"];
                fontrange.Cells.Font.Name = "Pyidaungsu";
                fontrange.Cells.Font.Bold = true;
                fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#054709");

                excelSheet.Range["A1:D1"].Merge();

                int RowSr = 1, sr = 0;

                foreach (DataRow drReport in dtReport.Rows)
                {
                    sr = 0;

                    ClubID = Convert.ToInt32(drReport["ClubID"]);
                    TID = Convert.ToInt32(drReport["TID"]);
                    RoundID = Convert.ToInt32(drReport["RoundID"]);

                    ClubName = UtilitySql.fExecSql("Select ClubName From Golf_Club Where ClubID=" + ClubID);
                    TournamentName = UtilitySql.fExecSql("Select Title From Tournament Where TID=" + TID);

                    RowSr++; RowSr++;

                    excelSheet.Range["A" + RowSr].Value = ClubName;
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();
                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = TournamentName;
                    excelSheet.Range["A" + RowSr + ":D" + RowSr].Merge();

                    fontrange = excelSheet.Range["A" + RowSr];
                    fontrange.Cells.Font.Name = "Pyidaungsu";
                    fontrange.Cells.Font.Bold = true;

                    RowSr++;

                    excelSheet.Range["A" + RowSr].Value = UtilitySql.fExecSql("Select RoundName From RoundName Where RoundID=" + RoundID);
                    excelSheet.Range["B" + RowSr].Value = UtilitySql.fExecSql("Select TDate From Tournament_Round Where TID=" + TID + " And RoundID=" + RoundID);
                    excelSheet.Range["B" + RowSr].NumberFormat = "dd/MM/yyyy";
                    excelSheet.Range["B" + RowSr + ":C" + RowSr].Merge();

                    H1Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=1 And ClubID=" + ClubID));
                    H2Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=2 And ClubID=" + ClubID));
                    H3Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=3 And ClubID=" + ClubID));
                    H4Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=4 And ClubID=" + ClubID));
                    H5Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=5 And ClubID=" + ClubID));
                    H6Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=6 And ClubID=" + ClubID));
                    H7Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=7 And ClubID=" + ClubID));
                    H8Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=8 And ClubID=" + ClubID));
                    H9Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=9 And ClubID=" + ClubID));
                    H10Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=10 And ClubID=" + ClubID));
                    H11Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=11 And ClubID=" + ClubID));
                    H12Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=12 And ClubID=" + ClubID));
                    H13Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=13 And ClubID=" + ClubID));
                    H14Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=14 And ClubID=" + ClubID));
                    H15Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=15 And ClubID=" + ClubID));
                    H16Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=16 And ClubID=" + ClubID));
                    H17Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=17 And ClubID=" + ClubID));
                    H18Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=18 And ClubID=" + ClubID));

                    CurGender = ""; PrevGender = "";

                    System.Data.DataTable table = UtilitySql.GetDataTable(" Select * From Xls_Tournament_Summary Where UserID=" + UtilitySystem.Sys_UserID + " And TID=" + TID + " And RoundID=" + RoundID +
                                                            " Order By GenderID, PlusMinus, Tie_9, Tie_6, Tie_3, Tie_1, PlayerName", fillOptions.normal);

                    foreach (DataRow row in table.Rows)
                    {
                        CurGender = row["GenderName"].ToString();
                        if (CurGender != PrevGender)
                        {
                            sr = 0;

                            RowSr++;

                            excelSheet.Range["A" + RowSr].Value = CurGender;
                            fontrange = excelSheet.Range["A" + RowSr];
                            fontrange.Cells.Font.Name = "Pyidaungsu";
                            fontrange.Cells.Font.Bold = true;

                            RowSr++;

                            fontrange = excelSheet.Range["A" + RowSr + ":Y" + RowSr];

                            border = fontrange.Borders;
                            border[XlBordersIndex.xlEdgeTop].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border.Color = Color.Aquamarine;
                            fontrange.Interior.Color = Color.Aquamarine;

                            excelSheet.Range["A" + RowSr].Value = "Pos.";
                            excelSheet.Range["B" + RowSr].Value = "Player";
                            excelSheet.Range["C" + RowSr].Value = 1;
                            excelSheet.Range["D" + RowSr].Value = 2;
                            excelSheet.Range["E" + RowSr].Value = 3;
                            excelSheet.Range["F" + RowSr].Value = 4;
                            excelSheet.Range["G" + RowSr].Value = 5;
                            excelSheet.Range["H" + RowSr].Value = 6;
                            excelSheet.Range["I" + RowSr].Value = 7;
                            excelSheet.Range["J" + RowSr].Value = 8;
                            excelSheet.Range["K" + RowSr].Value = 9;
                            excelSheet.Range["L" + RowSr].Value = 10;
                            excelSheet.Range["M" + RowSr].Value = 11;
                            excelSheet.Range["N" + RowSr].Value = 12;
                            excelSheet.Range["O" + RowSr].Value = 13;
                            excelSheet.Range["P" + RowSr].Value = 14;
                            excelSheet.Range["Q" + RowSr].Value = 15;
                            excelSheet.Range["R" + RowSr].Value = 16;
                            excelSheet.Range["S" + RowSr].Value = 17;
                            excelSheet.Range["T" + RowSr].Value = 18;

                            if (Convert.ToInt32(row["RoundID"]) == 1)
                            {
                                excelSheet.Range["U" + RowSr].Value = "Score";
                            }
                            else if (Convert.ToInt32(row["RoundID"]) == 2)
                            {
                                excelSheet.Range["U" + RowSr].Value = "R1";
                                excelSheet.Range["V" + RowSr].Value = "R2";
                                excelSheet.Range["W" + RowSr].Value = "Total";
                            }
                            else if (Convert.ToInt32(row["RoundID"]) == 3)
                            {
                                excelSheet.Range["U" + RowSr].Value = "R1";
                                excelSheet.Range["V" + RowSr].Value = "R2";
                                excelSheet.Range["W" + RowSr].Value = "R3";
                                excelSheet.Range["X" + RowSr].Value = "Total";
                            }
                            else if (Convert.ToInt32(row["RoundID"]) == 4)
                            {
                                excelSheet.Range["U" + RowSr].Value = "R1";
                                excelSheet.Range["V" + RowSr].Value = "R2";
                                excelSheet.Range["W" + RowSr].Value = "R3";
                                excelSheet.Range["X" + RowSr].Value = "R4";
                                excelSheet.Range["Y" + RowSr].Value = "Total";
                            }
                            else
                            {
                                excelSheet.Range["U" + RowSr].Value = "Total";
                            }

                            fontrange = excelSheet.Range["U" + RowSr + ":Y" + RowSr];
                            fontrange.Cells.HorizontalAlignment = HorizontalAlignment.Right;

                            fontrange = excelSheet.Range["A" + RowSr + ":Y" + RowSr];
                            fontrange.Cells.Font.Name = "Pyidaungsu";
                            fontrange.Cells.Font.Bold = true;

                            RowSr++;

                            excelSheet.Range["C" + RowSr].Value = H1Par;
                            excelSheet.Range["D" + RowSr].Value = H2Par;
                            excelSheet.Range["E" + RowSr].Value = H3Par;
                            excelSheet.Range["F" + RowSr].Value = H4Par;
                            excelSheet.Range["G" + RowSr].Value = H5Par;
                            excelSheet.Range["H" + RowSr].Value = H6Par;
                            excelSheet.Range["I" + RowSr].Value = H7Par;
                            excelSheet.Range["J" + RowSr].Value = H8Par;
                            excelSheet.Range["K" + RowSr].Value = H9Par;
                            excelSheet.Range["L" + RowSr].Value = H10Par;
                            excelSheet.Range["M" + RowSr].Value = H11Par;
                            excelSheet.Range["N" + RowSr].Value = H12Par;
                            excelSheet.Range["O" + RowSr].Value = H13Par;
                            excelSheet.Range["P" + RowSr].Value = H14Par;
                            excelSheet.Range["Q" + RowSr].Value = H15Par;
                            excelSheet.Range["R" + RowSr].Value = H16Par;
                            excelSheet.Range["S" + RowSr].Value = H17Par;
                            excelSheet.Range["T" + RowSr].Value = H18Par;

                            fontrange = excelSheet.Range["A" + RowSr + ":Y" + RowSr];
                            fontrange.Cells.Font.Name = "Pyidaungsu";
                            fontrange.Cells.Font.Bold = true;

                            border = fontrange.Borders;
                            border[XlBordersIndex.xlEdgeBottom].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border.Color = Color.Aquamarine;
                            fontrange.Interior.Color = Color.Aquamarine;

                            PrevGender = CurGender;
                        }

                        sr++;
                        RowSr++;

                        excelSheet.Range["A" + RowSr].Value = sr;
                        excelSheet.Range["B" + RowSr].Value = row["PlayerName"].ToString();

                        H1 = Convert.ToInt32(row["Hole1"].ToString());
                        excelSheet.Range["C" + RowSr].Value = H1;
                        fontrange = excelSheet.Range["C" + RowSr];
                        if ((H1 - H1Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H1 - H1Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H2 = Convert.ToInt32(row["Hole2"].ToString());
                        excelSheet.Range["D" + RowSr].Value = H2;
                        fontrange = excelSheet.Range["D" + RowSr];
                        if ((H2 - H2Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H2 - H2Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H3 = Convert.ToInt32(row["Hole3"].ToString());
                        excelSheet.Range["E" + RowSr].Value = H3;
                        fontrange = excelSheet.Range["E" + RowSr];
                        if ((H3 - H3Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H3 - H3Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H4 = Convert.ToInt32(row["Hole4"].ToString());
                        excelSheet.Range["F" + RowSr].Value = H4;
                        fontrange = excelSheet.Range["F" + RowSr];
                        if ((H4 - H4Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H4 - H4Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H5 = Convert.ToInt32(row["Hole5"].ToString());
                        excelSheet.Range["G" + RowSr].Value = H5;
                        fontrange = excelSheet.Range["G" + RowSr];
                        if ((H5 - H5Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H5 - H5Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H6 = Convert.ToInt32(row["Hole6"].ToString());
                        excelSheet.Range["H" + RowSr].Value = H6;
                        fontrange = excelSheet.Range["H" + RowSr];
                        if ((H6 - H6Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H6 - H6Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H7 = Convert.ToInt32(row["Hole7"].ToString());
                        excelSheet.Range["I" + RowSr].Value = H7;
                        fontrange = excelSheet.Range["I" + RowSr];
                        if ((H7 - H7Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H7 - H7Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H8 = Convert.ToInt32(row["Hole8"].ToString());
                        excelSheet.Range["J" + RowSr].Value = H8;
                        fontrange = excelSheet.Range["J" + RowSr];
                        if ((H8 - H8Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H8 - H8Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H9 = Convert.ToInt32(row["Hole9"].ToString());
                        excelSheet.Range["K" + RowSr].Value = H9;
                        fontrange = excelSheet.Range["K" + RowSr];
                        if ((H9 - H9Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H9 - H9Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H10 = Convert.ToInt32(row["Hole10"].ToString());
                        excelSheet.Range["L" + RowSr].Value = H10;
                        fontrange = excelSheet.Range["L" + RowSr];
                        if ((H10 - H10Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H10 - H10Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H11 = Convert.ToInt32(row["Hole11"].ToString());
                        excelSheet.Range["M" + RowSr].Value = H11;
                        fontrange = excelSheet.Range["M" + RowSr];
                        if ((H11 - H11Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H11 - H11Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H12 = Convert.ToInt32(row["Hole12"].ToString());
                        excelSheet.Range["N" + RowSr].Value = H12;
                        fontrange = excelSheet.Range["N" + RowSr];
                        if ((H12 - H12Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H12 - H12Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H13 = Convert.ToInt32(row["Hole13"].ToString());
                        excelSheet.Range["O" + RowSr].Value = H13;
                        fontrange = excelSheet.Range["O" + RowSr];
                        if ((H13 - H13Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H13 - H13Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H14 = Convert.ToInt32(row["Hole14"].ToString());
                        excelSheet.Range["P" + RowSr].Value = H14;
                        fontrange = excelSheet.Range["P" + RowSr];
                        if ((H14 - H14Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H14 - H14Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H15 = Convert.ToInt32(row["Hole15"].ToString());
                        excelSheet.Range["Q" + RowSr].Value = H15;
                        fontrange = excelSheet.Range["Q" + RowSr];
                        if ((H15 - H15Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H15 - H15Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H16 = Convert.ToInt32(row["Hole16"].ToString());
                        excelSheet.Range["R" + RowSr].Value = H16;
                        fontrange = excelSheet.Range["R" + RowSr];
                        if ((H16 - H16Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H16 - H16Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H17 = Convert.ToInt32(row["Hole17"].ToString());
                        excelSheet.Range["S" + RowSr].Value = H17;
                        fontrange = excelSheet.Range["S" + RowSr];
                        if ((H17 - H17Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H17 - H17Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        H18 = Convert.ToInt32(row["Hole18"].ToString());
                        excelSheet.Range["T" + RowSr].Value = H18;
                        fontrange = excelSheet.Range["T" + RowSr];
                        if ((H18 - H18Par) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((H18 - H18Par) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                        if (Convert.ToInt32(row["RoundID"]) == 1)
                        {
                            R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
                            excelSheet.Range["U" + RowSr].Value = R1;
                            fontrange = excelSheet.Range["U" + RowSr];
                            if ((R1 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R1 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            fontrange = excelSheet.Range["U" + RowSr];
                            fontrange.Cells.Interior.Color = ColorTranslator.FromHtml("#e8f6fa");
                        }
                        else if (Convert.ToInt32(row["RoundID"]) == 2)
                        {
                            R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
                            excelSheet.Range["U" + RowSr].Value = R1;
                            fontrange = excelSheet.Range["U" + RowSr];
                            if ((R1 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R1 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            R2 = row["R2"] != DBNull.Value ? Convert.ToInt32(row["R2"].ToString()) : 0;
                            excelSheet.Range["V" + RowSr].Value = R2;
                            fontrange = excelSheet.Range["V" + RowSr];
                            if ((R2 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R2 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
                            excelSheet.Range["W" + RowSr].Value = Total;
                            fontrange = excelSheet.Range["W" + RowSr];
                            if ((Total - (72 * 2)) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((Total - (72 * 2)) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            fontrange = excelSheet.Range["W" + RowSr];
                            fontrange.Cells.Interior.Color = ColorTranslator.FromHtml("#e8f6fa");

                        }
                        else if (Convert.ToInt32(row["RoundID"]) == 3)
                        {
                            R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
                            excelSheet.Range["U" + RowSr].Value = R1;
                            fontrange = excelSheet.Range["U" + RowSr];
                            if ((R1 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R1 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            R2 = row["R2"] != DBNull.Value ? Convert.ToInt32(row["R2"].ToString()) : 0;
                            excelSheet.Range["V" + RowSr].Value = R2;
                            fontrange = excelSheet.Range["V" + RowSr];
                            if ((R2 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R2 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            R3 = row["R3"] != DBNull.Value ? Convert.ToInt32(row["R3"].ToString()) : 0;
                            excelSheet.Range["W" + RowSr].Value = R3;
                            fontrange = excelSheet.Range["W" + RowSr];
                            if ((R3 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R3 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
                            excelSheet.Range["X" + RowSr].Value = Total;
                            fontrange = excelSheet.Range["X" + RowSr];
                            if ((Total - (72 * 3)) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((Total - (72 * 3)) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            fontrange = excelSheet.Range["X" + RowSr];
                            fontrange.Cells.Interior.Color = ColorTranslator.FromHtml("#e8f6fa");
                        }
                        else if (Convert.ToInt32(row["RoundID"]) == 4)
                        {
                            R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
                            excelSheet.Range["U" + RowSr].Value = R1;
                            fontrange = excelSheet.Range["U" + RowSr];
                            if ((R1 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R1 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            R2 = row["R2"] != DBNull.Value ? Convert.ToInt32(row["R2"].ToString()) : 0;
                            excelSheet.Range["V" + RowSr].Value = R2;
                            fontrange = excelSheet.Range["V" + RowSr];
                            if ((R2 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R2 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            R3 = row["R3"] != DBNull.Value ? Convert.ToInt32(row["R3"].ToString()) : 0;
                            excelSheet.Range["W" + RowSr].Value = R3;
                            fontrange = excelSheet.Range["W" + RowSr];
                            if ((R3 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R3 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            R4 = row["R4"] != DBNull.Value ? Convert.ToInt32(row["R4"].ToString()) : 0;
                            excelSheet.Range["X" + RowSr].Value = R4;
                            fontrange = excelSheet.Range["X" + RowSr];
                            if ((R4 - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((R4 - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
                            excelSheet.Range["Y" + RowSr].Value = Total;
                            fontrange = excelSheet.Range["Y" + RowSr];
                            if ((Total - (72 * 4)) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((Total - (72 * 4)) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            fontrange = excelSheet.Range["Y" + RowSr];
                            fontrange.Cells.Interior.Color = ColorTranslator.FromHtml("#e8f6fa");
                        }
                        else
                        {
                            Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
                            excelSheet.Range["U" + RowSr].Value = Total;
                            fontrange = excelSheet.Range["U" + RowSr];
                            if ((Total - (72 * RoundID)) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((Total - (72 * RoundID)) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }

                            fontrange = excelSheet.Range["U" + RowSr];
                            fontrange.Cells.Interior.Color = ColorTranslator.FromHtml("#e8f6fa");
                        }

                        fontrange = excelSheet.Range["U" + RowSr + ":Y" + RowSr];
                        fontrange.Cells.Font.Name = "Pyidaungsu";
                        fontrange.Cells.Font.Bold = true;
                    }
                }

                excelworkBook.SaveAs(System.Windows.Forms.Application.StartupPath + @"\Tournament_Summary_Leader_Board.xlsx");
                //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
                //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
                //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

                if (File.Exists(System.Windows.Forms.Application.StartupPath + @"\Tournament_Summary_Leader_Board.xlsx"))
                {
                    //File.Open(Application.StartupPath + @"\Tournament_Export.xlsx", FileMode.Open);
                    System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath + @"\Tournament_Summary_Leader_Board.xlsx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        //private void Tournament_Round_Strokes_Excel_Iron(string vWhere)
        //{
        //    try
        //    {
        //        WorkBook wb = WorkBook.Create(ExcelFileFormat.XLSX);
        //        WorkSheet ws = wb.DefaultWorkSheet;

        //        DataTable dtReport = UtilitySql.GetDataTable("Select Distinct tr.ClubID, tr.TID, tr.RoundID From Tournament_Round tr Join Tournament_Player tp On tr.TID=tp.TID " + vWhere, fillOptions.normal);

        //        int ClubID=0, TID = 0, RoundID = 0;
        //        string ClubName = "", TournamentName = "";
        //        string CurGender = "", PrevGender = "";

        //        int H1, H2, H3, H4, H5, H6, H7, H8, H9, H10, H11, H12, H13, H14, H15, H16, H17, H18, PlusMinus, HCap, TPar, TBirdie, TEagle, TBogey;
        //        int H1Par, H2Par, H3Par, H4Par, H5Par, H6Par, H7Par, H8Par, H9Par, H10Par, H11Par, H12Par, H13Par, H14Par, H15Par, H16Par, H17Par, H18Par;

        //        ws["A1"].Value = "Tournament Round Storkes";
        //        var fontrange = ws["A1"];
        //        fontrange.Style.Font.Name = "Pyidaungsu";
        //        fontrange.Style.Font.Bold = true;
        //        fontrange.Style.Font.Color = "#054709";

        //        ws.Merge("A1:D1");

        //        int RowSr = 1, sr = 0;

        //        foreach (DataRow drReport in dtReport.Rows)
        //        {
        //            sr = 0;

        //            ClubID = Convert.ToInt32(drReport["ClubID"]);
        //            TID = Convert.ToInt32(drReport["TID"]);
        //            RoundID = Convert.ToInt32(drReport["RoundID"]);

        //            ClubName = UtilitySql.fExecSql("Select ClubName From Golf_Club Where ClubID=" + ClubID);
        //            TournamentName = UtilitySql.fExecSql("Select Title From Tournament Where TID=" + TID);

        //            RowSr++; RowSr++;

        //            ws["A" + RowSr].Value = ClubName;
        //            ws.Merge("A" + RowSr + ":D" + RowSr);
        //            fontrange = ws["A" + RowSr];
        //            fontrange.Style.Font.Name = "Pyidaungsu";
        //            fontrange.Style.Font.Bold = true;

        //            RowSr++;

        //            ws["A" + RowSr].Value = TournamentName;
        //            ws.Merge("A" + RowSr + ":D" + RowSr);

        //            fontrange = ws["A" + RowSr];
        //            fontrange.Style.Font.Name = "Pyidaungsu";
        //            fontrange.Style.Font.Bold = true;

        //            RowSr++;

        //            ws["A" + RowSr].Value = UtilitySql.fExecSql("Select RoundName From RoundName Where RoundID=" + RoundID);
        //            ws["B" + RowSr].Value = UtilitySql.fExecSql("Select TDate From Tournament_Round Where TID=" + TID + " And RoundID=" + RoundID);
        //            ws["B" + RowSr].FormatString = BuiltinFormats.LongDate1;
        //            ws.Merge("B" + RowSr + ":C" + RowSr);

        //            H1Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=1 And ClubID=" + ClubID));
        //            H2Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=2 And ClubID=" + ClubID));
        //            H3Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=3 And ClubID=" + ClubID));
        //            H4Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=4 And ClubID=" + ClubID));
        //            H5Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=5 And ClubID=" + ClubID));
        //            H6Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=6 And ClubID=" + ClubID));
        //            H7Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=7 And ClubID=" + ClubID));
        //            H8Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=8 And ClubID=" + ClubID));
        //            H9Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=9 And ClubID=" + ClubID));
        //            H10Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=10 And ClubID=" + ClubID));
        //            H11Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=11 And ClubID=" + ClubID));
        //            H12Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=12 And ClubID=" + ClubID));
        //            H13Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=13 And ClubID=" + ClubID));
        //            H14Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=14 And ClubID=" + ClubID));
        //            H15Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=15 And ClubID=" + ClubID));
        //            H16Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=16 And ClubID=" + ClubID));
        //            H17Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=17 And ClubID=" + ClubID));
        //            H18Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=18 And ClubID=" + ClubID));

        //            CurGender = ""; PrevGender = "";

        //            DataTable table = UtilitySql.GetDataTable(" Select tp.PlayerName, g.Gender, ts.Hole1, ts.Hole2, ts.Hole3, ts.Hole4, ts.Hole5, ts.Hole6, ts.Hole7, ts.Hole8, ts.Hole9,  " +
        //                                                    " ts.Hole10, ts.Hole11, ts.Hole12, ts.Hole13, ts.Hole14, ts.Hole15, ts.Hole16, ts.Hole17, ts.Hole18, ts.TotalIn, ts.TotalOut, ts.Total, ts.HCap, ts.Net, ts.PlusMinus, ts.HCap, ts.Total_Par, ts.Total_Birdie, ts.Total_Bogey, ts.Total_Eagle " +
        //                                                    " From Tournament_Strokes ts Join Tournament_Player tp On ts.TID=tp.TID And ts.PlayerID=tp.PlayerID Left Join Gender g On tp.GenderID=g.GenderID " +
        //                                                    " Where ts.TID=" + TID + " And ts.RoundID= " + RoundID + " And isnull(ts.TotalIn,0) > 0 And isnull(ts.TotalOut,0) > 0" +
        //                                                    " And tp.PlayerID In (Select tp.PlayerID From Tournament_Round tr Join Tournament_Player tp On tr.TID=tp.TID " + vWhere + ")" +
        //                                                    " Order By ts.PlusMinus, ts.Tie_9, ts.Tie_6, ts.Tie_3, ts.Tie_1, tp.PlayerName", fillOptions.normal);

        //            foreach (DataRow row in table.Rows)
        //            {
        //                CurGender = row["Gender"].ToString();
        //                if (CurGender != PrevGender)
        //                {
        //                    sr = 0;

        //                    RowSr++;

        //                    ws["A" + RowSr].Value = CurGender;
        //                    fontrange = ws["A" + RowSr];
        //                    fontrange.Style.Font.Name = "Pyidaungsu";
        //                    fontrange.Style.Font.Bold = true;

        //                    RowSr++;

        //                    fontrange = ws["A" + RowSr + ":Z" + RowSr];
        //                    fontrange.Style.TopBorder.Type = BorderType.Thin;
        //                    fontrange.Style.TopBorder.SetColor(Color.Aquamarine);
        //                    fontrange.Style.SetBackgroundColor(Color.Aquamarine);

        //                    ws["A" + RowSr].Value = "Pos.";
        //                    ws["B" + RowSr].Value = "Player";
        //                    ws["C" + RowSr].Value = 1;
        //                    ws["D" + RowSr].Value = 2;
        //                    ws["E" + RowSr].Value = 3;
        //                    ws["F" + RowSr].Value = 4;
        //                    ws["G" + RowSr].Value = 5;
        //                    ws["H" + RowSr].Value = 6;
        //                    ws["I" + RowSr].Value = 7;
        //                    ws["J" + RowSr].Value = 8;
        //                    ws["K" + RowSr].Value = 9;
        //                    ws["L" + RowSr].Value = 10;
        //                    ws["M" + RowSr].Value = 11;
        //                    ws["N" + RowSr].Value = 12;
        //                    ws["O" + RowSr].Value = 13;
        //                    ws["P" + RowSr].Value = 14;
        //                    ws["Q" + RowSr].Value = 15;
        //                    ws["R" + RowSr].Value = 16;
        //                    ws["S" + RowSr].Value = 17;
        //                    ws["T" + RowSr].Value = 18;
        //                    ws["U" + RowSr].Value = "+/-";
        //                    ws["U" + RowSr].Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;
        //                    ws["V" + RowSr].Value = "H'Cap";
        //                    ws["V" + RowSr].Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;
        //                    ws["W" + RowSr].Value = "Par";
        //                    ws["W" + RowSr].Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;
        //                    ws["X" + RowSr].Value = "Birdie";
        //                    ws["X" + RowSr].Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;
        //                    ws["Y" + RowSr].Value = "Bogey";
        //                    ws["Y" + RowSr].Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;
        //                    ws["Z" + RowSr].Value = "Eagle";
        //                    ws["Z" + RowSr].Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;

        //                    fontrange = ws["A" + RowSr + ":Z" + RowSr];
        //                    fontrange.Style.Font.Name = "Pyidaungsu";
        //                    fontrange.Style.Font.Bold = true;

        //                    RowSr++;

        //                    ws["C" + RowSr].Value = H1Par;
        //                    ws["D" + RowSr].Value = H2Par;
        //                    ws["E" + RowSr].Value = H3Par;
        //                    ws["F" + RowSr].Value = H4Par;
        //                    ws["G" + RowSr].Value = H5Par;
        //                    ws["H" + RowSr].Value = H6Par;
        //                    ws["I" + RowSr].Value = H7Par;
        //                    ws["J" + RowSr].Value = H8Par;
        //                    ws["K" + RowSr].Value = H9Par;
        //                    ws["L" + RowSr].Value = H10Par;
        //                    ws["M" + RowSr].Value = H11Par;
        //                    ws["N" + RowSr].Value = H12Par;
        //                    ws["O" + RowSr].Value = H13Par;
        //                    ws["P" + RowSr].Value = H14Par;
        //                    ws["Q" + RowSr].Value = H15Par;
        //                    ws["R" + RowSr].Value = H16Par;
        //                    ws["S" + RowSr].Value = H17Par;
        //                    ws["T" + RowSr].Value = H18Par;

        //                    fontrange = ws["A" + RowSr + ":Z" + RowSr];
        //                    fontrange.Style.Font.Name = "Pyidaungsu";
        //                    fontrange.Style.Font.Bold = true;

        //                    fontrange.Style.BottomBorder.Type = BorderType.Thin;
        //                    fontrange.Style.BottomBorder.SetColor(Color.Aquamarine);
        //                    fontrange.Style.SetBackgroundColor(Color.Aquamarine);

        //                    PrevGender = CurGender;
        //                }

        //                sr++;
        //                RowSr++;

        //                ws["A" + RowSr].Value = sr;
        //                ws["B" + RowSr].Value = row["PlayerName"].ToString();

        //                H1 = Convert.ToInt32(row["Hole1"].ToString());
        //                ws["C" + RowSr].Value = H1;
        //                fontrange = ws["C" + RowSr];
        //                if ((H1 - H1Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H1 - H1Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H2 = Convert.ToInt32(row["Hole2"].ToString());
        //                ws["D" + RowSr].Value = H2;
        //                fontrange = ws["D" + RowSr];
        //                if ((H2 - H2Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H2 - H2Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H3 = Convert.ToInt32(row["Hole3"].ToString());
        //                ws["E" + RowSr].Value = H3;
        //                fontrange = ws["E" + RowSr];
        //                if ((H3 - H3Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H3 - H3Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H4 = Convert.ToInt32(row["Hole4"].ToString());
        //                ws["F" + RowSr].Value = H4;
        //                fontrange = ws["F" + RowSr];
        //                if ((H4 - H4Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H4 - H4Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H5 = Convert.ToInt32(row["Hole5"].ToString());
        //                ws["G" + RowSr].Value = H5;
        //                fontrange = ws["G" + RowSr];
        //                if ((H5 - H5Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H5 - H5Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H6 = Convert.ToInt32(row["Hole6"].ToString());
        //                ws["H" + RowSr].Value = H6;
        //                fontrange = ws["H" + RowSr];
        //                if ((H6 - H6Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H6 - H6Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H7 = Convert.ToInt32(row["Hole7"].ToString());
        //                ws["I" + RowSr].Value = H7;
        //                fontrange = ws["I" + RowSr];
        //                if ((H7 - H7Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H7 - H7Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H8 = Convert.ToInt32(row["Hole8"].ToString());
        //                ws["J" + RowSr].Value = H8;
        //                fontrange = ws["J" + RowSr];
        //                if ((H8 - H8Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H8 - H8Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H9 = Convert.ToInt32(row["Hole9"].ToString());
        //                ws["K" + RowSr].Value = H9;
        //                fontrange = ws["K" + RowSr];
        //                if ((H9 - H9Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H9 - H9Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H10 = Convert.ToInt32(row["Hole10"].ToString());
        //                ws["L" + RowSr].Value = H10;
        //                fontrange = ws["L" + RowSr];
        //                if ((H10 - H10Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H10 - H10Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H11 = Convert.ToInt32(row["Hole11"].ToString());
        //                ws["M" + RowSr].Value = H11;
        //                fontrange = ws["M" + RowSr];
        //                if ((H11 - H11Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H11 - H11Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H12 = Convert.ToInt32(row["Hole12"].ToString());
        //                ws["N" + RowSr].Value = H12;
        //                fontrange = ws["N" + RowSr];
        //                if ((H12 - H12Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H12 - H12Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H13 = Convert.ToInt32(row["Hole13"].ToString());
        //                ws["O" + RowSr].Value = H13;
        //                fontrange = ws["O" + RowSr];
        //                if ((H13 - H13Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H13 - H13Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H14 = Convert.ToInt32(row["Hole14"].ToString());
        //                ws["P" + RowSr].Value = H14;
        //                fontrange = ws["P" + RowSr];
        //                if ((H14 - H14Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H14 - H14Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H15 = Convert.ToInt32(row["Hole15"].ToString());
        //                ws["Q" + RowSr].Value = H15;
        //                fontrange = ws["Q" + RowSr];
        //                if ((H15 - H15Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H15 - H15Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H16 = Convert.ToInt32(row["Hole16"].ToString());
        //                ws["R" + RowSr].Value = H16;
        //                fontrange = ws["R" + RowSr];
        //                if ((H16 - H16Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H16 - H16Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H17 = Convert.ToInt32(row["Hole17"].ToString());
        //                ws["S" + RowSr].Value = H17;
        //                fontrange = ws["S" + RowSr];
        //                if ((H17 - H17Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H17 - H17Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H18 = Convert.ToInt32(row["Hole18"].ToString());
        //                ws["T" + RowSr].Value = H18;
        //                fontrange = ws["T" + RowSr];
        //                if ((H18 - H18Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H18 - H18Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                PlusMinus = Convert.ToInt32(Convert.ToDecimal(row["PlusMinus"].ToString()));
        //                ws["U" + RowSr].Value = PlusMinus;
        //                fontrange = ws["U" + RowSr];
        //                if ((PlusMinus - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((PlusMinus - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                HCap = row["HCap"] != DBNull.Value ? Convert.ToInt32(row["HCap"].ToString()) : 0;
        //                ws["V" + RowSr].Value = HCap;

        //                TPar = row["Total_Par"] != DBNull.Value ? Convert.ToInt32(row["Total_Par"].ToString()) : 0;
        //                ws["W" + RowSr].Value = TPar;

        //                TBirdie = row["Total_Birdie"] != DBNull.Value ? Convert.ToInt32(row["Total_Birdie"].ToString()) : 0;
        //                ws["X" + RowSr].Value = TBirdie;

        //                TBogey = row["Total_Bogey"] != DBNull.Value ? Convert.ToInt32(row["Total_Bogey"].ToString()) : 0;
        //                ws["Y" + RowSr].Value = TBogey;

        //                TEagle = row["Total_Eagle"] != DBNull.Value ? Convert.ToInt32(row["Total_Eagle"].ToString()) : 0;
        //                ws["Z" + RowSr].Value = TEagle;

        //                fontrange = ws["U" + RowSr + ":Z" + RowSr];
        //                fontrange.Style.Font.Name = "Pyidaungsu";
        //                fontrange.Style.Font.Bold = true;
        //                fontrange.Style.BackgroundColor = "#e8f6fa";
        //            }
        //        }

        //        wb.SaveAs(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx");
        //        //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
        //        //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
        //        //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

        //        if (File.Exists(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx"))
        //        {
        //            //File.Open(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx", FileMode.Open);
        //            System.Diagnostics.Process.Start(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //    }
        //}

        //private void Tournament_Summary_Leader_Board_Excel_Iron()
        //{
        //    try
        //    {
        //        WorkBook wb = WorkBook.Create(ExcelFileFormat.XLSX);
        //        WorkSheet ws = wb.DefaultWorkSheet;

        //        DataTable dtReport = UtilitySql.GetDataTable("Select Distinct ClubID, TID, RoundID From Xls_Tournament_Summary Where UserID=" + UtilitySystem.Sys_UserID, fillOptions.normal);

        //        int ClubID = 0, TID = 0, RoundID = 0;
        //        string ClubName = "", TournamentName = "";
        //        string CurGender = "", PrevGender = "";

        //        int H1, H2, H3, H4, H5, H6, H7, H8, H9, H10, H11, H12, H13, H14, H15, H16, H17, H18, R1, R2, R3, R4, Total;
        //        int H1Par, H2Par, H3Par, H4Par, H5Par, H6Par, H7Par, H8Par, H9Par, H10Par, H11Par, H12Par, H13Par, H14Par, H15Par, H16Par, H17Par, H18Par;

        //        ws["A1"].Value = "Tournament Summary (Leader Board)";
        //        var fontrange = ws["A1"];
        //        fontrange.Style.Font.Name = "Pyidaungsu";
        //        fontrange.Style.Font.Bold = true;
        //        fontrange.Style.Font.Color = "#054709";

        //        ws.Merge("A1:D1");

        //        int RowSr = 1, sr = 0;

        //        foreach (DataRow drReport in dtReport.Rows)
        //        {
        //            sr = 0;

        //            ClubID = Convert.ToInt32(drReport["ClubID"]);
        //            TID = Convert.ToInt32(drReport["TID"]);
        //            RoundID = Convert.ToInt32(drReport["RoundID"]);

        //            ClubName = UtilitySql.fExecSql("Select ClubName From Golf_Club Where ClubID=" + ClubID);
        //            TournamentName = UtilitySql.fExecSql("Select Title From Tournament Where TID=" + TID);

        //            RowSr++; RowSr++;

        //            ws["A" + RowSr].Value = ClubName;
        //            ws.Merge("A" + RowSr + ":D" + RowSr);
        //            fontrange = ws["A" + RowSr];
        //            fontrange.Style.Font.Name = "Pyidaungsu";
        //            fontrange.Style.Font.Bold = true;

        //            RowSr++;

        //            ws["A" + RowSr].Value = TournamentName;
        //            ws.Merge("A" + RowSr + ":D" + RowSr);

        //            fontrange = ws["A" + RowSr];
        //            fontrange.Style.Font.Name = "Pyidaungsu";
        //            fontrange.Style.Font.Bold = true;

        //            RowSr++;

        //            ws["A" + RowSr].Value = UtilitySql.fExecSql("Select RoundName From RoundName Where RoundID=" + RoundID);
        //            ws["B" + RowSr].Value = UtilitySql.fExecSql("Select TDate From Tournament_Round Where TID=" + TID + " And RoundID=" + RoundID);
        //            ws["B" + RowSr].FormatString = BuiltinFormats.LongDate1;
        //            ws.Merge("B" + RowSr + ":C" + RowSr);

        //            H1Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=1 And ClubID=" + ClubID));
        //            H2Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=2 And ClubID=" + ClubID));
        //            H3Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=3 And ClubID=" + ClubID));
        //            H4Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=4 And ClubID=" + ClubID));
        //            H5Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=5 And ClubID=" + ClubID));
        //            H6Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=6 And ClubID=" + ClubID));
        //            H7Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=7 And ClubID=" + ClubID));
        //            H8Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=8 And ClubID=" + ClubID));
        //            H9Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=9 And ClubID=" + ClubID));
        //            H10Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=10 And ClubID=" + ClubID));
        //            H11Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=11 And ClubID=" + ClubID));
        //            H12Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=12 And ClubID=" + ClubID));
        //            H13Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=13 And ClubID=" + ClubID));
        //            H14Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=14 And ClubID=" + ClubID));
        //            H15Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=15 And ClubID=" + ClubID));
        //            H16Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=16 And ClubID=" + ClubID));
        //            H17Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=17 And ClubID=" + ClubID));
        //            H18Par = Convert.ToInt32(UtilitySql.fExecSql("Select isnull(Par,0) From Holes Where HoleNo=18 And ClubID=" + ClubID));

        //            CurGender = ""; PrevGender = "";

        //            DataTable table = UtilitySql.GetDataTable(" Select * From Xls_Tournament_Summary Where UserID=" + UtilitySystem.Sys_UserID + " And TID=" + TID + " And RoundID=" + RoundID + 
        //                                                    " Order By GenderID, PlusMinus, Tie_9, Tie_6, Tie_3, Tie_1, PlayerName", fillOptions.normal);

        //            foreach (DataRow row in table.Rows)
        //            {
        //                CurGender = row["GenderName"].ToString();
        //                if (CurGender != PrevGender)
        //                {
        //                    sr = 0;

        //                    RowSr++;

        //                    ws["A" + RowSr].Value = CurGender;
        //                    fontrange = ws["A" + RowSr];
        //                    fontrange.Style.Font.Name = "Pyidaungsu";
        //                    fontrange.Style.Font.Bold = true;

        //                    RowSr++;

        //                    fontrange = ws["A" + RowSr + ":Y" + RowSr];
        //                    fontrange.Style.TopBorder.Type = BorderType.Thin;
        //                    fontrange.Style.TopBorder.SetColor(Color.Aquamarine);
        //                    fontrange.Style.SetBackgroundColor(Color.Aquamarine);

        //                    ws["A" + RowSr].Value = "Pos.";
        //                    ws["B" + RowSr].Value = "Player";
        //                    ws["C" + RowSr].Value = 1;
        //                    ws["D" + RowSr].Value = 2;
        //                    ws["E" + RowSr].Value = 3;
        //                    ws["F" + RowSr].Value = 4;
        //                    ws["G" + RowSr].Value = 5;
        //                    ws["H" + RowSr].Value = 6;
        //                    ws["I" + RowSr].Value = 7;
        //                    ws["J" + RowSr].Value = 8;
        //                    ws["K" + RowSr].Value = 9;
        //                    ws["L" + RowSr].Value = 10;
        //                    ws["M" + RowSr].Value = 11;
        //                    ws["N" + RowSr].Value = 12;
        //                    ws["O" + RowSr].Value = 13;
        //                    ws["P" + RowSr].Value = 14;
        //                    ws["Q" + RowSr].Value = 15;
        //                    ws["R" + RowSr].Value = 16;
        //                    ws["S" + RowSr].Value = 17;
        //                    ws["T" + RowSr].Value = 18;
                            
        //                    if (Convert.ToInt32(row["RoundID"]) == 1)
        //                    {
        //                        ws["U" + RowSr].Value = "Score";
        //                    }
        //                    else if (Convert.ToInt32(row["RoundID"]) == 2)
        //                    {
        //                        ws["U" + RowSr].Value = "R1";
        //                        ws["V" + RowSr].Value = "R2";
        //                        ws["W" + RowSr].Value = "Total";
        //                    }
        //                    else if (Convert.ToInt32(row["RoundID"]) == 3)
        //                    {
        //                        ws["U" + RowSr].Value = "R1";
        //                        ws["V" + RowSr].Value = "R2";
        //                        ws["W" + RowSr].Value = "R3";
        //                        ws["X" + RowSr].Value = "Total";
        //                    }
        //                    else if (Convert.ToInt32(row["RoundID"]) == 4)
        //                    {
        //                        ws["U" + RowSr].Value = "R1";
        //                        ws["V" + RowSr].Value = "R2";
        //                        ws["W" + RowSr].Value = "R3";
        //                        ws["X" + RowSr].Value = "R4";
        //                        ws["Y" + RowSr].Value = "Total";
        //                    }
        //                    else
        //                    {
        //                        ws["U" + RowSr].Value = "Total";
        //                    }

        //                    fontrange = ws["U" + RowSr + ":Y" + RowSr];
        //                    fontrange.Style.HorizontalAlignment = IronXL.Styles.HorizontalAlignment.Right;

        //                    fontrange = ws["A" + RowSr + ":Y" + RowSr];
        //                    fontrange.Style.Font.Name = "Pyidaungsu";
        //                    fontrange.Style.Font.Bold = true;

        //                    RowSr++;

        //                    ws["C" + RowSr].Value = H1Par;
        //                    ws["D" + RowSr].Value = H2Par;
        //                    ws["E" + RowSr].Value = H3Par;
        //                    ws["F" + RowSr].Value = H4Par;
        //                    ws["G" + RowSr].Value = H5Par;
        //                    ws["H" + RowSr].Value = H6Par;
        //                    ws["I" + RowSr].Value = H7Par;
        //                    ws["J" + RowSr].Value = H8Par;
        //                    ws["K" + RowSr].Value = H9Par;
        //                    ws["L" + RowSr].Value = H10Par;
        //                    ws["M" + RowSr].Value = H11Par;
        //                    ws["N" + RowSr].Value = H12Par;
        //                    ws["O" + RowSr].Value = H13Par;
        //                    ws["P" + RowSr].Value = H14Par;
        //                    ws["Q" + RowSr].Value = H15Par;
        //                    ws["R" + RowSr].Value = H16Par;
        //                    ws["S" + RowSr].Value = H17Par;
        //                    ws["T" + RowSr].Value = H18Par;

        //                    fontrange = ws["A" + RowSr + ":Y" + RowSr];
        //                    fontrange.Style.Font.Name = "Pyidaungsu";
        //                    fontrange.Style.Font.Bold = true;

        //                    fontrange.Style.BottomBorder.Type = BorderType.Thin;
        //                    fontrange.Style.BottomBorder.SetColor(Color.Aquamarine);
        //                    fontrange.Style.SetBackgroundColor(Color.Aquamarine);

        //                    PrevGender = CurGender;
        //                }

        //                sr++;
        //                RowSr++;

        //                ws["A" + RowSr].Value = sr;
        //                ws["B" + RowSr].Value = row["PlayerName"].ToString();

        //                H1 = Convert.ToInt32(row["Hole1"].ToString());
        //                ws["C" + RowSr].Value = H1;
        //                fontrange = ws["C" + RowSr];
        //                if ((H1 - H1Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H1 - H1Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H2 = Convert.ToInt32(row["Hole2"].ToString());
        //                ws["D" + RowSr].Value = H2;
        //                fontrange = ws["D" + RowSr];
        //                if ((H2 - H2Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H2 - H2Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H3 = Convert.ToInt32(row["Hole3"].ToString());
        //                ws["E" + RowSr].Value = H3;
        //                fontrange = ws["E" + RowSr];
        //                if ((H3 - H3Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H3 - H3Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H4 = Convert.ToInt32(row["Hole4"].ToString());
        //                ws["F" + RowSr].Value = H4;
        //                fontrange = ws["F" + RowSr];
        //                if ((H4 - H4Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H4 - H4Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H5 = Convert.ToInt32(row["Hole5"].ToString());
        //                ws["G" + RowSr].Value = H5;
        //                fontrange = ws["G" + RowSr];
        //                if ((H5 - H5Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H5 - H5Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H6 = Convert.ToInt32(row["Hole6"].ToString());
        //                ws["H" + RowSr].Value = H6;
        //                fontrange = ws["H" + RowSr];
        //                if ((H6 - H6Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H6 - H6Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H7 = Convert.ToInt32(row["Hole7"].ToString());
        //                ws["I" + RowSr].Value = H7;
        //                fontrange = ws["I" + RowSr];
        //                if ((H7 - H7Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H7 - H7Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H8 = Convert.ToInt32(row["Hole8"].ToString());
        //                ws["J" + RowSr].Value = H8;
        //                fontrange = ws["J" + RowSr];
        //                if ((H8 - H8Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H8 - H8Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H9 = Convert.ToInt32(row["Hole9"].ToString());
        //                ws["K" + RowSr].Value = H9;
        //                fontrange = ws["K" + RowSr];
        //                if ((H9 - H9Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H9 - H9Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H10 = Convert.ToInt32(row["Hole10"].ToString());
        //                ws["L" + RowSr].Value = H10;
        //                fontrange = ws["L" + RowSr];
        //                if ((H10 - H10Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H10 - H10Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H11 = Convert.ToInt32(row["Hole11"].ToString());
        //                ws["M" + RowSr].Value = H11;
        //                fontrange = ws["M" + RowSr];
        //                if ((H11 - H11Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H11 - H11Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H12 = Convert.ToInt32(row["Hole12"].ToString());
        //                ws["N" + RowSr].Value = H12;
        //                fontrange = ws["N" + RowSr];
        //                if ((H12 - H12Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H12 - H12Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H13 = Convert.ToInt32(row["Hole13"].ToString());
        //                ws["O" + RowSr].Value = H13;
        //                fontrange = ws["O" + RowSr];
        //                if ((H13 - H13Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H13 - H13Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H14 = Convert.ToInt32(row["Hole14"].ToString());
        //                ws["P" + RowSr].Value = H14;
        //                fontrange = ws["P" + RowSr];
        //                if ((H14 - H14Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H14 - H14Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H15 = Convert.ToInt32(row["Hole15"].ToString());
        //                ws["Q" + RowSr].Value = H15;
        //                fontrange = ws["Q" + RowSr];
        //                if ((H15 - H15Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H15 - H15Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H16 = Convert.ToInt32(row["Hole16"].ToString());
        //                ws["R" + RowSr].Value = H16;
        //                fontrange = ws["R" + RowSr];
        //                if ((H16 - H16Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H16 - H16Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H17 = Convert.ToInt32(row["Hole17"].ToString());
        //                ws["S" + RowSr].Value = H17;
        //                fontrange = ws["S" + RowSr];
        //                if ((H17 - H17Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H17 - H17Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                H18 = Convert.ToInt32(row["Hole18"].ToString());
        //                ws["T" + RowSr].Value = H18;
        //                fontrange = ws["T" + RowSr];
        //                if ((H18 - H18Par) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((H18 - H18Par) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                if (Convert.ToInt32(row["RoundID"]) == 1)
        //                {
        //                    R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
        //                    ws["U" + RowSr].Value = R1;
        //                    fontrange = ws["U" + RowSr];
        //                    if ((R1 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R1 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    fontrange = ws["U" + RowSr];
        //                    fontrange.Style.BackgroundColor = "#e8f6fa";
        //                }
        //                else if (Convert.ToInt32(row["RoundID"]) == 2)
        //                {
        //                    R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
        //                    ws["U" + RowSr].Value = R1;
        //                    fontrange = ws["U" + RowSr];
        //                    if ((R1 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R1 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    R2 = row["R2"] != DBNull.Value ? Convert.ToInt32(row["R2"].ToString()) : 0;
        //                    ws["V" + RowSr].Value = R2;
        //                    fontrange = ws["V" + RowSr];
        //                    if ((R2 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R2 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
        //                    ws["W" + RowSr].Value = Total;
        //                    fontrange = ws["W" + RowSr];
        //                    if ((Total - (72*2)) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((Total - (72*2)) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    fontrange = ws["W" + RowSr];
        //                    fontrange.Style.BackgroundColor = "#e8f6fa";

        //                }
        //                else if (Convert.ToInt32(row["RoundID"]) == 3)
        //                {
        //                    R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
        //                    ws["U" + RowSr].Value = R1;
        //                    fontrange = ws["U" + RowSr];
        //                    if ((R1 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R1 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    R2 = row["R2"] != DBNull.Value ? Convert.ToInt32(row["R2"].ToString()) : 0;
        //                    ws["V" + RowSr].Value = R2;
        //                    fontrange = ws["V" + RowSr];
        //                    if ((R2 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R2 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    R3 = row["R3"] != DBNull.Value ? Convert.ToInt32(row["R3"].ToString()) : 0;
        //                    ws["W" + RowSr].Value = R3;
        //                    fontrange = ws["W" + RowSr];
        //                    if ((R3 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R3 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
        //                    ws["X" + RowSr].Value = Total;
        //                    fontrange = ws["X" + RowSr];
        //                    if ((Total - (72 * 3)) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((Total - (72 * 3)) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    fontrange = ws["X" + RowSr];
        //                    fontrange.Style.BackgroundColor = "#e8f6fa";
        //                }
        //                else if (Convert.ToInt32(row["RoundID"]) == 4)
        //                {
        //                    R1 = row["R1"] != DBNull.Value ? Convert.ToInt32(row["R1"].ToString()) : 0;
        //                    ws["U" + RowSr].Value = R1;
        //                    fontrange = ws["U" + RowSr];
        //                    if ((R1 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R1 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    R2 = row["R2"] != DBNull.Value ? Convert.ToInt32(row["R2"].ToString()) : 0;
        //                    ws["V" + RowSr].Value = R2;
        //                    fontrange = ws["V" + RowSr];
        //                    if ((R2 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R2 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    R3 = row["R3"] != DBNull.Value ? Convert.ToInt32(row["R3"].ToString()) : 0;
        //                    ws["W" + RowSr].Value = R3;
        //                    fontrange = ws["W" + RowSr];
        //                    if ((R3 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R3 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    R4 = row["R4"] != DBNull.Value ? Convert.ToInt32(row["R4"].ToString()) : 0;
        //                    ws["X" + RowSr].Value = R4;
        //                    fontrange = ws["X" + RowSr];
        //                    if ((R4 - 72) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((R4 - 72) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
        //                    ws["Y" + RowSr].Value = Total;
        //                    fontrange = ws["Y" + RowSr];
        //                    if ((Total - (72 * 4)) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((Total - (72 * 4)) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    fontrange = ws["Y" + RowSr];
        //                    fontrange.Style.BackgroundColor = "#e8f6fa";
        //                }
        //                else
        //                {
        //                    Total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
        //                    ws["U" + RowSr].Value = Total;
        //                    fontrange = ws["U" + RowSr];
        //                    if ((Total - (72 * RoundID)) < 0) { fontrange.Style.Font.Color = "#0000FF"; } else if ((Total - (72 * RoundID)) > 0) { fontrange.Style.Font.Color = "#FF0000"; }

        //                    fontrange = ws["U" + RowSr];
        //                    fontrange.Style.BackgroundColor = "#e8f6fa";
        //                }

        //                fontrange = ws["U" + RowSr + ":Y" + RowSr];
        //                fontrange.Style.Font.Name = "Pyidaungsu";
        //                fontrange.Style.Font.Bold = true;
        //            }
        //        }

        //        wb.SaveAs(Application.StartupPath + @"\Tournament_Summary_Leader_Board.xlsx");
        //        //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
        //        //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
        //        //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

        //        if (File.Exists(Application.StartupPath + @"\Tournament_Summary_Leader_Board.xlsx"))
        //        {
        //            //File.Open(Application.StartupPath + @"\Tournament_Export.xlsx", FileMode.Open);
        //            System.Diagnostics.Process.Start(Application.StartupPath + @"\Tournament_Summary_Leader_Board.xlsx");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //    }
        //}

        private void dgvReport_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnExcel_Click(null, null);
        }

    }
}
