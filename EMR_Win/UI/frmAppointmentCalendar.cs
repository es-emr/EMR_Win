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

namespace EMR_Win.UI
{
    public partial class frmAppointmentCalendar : Form
    {
        frmMedicalRecordDental _parent;
        public static int _year, _month;

        private DataTable _dtAppointments;

        public frmAppointmentCalendar()
        {
            InitializeComponent();
        }

        public frmAppointmentCalendar(frmMedicalRecordDental parent)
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

        private void frmAppointment_Load(object sender, EventArgs e)
        {
            _month = DateTime.Today.Month;
            _year = DateTime.Today.Year;

            this.cboDoctor.DataSource = UtilitySql.GetDataTable("Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name", fillOptions.normal);
            this.cboDoctor.ValueMember = "Person_ID";
            this.cboDoctor.DisplayMember = "Person_Name";
            this.cboDoctor.SelectedValue = UtilitySystem.Sys_DoctorID;
            this.cboDoctor.SelectedValue = -1;

            UtilitySql.FillDgvCombo(DoctorID, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillDgvCombo(DentalDiagID, "DentalDiagID", "DiagName", "Select DentalDiagID, isnull(DiagCode,'DEF') + ' - ' + DiagName As DiagName From Dental_Diagnosis_Master Order By DiagCode");
            UtilitySql.FillDgvCombo(DentalProcID, "DentalProcID", "ProcName", "Select DentalProcID, isnull(ProcCode,'DEF') + ' - ' + isnull(ProcName,'') As ProcName From Dental_Procedure_Master Order By ProcCode");

            Customize_Theme();

            showDays(DateTime.Now.Month, DateTime.Now.Year);

            dgvAppointments.AutoGenerateColumns = false;
            LoadAppointmentsGrid();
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
            LoadAppointmentsGrid();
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
            LoadAppointmentsGrid();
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
            LoadAppointmentsGrid();
        }

        private void LoadAppointmentsGrid()
        {
            //grpSchedule.Text = $"Scheduled Appointments - Date: {dtpAppDate.Value:dd/MM/yyyy}";

            int filterDoctorId = (cboDoctor.SelectedValue != null && int.TryParse(cboDoctor.SelectedValue.ToString(), out int docId))
                ? docId : 0;

            //object branchParam = (cboBranch.SelectedValue != null && cboBranch.SelectedValue != DBNull.Value)
            //    ? cboBranch.SelectedValue : DBNull.Value;

            DateTime FDate = UtilitySystem.Get_StartDate(_month, _year);
            DateTime TDate = UtilitySystem.Get_EndDate(_month, _year);

            _dtAppointments = UtilitySql.GetDataTable($@"
                SELECT * FROM Appointment_View
                WHERE (CAST(AppDate AS date) Between '{FDate.ToString("dd-MMM-yyyy")}' And '{TDate.ToString("dd-MMM-yyyy")}')
                  AND ({filterDoctorId} = 0 OR DoctorID = {filterDoctorId})
                ORDER BY AppTime ASC, AppID ASC;", fillOptions.normal);

            ApplyGridSearchFilter();
        }

        private void ApplyGridSearchFilter()
        {
            if (_dtAppointments == null) return;

            DataView dv = _dtAppointments.DefaultView;
            string keyword = txtSearch.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(keyword))
            {
                dv.RowFilter = string.Empty;
            }
            else
            {
                dv.RowFilter = $"RegNo LIKE '%{keyword}%' OR PatientName LIKE '%{keyword}%' OR ContactNo LIKE '%{keyword}%' OR DoctorName LIKE '%{keyword}%'";
            }

            dgvAppointments.DataSource = dv;
        }

        public void Load_Entry(int AppID)
        {
            try
            {
                _parent.Load_Appointment_Entry(AppID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void cboDoctor_SelectedValueChanged(object sender, EventArgs e)
        {
            if (this.cboDoctor.SelectedValue != null && (this.cboDoctor.SelectedValue.GetType() != typeof(System.Data.DataRowView)))
            {
                UtilitySystem.Sys_DoctorID = Convert.ToInt32(cboDoctor.SelectedValue);
            }
            else
            {
                UtilitySystem.Sys_DoctorID = 0;
            }

            showDays(_month, _year);
        }

        private void rdoByCalendar_CheckedChanged(object sender, EventArgs e)
        {
            Set_Form();
        }

        private void rdoByList_CheckedChanged(object sender, EventArgs e)
        {
            Set_Form();
        }

        private void Set_Form()
        {
            if (rdoByCalendar.Checked)
            {
                panelByCalendar.Visible = true;
                panelByCalendar.Focus();
                panelByList.Visible = false;
            }
            else
            {
                panelByList.Visible = true;
                panelByList.Focus();
                panelByCalendar.Visible = false;
            }
        }

        private void dgvAppointments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                UtilitySystem.Sys_SelectedID = 0;
                UtilitySystem.Sys_PatientID = 0;
                UtilitySystem.Sys_SelectedPatientID = 0;
                UtilitySystem.Sys_SelectedRegNo = "";
            }
            else
            {
                DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
                UtilitySystem.Sys_SelectedID = Convert.ToInt32(row.Cells["colAppID"].Value);

                object pidObj = row.Cells["colPatientID"].Value;
                if (pidObj != null && pidObj != DBNull.Value)
                {
                    UtilitySystem.Sys_PatientID = Convert.ToInt32(row.Cells["colPatientID"].Value);
                    UtilitySystem.Sys_SelectedPatientID = UtilitySystem.Sys_PatientID;
                }
                else
                {
                    UtilitySystem.Sys_PatientID = 0;
                    UtilitySystem.Sys_SelectedPatientID = 0;
                }

                UtilitySystem.Sys_SelectedRegNo = row.Cells["colRegNo"].Value?.ToString() ?? string.Empty;
            }

            Load_Entry(UtilitySystem.Sys_SelectedID);
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_SelectedID = 0;
            UtilitySystem.Sys_PatientID = 0;
            UtilitySystem.Sys_SelectedPatientID = 0;
            UtilitySystem.Sys_SelectedRegNo = "";
            Load_Entry(UtilitySystem.Sys_SelectedID);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAppointmentsGrid();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cboDoctor.SelectedIndex = -1;
            txtSearch.Text = string.Empty;
            LoadAppointmentsGrid();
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
