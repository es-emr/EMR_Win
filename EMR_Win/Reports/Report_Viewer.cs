using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace EMR_Win.Reports
{
    public partial class Report_Viewer : Form
    {
        BindingSource bsTmp;
        DataTable dtTmp;
        BindingSource bsDetTmp;
        DataTable dtDetTmp;
        //ReportDocument rpt = new ReportDocument();

        public Report_Viewer()
        {
            InitializeComponent();
        }
        
        public Report_Viewer(string rptName)
        {
            InitializeComponent();

            //string l_string = System.IO.Directory.GetCurrentDirectory();
            //l_string = Environment.CurrentDirectory; 
            string logoUrl = Application.StartupPath + @"\Images\Logos\SSC-Banner.png";

            switch (rptName)
            {
                case "Patient_List":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_Patient_List rptPatList = new EMR_Win.Reports.CR_Rpt_Patient_List();

                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_Patient_List Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;

                    rptPatList.SetDataSource(dtTmp);

                    rptPatList.SetParameterValue("Org_Name", UtilitySystem.Sys_Title);
                    rptPatList.SetParameterValue("Logo_Url", logoUrl);
                    rptPatList.SetParameterValue("Sys_ImagePath", UtilitySystem.Sys_ImagePath);

                    RptViewer.ReportSource = rptPatList;
                    RptViewer.Refresh();

                    break;

                case "Patient_Info_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_Patient_Info rptPat = new EMR_Win.Reports.CR_Rpt_Patient_Info();

                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_Registration Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;

                    rptPat.SetDataSource(dtTmp);

                    rptPat.SetParameterValue("Org_Name", UtilitySystem.Sys_Title);
                    rptPat.SetParameterValue("Logo_Url", logoUrl);
                    rptPat.SetParameterValue("Sys_ImagePath", UtilitySystem.Sys_ImagePath);

                    RptViewer.ReportSource = rptPat;
                    RptViewer.Refresh();

                    break;

                case "Visit_History":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_Visit_History rptVisitHis = new EMR_Win.Reports.CR_Rpt_Visit_History();

                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_Visit_History Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;

                    rptVisitHis.SetDataSource(dtTmp);

                    rptVisitHis.SetParameterValue("Org_Name", UtilitySystem.Sys_Title);
                    rptVisitHis.SetParameterValue("Logo_Url", logoUrl);
                    rptVisitHis.SetParameterValue("Sys_ImagePath", UtilitySystem.Sys_ImagePath);

                    RptViewer.ReportSource = rptVisitHis;
                    RptViewer.Refresh();

                    break;

                case "PD_Gastroscopy_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_Gastroscopy_Main rptEndo = new EMR_Win.Reports.CR_Rpt_Gastroscopy_Main();
                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_Gastroscopy Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsTmp.DataSource = dtTmp;

                    //Set_Logo();

                    rptEndo.SetDataSource(dtTmp);

                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable(" Select * From Rpt_PD_Multi_Photo_Gastroscopy Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsDetTmp.DataSource = dtDetTmp;

                    rptEndo.Subreports[0].SetDataSource(dtTmp);
                    rptEndo.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptEndo;
                    RptViewer.Refresh();

                    break;

                case "PD_Colonoscopy_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_Colonoscopy_Main rptColono = new EMR_Win.Reports.CR_Rpt_Colonoscopy_Main();
                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_Colonoscopy Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsTmp.DataSource = dtTmp;

                    //Set_Logo();

                    rptColono.SetDataSource(dtTmp);


                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable(" Select * From Rpt_PD_Multi_Photo_Colonoscopy Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsDetTmp.DataSource = dtDetTmp;

                    rptColono.Subreports[0].SetDataSource(dtTmp);
                    rptColono.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptColono;
                    RptViewer.Refresh();

                    break;

                case "PD_ERCP_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_ERCP_Main rptERCP = new EMR_Win.Reports.CR_Rpt_ERCP_Main();
                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_ERCP Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsTmp.DataSource = dtTmp;

                    //Set_Logo();

                    rptERCP.SetDataSource(dtTmp);

                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable(" Select * From Rpt_PD_Multi_Photo_ERCP Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsDetTmp.DataSource = dtDetTmp;

                    rptERCP.Subreports[0].SetDataSource(dtTmp);
                    rptERCP.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptERCP;
                    RptViewer.Refresh();

                    break;

                case "PD_DBE_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_DBE_Main rptDBE = new EMR_Win.Reports.CR_Rpt_DBE_Main();
                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_DBE Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsTmp.DataSource = dtTmp;

                    //Set_Logo();

                    rptDBE.SetDataSource(dtTmp);

                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable(" Select * From Rpt_PD_Multi_Photo_DBE Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsDetTmp.DataSource = dtDetTmp;

                    rptDBE.Subreports[0].SetDataSource(dtTmp);
                    rptDBE.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptDBE;
                    RptViewer.Refresh();

                    break;

                case "PD_EUS_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_EUS_Main rptEUS = new EMR_Win.Reports.CR_Rpt_EUS_Main();
                    dtTmp = UtilitySql.GetDataTable(" Select * From Rpt_EUS Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsTmp.DataSource = dtTmp;

                    //Set_Logo();

                    rptEUS.SetDataSource(dtTmp);

                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable(" Select * From Rpt_PD_Multi_Photo_EUS Where UserID =  " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    bsDetTmp.DataSource = dtDetTmp;

                    rptEUS.Subreports[0].SetDataSource(dtTmp);
                    rptEUS.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptEUS;
                    RptViewer.Refresh();

                    break;

                case "PD_MedicalDischargeRecord_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_MedicalDischargeRecord_Main rptMDR = new EMR_Win.Reports.CR_Rpt_MedicalDischargeRecord_Main();

                    // 1. Get main report data
                    dtTmp = UtilitySql.GetDataTable("Select * From Rpt_MedicalDischargeRecord Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;
                    rptMDR.SetDataSource(dtTmp);

                    // 2. Get photo subreport data
                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable("Select * From Rpt_PD_Main_Photo_MedicalDischargeRecord Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    // --- SCHEMA CRITICAL CHECK ---
                    // If the DB column is returning text/Base64, we must map it manually to a Byte array column
                    //if (dtDetTmp.Columns["Photo"].DataType == typeof(string))
                    //{
                    //    // Create a temporary cloned table with a proper Byte[] definition for the photo
                    //    DataTable dtCorrected = dtDetTmp.Clone();
                    //    dtCorrected.Columns["Photo"].DataType = typeof(byte[]);

                    //    foreach (DataRow row in dtDetTmp.Rows)
                    //    {
                    //        DataRow newRow = dtCorrected.NewRow();
                    //        newRow.ItemArray = row.ItemArray; // Copies all other matching columns

                    //        // Convert the string representation of your image back into raw bytes
                    //        string base64String = row["Photo"].ToString();
                    //        if (!string.IsNullOrEmpty(base64String))
                    //        {
                    //            newRow["Photo"] = Convert.FromBase64String(base64String);
                    //        }
                    //        dtCorrected.Rows.Add(newRow);
                    //    }
                    //    dtDetTmp = dtCorrected; // Swap with corrected byte array table
                    //}
                    // -----------------------------

                    foreach (DataRow row in dtDetTmp.Rows)
                    {
                        if (row["Photo"] != DBNull.Value)
                        {
                            byte[] rawBytes = (byte[])row["Photo"];

                            // Check if it contains an OLE Header (common with older 'image' types)
                            if (rawBytes.Length > 78 && rawBytes[0] == 0x15 && rawBytes[1] == 0x1C)
                            {
                                byte[] strippedBytes = new byte[rawBytes.Length - 78];
                                Array.Copy(rawBytes, 78, strippedBytes, 0, strippedBytes.Length);
                                row["Photo"] = strippedBytes;
                            }
                        }
                    }

                    bsDetTmp.DataSource = dtDetTmp;

                    // 3. Bind subreports safely by their exact Design Name instead of index numbers
                    // (Replace "NameOfYourSubreport" with the actual object names found in properties)
                    rptMDR.Subreports[0].SetDataSource(dtTmp);
                    rptMDR.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptMDR;
                    RptViewer.Refresh();

                    break;

                case "PD_Discharge_Detail_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_Discharge_Detail_Main rptDD = new EMR_Win.Reports.CR_Rpt_Discharge_Detail_Main();

                    // 1. Get main report data
                    dtTmp = UtilitySql.GetDataTable("Select * From Rpt_MDR_Detail Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;
                    rptDD.SetDataSource(dtTmp);

                    // 2. Get photo subreport data
                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable("Select * From Rpt_PD_Main_Photo_MedicalDischargeRecord Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    foreach (DataRow row in dtDetTmp.Rows)
                    {
                        if (row["Photo"] != DBNull.Value)
                        {
                            byte[] rawBytes = (byte[])row["Photo"];

                            // Check if it contains an OLE Header (common with older 'image' types)
                            if (rawBytes.Length > 78 && rawBytes[0] == 0x15 && rawBytes[1] == 0x1C)
                            {
                                byte[] strippedBytes = new byte[rawBytes.Length - 78];
                                Array.Copy(rawBytes, 78, strippedBytes, 0, strippedBytes.Length);
                                row["Photo"] = strippedBytes;
                            }
                        }
                    }

                    bsDetTmp.DataSource = dtDetTmp;

                    // 3. Bind subreports safely by their exact Design Name instead of index numbers
                    // (Replace "NameOfYourSubreport" with the actual object names found in properties)
                    rptDD.Subreports[0].SetDataSource(dtTmp);
                    rptDD.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptDD;
                    RptViewer.Refresh();

                    break;

                case "PD_COD_Print":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_COD_Detail_Main rptCOD = new EMR_Win.Reports.CR_Rpt_COD_Detail_Main();

                    // 1. Get main report data
                    dtTmp = UtilitySql.GetDataTable("Select * From Rpt_MDR_Detail Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;
                    rptCOD.SetDataSource(dtTmp);

                    // 2. Get photo subreport data
                    bsDetTmp = new BindingSource();
                    dtDetTmp = new DataTable();
                    dtDetTmp = UtilitySql.GetDataTable("Select * From Rpt_PD_Main_Photo_MedicalDischargeRecord Where UserID = " + UtilitySystem.Sys_UserID, fillOptions.normal);

                    foreach (DataRow row in dtDetTmp.Rows)
                    {
                        if (row["Photo"] != DBNull.Value)
                        {
                            byte[] rawBytes = (byte[])row["Photo"];

                            // Check if it contains an OLE Header (common with older 'image' types)
                            if (rawBytes.Length > 78 && rawBytes[0] == 0x15 && rawBytes[1] == 0x1C)
                            {
                                byte[] strippedBytes = new byte[rawBytes.Length - 78];
                                Array.Copy(rawBytes, 78, strippedBytes, 0, strippedBytes.Length);
                                row["Photo"] = strippedBytes;
                            }
                        }
                    }

                    bsDetTmp.DataSource = dtDetTmp;

                    // 3. Bind subreports safely by their exact Design Name instead of index numbers
                    // (Replace "NameOfYourSubreport" with the actual object names found in properties)
                    rptCOD.Subreports[0].SetDataSource(dtTmp);
                    rptCOD.Subreports[1].SetDataSource(dtDetTmp);

                    RptViewer.ReportSource = rptCOD;
                    RptViewer.Refresh();

                    break;

                case "PD_DC_Summary":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_DC_Summary rptDCSum = new EMR_Win.Reports.CR_Rpt_DC_Summary();

                    dtTmp = UtilitySql.GetDataTable(" Select * From Xls_DC_Summary Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;

                    rptDCSum.SetDataSource(dtTmp);

                    rptDCSum.SetParameterValue("Org_Name", UtilitySystem.Sys_Title);
                    rptDCSum.SetParameterValue("Logo_Url", logoUrl);
                    rptDCSum.SetParameterValue("Sys_ImagePath", UtilitySystem.Sys_ImagePath);

                    RptViewer.ReportSource = rptDCSum;
                    RptViewer.Refresh();

                    break;

                case "PD_DC_Summary_COD":
                    bsTmp = new BindingSource();
                    dtTmp = new DataTable();
                    EMR_Win.Reports.CR_Rpt_DC_Summary_COD rptDCSumCOD = new EMR_Win.Reports.CR_Rpt_DC_Summary_COD();

                    dtTmp = UtilitySql.GetDataTable(" Select * From Xls_DC_Summary_COD Where User_ID = " + UtilitySystem.Sys_UserID, fillOptions.normal);
                    bsTmp.DataSource = dtTmp;

                    rptDCSumCOD.SetDataSource(dtTmp);

                    rptDCSumCOD.SetParameterValue("Org_Name", UtilitySystem.Sys_Title);
                    rptDCSumCOD.SetParameterValue("Logo_Url", logoUrl);
                    rptDCSumCOD.SetParameterValue("Sys_ImagePath", UtilitySystem.Sys_ImagePath);

                    RptViewer.ReportSource = rptDCSumCOD;
                    RptViewer.Refresh();

                    break;

                default:
                    break;

            }
            
        }

        private void Report_Viewer_Load(object sender, EventArgs e)
        {

        }

        private void Set_Photo()
        {
            try
            {
                for (int index = 0; index < dtTmp.Rows.Count; index++)
                {
                    if (dtTmp.Rows[index]["PhotoPath"].ToString() != "")
                    {
                        string s = dtTmp.Rows[index]["PhotoPath"].ToString();

                        if (File.Exists(s))
                        {
                            LoadImage(dtTmp.Rows[index], "Photo", s);
                        }
                        else
                        {
                            LoadImage(dtTmp.Rows[index], "Photo",
                                      "DefaultPicturePath");
                        }
                    }
                    else
                    {
                        LoadImage(dtTmp.Rows[index], "Photo",
                                  "DefaultPicturePath");
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Set Image Error : " + ex.Message);
            }
        }

        private void Set_Logo()
        {
            try
            {
                for (int index = 0; index < dtTmp.Rows.Count; index++)
                {
                    if (dtTmp.Rows[index]["LogoPath"].ToString() != "")
                    {
                        string s = dtTmp.Rows[index]["LogoPath"].ToString();

                        if (File.Exists(s))
                        {
                            LoadImage(dtTmp.Rows[index], "Logo", s);
                        }
                        else
                        {
                            LoadImage(dtTmp.Rows[index], "Logo",
                                      "DefaultPicturePath");
                        }
                    }
                    else
                    {
                        LoadImage(dtTmp.Rows[index], "Logo",
                                  "DefaultPicturePath");
                    }
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Set Image Error : " + ex.Message);
            }
        }

        private void LoadImage(DataRow objDataRow, string strImageField, string FilePath)
        {
            try
            {
                FileStream fs = new FileStream(FilePath,
                           System.IO.FileMode.Open, System.IO.FileAccess.Read);
                byte[] Image = new byte[fs.Length];
                fs.Read(Image, 0, Convert.ToInt32(fs.Length));
                fs.Close();
                objDataRow[strImageField] = Image;
            }
            catch (Exception ex)
            {
                //MessageBox.Show("<font color=red>" + ex.Message + "</font>");
            }
        }
    }
}
