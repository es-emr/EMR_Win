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
            

            switch(rptName)
            {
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
