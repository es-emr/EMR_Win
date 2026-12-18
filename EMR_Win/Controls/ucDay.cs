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
using EMR_Win.UI;

namespace EMR_Win
{
    public partial class ucDay : UserControl
    {
        frmAppointmentCalendar _parent;
        string _day, date, weekday;

        public ucDay(frmAppointmentCalendar parent, string day)
        {
            InitializeComponent();
            this._parent = parent;

            _day = day;
            label1.Text = day;

            //date = frmHome._month + "/" + _day + "/" + frmHome._year;
            string monthName = new DateTimeFormatInfo().GetMonthName(frmAppointmentCalendar._month);
            date = _day + "-" + monthName + "-" + frmAppointmentCalendar._year;
            label1.Tag = date;

            string strToday = DateTime.Today.ToString("d-MMMM-yyyy");
            if (date == strToday)
            {
                label1.Font = new Font(label1.Font, FontStyle.Bold);
                panel1.BackColor = Color.FromArgb(213, 222, 230);
            }

            //App Info            
            DateTime Start_Date, End_Date;

            lstPatient.Items.Clear();

            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Appointment Where DoctorID=" + UtilitySystem.Sys_DoctorID + " And AppDate='" + date + "' ")) > 0)
            {
                DataTable dtAppointment = UtilitySql.GetDataTable("Select AppID, PatientID, PatientName, RegNo From Appointment_View Where DoctorID=" + UtilitySystem.Sys_DoctorID + " And AppDate = '" + date + "' ", fillOptions.normal);

                foreach (DataRow dr in dtAppointment.Rows)
                {
                    ListViewItem item = new ListViewItem();
                    item.Tag = dr[0];
                    item.Text = dr[2].ToString();
                    lstPatient.Items.Add(item);
                }
            }
        }

        private void ucDay_Load(object sender, EventArgs e)
        {
            sundays();
        }

        private void lstPatient_DoubleClick(object sender, EventArgs e)
        {
            if (lstPatient.Items.Count > 0 && lstPatient.SelectedValue != null)
            {
                //return;
                int AppID = Convert.ToInt32(lstPatient.SelectedValue.ToString());
                _parent.Load_Entry(AppID);
            }
            else
            {
                _parent.Load_Entry(0);
            }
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

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                //if (lstPatient.Items.Count == 0)
                //{
                //    MessageBox.Show("No Data!", UtilitySystem.Msg_Title);
                //}
                if (lstPatient.Items.Count > 0 && lstPatient.SelectedValue != null)
                {
                    //return;
                    int AppID = Convert.ToInt32(lstPatient.SelectedValue.ToString());
                    _parent.Load_Entry(AppID);
                }
                else
                {
                    _parent.Load_Entry(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }
    }
}
