using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EMR_Win.Reports
{
    public partial class MS_Report_Viewer : Form
    {
        BindingSource bsTmp;
        DataTable dtTmp;
        //ReportDocument rpt = new ReportDocument();

        public MS_Report_Viewer()
        {
            InitializeComponent();
        }

        private void MS_Report_Viewer_Load(object sender, EventArgs e)
        {

        }
        
        //public MS_Report_Viewer(string rptName)
        //{
        //    InitializeComponent();

        //    //string l_string = System.IO.Directory.GetCurrentDirectory();
        //    //l_string = Environment.CurrentDirectory; 
            

        //    switch(rptName)
        //    {
        //        case "Profit_Loss":
        //            bsTmp = new BindingSource();
        //            dtTmp = new DataTable();
        //            dtTmp = UtilitySQL.GetDataTable(" SELECT isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE) AS ACCOUNT_CODE, ACCOUNT.ACCOUNT_NAME, Sum(TMP_INCOME_EXPENSE.CONVERTED_AMOUNT) AS SumOfCONVERTED_AMOUNT, TMP_INCOME_EXPENSE.TYPE_ID, Null As Cost_Percent " +
        //                                    " FROM ACCOUNT INNER JOIN TMP_INCOME_EXPENSE ON ACCOUNT.ACCOUNT_ID = TMP_INCOME_EXPENSE.ID Where User_ID = " + UtilitySystem.Sys_UserID +
        //                                    " GROUP BY isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE), ACCOUNT.ACCOUNT_NAME, TMP_INCOME_EXPENSE.TYPE_ID " +
        //                                    " HAVING ((isnull(TMP_INCOME_EXPENSE.TYPE_ID, 0)<> 8)) " +
        //                                    " ORDER BY isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE)", fillOptions.normal);
        //            ReportDataSource

        //            BindingSource bsRpt2 = new BindingSource();
        //            DataTable dtRpt2 = new DataTable();

        //            dtRpt2 = UtilitySQL.GetDataTable(" SELECT TMP_PROFIT_LOSS_COGS.ID, Sum(TMP_PROFIT_LOSS_COGS.CONVERTED_AMOUNT) AS SumOfCONVERTED_AMOUNT, (Case When([ID]=1 Or [ID]=3) Then TMP_PROFIT_LOSS_COGS.DESCRIPTION Else ACCOUNT.ACCOUNT_NAME End) AS DESP, " +
        //                                            " ACCOUNT.ACCOUNT_NAME, isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE) AS ACCOUNT_CODE, Null As Cost_Percent " +
        //                                            " FROM TMP_PROFIT_LOSS_COGS INNER JOIN ACCOUNT ON TMP_PROFIT_LOSS_COGS.ACCOUNT_ID=ACCOUNT.ACCOUNT_ID Where User_ID = " + UtilitySystem.Sys_UserID +
        //                                            " GROUP BY TMP_PROFIT_LOSS_COGS.ID, (Case When ([ID]=1 Or [ID]=3) Then TMP_PROFIT_LOSS_COGS.DESCRIPTION Else ACCOUNT.ACCOUNT_NAME End), ACCOUNT.ACCOUNT_NAME, isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE) " +
        //                                            " HAVING (((TMP_PROFIT_LOSS_COGS.ID)>0)) ORDER BY TMP_PROFIT_LOSS_COGS.ID", fillOptions.normal);
        //            bsRpt2.DataSource = dtRpt2;

        //            BindingSource bsRpt3 = new BindingSource();
        //            DataTable dtRpt3 = new DataTable();

        //            dtRpt3 = UtilitySQL.GetDataTable(" SELECT ACCOUNT.ACCOUNT_CODE, ACCOUNT.ACCOUNT_NAME, Sum(TMP_INCOME_EXPENSE.CONVERTED_AMOUNT) AS SumOfCONVERTED_AMOUNT, TMP_INCOME_EXPENSE.TYPE_ID, Null As Cost_Percent " +
        //                                            " FROM ACCOUNT INNER JOIN TMP_INCOME_EXPENSE ON ACCOUNT.ACCOUNT_ID=TMP_INCOME_EXPENSE.ID Where User_ID = " + UtilitySystem.Sys_UserID +
        //                                            " GROUP BY ACCOUNT.ACCOUNT_CODE, ACCOUNT.ACCOUNT_NAME, TMP_INCOME_EXPENSE.TYPE_ID " +
        //                                            " HAVING ((isnull(TMP_INCOME_EXPENSE.TYPE_ID, 0)=8))", fillOptions.normal);
        //            bsRpt3.DataSource = dtRpt3;

        //            BindingSource bsRpt4 = new BindingSource();
        //            DataTable dtRpt4 = new DataTable();

        //            dtRpt4 = UtilitySQL.GetDataTable(" SELECT AC_TYPE.ACCOUNT_TYPE_ID, TMP_ID.DESCRIPTION, TMP_ID.DESP_CODE, Sum(TMP_ID.CONVERTED_AMOUNT) AS SumOfCONVERTED_AMOUNT, AC_TYPE.ACCOUNT_TYPE_NAME, isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE) AS ACCOUNT_CODE, Null As Cost_Percent " +
        //                                            " FROM (TMP_ID LEFT JOIN ACCOUNT ON TMP_ID.ID = ACCOUNT.ACCOUNT_ID) LEFT JOIN AC_TYPE ON ACCOUNT.ACCOUNT_TYPE_ID = AC_TYPE.ACCOUNT_TYPE_ID Where User_ID = " + UtilitySystem.Sys_UserID +
        //                                            " GROUP BY AC_TYPE.ACCOUNT_TYPE_ID, TMP_ID.DESCRIPTION, TMP_ID.DESP_CODE, AC_TYPE.ACCOUNT_TYPE_NAME, isnull([USER_CODE],ACCOUNT.ACCOUNT_CODE)", fillOptions.normal);
        //            bsRpt4.DataSource = dtRpt4;
        //            bsTmp.DataSource = dtTmp;

        //            break;

        //        default:
        //            break;

        //    }
            
        //}
    }
}
