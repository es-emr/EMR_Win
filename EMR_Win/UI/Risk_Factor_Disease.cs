using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class Risk_Factor_Disease : Form
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int WM_KEYDOWN = 0x0100;

        private DateTimePicker dtpExamDate;
        private int _examDateRowIndex = -1;
        private bool _isSettingExamDate = false;
        private bool _cancelExamDate = false;
        private bool _isExamCalendarOpen = false;

        private readonly int _initialDiseaseID = 0;
        private int _currentDiseaseID = 0;
        private bool _isLoading = false;
        private bool _isUpdatingExamCheck = false;

        BindingSource bsDiseases;
        DataTable dtDiseases;

        BindingSource bsExams;
        DataTable dtExams;

        public Risk_Factor_Disease() : this(0)
        {
        }

        public Risk_Factor_Disease(int selectedDiseaseID)
        {
            InitializeComponent();
            _initialDiseaseID = selectedDiseaseID;

            this.chkListLeft.SelectedIndexChanged += chkListLeft_SelectedIndexChanged;
            this.lblSaveClose.Click += btnSaveClose_Click;

            this.dgvExam.CurrentCellDirtyStateChanged += dgvExam_CurrentCellDirtyStateChanged;
            this.dgvExam.CellValueChanged += dgvExam_CellValueChanged;
            this.dgvExam.DataError += (s, e) => { e.ThrowException = false; };
        }

        public void Customize_Theme()
        {
            try
            {
                gPanelTop.Color1 = Color.FromArgb(75, 178, 249);
                gPanelTop.Color2 = Color.FromArgb(130, 220, 212);
                gPanelTop.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }

        }

        private void Risk_Factor_Disease_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Default_Load();
        }

        private string SafeSql(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.Length > maxLen) text = text.Substring(0, maxLen);
            return text.Replace("'", "''");
        }

        private void Default_Load()
        {
            _isLoading = true;
            try
            {
                int patientID = UtilitySystem.Sys_PatientID;
                int userID = UtilitySystem.Sys_UserID;
                this.txtPatientID.Text = patientID.ToString();

                UtilitySql.ExecSql("Delete From Risk_Factors_Exams_Tmp Where UserID = " + userID);

                string sqlDisease =
                    "Select d.DiseaseID, ISNULL(d.Name, '') As DiseaseName, " +
                    "  Case When Exists ( " +
                    "    Select 1 From Risk_Factors_Diseases rfd " +
                    "    Where rfd.PatientID=" + patientID + " And rfd.DiseaseID=d.DiseaseID And ISNULL(rfd.Deleted,0)=0 " +
                    "  ) Then 1 Else 0 End As IsSelected " +
                    "From Disease d " +
                    "Where ISNULL(d.Active, 0) <> 0 " +
                    "Order By d.Name";

                dtDiseases = UtilitySql.GetDataTable(sqlDisease, fillOptions.normal);
                bsDiseases = new BindingSource();
                bsDiseases.DataSource = dtDiseases;

                this.chkListLeft.DataSource = bsDiseases;
                this.chkListLeft.DisplayMember = "DiseaseName";
                this.chkListLeft.ValueMember = "DiseaseID";

                int firstCheckedIndex = -1;
                int targetIndex = -1;

                for (int i = 0; i < dtDiseases.Rows.Count; i++)
                {
                    int dID = Convert.ToInt32(dtDiseases.Rows[i]["DiseaseID"]);
                    bool isSelected = Convert.ToInt32(dtDiseases.Rows[i]["IsSelected"]) != 0;
                    this.chkListLeft.SetItemChecked(i, isSelected);

                    if (isSelected && firstCheckedIndex < 0) firstCheckedIndex = i;
                    if (_initialDiseaseID > 0 && dID == _initialDiseaseID) targetIndex = i;
                }

                this.dgvExam.AutoGenerateColumns = false;
                this.dgvETxtExamName.ReadOnly = true;
                this.dgvETxtDate.DefaultCellStyle.Format = "dd/MM/yyyy";

                this.dgvETxtDate.ReadOnly = true;
                Init_Exam_DatePicker();

                bsExams = new BindingSource();

                int selectIdx = targetIndex >= 0 ? targetIndex : (firstCheckedIndex >= 0 ? firstCheckedIndex : (dtDiseases.Rows.Count > 0 ? 0 : -1));
                if (selectIdx >= 0)
                {
                    this.chkListLeft.SelectedIndex = selectIdx;
                    _currentDiseaseID = Convert.ToInt32(dtDiseases.Rows[selectIdx]["DiseaseID"]);
                    this.txtDiseaseID.Text = _currentDiseaseID.ToString();
                }
            }
            finally
            {
                _isLoading = false;
            }

            if (_currentDiseaseID > 0)
            {
                Load_Exams_For_Disease(_currentDiseaseID);
            }
        }

        private void Init_Exam_DatePicker()
        {
            if (dtpExamDate != null) return;

            dtpExamDate = new DateTimePicker();
            dtpExamDate.Format = DateTimePickerFormat.Custom;
            dtpExamDate.CustomFormat = "dd/MM/yyyy";
            dtpExamDate.Font = new Font("Pyidaungsu", 9.5F);
            dtpExamDate.Visible = false;

            dtpExamDate.DropDown += (s, e) => { _isExamCalendarOpen = true; };
            dtpExamDate.ValueChanged += dtpExamDate_ValueChanged;
            dtpExamDate.CloseUp += dtpExamDate_CloseUp;
            dtpExamDate.Leave += (s, e) => dtpExamDate.Visible = false;
            dtpExamDate.KeyDown += dtpExamDate_KeyDown;

            this.dgvExam.Controls.Add(dtpExamDate);

            this.dgvExam.CellMouseDown += dgvExam_CellMouseDown;
            this.dgvExam.Scroll += (s, e) => dtpExamDate.Visible = false;
            this.dgvExam.ColumnWidthChanged += (s, e) => dtpExamDate.Visible = false;
        }

        private void dgvExam_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                this.dgvExam.Columns[e.ColumnIndex].Name != "dgvETxtDate")
            {
                if (dtpExamDate != null) dtpExamDate.Visible = false;
                return;
            }

            this.dgvExam.EndEdit();
            if (bsExams != null) bsExams.EndEdit();

            _examDateRowIndex = e.RowIndex;
            _cancelExamDate = false;
            _isExamCalendarOpen = false;

            this.dgvExam.CurrentCell = this.dgvExam.Rows[e.RowIndex].Cells[e.ColumnIndex];

            Rectangle rect = this.dgvExam.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            dtpExamDate.Bounds = rect;

            _isSettingExamDate = true;
            object cellVal = this.dgvExam.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
            if (cellVal != null && cellVal != DBNull.Value && DateTime.TryParse(cellVal.ToString(), out DateTime parsedDate))
            {
                dtpExamDate.Value = parsedDate;
            }
            else
            {
                dtpExamDate.Value = DateTime.Today;
            }
            _isSettingExamDate = false;

            this.BeginInvoke(new Action(() =>
            {
                if (_examDateRowIndex < 0) return;

                dtpExamDate.Visible = true;
                dtpExamDate.Focus();
                PostMessage(dtpExamDate.Handle, WM_KEYDOWN, (IntPtr)Keys.F4, IntPtr.Zero);
            }));
        }

        private void Apply_Exam_Date()
        {
            if (_cancelExamDate || _examDateRowIndex < 0 || _examDateRowIndex >= this.dgvExam.Rows.Count) return;

            DateTime picked = dtpExamDate.Value.Date;
            if (this.dgvExam.Rows[_examDateRowIndex].DataBoundItem is DataRowView drv)
            {
                drv["Date"] = picked;
                bsExams.EndEdit();
            }
            else
            {
                this.dgvExam.Rows[_examDateRowIndex].Cells["dgvETxtDate"].Value = picked;
            }

            this.dgvExam.Refresh();
        }

        private void dtpExamDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isSettingExamDate || _isExamCalendarOpen) return;
            Apply_Exam_Date();
        }

        private void dtpExamDate_CloseUp(object sender, EventArgs e)
        {
            _isExamCalendarOpen = false;
            if (!_cancelExamDate)
            {
                Apply_Exam_Date();
            }
            dtpExamDate.Visible = false;
        }

        private void dtpExamDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Apply_Exam_Date();
                dtpExamDate.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _cancelExamDate = true;
                dtpExamDate.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                // Date ပြန်ဖျက်ချင်ရင် Delete/Backspace နှိပ်ပြီး ရှင်းနိုင်ရန်
                if (_examDateRowIndex >= 0 && _examDateRowIndex < this.dgvExam.Rows.Count &&
                    this.dgvExam.Rows[_examDateRowIndex].DataBoundItem is DataRowView drv)
                {
                    drv["Date"] = DBNull.Value;
                    bsExams.EndEdit();
                    this.dgvExam.Refresh();
                }
                _cancelExamDate = true;
                dtpExamDate.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void Save_Current_Exam_Tmp()
        {
            if (dtpExamDate != null) dtpExamDate.Visible = false;

            if (_currentDiseaseID <= 0 || dtExams == null || bsExams == null) return;

            this.dgvExam.EndEdit();
            bsExams.EndEdit();

            UtilitySql.SaveData(
                "Select * From Risk_Factors_Exams_Tmp Where UserID=" + UtilitySystem.Sys_UserID + " And DiseaseID=" + _currentDiseaseID,
                dtExams);
        }



        private void Load_Exams_For_Disease(int diseaseID)
        {
            if (diseaseID <= 0)
            {
                this.dgvExam.DataSource = null;
                return;
            }

            int patientID = Convert.ToInt32(this.txtPatientID.Text);
            int consultID = UtilitySystem.Sys_ConsultID;
            int userID = UtilitySystem.Sys_UserID;

            string cnt = UtilitySql.fExecSql(
                "Select Count(*) From Risk_Factors_Exams_Tmp Where UserID=" + userID + " And DiseaseID=" + diseaseID);

            if (string.IsNullOrEmpty(cnt) || Convert.ToInt32(cnt) == 0)
            {
                string regNo = SafeSql(UtilitySql.fExecSql("Select ISNULL(RegNo,'') From Patient Where PatientID=" + patientID), 50);
                string strAdm = UtilitySql.fExecSql("Select ISNULL(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
                int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

                UtilitySql.ExecSql(
                    "Insert Into Risk_Factors_Exams_Tmp (AdmissionID, ConsultID, DiseaseID, ExamID, ExamName, NA, Nor, Abn, [Date], Note, Remark, Status, PatientID, RegNo, Deleted, UserID) " +
                    "Select " + admissionID + ", " + consultID + ", " + diseaseID + ", ExamID, ISNULL([Name], ''), 1, 0, 0, NULL, '', '', 0, " + patientID + ", '" + regNo + "', 0, " + userID + " " +
                    "From Exam_Test Where ISNULL(Active, 0) <> 0 Order By [Name]");

                UtilitySql.ExecSql(
                    "Update tmp Set " +
                    "  tmp.NA = ISNULL(src.NA, 0), " +
                    "  tmp.Nor = ISNULL(src.Nor, 0), " +
                    "  tmp.Abn = ISNULL(src.Abn, 0), " +
                    "  tmp.[Date] = src.[Date], " +
                    "  tmp.Note = ISNULL(src.Note, ''), " +
                    "  tmp.Remark = ISNULL(src.Remark, ''), " +
                    "  tmp.Status = ISNULL(src.Status, 0), " +
                    "  tmp.Lab = src.Lab " +
                    "From Risk_Factors_Exams_Tmp tmp " +
                    "Join Risk_Factors_Exams src On tmp.PatientID = src.PatientID And tmp.DiseaseID = src.DiseaseID And tmp.ExamID = src.ExamID " +
                    "Where tmp.PatientID=" + patientID + " And tmp.DiseaseID=" + diseaseID + " And ISNULL(src.Deleted, 0) = 0 And tmp.UserID=" + userID);
            }

            dtExams = UtilitySql.GetDataTable(
                "Select * From Risk_Factors_Exams_Tmp Where UserID=" + userID + " And DiseaseID=" + diseaseID + " Order By ExamName",
                fillOptions.normal);
            bsExams.DataSource = dtExams;
            this.dgvExam.DataSource = bsExams;
        }

      

        private void chkListLeft_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_isLoading || dtDiseases == null || e.Index < 0 || e.Index >= dtDiseases.Rows.Count) return;

            int diseaseID = Convert.ToInt32(dtDiseases.Rows[e.Index]["DiseaseID"]);
            if (diseaseID != _currentDiseaseID)
            {
                Save_Current_Exam_Tmp();
                _currentDiseaseID = diseaseID;
                this.txtDiseaseID.Text = _currentDiseaseID.ToString();
                Load_Exams_For_Disease(_currentDiseaseID);
            }
        }

        private void btnSaveClose_Click(object sender, EventArgs e)
        {
            try
            {
                Save_Current_Exam_Tmp();

                int patientID = Convert.ToInt32(this.txtPatientID.Text);
                int consultID = UtilitySystem.Sys_ConsultID;
                int userID = UtilitySystem.Sys_UserID;

                string regNo = SafeSql(UtilitySql.fExecSql("Select ISNULL(RegNo,'') From Patient Where PatientID=" + patientID), 50);
                string strAdm = UtilitySql.fExecSql("Select ISNULL(ADMISSION_ID,0) From Patient Where PatientID=" + patientID);
                int admissionID = int.TryParse(strAdm, out int adm) ? adm : 0;

                List<int> checkedDiseaseIDs = new List<int>();
                foreach (object item in this.chkListLeft.CheckedItems)
                {
                    if (item is DataRowView drv)
                    {
                        checkedDiseaseIDs.Add(Convert.ToInt32(drv["DiseaseID"]));
                    }
                }

                UtilitySql.ExecSql("Delete From Risk_Factors_Diseases_Tmp Where UserID=" + userID);

                if (checkedDiseaseIDs.Count == 0)
                {
                    UtilitySql.ExecSql(
                        "Update Risk_Factors_Diseases Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                        " Where PatientID=" + patientID + " And ISNULL(Deleted,0)=0");

                    UtilitySql.ExecSql(
                        "Update Risk_Factors_Exams Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                        " Where PatientID=" + patientID + " And ISNULL(Deleted,0)=0");
                }
                else
                {
                    string inClause = string.Join(",", checkedDiseaseIDs);

                    UtilitySql.ExecSql(
                        "Update Risk_Factors_Diseases Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                        " Where PatientID=" + patientID + " And ISNULL(Deleted,0)=0 And DiseaseID Not In (" + inClause + ")");

                    UtilitySql.ExecSql(
                        "Update Risk_Factors_Exams Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                        " Where PatientID=" + patientID + " And ISNULL(Deleted,0)=0 And DiseaseID Not In (" + inClause + ")");

                    foreach (int diseaseID in checkedDiseaseIDs)
                    {
                        UtilitySql.ExecSql(
                            "Insert Into Risk_Factors_Diseases_Tmp (AdmissionID, ConsultID, CreateDT, CreateUser, DiseaseID, Edited, OtherDesp, PatientID, RegNo, Deleted, UserID) " +
                            "Values (" + admissionID + ", " + consultID + ", getdate(), " + userID + ", " + diseaseID + ", 0, '', " + patientID + ", '" + regNo + "', 0, " + userID + ")");

                        string exists = UtilitySql.fExecSql(
                            "Select Count(*) From Risk_Factors_Diseases Where PatientID=" + patientID + " And DiseaseID=" + diseaseID);

                        if (!string.IsNullOrEmpty(exists) && Convert.ToInt32(exists) > 0)
                        {
                            UtilitySql.ExecSql(
                                "Update Risk_Factors_Diseases Set ConsultID=" + consultID + ", Edited=1, EditDT=getdate(), EditUser=" + userID + ", Deleted=0, DeleteDT=NULL, DeleteUser=NULL " +
                                "Where PatientID=" + patientID + " And DiseaseID=" + diseaseID);
                        }
                        else
                        {
                            UtilitySql.ExecSql(
                                "Insert Into Risk_Factors_Diseases (AdmissionID, ConsultID, CreateDT, CreateUser, DiseaseID, Edited, OtherDesp, PatientID, RegNo, Deleted) " +
                                "Values (" + admissionID + ", " + consultID + ", getdate(), " + userID + ", " + diseaseID + ", 0, '', " + patientID + ", '" + regNo + "', 0)");
                        }

                        string hasExamTmp = UtilitySql.fExecSql(
                            "Select Count(*) From Risk_Factors_Exams_Tmp Where UserID=" + userID + " And DiseaseID=" + diseaseID);

                        if (!string.IsNullOrEmpty(hasExamTmp) && Convert.ToInt32(hasExamTmp) > 0)
                        {
                            UtilitySql.ExecSql(
                                "Update Risk_Factors_Exams Set Deleted=1, DeleteDT=getdate(), DeleteUser=" + userID +
                                " Where PatientID=" + patientID + " And DiseaseID=" + diseaseID + " And ISNULL(Deleted,0)=0");

                            UtilitySql.ExecSql(
                                "Insert Into Risk_Factors_Exams (Abn, AdmissionID, ConsultID, DiseaseID, [Date], ExamID, ExamName, Lab, NA, Nor, Note, PatientID, RegNo, Remark, Status, Deleted) " +
                                "Select ISNULL(Abn,0), AdmissionID, ConsultID, DiseaseID, [Date], ExamID, ExamName, Lab, ISNULL(NA,0), ISNULL(Nor,0), Note, PatientID, RegNo, Remark, Status, 0 " +
                                "From Risk_Factors_Exams_Tmp " +
                                "Where UserID=" + userID + " And DiseaseID=" + diseaseID +
                                " And (ISNULL(Nor,0)=1 Or ISNULL(Abn,0)=1 Or ISNULL(Note,'')<>'' Or ISNULL(Remark,'')<>'')");
                        }
                    }
                }

                MessageBox.Show("Save Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkListLeft_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || this.chkListLeft.SelectedIndex < 0) return;

            if (this.chkListLeft.SelectedItem is DataRowView drv)
            {
                int newDiseaseID = Convert.ToInt32(drv["DiseaseID"]);
                if (newDiseaseID == _currentDiseaseID) return;

                Save_Current_Exam_Tmp();
                _currentDiseaseID = newDiseaseID;
                this.txtDiseaseID.Text = _currentDiseaseID.ToString();
                Load_Exams_For_Disease(_currentDiseaseID);
            }
        }

        private void dgvExam_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (!this.dgvExam.IsCurrentCellDirty || this.dgvExam.CurrentCell == null) return;

            string colName = this.dgvExam.Columns[this.dgvExam.CurrentCell.ColumnIndex].Name;
            if (colName == "dgvEChkNA" || colName == "dgvEChkNor" || colName == "dgvEChkAbn")
            {
                this.dgvExam.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvExam_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isUpdatingExamCheck || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = this.dgvExam.Columns[e.ColumnIndex].Name;
            if (colName != "dgvEChkNA" && colName != "dgvEChkNor" && colName != "dgvEChkAbn") return;

            DataGridViewRow row = this.dgvExam.Rows[e.RowIndex];
            bool isChecked = row.Cells[e.ColumnIndex].Value != null &&
                             row.Cells[e.ColumnIndex].Value != DBNull.Value &&
                             Convert.ToBoolean(row.Cells[e.ColumnIndex].Value);

            if (!isChecked) return;

            _isUpdatingExamCheck = true;
            try
            {
                if (colName != "dgvEChkNA") row.Cells["dgvEChkNA"].Value = false;
                if (colName != "dgvEChkNor") row.Cells["dgvEChkNor"].Value = false;
                if (colName != "dgvEChkAbn") row.Cells["dgvEChkAbn"].Value = false;

                if ((colName == "dgvEChkNor" || colName == "dgvEChkAbn") &&
                    (row.Cells["dgvETxtDate"].Value == null || row.Cells["dgvETxtDate"].Value == DBNull.Value || string.IsNullOrWhiteSpace(row.Cells["dgvETxtDate"].Value.ToString())))
                {
                    row.Cells["dgvETxtDate"].Value = DateTime.Today;
                }
            }
            finally
            {
                _isUpdatingExamCheck = false;
            }
        }
    }
}
