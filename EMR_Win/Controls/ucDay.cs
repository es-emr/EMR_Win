using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EMR_Win
{
    public partial class ucDay : UserControl
    {
        frmHome _parent;
        string _day, date, weekday;

        public ucDay(frmHome parent, string day)
        {
            InitializeComponent();
            this._parent = parent;

            _day = day;
            label1.Text = day;
            checkBox1.Hide();
            //date = frmHome._month + "/" + _day + "/" + frmHome._year;
            string monthName = new DateTimeFormatInfo().GetMonthName(frmHome._month);
            date = _day + "-" + monthName +  "-" + frmHome._year;

            string strToday = DateTime.Today.ToString("d-MMMM-yyyy");
            if (date==strToday)
            {
                label1.Font = new Font(label1.Font, FontStyle.Bold);
                panel1.BackColor = Color.FromArgb(213, 222, 230);
                lbTID.ForeColor = Color.FromArgb(213, 222, 230);
                lbRID.ForeColor = Color.FromArgb(213, 222, 230);
            }
            else
            {
                lbTID.ForeColor = Color.White;
                lbRID.ForeColor = Color.White;
            }

            if (day == "")
            {
                lbTInfo.Text = "";
                lbRInfo.Text = "";
                return;
            }
            else if (day == "11")
            {
                lbTInfo.Text = "";
                lbRInfo.Text = "";
            }

            //TInfo
            string strTID="", strRID="", strTInfo="", strRInfo="";
            int TID = 0, RoundID = 0, TRound = 0, TmpR = 0;
            DateTime Start_Date, End_Date;

            //if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From (Select TID From Tournament Where ClubID=" + UtilitySystem.Sys_DeptID + " And '" + date + "' Between Start_Date And End_Date " +
            //    "Union Select t.TID From Tournament t Join Tournament_Round tr On t.TID=tr.TID Where tr.ClubID=" + UtilitySystem.Sys_DeptID + " And '" + date + "' Between t.Start_Date And t.End_Date)Tmp")) > 0)

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Tournament t Join Tournament_Round tr On t.TID=tr.TID Where (tr.ClubID=" + UtilitySystem.Sys_DeptID + " Or " + UtilitySystem.Sys_DeptID + "=0) And tr.TDate='" + date + "' ")) > 0)
            {
                //DataTable dtTournament = UtilitySql.GetDataTable("Select TID, Short, Total_Round, Start_Date, End_Date, Finished From ( " +
                //                                            " Select TID, Short, Total_Round, Start_Date, End_Date, Finished From Tournament Where ClubID=" + UtilitySystem.Sys_DeptID + " And '" + date + "' Between Start_Date And End_Date " +
                //                                            " Union Select t.TID, t.Short, t.Total_Round, t.Start_Date, t.End_Date, t.Finished From Tournament t Join Tournament_Round tr On t.TID=tr.TID Where tr.ClubID=" + UtilitySystem.Sys_DeptID + " And '" + date + "' Between t.Start_Date And t.End_Date) Tmp ", fillOptions.normal);

                DataTable dtTournament = UtilitySql.GetDataTable("Select t.TID, t.Short, t.Total_Round, tr.TDate, tr.RoundID, t.Finished From Tournament t Join Tournament_Round tr On t.TID=tr.TID Where (tr.ClubID=" + UtilitySystem.Sys_DeptID + " Or " + UtilitySystem.Sys_DeptID + "=0) And tr.TDate = '" + date + "' ", fillOptions.normal);

                foreach (DataRow dr in dtTournament.Rows)
                {
                    strTInfo += dr[1].ToString() + ", ";

                    TID = dr[0] != null ? Convert.ToInt32(dr[0]) : 0;
                    strTID += TID.ToString() + ", ";

                    TRound = dr[2] != null ? Convert.ToInt32(dr[2]) : 0;
                    if (TRound > 1)
                    {
                        Start_Date = dr[3] != null ? Convert.ToDateTime(dr[3]) : Convert.ToDateTime("1-Jan-2000");
                        End_Date = dr[3] != null ? Convert.ToDateTime(dr[3]) : Convert.ToDateTime("1-Jan-2000");
                        //TmpR = Convert.ToInt32((Convert.ToDateTime(date) - Start_Date).TotalDays) + 1;
                        TmpR = Convert.ToInt32(dr["RoundID"].ToString());
                        strRInfo += "Round " + TmpR + ", ";

                        RoundID = TmpR;
                        strRID += RoundID.ToString() + ", ";
                    }
                    else
                    {
                        if (dtTournament.Rows.Count > 1)
                        {
                            strRInfo += "Round 1, ";
                            RoundID = 1;
                            strRID += RoundID.ToString() + ", ";
                        }
                        else
                        {
                            RoundID = 1;
                            strRID = RoundID.ToString();
                        }
                    }

                    if (dr[4] != null)
                    {
                        if (Convert.ToBoolean(dr[4]) == true)
                        {
                            //lbTInfo.ForeColor = Color.Crimson;
                            //lbTInfo.ForeColor = Color.DarkOliveGreen;
                            lbTInfo.ForeColor = Color.FromArgb(7, 84, 124);
                        }
                    }
                }
            }

            if (strTID.Contains(","))
            {
                lbTID.Text = strTID.Substring(0, strTID.Length - 2);
            }
            else
            {
                lbTID.Text = strTID;
            }

            if (strTInfo != "")
            {
                lbTInfo.Text = strTInfo.Substring(0, strTInfo.Length - 2);
            }
            else
            {
                lbTInfo.Text = "";
            }

            if (strRID.Contains(","))
            {
                lbRID.Text = strRID.Substring(0, strRID.Length - 2);
            }
            else
            {
                lbRID.Text = strRID;
            }

            if (strRInfo != "")
            {
                lbRInfo.Text = strRInfo.Substring(0, strRInfo.Length - 2);
            }
            else
            {
                lbRInfo.Text = "";
            }
        }

        private void ucDay_Load(object sender, EventArgs e)
        {
            sundays();
        }

        private void sundays()
        {
            try
            {
                DateTime day = DateTime.Parse(date);
                weekday = day.ToString("ddd");
                if ((weekday == "Sat") || (weekday == "Sun"))
                {
                    //label1.ForeColor = Color.FromArgb(255, 128, 128);
                    label1.ForeColor = Color.Crimson;
                }
                else
                {
                    label1.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            catch (Exception ex)
            { }
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                checkBox1.Checked = true;
                this.BackColor = Color.FromArgb(255, 150, 79);
            }
            else
            {
                checkBox1.Checked = false;
                this.BackColor = Color.White;
            }
        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if ((lbTID.Text != "TID") && (lbRID.Text != "RID") && (lbTID.Text != "") && (lbRID.Text != ""))
                {
                    if ((lbTID.Text.Contains(",")) || (lbRID.Text.Contains(",")))
                    {
                        frmTRSelect frm = new frmTRSelect(lbTID.Text, lbRID.Text);
                        frm.ShowDialog();
                        if ((UtilitySystem.vTID > 0) && (UtilitySystem.vRoundID > 0))
                        {
                            _parent.Load_Tournament(UtilitySystem.vTID, UtilitySystem.vRoundID);
                        }
                    }
                    else
                    {
                        int TID = 0, RoundID = 0;
                        TID = Convert.ToInt32(lbTID.Text);
                        RoundID = Convert.ToInt32(lbRID.Text);
                        UtilitySystem.vTID = TID;
                        UtilitySystem.vRoundID = RoundID;
                        _parent.Load_Tournament(TID, RoundID);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }
    }
}
