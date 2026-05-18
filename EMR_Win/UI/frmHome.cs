using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EMR_Win
{
    public partial class frmHome : Form
    {
        frmMain _parent;
        public static int _year, _month;
        public frmHome()
        {
            InitializeComponent();
        }

        public frmHome(frmMain parent)
        {
            InitializeComponent();
            _parent = parent;
        }

        public void Customize_Theme()
        {
            try
            {
                //PrivateFontCollection pfcBold = new PrivateFontCollection();
                //pfcBold.AddFontFile(Application.StartupPath + @"\Fonts\PYIDAUNGSU-1.8.3_BOLD.ttf");

                //PrivateFontCollection pfc = new PrivateFontCollection();
                //pfc.AddFontFile(Application.StartupPath + @"\Fonts\PYIDAUNGSU-1.8.3_REGULAR.ttf");

                //lbMonth.Font = new Font(pfcBold.Families[0], 14, FontStyle.Bold);
                lbMonth.BackColor = Color.Transparent;
                lbMonth.ForeColor = Color.DarkSlateGray;

                //rdoTEntry.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                rdoTEntry.BackColor = Color.Transparent;
                rdoTEntry.ForeColor = Color.DarkSlateGray;

                //rdoTDisplay.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                rdoTDisplay.BackColor = Color.Transparent;
                rdoTDisplay.ForeColor = Color.DarkSlateGray;

                //lbSunday.Font = new Font(pfcBold.Families[0], 12, FontStyle.Bold);
                lbSunday.BackColor = Color.Transparent;
                lbSunday.ForeColor = Color.Crimson;

                //lbMonday.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                lbMonday.BackColor = Color.Transparent;

                //lbTuesday.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                lbTuesday.BackColor = Color.Transparent;

                //lbWednesday.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                lbWednesday.BackColor = Color.Transparent;

                //lbThursday.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                lbThursday.BackColor = Color.Transparent;

                //lbFriday.Font = new Font(pfc.Families[0], 12, FontStyle.Regular);
                lbFriday.BackColor = Color.Transparent;

                //lbSaturday.Font = new Font(pfcBold.Families[0], 12, FontStyle.Bold);
                lbSaturday.BackColor = Color.Transparent;
                lbSaturday.ForeColor = Color.Crimson;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            _month = DateTime.Today.Month;
            _year = DateTime.Today.Year;

            this.cboGolfClub.DataSource = UtilitySql.GetDataTable("Select 0 As ClubID, '' As ClubName Union Select ClubID, ClubName From Golf_Club Order By ClubName", 0);
            this.cboGolfClub.ValueMember = "ClubID";
            this.cboGolfClub.DisplayMember = "ClubName";
            //this.cboGolfClub.SelectedValue = UtilitySystem.Sys_DeptID;
            this.cboGolfClub.SelectedValue = 0;

            Customize_Theme();

            showDays(DateTime.Now.Month, DateTime.Now.Year);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            _month += 1;
            if (_month > 12)
            {
                _month = 1;
                _year += 1;
            }
            showDays(_month, _year);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            _month -= 1;
            if (_month < 1)
            {
                _month = 12;
                _year -= 1;
            }
            showDays(_month, _year);
        }

        private void showDays(int month, int year)
        {
            flowLayoutPanel1.Controls.Clear();
            _year = year;
            _month = month;

            string monthName = new DateTimeFormatInfo().GetMonthName(month);
            lbMonth.Text = monthName.ToUpper() + " " + year;
            DateTime startofTheMonth = new DateTime(year, month, 1);
            int day = DateTime.DaysInMonth(year, month);
            int week = Convert.ToInt32(startofTheMonth.DayOfWeek.ToString("d")) + 1;

            for (int i = 1; i < week; i++)
            {
                ucDay uc = new ucDay(this, "");
                flowLayoutPanel1.Controls.Add(uc);
                uc.Invalidate();
                uc.Refresh();
            }

            for (int i = 1; i <= day; i++)
            {
                ucDay uc = new ucDay(this, i.ToString());
                flowLayoutPanel1.Controls.Add(uc);
                uc.Invalidate();
                uc.Refresh();
            }
        }

        private void lbMonth_DoubleClick(object sender, EventArgs e)
        {
            _month = DateTime.Today.Month;
            _year = DateTime.Today.Year;

            showDays(_month, _year);
        }

        public void Load_Tournament(int TID, int RoundID)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void cboGolfClub_SelectedValueChanged(object sender, EventArgs e)
        {
            //showDays(_month, _year);
        }

        private void btnCloseDisplay_Click(object sender, EventArgs e)
        {
            
        }

        private void setFormLocation(Form form, Screen screen)
        {
            //Screen screen = Screen.AllScreens[1];
            //form.WindowState = FormWindowState.Normal;
            //var workingArea = screen.WorkingArea;
            //form.Left = workingArea.Left + 10;
            //form.Top = workingArea.Top + 10;
            //form.Width = workingArea.Width + 10;
            //form.Height = workingArea.Height + 10;
            //form.WindowState = FormWindowState.Maximized;
            Rectangle bounds = screen.Bounds;
            form.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }
    }
}
