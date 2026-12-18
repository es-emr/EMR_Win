using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class frmAppointmentEntry : Form
    {
        frmMedicalRecordDental _parent;

        private int? _editingAppId = null;
        private DataTable _dtAppointments;
        private BindingSource _bsAppointments;

        public frmAppointmentEntry()
        {
            InitializeComponent();
        }

        public frmAppointmentEntry(frmMedicalRecordDental parent)
        {
            InitializeComponent();
            _parent = parent;
        }

        public void Customize_Theme()
        {
            try
            {
                gPanelTop.Color1 = Color.CadetBlue;
                gPanelTop.Color2 = Color.Azure;
                gPanelTop.Angle = 260f;

                gPanelFill.Color1 = Color.Azure;
                gPanelFill.Color2 = Color.CadetBlue;
                gPanelFill.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        private void frmAppointmentEntry_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            Customize_Theme();
            LoadBranches();
            LoadDepartments();
            LoadDoctors();
            LoadFilterDoctors();
            ResetForm();

            dgvAppointments.AutoGenerateColumns = false;

            Reload_List();

            cboDiagnosis.SelectedIndex = -1;
            cboProcedure.SelectedIndex = -1;

            LoadAppointmentsGrid();

            if (UtilitySystem.Sys_SelectedID > 0)
            {
                Load_Entry(UtilitySystem.Sys_SelectedID);
            }
        }

        private void Reload_List()
        {
            UtilitySql.FillCombo(cboDiagnosis, "DentalDiagID", "DiagName", "Select DentalDiagID, isnull(DiagCode,'DEF') + ' - ' + DiagName As DiagName From Dental_Diagnosis_Master Order By DiagCode");
            UtilitySql.FillCombo(cboProcedure, "DentalProcID", "ProcName", "Select DentalProcID, isnull(ProcCode,'DEF') + ' - ' + isnull(ProcName,'') As ProcName From Dental_Procedure_Master Order By ProcCode");

            UtilitySql.FillDgvCombo(DoctorID, "Person_ID", "Person_Name", "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name");
            UtilitySql.FillDgvCombo(DentalDiagID, "DentalDiagID", "DiagName", "Select DentalDiagID, isnull(DiagCode,'DEF') + ' - ' + DiagName As DiagName From Dental_Diagnosis_Master Order By DiagCode");
            UtilitySql.FillDgvCombo(DentalProcID, "DentalProcID", "ProcName", "Select DentalProcID, isnull(ProcCode,'DEF') + ' - ' + isnull(ProcName,'') As ProcName From Dental_Procedure_Master Order By ProcCode");
        }

        #region Master Data Loaders (Adjust table/column names to match your DB)

        private void LoadBranches()
        {
            // Replace dbo.Branch with your actual branch master table
            const string sql = "SELECT BranchID, BranchName FROM Branch ORDER BY BranchName";
            DataTable dt = UtilitySql.GetDataTable(sql, fillOptions.normal);
            cboBranch.DisplayMember = "BranchName";
            cboBranch.ValueMember = "BranchID";
            cboBranch.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                cboBranch.SelectedValue = UtilitySystem.Sys_BranchID;
            }
        }

        private void LoadDepartments()
        {
            // Replace dbo.Department with your actual department master table
            const string sql = "SELECT DeptID, Name FROM Department ORDER BY Name";
            DataTable dt = UtilitySql.GetDataTable(sql,fillOptions.normal);

            DataRow allRow = dt.NewRow();
            allRow["DeptID"] = DBNull.Value;
            allRow["Name"] = "-- Select Department --";
            dt.Rows.InsertAt(allRow, 0);

            cboDept.DisplayMember = "Name";
            cboDept.ValueMember = "DeptID";
            cboDept.DataSource = dt;
        }

        private void LoadDoctors()
        {
            string sql = "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name";

            DataTable dt = UtilitySql.GetDataTable(sql, fillOptions.normal);

            DataRow selectRow = dt.NewRow();
            selectRow["Person_ID"] = DBNull.Value;
            selectRow["Person_Name"] = "-- Select Doctor --";
            dt.Rows.InsertAt(selectRow, 0);

            cboDoctor.DisplayMember = "Person_Name";
            cboDoctor.ValueMember = "Person_ID";
            cboDoctor.DataSource = dt;
        }

        private void LoadFilterDoctors()
        {
            const string sql = "Select Person_ID,Person_Name From Person Where isnull(Is_Doctor,0)<>0 Order By Person_Name";

            DataTable dt = UtilitySql.GetDataTable(sql, fillOptions.normal);

            DataRow allRow = dt.NewRow();
            allRow["Person_ID"] = 0;
            allRow["Person_Name"] = "All Doctors";
            dt.Rows.InsertAt(allRow, 0);

            cboFilterDoctor.DisplayMember = "Person_Name";
            cboFilterDoctor.ValueMember = "Person_ID";
            cboFilterDoctor.DataSource = dt;
        }

        #endregion

        #region Appointment Grid & Patient Lookup

        private void LoadAppointmentsGrid()
        {
            //grpSchedule.Text = $"Scheduled Appointments - Date: {dtpAppDate.Value:dd/MM/yyyy}";

            int filterDoctorId = (cboFilterDoctor.SelectedValue != null && int.TryParse(cboFilterDoctor.SelectedValue.ToString(), out int docId))
                ? docId : 0;

            object branchParam = (cboBranch.SelectedValue != null && cboBranch.SelectedValue != DBNull.Value)
                ? cboBranch.SelectedValue : DBNull.Value;

            DateTime FDate = dtpFrom.Value.Date;
            DateTime TDate = dtpTo.Value.Date;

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

            _bsAppointments = new BindingSource();
            _bsAppointments.DataSource = dv;
            
            dgvAppointments.AutoGenerateColumns = false;
            dgvAppointments.DataSource = _bsAppointments;
        }

        private void LookupPatientByRegNo(string regNo)
        {
            if (string.IsNullOrWhiteSpace(regNo)) return;

            // Replace dbo.Patient with your actual patient registration table
            const string sql = @"
                SELECT TOP 1 PatientID, RegNo, PatientName, Phone, Email
                FROM dbo.Patient
                WHERE RegNo = @RegNo;";

            DataTable dt = UtilitySql.GetDataTable($@"
                SELECT TOP 1 PatientID, RegNo, PatientName, Age, Phone, Email
                FROM dbo.Patient
                WHERE RegNo = '{regNo}';", fillOptions.normal);

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                chkWalkIn.Checked = false;
                txtPatientID.Text = r["PatientID"].ToString();
                txtRegNo.Text = r["RegNo"].ToString();
                txtPatientName.Text = r["PatientName"].ToString();
                txtAge.Text = r["Age"].ToString();
                txtContactNo.Text = r["Phone"]?.ToString() ?? string.Empty;
                txtContactEmail.Text = r["Email"]?.ToString() ?? string.Empty;
                cboDept.Focus();
            }
            else
            {
                MessageBox.Show("Patient Reg No not found. You can enter details as a Walk-in patient.", "Patient Lookup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPatientID.Clear();
                txtPatientName.Focus();
            }
        }

        #endregion

        #region CRUD Operations (Save / Update / Delete)

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_editingAppId.HasValue)
            {
                MessageBox.Show("Record is already saved. Click 'Update (F4)' to modify or 'New (F2)' to create a new appointment.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput()) return;
            if (HasDoctorTimeClash(null)) return;

            try
            {
                int appId = 0;

                Object[] param = { "AppID", appId };
                UtilitySql.ReturnProcedure("GetLastID", param);
                UtilitySystem.Sys_SelectedID = Int32.Parse(param[1].ToString());
                appId = Int32.Parse(param[1].ToString());

                int? patientId = (!chkWalkIn.Checked && int.TryParse(txtPatientID.Text, out int pid)) ? (int?)pid : null;
                int? doctorId = (cboDoctor.SelectedValue != null && cboDoctor.SelectedValue != DBNull.Value)
                    ? (int?)Convert.ToInt32(cboDoctor.SelectedValue) : null;
                int? deptId = (cboDept.SelectedValue != null && cboDept.SelectedValue != DBNull.Value)
                    ? (int?)Convert.ToInt32(cboDept.SelectedValue) : UtilitySystem.Sys_DeptID;
                int? branchId = (cboBranch.SelectedValue != null && cboBranch.SelectedValue != DBNull.Value)
                    ? (int?)Convert.ToInt32(cboBranch.SelectedValue) : UtilitySystem.Sys_BranchID;

                DateTime appDate = dtpAppDate.Value.Date;
                DateTime appTime = appDate.Add(new TimeSpan(dtpAppTime.Value.Hour, dtpAppTime.Value.Minute, 0));

                string regNo = string.IsNullOrWhiteSpace(txtRegNo.Text) ? "" : txtRegNo.Text.Trim();
                string patientName = txtPatientName.Text.Trim();
                int age = string.IsNullOrEmpty(txtAge.Text) ? 0 : Convert.ToInt32(txtAge.Text);
                int dentalDiagId = cboDiagnosis.SelectedIndex >= 0 ? Convert.ToInt32(cboDiagnosis.SelectedValue) : 0;
                string diagCode = string.IsNullOrWhiteSpace(txtDiagCode.Text) ? "" : txtDiagCode.Text.Trim();
                int dentalProcId = cboProcedure.SelectedIndex >= 0 ? Convert.ToInt32(cboProcedure.SelectedValue) : 0;
                string procCode = string.IsNullOrWhiteSpace(txtProcCode.Text) ? "" : txtProcCode.Text.Trim();
                string contactNo = string.IsNullOrWhiteSpace(txtContactNo.Text) ? "" : txtContactNo.Text.Trim();
                string contactEmail = string.IsNullOrWhiteSpace(txtContactEmail.Text) ? "" : txtContactEmail.Text.Trim();
                string remark = string.IsNullOrWhiteSpace(txtRemark.Text) ? "" : txtRemark.Text.Trim();
                DateTime EditDateTime = DateTime.Now;

                UtilitySql.ExecSql($@"
                INSERT INTO dbo.Appointment
                (
                    AppID, PatientID, RegNo, PatientName, Age, DoctorID,
                    AppDate, AppTime, DentalDiagId, DiagCode, DentalProcId, ProcCode,
                    ContactNo, ContactEmail, Remark,
                    DeptID, BranchID, EditUserID, EditDateTime
                )
                VALUES
                (
                    {appId}, {patientId}, '{regNo}', N'{patientName}', {age}, {doctorId},
                    '{appDate}', '{appTime}', {dentalDiagId}, '{diagCode}', {dentalProcId}, '{procCode}',
                    '{contactNo}', '{contactEmail}', N'{remark}',
                    {deptId}, {branchId}, {UtilitySystem.Sys_UserID}, '{EditDateTime}'
                )");

                _editingAppId = appId;
                txtAppID.Text = appId.ToString();
                SetButtonStates(isEditMode: true);
                _parent.lblStatusReady.Text = $"Saved AppID: {appId}";
                _parent.lblStatusEdited.Text = $"Last Edited: {DateTime.Now:yyyy-MM-dd hh:mm tt}";

                LoadAppointmentsGrid();
                MessageBox.Show($"Appointment saved successfully (App ID: {appId}).", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving appointment:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!_editingAppId.HasValue)
            {
                MessageBox.Show("Select an existing appointment from the list first, or click 'Save (F3)' for a new entry.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;
            if (HasDoctorTimeClash(_editingAppId.Value)) return;

            int appId = _editingAppId.Value;

            int ? patientId = (!chkWalkIn.Checked && int.TryParse(txtPatientID.Text, out int pid)) ? (int?)pid : null;
            int? doctorId = (cboDoctor.SelectedValue != null && cboDoctor.SelectedValue != DBNull.Value)
                ? (int?)Convert.ToInt32(cboDoctor.SelectedValue) : null;
            int? deptId = (cboDept.SelectedValue != null && cboDept.SelectedValue != DBNull.Value)
                ? (int?)Convert.ToInt32(cboDept.SelectedValue) : UtilitySystem.Sys_DeptID;
            int? branchId = (cboBranch.SelectedValue != null && cboBranch.SelectedValue != DBNull.Value)
                ? (int?)Convert.ToInt32(cboBranch.SelectedValue) : UtilitySystem.Sys_BranchID;

            DateTime appDate = dtpAppDate.Value.Date;
            DateTime appTime = appDate.Add(new TimeSpan(dtpAppTime.Value.Hour, dtpAppTime.Value.Minute, 0));

            string regNo = string.IsNullOrWhiteSpace(txtRegNo.Text) ? "" : txtRegNo.Text.Trim();
            string patientName = txtPatientName.Text.Trim();
            int age = string.IsNullOrEmpty(txtAge.Text) ? 0 : Convert.ToInt32(txtAge.Text);
            int dentalDiagId = cboDiagnosis.SelectedIndex >= 0 ? Convert.ToInt32(cboDiagnosis.SelectedValue) : 0;
            string diagCode = string.IsNullOrWhiteSpace(txtDiagCode.Text) ? "" : txtDiagCode.Text.Trim();
            int dentalProcId = cboProcedure.SelectedIndex >= 0 ? Convert.ToInt32(cboProcedure.SelectedValue) : 0;
            string procCode = string.IsNullOrWhiteSpace(txtProcCode.Text) ? "" : txtProcCode.Text.Trim();
            string contactNo = string.IsNullOrWhiteSpace(txtContactNo.Text) ? "" : txtContactNo.Text.Trim();
            string contactEmail = string.IsNullOrWhiteSpace(txtContactEmail.Text) ? "" : txtContactEmail.Text.Trim();
            string remark = string.IsNullOrWhiteSpace(txtRemark.Text) ? "" : txtRemark.Text.Trim();
            DateTime EditDateTime = DateTime.Now;

            try
            {
                UtilitySql.ExecSql($@"
                UPDATE dbo.Appointment
                SET
                    PatientID    = {patientId},
                    RegNo        = '{regNo}',
                    PatientName  = N'{patientName}',
                    Age          = {age},
                    DoctorID     = {doctorId},
                    AppDate      = '{appDate}',
                    AppTime      = '{appTime}',
                    DentalDiagID = '{dentalDiagId}',
                    DiagCode     = '{diagCode}',
                    ProcDiagID   = '{dentalProcId}',
                    ProcCode     = '{procCode}',
                    ContactNo    = '{contactNo}',
                    ContactEmail = '{contactEmail}',
                    Remark       = N'{remark}',
                    DeptID       = {deptId},
                    BranchID     = {branchId},
                    EditUserID   = {UtilitySystem.Sys_UserID},
                    EditDateTime = '{EditDateTime}'
                WHERE AppID = {appId}");

                _parent.lblStatusReady.Text = $"Updated AppID: {_editingAppId.Value}";
                _parent.lblStatusEdited.Text = $"Last Edited: {DateTime.Now:yyyy-MM-dd hh:mm tt}";

                LoadAppointmentsGrid();
                MessageBox.Show("Appointment updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating appointment:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!_editingAppId.HasValue)
            {
                MessageBox.Show("Please double-click an appointment from the grid to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete Appointment ID {_editingAppId.Value} ({txtPatientName.Text})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            const string sql = "DELETE FROM dbo.Appointment WHERE AppID = @AppID;";

            try
            {
                UtilitySql.ExecSql("DELETE FROM dbo.Appointment WHERE AppID = " + txtAppID.Text);

                _parent.lblStatusReady.Text = $"Deleted AppID: {_editingAppId.Value}";
                ResetForm();
                LoadAppointmentsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting appointment:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Patient Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientName.Focus();
                return false;
            }

            if (cboDoctor.SelectedValue == null || cboDoctor.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Please select a Doctor.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDoctor.Focus();
                return false;
            }

            return true;
        }

        private bool HasDoctorTimeClash(int? excludeAppId)
        {
            if (cboDoctor.SelectedValue == null || cboDoctor.SelectedValue == DBNull.Value) return false;

            DateTime appDate = dtpAppDate.Value.Date;
            DateTime appTime = appDate.Add(new TimeSpan(dtpAppTime.Value.Hour, dtpAppTime.Value.Minute, 0));

            int doctorId = Convert.ToInt32(cboDoctor.SelectedValue);

            int count = Convert.ToInt32(UtilitySql.fExecSql($@"
                SELECT COUNT(1)
                FROM dbo.Appointment
                WHERE DoctorID = {doctorId}
                  AND CAST(AppDate AS date) = '{appDate}'
                  AND DATEDIFF(MINUTE, AppTime, '{appTime}') = 0
                  AND ({excludeAppId} IS NULL OR AppID <> {excludeAppId});"));

            if (count > 0)
            {
                DialogResult ans = MessageBox.Show(
                    "This doctor already has an appointment at the exact same time. Do you still want to book?",
                    "Time Slot Clash",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                return ans != DialogResult.Yes;
            }
            return false;
        }

        #endregion

        #region UI Events & Helpers

        private void ResetForm()
        {
            _editingAppId = null;
            txtAppID.Text = "NEW / Auto";
            txtRegNo.Clear();
            txtPatientID.Clear();
            txtPatientName.Clear();
            txtAge.Clear();
            txtContactNo.Clear();
            txtContactEmail.Clear();
            chkWalkIn.Checked = false;

            if (cboDept.Items.Count > 0) cboDept.SelectedIndex = 0;
            if (cboDoctor.Items.Count > 0) cboDoctor.SelectedIndex = 0;

            dtpAppTime.Value = DateTime.Today.AddHours(9); // Default 09:00 AM
            txtDiagCode.Clear();
            txtProcCode.Clear();
            txtRemark.Clear();

            SetButtonStates(isEditMode: false);
            txtRegNo.Focus();
        }

        private void SetButtonStates(bool isEditMode)
        {
            btnSave.Enabled = !isEditMode;
            btnUpdate.Enabled = isEditMode;
            btnDelete.Enabled = isEditMode;
        }

        private void dgvAppointments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
            _editingAppId = Convert.ToInt32(row.Cells["colAppID"].Value);
            txtAppID.Text = _editingAppId.Value.ToString();

            object pidObj = row.Cells["colPatientID"].Value;
            if (pidObj != null && pidObj != DBNull.Value)
            {
                chkWalkIn.Checked = false;
                txtPatientID.Text = pidObj.ToString();
            }
            else
            {
                chkWalkIn.Checked = true;
                txtPatientID.Clear();
            }

            txtRegNo.Text = row.Cells["colRegNo"].Value?.ToString() ?? string.Empty;
            txtPatientName.Text = row.Cells["colPatientName"].Value?.ToString() ?? string.Empty;
            txtAge.Text = row.Cells["colAge"].Value?.ToString() ?? string.Empty;
            txtContactNo.Text = row.Cells["colContactNo"].Value?.ToString() ?? string.Empty;
            txtContactEmail.Text = row.Cells["colContactEmail"].Value?.ToString() ?? string.Empty;

            if (row.Cells["colDeptID"].Value != null && row.Cells["colDeptID"].Value != DBNull.Value)
                cboDept.SelectedValue = Convert.ToInt32(row.Cells["colDeptID"].Value);
            else if (cboDept.Items.Count > 0)
                cboDept.SelectedIndex = 0;

            if (row.Cells["colDoctorID"].Value != null && row.Cells["colDoctorID"].Value != DBNull.Value)
                cboDoctor.SelectedValue = Convert.ToInt32(row.Cells["colDoctorID"].Value);

            if (row.Cells["colAppDate"].Value != null && row.Cells["colAppDate"].Value != DBNull.Value)
                dtpAppDate.Value = Convert.ToDateTime(row.Cells["colAppDate"].Value);

            if (row.Cells["colAppTime"].Value != null && row.Cells["colAppTime"].Value != DBNull.Value)
                dtpAppTime.Value = Convert.ToDateTime(row.Cells["colAppTime"].Value);

            txtDiagCode.Text = row.Cells["colDiagCode"].Value?.ToString() ?? string.Empty;
            txtDiagCode_TextChanged(null, null);
            txtProcCode.Text = row.Cells["colProcCode"].Value?.ToString() ?? string.Empty;
            txtProcCode_TextChanged(null, null);
            txtRemark.Text = row.Cells["colRemark"].Value?.ToString() ?? string.Empty;

            SetButtonStates(isEditMode: true);
            _parent.lblStatusReady.Text = $"Editing AppID: {_editingAppId.Value}";
        }

        private void Load_Entry(int appId)
        {
            _editingAppId = appId;
            txtAppID.Text = _editingAppId.Value.ToString();

            DataTable dtEntry = UtilitySql.GetDataTable("Select * From Appointment Where AppID=" + appId, fillOptions.normal);
            foreach(DataRow dr in dtEntry.Rows)
            {
                object pidObj = dr["PatientID"];
                if (pidObj != null && pidObj != DBNull.Value)
                {
                    chkWalkIn.Checked = false;
                    txtPatientID.Text = pidObj.ToString();
                }
                else
                {
                    chkWalkIn.Checked = true;
                    txtPatientID.Clear();
                }

                txtRegNo.Text = dr["RegNo"] != DBNull.Value ? dr["RegNo"].ToString() : string.Empty;
                txtPatientName.Text = dr["PatientName"] != DBNull.Value ? dr["PatientName"].ToString() : string.Empty;
                txtAge.Text = dr["Age"] != DBNull.Value ? dr["Age"].ToString() : string.Empty;
                txtContactNo.Text = dr["ContactNo"] != DBNull.Value ? dr["ContactNo"].ToString() : string.Empty;
                txtContactEmail.Text = dr["ContactEmail"] != DBNull.Value ? dr["ContactEmail"].ToString() : string.Empty;

                cboDept.SelectedValue = dr["DeptID"] != DBNull.Value ? Convert.ToInt32(dr["DeptID"]) : UtilitySystem.Sys_DeptID;

                cboDoctor.SelectedValue = dr["DoctorID"] != DBNull.Value ? Convert.ToInt32(dr["DoctorID"]) : 0;

                dtpAppDate.Value = dr["AppDate"] != DBNull.Value ? Convert.ToDateTime(dr["AppDate"]) : DateTime.Today;

                dtpAppTime.Value = dr["AppTime"] != DBNull.Value ? Convert.ToDateTime(dr["AppTime"]) : DateTime.Now;

                txtDiagCode.Text = dr["DiagCode"] != DBNull.Value ? dr["DiagCode"].ToString() : string.Empty;
                txtDiagCode_TextChanged(null, null);
                txtProcCode.Text = dr["ProcCode"] != DBNull.Value ? dr["ProcCode"].ToString() : string.Empty;
                txtProcCode_TextChanged(null, null);
                txtRemark.Text = dr["Remark"] != DBNull.Value ? dr["Remark"].ToString() : string.Empty;
            }

            SetButtonStates(isEditMode: true);
            _parent.lblStatusReady.Text = $"Editing AppID: {_editingAppId.Value}";
        }

        private void chkWalkIn_CheckedChanged(object sender, EventArgs e)
        {
            if (chkWalkIn.Checked)
            {
                txtPatientID.Clear();
                txtRegNo.Clear();
                txtRegNo.Enabled = false;
                btnFindPatient.Enabled = false;
                txtPatientName.Focus();
            }
            else
            {
                txtRegNo.Enabled = true;
                btnFindPatient.Enabled = true;
                txtRegNo.Focus();
            }
        }

        private void cboDept_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDept.SelectedValue != null && int.TryParse(cboDept.SelectedValue.ToString(), out int deptId))
                LoadDoctors();
            else
                LoadDoctors();
        }

        private void dtpAppDate_ValueChanged(object sender, EventArgs e)
        {
            LoadAppointmentsGrid();
        }

        private void cboFilterDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAppointmentsGrid();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyGridSearchFilter();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointmentsGrid();
        }

        private void txtRegNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LookupPatientByRegNo(txtRegNo.Text);
            }
        }

        private void btnFindPatient_Click(object sender, EventArgs e)
        {
            LookupPatientByRegNo(txtRegNo.Text);
        }

        private void btnLookupDiag_Click(object sender, EventArgs e)
        {
            Form frmSetup = new EMR_Win.UI.Setting.Setting_Dental_Diagnosis();
            frmSetup.ShowDialog();
            Reload_List();
        }

        private void btnLookupProc_Click(object sender, EventArgs e)
        {
            Form frmSetup = new EMR_Win.UI.Setting.Setting_Dental_Procedure();
            frmSetup.ShowDialog();
            Reload_List();
        }

        private void btnPrintSlip_Click(object sender, EventArgs e)
        {
            if (!_editingAppId.HasValue)
            {
                MessageBox.Show("Save or select an appointment before printing the slip.", "Print Slip", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Hook your Crystal Report / RDLC appointment token print logic here using _editingAppId.Value
            MessageBox.Show($"Printing appointment slip for AppID: {_editingAppId.Value}", "Print Slip", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNew_Click(object sender, EventArgs e) => ResetForm();
        private void btnClear_Click(object sender, EventArgs e) => ResetForm();

        private void frmAppointmentEntry_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2: btnNew.PerformClick(); break;
                case Keys.F3: if (btnSave.Enabled) btnSave.PerformClick(); break;
                case Keys.F4: if (btnUpdate.Enabled) btnUpdate.PerformClick(); break;
                case Keys.F5: if (btnDelete.Enabled) btnDelete.PerformClick(); break;
                case Keys.F6: btnClear.PerformClick(); break;
            }
        }

        #endregion

        private void txtDiagCode_TextChanged(object sender, EventArgs e)
        {
            string strTmp = UtilitySql.fExecSql("Select DentalDiagID From Dental_Diagnosis_Master Where DiagCode='" + txtDiagCode.Text + "'");
            strTmp = strTmp != "" ? strTmp : "0";
            cboDiagnosis.SelectedValue = Convert.ToInt32(strTmp);
        }

        private void txtProcCode_TextChanged(object sender, EventArgs e)
        {
            string strTmp = UtilitySql.fExecSql("Select DentalProcID From Dental_Procedure_Master Where ProcCode='" + txtProcCode.Text + "'");
            strTmp = strTmp != "" ? strTmp : "0";
            cboDiagnosis.SelectedValue = Convert.ToInt32(strTmp);
        }
    }
}