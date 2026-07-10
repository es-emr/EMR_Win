using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;

namespace EMR_Win
{
    public class UtilityExcel
    {
        //public void ExportSats(string dbpath)
        //{
        //    UtilityExcel obj = new UtilityExcel();
        //    System.Data.DataTable dt = UtilitySql.GetDataTable(dbpath,fillOptions.normal);
        //    string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\" + "Data" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
        //    obj.WriteDataTableToExcel(dt, "Stats", path, "Details");
        //    MessageBox.Show("Excel created/saved on the desktop.xlsx");
        //}

        public static bool WriteDataTableToExcel(System.Data.DataTable dataTable, string worksheetName, string saveAsLocation, string ReportType)
        {
            Microsoft.Office.Interop.Excel.Application excel;
            Workbook excelworkBook;
            Worksheet excelSheet;
            Range excelCellrange;
            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();


                excel.Visible = false;
                excel.DisplayAlerts = false;
                excelworkBook = excel.Workbooks.Add(Type.Missing);
                excelSheet = (Worksheet)excelworkBook.ActiveSheet;
                excelSheet.Name = worksheetName;




                //excelSheet.Cells[1, 2] = "Date : " + DateTime.Now.ToShortDateString();  
                int rowcount = 2;
                for (int Idx = 0; Idx < dataTable.Columns.Count; Idx++)
                {
                    excelSheet.Range["A1"].Offset[0, Idx].Value = dataTable.Columns[Idx].ColumnName;
                    //row header styles  
                    excelSheet.Range["A1"].Offset[0, Idx].Font.Size = 14;
                    excelSheet.Range["A1"].Offset[0, Idx].Font.Name = "Arial";
                    excelSheet.Range["A1"].Offset[0, Idx].Font.FontStyle = "Bold";
                    excelSheet.Range["A1"].Offset[0, Idx].Font.Color = System.Drawing.Color.White;
                    excelSheet.Range["A1"].Offset[0, Idx].Interior.Color = System.Drawing.Color.Gray;




                }
                for (int Idx = 0; Idx < dataTable.Rows.Count; Idx++)
                {
                    excelSheet.Range["A2"].Offset[Idx].Resize[1, dataTable.Columns.Count].Value =
                    dataTable.Rows[Idx].ItemArray;
                }


                excelSheet.Activate();
                excelSheet.Application.ActiveWindow.FreezePanes = true;
                Microsoft.Office.Interop.Excel.Range firstRow = (Microsoft.Office.Interop.Excel.Range)excelSheet.Rows[1];


                firstRow.AutoFilter(1,
                Type.Missing,
                Microsoft.Office.Interop.Excel.XlAutoFilterOperator.xlAnd,
                Type.Missing,
                true);


                excelSheet.Columns.AutoFit();


                excelworkBook.SaveAs(saveAsLocation);
                excelworkBook.Close();
                excel.Quit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                excelSheet = null;
                excelCellrange = null;
                excelworkBook = null;
            }


        }

        public static void Tournament_Round_Strokes_Excel(int TID, int RoundID)
        {
            try
            {
                if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Tournament_Round tr Join Tournament_Player tp On tr.TID=tp.TID " +
                                    " where isnull(tr.ClubID,0)=0 And tr.TID=" + TID + " And RoundID=" + RoundID)) > 0)
                {
                    MessageBox.Show("This tournament round has to fill golf club first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                Microsoft.Office.Interop.Excel.Application excel;
                Workbook excelworkBook;
                Worksheet excelSheet;
                Range excelCellrange;
                Microsoft.Office.Interop.Excel.Borders border;

                string worksheetName = "Tournament Round Storkes";

                System.Data.DataTable dtReport = UtilitySql.GetDataTable("Select Distinct tr.ClubID, tr.TID, tr.RoundID From Tournament_Round tr Join Tournament_Player tp On tr.TID=tp.TID " +
                                                            " where tr.TID=" + TID + " And RoundID=" + RoundID, fillOptions.normal);

                int ClubID = 0;
                string ClubName = "", TournamentName = "";
                string CurGender = "", PrevGender = "";

                int H1, H2, H3, H4, H5, H6, H7, H8, H9, H10, H11, H12, H13, H14, H15, H16, H17, H18, TIn, TOut, TTotal, TPar, TBirdie, TEagle, TBogey;
                int H1Par, H2Par, H3Par, H4Par, H5Par, H6Par, H7Par, H8Par, H9Par, H10Par, H11Par, H12Par, H13Par, H14Par, H15Par, H16Par, H17Par, H18Par;
                decimal PlusMinus, HCap;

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
                                                            " ts.Hole10, ts.Hole11, ts.Hole12, ts.Hole13, ts.Hole14, ts.Hole15, ts.Hole16, ts.Hole17, ts.Hole18, ts.TotalIn, ts.TotalOut, ts.Total, ts.HCap, ts.Net, ts.PlusMinus, ts.HCap, ts.Net, ts.PlusMinus, ts.HCap, ts.Total_Par, ts.Total_Birdie, ts.Total_Bogey, ts.Total_Eagle " +
                                                            " From Tournament_Strokes ts Join Tournament_Player tp On ts.TID=tp.TID And ts.PlayerID=tp.PlayerID Left Join Gender g On tp.GenderID=g.GenderID " +
                                                            " Where ts.TID=" + TID + " And ts.RoundID= " + RoundID + " And isnull(ts.TotalIn,0) > 0 And isnull(ts.TotalOut,0) > 0" +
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

                            fontrange = excelSheet.Range["A" + RowSr + ":AC" + RowSr];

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
                            excelSheet.Range["U" + RowSr].Value = "In";
                            excelSheet.Range["U" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["V" + RowSr].Value = "Out";
                            excelSheet.Range["V" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["W" + RowSr].Value = "Total";
                            excelSheet.Range["W" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["X" + RowSr].Value = "H'Cap";
                            excelSheet.Range["X" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["Y" + RowSr].Value = "+/-";
                            excelSheet.Range["Y" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;                            
                            excelSheet.Range["Z" + RowSr].Value = "Par";
                            excelSheet.Range["Z" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["AA" + RowSr].Value = "Birdie";
                            excelSheet.Range["AA" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["AB" + RowSr].Value = "Bogey";
                            excelSheet.Range["AB" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;
                            excelSheet.Range["AC" + RowSr].Value = "Eagle";
                            excelSheet.Range["AC" + RowSr].Cells.HorizontalAlignment = HorizontalAlignment.Center;

                            fontrange = excelSheet.Range["A" + RowSr + ":AC" + RowSr];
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

                            fontrange = excelSheet.Range["A" + RowSr + ":AC" + RowSr];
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

                        TIn = row["TotalIn"] != DBNull.Value ? Convert.ToInt32(row["TotalIn"].ToString()) : 0;
                        excelSheet.Range["U" + RowSr].Value = TIn;

                        TOut = row["TotalOut"] != DBNull.Value ? Convert.ToInt32(row["TotalOut"].ToString()) : 0;
                        excelSheet.Range["V" + RowSr].Value = TOut;

                        TTotal = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"].ToString()) : 0;
                        excelSheet.Range["W" + RowSr].Value = TTotal;

                        HCap = row["HCap"] != DBNull.Value ? Convert.ToInt32(row["HCap"]) : 0;
                        excelSheet.Range["X" + RowSr].Value = HCap;

                        if (row["PlusMinus"] != DBNull.Value)
                        {
                            PlusMinus = Convert.ToInt32(Convert.ToDecimal(row["PlusMinus"].ToString()));
                            excelSheet.Range["Y" + RowSr].Value = PlusMinus;
                            fontrange = excelSheet.Range["Y" + RowSr];
                            if ((PlusMinus - 72) < 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#0000FF"); } else if ((PlusMinus - 72) > 0) { fontrange.Cells.Font.Color = ColorTranslator.FromHtml("#FF0000"); }
                        }

                        TPar = row["Total_Par"] != DBNull.Value ? Convert.ToInt32(row["Total_Par"].ToString()) : 0;
                        excelSheet.Range["Z" + RowSr].Value = TPar;

                        TBirdie = row["Total_Birdie"] != DBNull.Value ? Convert.ToInt32(row["Total_Birdie"].ToString()) : 0;
                        excelSheet.Range["AA" + RowSr].Value = TBirdie;

                        TBogey = row["Total_Bogey"] != DBNull.Value ? Convert.ToInt32(row["Total_Bogey"].ToString()) : 0;
                        excelSheet.Range["AB" + RowSr].Value = TBogey;

                        TEagle = row["Total_Eagle"] != DBNull.Value ? Convert.ToInt32(row["Total_Eagle"].ToString()) : 0;
                        excelSheet.Range["AC" + RowSr].Value = TEagle;

                        fontrange = excelSheet.Range["U" + RowSr + ":AC" + RowSr];
                        fontrange.Cells.Font.Name = "Pyidaungsu";
                        fontrange.Cells.Font.Bold = true;
                        fontrange.Cells.Interior.Color = ColorTranslator.FromHtml("#e8f6fa");
                    }
                }

                FolderBrowserDialog fbd = new FolderBrowserDialog();
                string strDir = "";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    if ((fbd.SelectedPath != null) && (fbd.SelectedPath != ""))
                    {
                        strDir = fbd.SelectedPath;                        
                    }
                    else
                    {
                        strDir = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    }
                }

                //wb.SaveAsCsv("DataTable_to_Excel_IronXL.csv");
                //wb.SaveAsJson("DataTable_to_Excel_IronXL.json");
                //wb.SaveAsXml("DataTable_to_Excel_IronXL.xml");

                string strFilePath = strDir + @"\Tournament_Round_Strokes.xlsx";

                if (File.Exists(strFilePath))
                {
                    if (MessageBox.Show("File is already exist. Do you want to overwrite file?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2 ) == DialogResult.Yes)
                    {
                        File.Delete(strFilePath);
                    }
                }

                excelworkBook.SaveAs(strFilePath);

                if (File.Exists(strFilePath))
                {
                    //File.Open(Application.StartupPath + @"\Tournament_Round_Strokes.xlsx", FileMode.Open);
                    MessageBox.Show("Excel File Export to '" + strFilePath + "' complete.", UtilitySystem.Msg_Title);
                    System.Diagnostics.Process.Start(strFilePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

    }
}
