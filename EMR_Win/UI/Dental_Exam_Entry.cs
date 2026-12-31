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
    public partial class Dental_Exam_Entry : Form
    {
        private readonly Medical_Record_Dental _parent;

        private int _patientId;
        private int _consultId;
        private int _doctorId;
        private int _examId;
        private int _tempRowSeq = -1;

        private DataTable _dtProcedures;
        private DataTable _dtExamItems;
        private readonly List<string> _selectedTeeth = new List<string>();
        private readonly List<Button> _toothButtons = new List<Button>();
        private readonly Dictionary<string, Label> _toothLabels = new Dictionary<string, Label>(StringComparer.OrdinalIgnoreCase);
        private DataRow _editingRow;
        private bool _isLoadingRowToEntry;
        private bool _isLoadingDoctors;

        // Status Color Icons for Grid
        private readonly Bitmap _iconDone;
        private readonly Bitmap _iconPlan;
        private readonly Bitmap _iconRec;

        // Selection & Status BackColors
        private readonly Color _selectionFillColor = Color.FromArgb(147, 197, 253);   // Clear selection BackColor
        private readonly Color _completedFillColor = Color.FromArgb(198, 246, 213);   // Done / Completed
        
        private readonly Color _recommendedFillColor = Color.FromArgb(219, 234, 254); // Rec / Recommended

        private readonly Color _plannedFillColor = Color.FromArgb(250, 204, 21);     // Bright Yellow for Planned

        private readonly Dictionary<string, string> _toothStatuses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public void Customize_Theme()
        {
            try
            {
                pnlHeader.Color1 = Color.CadetBlue;
                pnlHeader.Color2 = Color.Azure;
                pnlHeader.Angle = 260f;

                pnlChartArea.Color1 = Color.Azure;
                pnlChartArea.Color2 = Color.CadetBlue;
                pnlChartArea.Angle = 90f;

                pnlEntryArea.Color1 = Color.Azure;
                pnlEntryArea.Color2 = Color.CadetBlue;
                pnlEntryArea.Angle = 90f;

                pnlGridArea.Color1 = Color.Azure;
                pnlGridArea.Color2 = Color.CadetBlue;
                pnlGridArea.Angle = 90f;

                pnlClinicalNotes.Color1 = Color.Azure;
                pnlClinicalNotes.Color2 = Color.CadetBlue;
                pnlClinicalNotes.Angle = 90f;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, UtilitySystem.Msg_Title);
            }
        }

        public Dental_Exam_Entry(Medical_Record_Dental parent)
        {
            _iconDone = CreateStatusCircleIcon(Color.FromArgb(34, 197, 94));   // Green: Done / Completed
            _iconPlan = CreateStatusCircleIcon(Color.FromArgb(245, 158, 11));  // Amber: Plan / Planned
            _iconRec = CreateStatusCircleIcon(Color.FromArgb(37, 99, 235));    // Blue:  Rec / Recommended

            InitializeComponent();
            _parent = parent;
            WireEvents();
        }

        public Dental_Exam_Entry(int patientId, int consultId, int doctorId, int examId = 0)
            : this((Medical_Record_Dental)null)
        {
            _patientId = patientId;
            _consultId = consultId;
            _doctorId = doctorId;
            _examId = examId;
        }

        private Bitmap CreateStatusCircleIcon(Color fillColor)
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (SolidBrush br = new SolidBrush(fillColor))
                {
                    g.FillEllipse(br, 2, 2, 12, 12);
                }
                using (Pen pen = new Pen(Color.FromArgb(60, 60, 60), 1f))
                {
                    g.DrawEllipse(pen, 2, 2, 12, 12);
                }
            }
            return bmp;
        }

        public void SetContext(int patientId, int consultId, int doctorId, int examId = 0)
        {
            _patientId = patientId;
            _consultId = consultId;
            _doctorId = doctorId;
            _examId = examId;

            LoadPatientInfo();
            SelectDoctorInCombo(_doctorId);
            LoadPatientAndHistory();
            if (_examId > 0)
                LoadExistingExam(_examId);
        }

        private void WireEvents()
        {
            this.Load -= Dental_Exam_Entry_Load;
            this.Load += Dental_Exam_Entry_Load;

            this.pnlArchCanvas.Resize -= pnlArchCanvas_Resize;
            this.pnlArchCanvas.Resize += pnlArchCanvas_Resize;

            this.chkPrimaryTeeth.CheckedChanged -= chkPrimaryTeeth_CheckedChanged;
            this.chkPrimaryTeeth.CheckedChanged += chkPrimaryTeeth_CheckedChanged;

            this.cboDoctor.SelectedIndexChanged -= cboDoctor_SelectedIndexChanged;
            this.cboDoctor.SelectedIndexChanged += cboDoctor_SelectedIndexChanged;

            this.btnAddToChart.Click -= btnAddToChart_Click;
            this.btnAddToChart.Click += btnAddToChart_Click;

            this.btnUpdateRow.Click -= btnUpdateRow_Click;
            this.btnUpdateRow.Click += btnUpdateRow_Click;

            this.btnRemoveItem.Click -= btnRemoveItem_Click;
            this.btnRemoveItem.Click += btnRemoveItem_Click;

            this.btnSaveDraft.Click -= btnSaveDraft_Click;
            this.btnSaveDraft.Click += btnSaveDraft_Click;

            this.btnFinalize.Click -= btnFinalize_Click;
            this.btnFinalize.Click += btnFinalize_Click;

            this.btnPrescription.Click -= btnPrescription_Click;
            this.btnPrescription.Click += btnPrescription_Click;

            this.cboProcedure.SelectedIndexChanged -= cboProcedure_SelectedIndexChanged;
            this.cboProcedure.SelectedIndexChanged += cboProcedure_SelectedIndexChanged;

            this.dgvExamItems.CellPainting -= dgvExamItems_CellPainting;
            this.dgvExamItems.CellPainting += dgvExamItems_CellPainting;

            this.dgvExamItems.SelectionChanged -= dgvExamItems_SelectionChanged;
            this.dgvExamItems.SelectionChanged += dgvExamItems_SelectionChanged;

            this.dgvExamItems.CellClick -= dgvExamItems_CellClick;
            this.dgvExamItems.CellClick += dgvExamItems_CellClick;

            this.dgvExamItems.CellValueChanged -= dgvExamItems_CellValueChanged;
            this.dgvExamItems.CellValueChanged += dgvExamItems_CellValueChanged;

            this.dgvExamItems.UserDeletedRow -= dgvExamItems_UserDeletedRow;
            this.dgvExamItems.UserDeletedRow += dgvExamItems_UserDeletedRow;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //this.Close();
        }

        private void Dental_Exam_Entry_Load(object sender, EventArgs e)
        {
            Customize_Theme();
            Reload_Data();
        }

        private void Clear_Exam_Data()
        {
            txtToothCode.Text = string.Empty;
            txtSurfaces.Text = string.Empty;
            cboDiagnosis.SelectedIndex = -1;
            cboProcedure.SelectedIndex = -1;
            cboItemStatus.SelectedIndex = -1;
            txtFee.Text = string.Empty;
            txtItemNotes.Text = string.Empty;

            txtChiefComplaint.Text = string.Empty;
            txtClinicalFindings.Text = string.Empty;
            txtHistory.Text = string.Empty;
        }

        private void LoadPatientInfo()
        {
            if (UtilitySystem.Sys_PatientID > 0)
                _patientId = UtilitySystem.Sys_PatientID;

            lblPatientInfo.Text = "PATIENT: " + UtilitySystem.Sys_PatientName + " | ID: " + UtilitySystem.Sys_SelectedRegNo + " | Sex: " + UtilitySystem.Sys_SelectedGender;
        }

        private void Reload_Data()
        {
            LoadPatientInfo();
            LoadVisitInfo();

            if ((txtConsultID.Text == "0") || (txtConsultID.Text == ""))
            {
                pnlChartArea.Enabled = false;
                pnlEntryArea.Enabled = false;
                pnlGridArea.Enabled = false;
                pnlClinicalNotes.Enabled = false;
            }
            else
            {
                pnlChartArea.Enabled = true;
                pnlEntryArea.Enabled = true;
                pnlGridArea.Enabled = true;
                pnlClinicalNotes.Enabled = true;

                LayoutArchTeeth();
                InitItemsTable();
                LoadLookups();
                LoadDoctors();
                LoadPatientAndHistory();

                if (_examId <= 0 && _consultId > 0)
                {
                    string foundExamId = UtilitySql.fExecSql(
                        "SELECT TOP 1 ExamId FROM Dental_Exam WHERE ConsultID = " + _consultId + " ORDER BY ExamId DESC"
                    );
                    if (int.TryParse(foundExamId, out int parsedExamId) && parsedExamId > 0)
                        _examId = parsedExamId;
                }

                if (_examId > 0)
                {
                    LoadExistingExam(_examId);
                }
                else
                {
                    cboDiagnosis.SelectedIndex = -1;
                    cboProcedure.SelectedIndex = -1;
                    cboItemStatus.SelectedIndex = -1;
                }
            }
        }

        private void LoadVisitInfo()
        {
            _consultId = UtilitySystem.Sys_ConsultID;
            txtConsultID.Text = UtilitySystem.Sys_ConsultID.ToString();
            txtConsultNo.Text = UtilitySystem.Sys_ConsultNo;
            string strTmp;
            strTmp = UtilitySql.fExecSql("Select CDate From Consult_His Where ConsultID=" + txtConsultID.Text);
            strTmp = strTmp != "" ? strTmp : DateTime.Today.ToString("dd-MMM-yyyy");
            dtpExamDate.Value = Convert.ToDateTime(strTmp);
        }

        private void LoadDoctors()
        {
            _isLoadingDoctors = true;
            try
            {
                DataTable dtDoc = UtilitySql.GetDataTable(
                    "Select Person_ID, Person_Name From Person Where IsNull(Active,0)<>0 And Isnull(Is_Doctor,0)<>0 Order By Person_Name",
                    fillOptions.normal
                );

                if (dtDoc.Rows.Count > 0)
                {
                    cboDoctor.DisplayMember = "Person_Name";
                    cboDoctor.ValueMember = "Person_ID";
                    cboDoctor.DataSource = dtDoc;
                    SelectDoctorInCombo(_doctorId);
                }
            }
            catch
            {
                // Keep dropdown usable if Doctor lookup fails
            }
            finally
            {
                _isLoadingDoctors = false;
            }
        }

        private void SelectDoctorInCombo(int doctorId)
        {
            if (cboDoctor.DataSource == null || doctorId <= 0) return;

            _isLoadingDoctors = true;
            try
            {
                cboDoctor.SelectedValue = doctorId;
            }
            finally
            {
                _isLoadingDoctors = false;
            }
        }

        private void cboDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDoctors) return;
            if (cboDoctor.SelectedValue != null && int.TryParse(cboDoctor.SelectedValue.ToString(), out int docId))
            {
                _doctorId = docId;
            }
        }

        private void pnlArchCanvas_Resize(object sender, EventArgs e)
        {
            List<string> prevSelected = new List<string>(_selectedTeeth);
            LayoutArchTeeth();
            _selectedTeeth.Clear();
            foreach (string code in prevSelected)
            {
                if (FindToothButton(code) != null)
                    _selectedTeeth.Add(code);
            }
            RefreshToothChartHighlights();
        }

        private void chkPrimaryTeeth_CheckedChanged(object sender, EventArgs e)
        {
            _selectedTeeth.Clear();
            txtToothCode.Clear();
            LayoutArchTeeth();
            RefreshToothChartHighlights();
        }

        private void LayoutArchTeeth()
        {
            if (pnlArchCanvas == null || pnlArchCanvas.Width < 180 || pnlArchCanvas.Height < 320)
                return;

            bool isPrimary = chkPrimaryTeeth != null && chkPrimaryTeeth.Checked;

            string[] upperLeft = isPrimary
                ? new[] { "A", "B", "C", "D", "E" }
                : new[] { "1", "2", "3", "4", "5", "6", "7", "8" };

            string[] upperRight = isPrimary
                ? new[] { "F", "G", "H", "I", "J" }
                : new[] { "9", "10", "11", "12", "13", "14", "15", "16" };

            string[] lowerLeft = isPrimary
                ? new[] { "T", "S", "R", "Q", "P" }
                : new[] { "32", "31", "30", "29", "28", "27", "26", "25" };

            string[] lowerRight = isPrimary
                ? new[] { "O", "N", "M", "L", "K" }
                : new[] { "24", "23", "22", "21", "20", "19", "18", "17" };

            foreach (Button b in _toothButtons)
            {
                b.Click -= ToothButton_Click;
                if (b.BackgroundImage != null && b.BackgroundImage != GetToothResourceImage(true, true, 0, 1))
                {
                    // Disposed safely below if needed
                }
                b.Dispose();
            }
            _toothButtons.Clear();

            foreach (Label lbl in _toothLabels.Values)
            {
                lbl.Dispose();
            }
            _toothLabels.Clear();
            pnlArchCanvas.Controls.Clear();

            int w = pnlArchCanvas.ClientSize.Width;
            int h = pnlArchCanvas.ClientSize.Height;
            int btnSize = 22;
            int labelW = 74;
            int labelH = 15;

            int leftX = Math.Max(labelW + 8, (w / 2) - btnSize - 38);
            int rightX = Math.Min(w - btnSize - labelW - 8, (w / 2) + 38);
            int centerX = (w - btnSize) / 2;

            // Upper arch
            int upperTopY = labelH + 12;
            int upperBottomY = (h / 2) - btnSize - 24;
            int upperCount = upperLeft.Length;

            for (int i = 0; i < upperCount; i++)
            {
                double progress = upperCount > 1 ? (double)i / (upperCount - 1) : 1.0;
                int y = (int)Math.Round(upperBottomY - (progress * (upperBottomY - upperTopY)));

                double curveFactor = Math.Pow(progress, 1.35);
                int xL = (int)Math.Round(leftX + ((centerX - 16 - leftX) * curveFactor));
                int xR = (int)Math.Round(rightX - ((rightX - (centerX + 16)) * curveFactor));

                AddToothWithSideLabel(upperLeft[i], xL, y, btnSize, labelW, labelH, placeLabelLeft: true, isUpperArch: true, index: i, total: upperCount * 2);
                AddToothWithSideLabel(upperRight[i], xR, y, btnSize, labelW, labelH, placeLabelLeft: false, isUpperArch: true, index: (upperCount * 2) - 1 - i, total: upperCount * 2);
            }

            // Lower arch
            int lowerTopY = (h / 2) + 24;
            int lowerBottomY = h - btnSize - labelH - 22;
            int lowerCount = lowerLeft.Length;

            for (int i = 0; i < lowerCount; i++)
            {
                double progress = lowerCount > 1 ? (double)i / (lowerCount - 1) : 1.0;
                int y = (int)Math.Round(lowerTopY + (progress * (lowerBottomY - lowerTopY)));

                double curveFactor = Math.Pow(progress, 1.35);
                int xL = (int)Math.Round(leftX + ((centerX - 16 - leftX) * curveFactor));
                int xR = (int)Math.Round(rightX - ((rightX - (centerX + 16)) * curveFactor));

                AddToothWithSideLabel(lowerLeft[i], xL, y, btnSize, labelW, labelH, placeLabelLeft: true, isUpperArch: false, index: i, total: lowerCount * 2);
                AddToothWithSideLabel(lowerRight[i], xR, y, btnSize, labelW, labelH, placeLabelLeft: false, isUpperArch: false, index: (lowerCount * 2) - 1 - i, total: lowerCount * 2);
            }
        }

        private void AddToothWithSideLabel(string toothCode, int x, int y, int btnSize, int labelW, int labelH, bool placeLabelLeft, bool isUpperArch, int index, int total)
        {
            Image baseImg = GetToothResourceImage(isUpperArch, placeLabelLeft, index, total);
            float tiltAngle = GetArchTiltAngle(isUpperArch, placeLabelLeft, index, total);
            Image angledImg = RotateToothImage(baseImg, tiltAngle) ?? baseImg;

            Button btn = new Button
            {
                Text = string.Empty,
                Tag = toothCode,
                Location = new Point(x, y),
                Width = btnSize,
                Height = btnSize,
                BackColor = Color.Transparent,
                BackgroundImage = angledImg,
                BackgroundImageLayout = ImageLayout.Zoom,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 242, 254);
            btn.FlatAppearance.MouseDownBackColor = _selectionFillColor;
            btn.Click += ToothButton_Click;

            bool isTopCenter = isUpperArch && (toothCode == "8" || toothCode == "E");
            bool isBottomCenter = !isUpperArch && (toothCode == "25" || toothCode == "P");

            int lblX;
            int lblY;
            ContentAlignment align;

            if (isTopCenter)
            {
                lblX = Math.Max(2, Math.Min(pnlArchCanvas.ClientSize.Width - labelW - 2, x + (btnSize - labelW) / 2));
                lblY = Math.Max(2, y - labelH - 2);
                align = ContentAlignment.MiddleCenter;
            }
            else if (isBottomCenter)
            {
                lblX = Math.Max(2, Math.Min(pnlArchCanvas.ClientSize.Width - labelW - 2, x + (btnSize - labelW) / 2));
                lblY = Math.Min(pnlArchCanvas.ClientSize.Height - labelH - 2, y + btnSize + 2);
                align = ContentAlignment.MiddleCenter;
            }
            else
            {
                lblX = placeLabelLeft
                    ? Math.Max(2, x - labelW - 4)
                    : Math.Min(pnlArchCanvas.ClientSize.Width - labelW - 2, x + btnSize + 4);
                lblY = y + ((btnSize - labelH) / 2);
                align = placeLabelLeft ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            }

            Label lbl = new Label
            {
                Text = toothCode + "-Occlusal",
                Location = new Point(lblX, lblY),
                Width = labelW,
                Height = labelH,
                Font = new Font("Segoe UI", 7.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                TextAlign = align
            };

            _toothButtons.Add(btn);
            _toothLabels[toothCode] = lbl;
            pnlArchCanvas.Controls.Add(btn);
            pnlArchCanvas.Controls.Add(lbl);
        }

        private float GetArchTiltAngle(bool isUpper, bool placeLabelLeft, int index, int total)
        {
            int half = Math.Max(1, total / 2);
            int posFromCenter = placeLabelLeft
                ? Math.Max(0, (half - 1) - index)
                : Math.Max(0, index - half);

            double ratio = half > 1 ? (double)posFromCenter / (half - 1) : 0;
            float maxAngle = 68f;
            float mag = (float)(Math.Pow(ratio, 0.85) * maxAngle);

            if (isUpper)
                return placeLabelLeft ? -mag : mag;
            else
                return placeLabelLeft ? mag : -mag;
        }

        private Image RotateToothImage(Image src, float angleDegrees)
        {
            if (src == null) return null;

            Bitmap bmp = new Bitmap(src.Width, src.Height);
            bmp.SetResolution(src.HorizontalResolution, src.VerticalResolution);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                g.TranslateTransform(bmp.Width / 2f, bmp.Height / 2f);
                g.RotateTransform(angleDegrees);
                g.TranslateTransform(-bmp.Width / 2f, -bmp.Height / 2f);

                g.DrawImage(src, 0, 0, src.Width, src.Height);
            }

            return bmp;
        }

        private Image GetToothResourceImage(bool isUpper, bool placeLabelLeft, int index, int total)
        {
            int half = Math.Max(1, total / 2);
            int posFromCenter = placeLabelLeft
                ? Math.Max(0, (half - 1) - index)
                : Math.Max(0, index - half);

            double ratio = half > 1 ? (double)posFromCenter / (half - 1) : 0;

            string kind;
            if (ratio <= 0.18)
                kind = "incisor";
            else if (ratio <= 0.36)
                kind = "canine";
            else if (ratio <= 0.65)
                kind = "premolar";
            else
                kind = "molar";

            return CreateProceduralToothImage(kind, 64);
        }

        private Image CreateProceduralToothImage(string kind, int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (SolidBrush fillBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (Pen borderPen = new Pen(Color.FromArgb(30, 41, 59), 4.5f))   // #1E293B
                using (Pen groovePen = new Pen(Color.FromArgb(71, 85, 105), 2.8f))  // #475569
                {
                    borderPen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                    int pad = 6;
                    int w = size - (pad * 2);
                    int h = size - (pad * 2);
                    int cx = size / 2;
                    int cy = size / 2;

                    if (kind == "molar")
                    {
                        g.FillRectangle(fillBrush, pad, pad + 2, w, h - 4);
                        g.DrawRectangle(borderPen, pad, pad + 2, w, h - 4);
                        g.DrawLine(groovePen, cx - 11, cy, cx + 11, cy);
                        g.DrawLine(groovePen, cx, cy - 10, cx, cy + 10);
                    }
                    else if (kind == "premolar")
                    {
                        g.FillEllipse(fillBrush, pad + 2, pad + 1, w - 4, h - 2);
                        g.DrawEllipse(borderPen, pad + 2, pad + 1, w - 4, h - 2);
                        g.DrawLine(groovePen, cx - 8, cy, cx + 8, cy);
                    }
                    else if (kind == "canine")
                    {
                        Point[] pts =
                        {
                            new Point(cx, pad + 1),
                            new Point(size - pad - 2, cy - 3),
                            new Point(size - pad - 5, size - pad - 1),
                            new Point(pad + 5, size - pad - 1),
                            new Point(pad + 2, cy - 3)
                        };
                        g.FillPolygon(fillBrush, pts);
                        g.DrawPolygon(borderPen, pts);
                        g.DrawLine(groovePen, cx, cy - 6, cx, cy + 8);
                    }
                    else // incisor
                    {
                        g.FillRectangle(fillBrush, pad + 4, pad, w - 8, h);
                        g.DrawRectangle(borderPen, pad + 4, pad, w - 8, h);
                        g.DrawLine(groovePen, cx - 6, cy, cx + 6, cy);
                    }
                }
            }
            return bmp;
        }

        private void ToothButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn) || !(btn.Tag is string toothCode))
                return;

            bool multiSelect = (ModifierKeys & Keys.Control) == Keys.Control;
            if (!multiSelect)
            {
                bool alreadyOnlySelected = _selectedTeeth.Count == 1 &&
                    _selectedTeeth.Any(t => string.Equals(t, toothCode, StringComparison.OrdinalIgnoreCase));

                _selectedTeeth.Clear();
                if (!alreadyOnlySelected)
                    _selectedTeeth.Add(toothCode);
            }
            else
            {
                int existingIdx = _selectedTeeth.FindIndex(t => string.Equals(t, toothCode, StringComparison.OrdinalIgnoreCase));
                if (existingIdx >= 0)
                    _selectedTeeth.RemoveAt(existingIdx);
                else
                    _selectedTeeth.Add(toothCode);
            }

            txtToothCode.Text = string.Join(", ", _selectedTeeth);
            RefreshToothVisualStates();
        }

        public void SetToothStatusColor(string toothCode, string status)
        {
            if (string.IsNullOrWhiteSpace(toothCode)) return;

            if (string.IsNullOrWhiteSpace(status))
                _toothStatuses.Remove(toothCode);
            else
                _toothStatuses[toothCode] = status.Trim();

            RefreshToothVisualStates();
        }

        private void RefreshToothVisualStates()
        {
            Dictionary<string, (string Status, string Surf)> itemMap =
                new Dictionary<string, (string Status, string Surf)>(StringComparer.OrdinalIgnoreCase);

            if (_dtExamItems != null)
            {
                foreach (DataRow row in _dtExamItems.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;

                    string tCode = row["ToothCode"]?.ToString().Trim();
                    if (string.IsNullOrEmpty(tCode)) continue;

                    string tSurf = row["Surfaces"]?.ToString().Trim() ?? "";
                    string tStatus = row["ItemStatus"]?.ToString().Trim() ?? "";
                    itemMap[tCode] = (tStatus, tSurf);
                }
            }

            foreach (Button btn in _toothButtons)
            {
                string code = btn.Tag as string;
                if (string.IsNullOrEmpty(code)) continue;

                bool isSelected = _selectedTeeth.Any(t => string.Equals(t, code, StringComparison.OrdinalIgnoreCase));

                string status = "";
                string surf = "";

                if (itemMap.TryGetValue(code, out var info))
                {
                    status = info.Status;
                    surf = info.Surf;
                }
                else
                {
                    _toothStatuses.TryGetValue(code, out status);
                }

                Color btnBack = Color.Transparent;
                Color lblColor = Color.FromArgb(55, 65, 81);
                string lblText = !string.IsNullOrEmpty(surf) ? $"{code}-{surf}" : $"{code}-Occlusal";

                if (!string.IsNullOrEmpty(status))
                {
                    if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) || status.Equals("Done", StringComparison.OrdinalIgnoreCase))
                    {
                        btnBack = _completedFillColor;
                        lblColor = Color.FromArgb(21, 128, 61);
                    }
                    else if (status.Equals("Planned", StringComparison.OrdinalIgnoreCase) || status.Equals("Plan", StringComparison.OrdinalIgnoreCase))
                    {
                        btnBack = _plannedFillColor;
                        lblColor = Color.FromArgb(133, 77, 14);
                    }
                    else if (status.Equals("Recommended", StringComparison.OrdinalIgnoreCase) || status.Equals("Rec", StringComparison.OrdinalIgnoreCase))
                    {
                        btnBack = _recommendedFillColor;
                        lblColor = Color.FromArgb(29, 78, 216);
                    }
                }

                btn.BackColor = btnBack;

                if (isSelected)
                {
                    btn.BackColor = _selectionFillColor;
                    lblColor = Color.FromArgb(30, 64, 175);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
                    btn.FlatAppearance.BorderSize = 1;
                }
                else
                {
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.BorderColor = Color.Empty;
                }

                if (_toothLabels.TryGetValue(code, out Label lbl))
                {
                    lbl.Text = lblText;
                    lbl.ForeColor = lblColor;
                }
            }
        }

        private void RefreshToothChartHighlights()
        {
            RefreshToothVisualStates();
        }

        private void ResetToothStyle(Button btn)
        {
            btn.BackColor = Color.Transparent;
            btn.FlatAppearance.BorderSize = 0;
        }

        private Button FindToothButton(string toothCode)
        {
            foreach (Button b in _toothButtons)
            {
                if (string.Equals(b.Tag?.ToString(), toothCode, StringComparison.OrdinalIgnoreCase))
                    return b;
            }
            return null;
        }

        private void dgvExamItems_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvExamItems.Columns[e.ColumnIndex].Name == "colStatus")
            {
                e.PaintBackground(e.CellBounds, true);

                string rawStatus = e.FormattedValue?.ToString().Trim() ?? "";
                string displayText;
                Bitmap icon;

                if (rawStatus.Equals("Completed", StringComparison.OrdinalIgnoreCase) || rawStatus.Equals("Done", StringComparison.OrdinalIgnoreCase))
                {
                    displayText = "Done";
                    icon = _iconDone;
                }
                else if (rawStatus.Equals("Planned", StringComparison.OrdinalIgnoreCase) || rawStatus.Equals("Plan", StringComparison.OrdinalIgnoreCase))
                {
                    displayText = "Plan";
                    icon = _iconPlan;
                }
                else
                {
                    displayText = "Rec";
                    icon = _iconRec;
                }

                int iconSize = 14;
                int iconX = e.CellBounds.Left + 6;
                int iconY = e.CellBounds.Top + (e.CellBounds.Height - iconSize) / 2;

                if (icon != null)
                    e.Graphics.DrawImage(icon, iconX, iconY, iconSize, iconSize);

                Rectangle textRect = new Rectangle(
                    iconX + iconSize + 5,
                    e.CellBounds.Top,
                    Math.Max(10, e.CellBounds.Width - (iconX + iconSize + 7 - e.CellBounds.Left)),
                    e.CellBounds.Height
                );

                TextRenderer.DrawText(
                    e.Graphics,
                    displayText,
                    e.CellStyle.Font ?? dgvExamItems.Font,
                    textRect,
                    e.CellStyle.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left
                );

                e.Handled = true;
            }
        }

        private void LoadLookups()
        {
            cboItemStatus.Items.Clear();
            cboItemStatus.Items.AddRange(new object[] { "Planned", "Completed", "Recommended" });
            cboItemStatus.SelectedIndex = 0;

            UtilitySql.FillCombo(
                cboDiagnosis,
                "DiagCode",
                "DiagDisplay",
                "SELECT DiagCode, DiagCode + ' - ' + DiagName AS DiagDisplay FROM Dental_Diagnosis_Master ORDER BY DiagCode"
            );

            _dtProcedures = UtilitySql.GetDataTable(
                "SELECT ProcCode, ProcName, DefaultFee, (ProcCode + ' - ' + ProcName) AS ProcDisplay FROM Dental_Procedure_Master ORDER BY ProcCode",
                fillOptions.normal
            );

            cboProcedure.DisplayMember = "ProcDisplay";
            cboProcedure.ValueMember = "ProcCode";
            cboProcedure.DataSource = _dtProcedures;
        }

        private void cboProcedure_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingRowToEntry) return;

            if (cboProcedure.SelectedItem is DataRowView row && _dtProcedures != null && _dtProcedures.Columns.Contains("DefaultFee"))
            {
                txtFee.Text = row["DefaultFee"] != DBNull.Value
                    ? Convert.ToDecimal(row["DefaultFee"]).ToString("0.00")
                    : "0.00";
            }
        }

        private void LoadPatientAndHistory()
        {
            if (_patientId <= 0)
            {
                lblVisitInfo.Text = "Visit: -";
                txtHistory.Text = string.Empty;
                return;
            }

            DataTable dtPat = UtilitySql.GetDataTable(
                "SELECT TOP 1 * FROM Patient WHERE PatientId = " + _patientId,
                fillOptions.normal
            );

            if (dtPat.Rows.Count > 0)
            {
                DataRow r = dtPat.Rows[0];
                if (dtPat.Columns.Contains("Allergy") && !string.IsNullOrWhiteSpace(r["Allergy"].ToString()))
                    lblAlert.Text = "ALERTS: " + r["Allergy"].ToString();
                else
                    lblAlert.Text = "ALERTS: None";
            }

            lblVisitInfo.Text = $"Visit: {_consultId}";

            DataTable dtHist = UtilitySql.GetDataTable(
                "SELECT TOP 10 CONVERT(varchar(10), ExamDate, 120) AS ExamDt, ChiefComplaint, ClinicalFindings " +
                "FROM Dental_Exam WHERE PatientId = " + _patientId + " ORDER BY ExamDate DESC",
                fillOptions.normal
            );

            StringBuilder sb = new StringBuilder();
            foreach (DataRow hr in dtHist.Rows)
            {
                sb.AppendLine($"[{hr["ExamDt"]}] {hr["ChiefComplaint"]}");
                if (!string.IsNullOrWhiteSpace(hr["ClinicalFindings"].ToString()))
                    sb.AppendLine("  Findings: " + hr["ClinicalFindings"]);
            }
            txtHistory.Text = sb.ToString();
        }

        private void InitItemsTable()
        {
            _dtExamItems = new DataTable();
            _dtExamItems.Columns.Add("ExamItemId", typeof(int));
            _dtExamItems.Columns.Add("ExamId", typeof(int));
            _dtExamItems.Columns.Add("ConsultID", typeof(int));
            _dtExamItems.Columns.Add("PatientID", typeof(int));
            _dtExamItems.Columns.Add("ToothCode", typeof(string));
            _dtExamItems.Columns.Add("Surfaces", typeof(string));
            _dtExamItems.Columns.Add("DiagnosisCode", typeof(string));
            _dtExamItems.Columns.Add("ProcedureCode", typeof(string));
            _dtExamItems.Columns.Add("ProcedureName", typeof(string));
            _dtExamItems.Columns.Add("ItemStatus", typeof(string));
            _dtExamItems.Columns.Add("Fee", typeof(decimal));
            _dtExamItems.Columns.Add("Notes", typeof(string));

            dgvExamItems.DataSource = _dtExamItems;
            dgvExamItems.Columns[0].Visible = false;
            dgvExamItems.Columns[1].Visible = false;
            dgvExamItems.Columns[2].Visible = false;
            dgvExamItems.Columns[3].Visible = false;

            RecalculateTotals();
            RefreshToothChartHighlights();
        }

        private void LoadExistingExam(int examId)
        {
            DataTable dtHdr = UtilitySql.GetDataTable(
                "SELECT TOP 1 * FROM Dental_Exam WHERE ExamId = " + examId,
                fillOptions.normal
            );

            if (dtHdr.Rows.Count > 0)
            {
                DataRow r = dtHdr.Rows[0];
                if (dtHdr.Columns.Contains("DoctorId") && r["DoctorId"] != DBNull.Value)
                {
                    _doctorId = Convert.ToInt32(r["DoctorId"]);
                    SelectDoctorInCombo(_doctorId);
                }
                txtChiefComplaint.Text = r["ChiefComplaint"].ToString();
                txtClinicalFindings.Text = r["ClinicalFindings"].ToString();
                if (r["ExamDate"] != DBNull.Value)
                    dtpExamDate.Value = Convert.ToDateTime(r["ExamDate"]);
            }

            DataTable dtLoaded = UtilitySql.GetDataTable(
                "SELECT ExamItemId, ExamId, ConsultID, PatientID, ToothCode, Surfaces, DiagnosisCode, ProcedureCode, ProcedureName, ItemStatus, Fee, Notes " +
                "FROM Dental_ExamItem WHERE ExamId = " + examId + " ORDER BY ExamItemId",
                fillOptions.normal
            );

            _dtExamItems.Clear();
            foreach (DataRow src in dtLoaded.Rows)
            {
                DataRow dst = _dtExamItems.NewRow();
                dst["ExamItemId"] = src["ExamItemId"] == DBNull.Value ? 0 : Convert.ToInt32(src["ExamItemId"]);
                dst["ExamId"] = src["ExamId"] == DBNull.Value ? examId : Convert.ToInt32(src["ExamId"]);
                dst["ConsultID"] = src["ConsultID"] == DBNull.Value ? _consultId : Convert.ToInt32(src["ConsultID"]);
                dst["PatientID"] = src["PatientID"] == DBNull.Value ? UtilitySystem.Sys_PatientID : Convert.ToInt32(src["PatientID"]);
                dst["ToothCode"] = src["ToothCode"]?.ToString() ?? "";
                dst["Surfaces"] = src["Surfaces"]?.ToString() ?? "";
                dst["DiagnosisCode"] = src["DiagnosisCode"]?.ToString() ?? "";
                dst["ProcedureCode"] = src["ProcedureCode"]?.ToString() ?? "";
                dst["ProcedureName"] = src["ProcedureName"]?.ToString() ?? "";
                dst["ItemStatus"] = src["ItemStatus"]?.ToString() ?? "Planned";
                dst["Fee"] = src["Fee"] == DBNull.Value ? 0m : Convert.ToDecimal(src["Fee"]);
                dst["Notes"] = src["Notes"]?.ToString() ?? "";
                _dtExamItems.Rows.Add(dst);
            }
            _dtExamItems.AcceptChanges();

            RecalculateTotals();
            RefreshToothChartHighlights();
        }

        private void btnAddToChart_Click(object sender, EventArgs e)
        {
            if (!TryReadEntryValues(out string procCode, out string procName, out string diagCode, out string surfaces, out string statusText, out decimal fee, out string notes))
                return;

            List<string> targetTeeth = _selectedTeeth.Count > 0
                ? new List<string>(_selectedTeeth)
                : txtToothCode.Text
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

            if (targetTeeth.Count == 0)
                targetTeeth.Add("");

            foreach (string tooth in targetTeeth)
            {
                DataRow newRow = _dtExamItems.NewRow();
                newRow["ExamItemId"] = _tempRowSeq--;
                newRow["ExamId"] = _examId;
                newRow["ConsultID"] = _consultId;
                newRow["PatientID"] = UtilitySystem.Sys_PatientID;
                newRow["ToothCode"] = tooth;
                newRow["Surfaces"] = surfaces;
                newRow["DiagnosisCode"] = diagCode;
                newRow["ProcedureCode"] = procCode;
                newRow["ProcedureName"] = procName;
                newRow["ItemStatus"] = statusText;
                newRow["Fee"] = fee;
                newRow["Notes"] = notes;
                _dtExamItems.Rows.Add(newRow);
            }

            _editingRow = null;
            RecalculateTotals();
            RefreshToothChartHighlights();

            txtSurfaces.Clear();
            txtItemNotes.Clear();
        }

        private void btnUpdateRow_Click(object sender, EventArgs e)
        {
            DataRow rowToUpdate = _editingRow ?? (dgvExamItems.CurrentRow?.DataBoundItem as DataRowView)?.Row;
            if (rowToUpdate == null || rowToUpdate.RowState == DataRowState.Deleted)
            {
                MessageBox.Show("Please click a row in the grid first to edit it.", "Update Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryReadEntryValues(out string procCode, out string procName, out string diagCode, out string surfaces, out string statusText, out decimal fee, out string notes))
                return;

            string tooth = txtToothCode.Text.Split(',')[0].Trim();

            rowToUpdate["ToothCode"] = tooth;
            rowToUpdate["Surfaces"] = surfaces;
            rowToUpdate["DiagnosisCode"] = diagCode;
            rowToUpdate["ProcedureCode"] = procCode;
            rowToUpdate["ProcedureName"] = procName;
            rowToUpdate["ItemStatus"] = statusText;
            rowToUpdate["Fee"] = fee;
            rowToUpdate["Notes"] = notes;

            RecalculateTotals();
            RefreshToothChartHighlights();
        }

        private bool TryReadEntryValues(out string procCode, out string procName, out string diagCode, out string surfaces, out string statusText, out decimal fee, out string notes)
        {
            procCode = "";
            procName = "";
            diagCode = "";
            surfaces = txtSurfaces.Text.Trim().ToUpper();
            statusText = string.IsNullOrWhiteSpace(cboItemStatus.Text) ? "Planned" : cboItemStatus.Text.Trim();
            decimal.TryParse(txtFee.Text, out fee);
            notes = txtItemNotes.Text.Trim();

            if (cboProcedure.SelectedItem is DataRowView procRow)
            {
                procCode = procRow["ProcCode"]?.ToString() ?? "";
                procName = procRow["ProcName"]?.ToString() ?? "";
            }
            else if (!string.IsNullOrWhiteSpace(cboProcedure.Text))
            {
                procCode = cboProcedure.SelectedValue?.ToString() ?? "CUSTOM";
                procName = cboProcedure.Text.Trim();
            }
            else
            {
                MessageBox.Show("Please select or enter a procedure.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            diagCode = cboDiagnosis.SelectedValue?.ToString() ?? cboDiagnosis.Text.Trim();
            return true;
        }

        private void dgvExamItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                LoadRowIntoEntryFields(dgvExamItems.Rows[e.RowIndex]);
        }

        private void dgvExamItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvExamItems.CurrentRow != null && !dgvExamItems.CurrentRow.IsNewRow)
                LoadRowIntoEntryFields(dgvExamItems.CurrentRow);
        }

        private void LoadRowIntoEntryFields(DataGridViewRow gridRow)
        {
            if (!(gridRow?.DataBoundItem is DataRowView drv) || drv.Row.RowState == DataRowState.Deleted)
                return;

            _isLoadingRowToEntry = true;
            try
            {
                DataRow r = drv.Row;
                _editingRow = r;

                string tooth = r["ToothCode"]?.ToString().Trim() ?? "";
                txtToothCode.Text = tooth;
                txtSurfaces.Text = r["Surfaces"]?.ToString() ?? "";
                txtItemNotes.Text = r["Notes"]?.ToString() ?? "";
                txtFee.Text = r["Fee"] == DBNull.Value ? "0.00" : Convert.ToDecimal(r["Fee"]).ToString("0.00");

                string status = r["ItemStatus"]?.ToString() ?? "Planned";
                int stIdx = cboItemStatus.FindStringExact(status);
                if (stIdx >= 0) cboItemStatus.SelectedIndex = stIdx;
                else cboItemStatus.Text = status;

                string diag = r["DiagnosisCode"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(diag))
                    cboDiagnosis.SelectedValue = diag;

                string proc = r["ProcedureCode"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(proc))
                    cboProcedure.SelectedValue = proc;

                _selectedTeeth.Clear();
                if (!string.IsNullOrEmpty(tooth))
                    _selectedTeeth.Add(tooth);

                RefreshToothChartHighlights();
            }
            finally
            {
                _isLoadingRowToEntry = false;
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvExamItems.CurrentRow != null && !dgvExamItems.CurrentRow.IsNewRow)
            {
                if (dgvExamItems.CurrentRow.DataBoundItem is DataRowView drv)
                {
                    if (_editingRow == drv.Row)
                        _editingRow = null;

                    drv.Row.Delete();
                    RecalculateTotals();
                    RefreshToothChartHighlights();
                }
            }
        }

        private void dgvExamItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            RecalculateTotals();
            RefreshToothChartHighlights();
        }

        private void dgvExamItems_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            RecalculateTotals();
            RefreshToothChartHighlights();
        }

        private void RecalculateTotals()
        {
            if (_dtExamItems == null) return;

            decimal planned = 0;
            decimal done = 0;

            foreach (DataRow r in _dtExamItems.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;

                decimal fee = r["Fee"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Fee"]);
                string status = r["ItemStatus"]?.ToString() ?? "";

                if (status.Equals("Planned", StringComparison.OrdinalIgnoreCase) || status.Equals("Plan", StringComparison.OrdinalIgnoreCase))
                    planned += fee;
                else if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) || status.Equals("Done", StringComparison.OrdinalIgnoreCase))
                    done += fee;
            }

            lblTotalPlanned.Text = $"Total Planned: {planned:N2}";
            lblTotalDone.Text = $"Total Done: {done:N2}";
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveExamData("Draft");
        }

        private void btnFinalize_Click(object sender, EventArgs e)
        {
            SaveExamData("Finalized");
        }

        private void btnPrescription_Click(object sender, EventArgs e)
        {
            int patId = _patientId > 0 ? _patientId : UtilitySystem.Sys_PatientID;
            int consId = _consultId > 0 ? _consultId : UtilitySystem.Sys_ConsultID;
            int docId = _doctorId;

            if (cboDoctor.SelectedValue != null && int.TryParse(cboDoctor.SelectedValue.ToString(), out int selectedDocId) && selectedDocId > 0)
                docId = selectedDocId;

            if (patId <= 0 || consId <= 0)
            {
                MessageBox.Show("Please select a valid patient and visit first.", "Prescription", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var frmRx = new Medication_Entry(patId, consId);
            frmRx.ShowDialog(this);
        }

        private void SaveExamData(string status)
        {
            if (cboDoctor.SelectedValue != null && int.TryParse(cboDoctor.SelectedValue.ToString(), out int docId))
                _doctorId = docId;

            int patId = _patientId > 0 ? _patientId : UtilitySystem.Sys_PatientID;
            int consId = _consultId > 0 ? _consultId : UtilitySystem.Sys_ConsultID;
            string cc = txtChiefComplaint.Text.Trim().Replace("'", "''");
            string findings = txtClinicalFindings.Text.Trim().Replace("'", "''");
            string examDt = dtpExamDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

            if (_examId == 0)
            {
                string insSql =
                    "INSERT INTO Dental_Exam (PatientId, ConsultID, DoctorId, ExamDate, ChiefComplaint, ClinicalFindings, Status) " +
                    $"VALUES ({patId}, {consId}, {_doctorId}, '{examDt}', N'{cc}', N'{findings}', '{status}'); " +
                    "SELECT SCOPE_IDENTITY();";

                string newIdStr = UtilitySql.fExecSql(insSql);
                int.TryParse(newIdStr, out _examId);
            }
            else
            {
                string updSql =
                    "UPDATE Dental_Exam SET " +
                    $"PatientId = {patId}, " +
                    $"ConsultID = {consId}, " +
                    $"DoctorId = {_doctorId}, " +
                    $"ExamDate = '{examDt}', " +
                    $"ChiefComplaint = N'{cc}', " +
                    $"ClinicalFindings = N'{findings}', " +
                    $"Status = '{status}' " +
                    $"WHERE ExamId = {_examId}";

                UtilitySql.ExecSql(updSql);
                UtilitySql.ExecSql("DELETE FROM Dental_ExamItem WHERE ExamId = " + _examId);
            }

            foreach (DataRow r in _dtExamItems.Rows)
            {
                if (r.RowState == DataRowState.Deleted) continue;

                string tooth = (r["ToothCode"]?.ToString() ?? "").Replace("'", "''");
                string surf = (r["Surfaces"]?.ToString() ?? "").Replace("'", "''");
                string diag = (r["DiagnosisCode"]?.ToString() ?? "").Replace("'", "''");
                string pCode = (r["ProcedureCode"]?.ToString() ?? "").Replace("'", "''");
                string pName = (r["ProcedureName"]?.ToString() ?? "").Replace("'", "''");
                string iStatus = (r["ItemStatus"]?.ToString() ?? "Planned").Replace("'", "''");
                decimal fee = r["Fee"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Fee"]);
                string notes = (r["Notes"]?.ToString() ?? "").Replace("'", "''");

                string itemSql =
                    "INSERT INTO Dental_ExamItem (ExamId, ConsultID, PatientID, ToothCode, Surfaces, DiagnosisCode, ProcedureCode, ProcedureName, ItemStatus, Fee, Notes) " +
                    $"VALUES ({_examId}, {consId}, {patId}, '{tooth}', '{surf}', '{diag}', '{pCode}', N'{pName}', '{iStatus}', {fee}, N'{notes}')";

                UtilitySql.ExecSql(itemSql);
            }

            _dtExamItems.AcceptChanges();
            MessageBox.Show($"Dental exam saved ({status}).", "EMR", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSaveVisit_Click(object sender, EventArgs e)
        {
            string strDoctor = cboDoctor.SelectedValue.ToString();
            strDoctor = strDoctor != "" ? strDoctor : "null";

            UtilitySql.ExecSql("Update Consult_Tmp Set DoctorID=" + strDoctor + ", CDate = '" + dtpExamDate.Value.ToString("dd-MMM-yyyy") + "' Where UserID=" + UtilitySystem.Sys_UserID + " And ConsultID=" + txtConsultID.Text);
            UtilitySql.AppendProcedure("Consult_Confirm", txtConsultID.Text, UtilitySystem.Sys_UserID);

            MessageBox.Show("Visit Info Saved.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDeleteVisit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this visit and all its entire contents?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                UtilitySql.AppendProcedure("Consult_Delete", txtConsultID.Text, UtilitySystem.Sys_UserID);
                MessageBox.Show("Deleting Complete.", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

                UtilitySystem.Sys_ConsultID = 0;
                UtilitySystem.Sys_ConsultNo = "";

                Reload_Data();
                _parent.Load_Patient_Visit();
            }
        }

        private void btnPrintVisit_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Consult_His Where ConsultID=" + txtConsultID.Text)) == 0)
            {
                MessageBox.Show("You've to save visit first!", UtilitySystem.Msg_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            UtilitySql.AppendProcedure("Consult_Dental_Print", txtConsultID.Text, UtilitySystem.Sys_UserID);

            // Print Report Here
        }

        private void btnNewVisit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to clear this entry and create new visit?", UtilitySystem.Msg_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            int vNewID = 0;

            Object[] param = { "ConsultID", vNewID };
            UtilitySql.ReturnProcedure("GetLastID", param);
            UtilitySystem.Sys_ConsultID = Int32.Parse(param[1].ToString());
            _consultId = UtilitySystem.Sys_ConsultID;
            vNewID = Int32.Parse(param[1].ToString());

            UtilitySql.ExecSql("Delete From Consult_Tmp Where UserID=" + UtilitySystem.Sys_UserID);
            UtilitySql.ExecSql("Delete From Medication_Tmp Where UserID=" + UtilitySystem.Sys_UserID);

            UtilitySql.ExecSql(
                "Insert Into Consult_Tmp (DeptID, BranchID, ConsultID, ConsultNo, TreatmentDate, AppointmentDate, VitalsDate, VitalsTime, CDate, CTime, PatientID, UserID, Updated) " +
                " Values (" + UtilitySystem.Sys_DeptID + ", " + UtilitySystem.Sys_BranchID + "," + vNewID + ", 'V-" + vNewID + "', cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), cast(Convert(char(11), getdate(), 13) as datetime), getdate(), " + UtilitySystem.Sys_PatientID + ", " + UtilitySystem.Sys_UserID + ", 1)");

            UtilitySystem.Sys_ConsultNo = "V-" + vNewID;
            txtConsultNo.Text = UtilitySystem.Sys_ConsultNo;

            _examId = 0;
            Clear_Exam_Data();

            Reload_Data();

            Clear_Exam_Data();
        }

        private void lblNotes_MouseHover(object sender, EventArgs e)
        {
            lblNotes.Font = new Font(lblNotes.Font, FontStyle.Underline);
        }

        private void lblNotes_MouseLeave(object sender, EventArgs e)
        {
            lblNotes.Font = new Font(lblNotes.Font, FontStyle.Regular);
        }

        private void lblChiefComplaint_MouseHover(object sender, EventArgs e)
        {
            lblChiefComplaint.Font = new Font(lblChiefComplaint.Font, FontStyle.Underline);
        }

        private void lblChiefComplaint_MouseLeave(object sender, EventArgs e)
        {
            lblChiefComplaint.Font = new Font(lblChiefComplaint.Font, FontStyle.Bold);
        }

        private void lblClinicalFindings_MouseHover(object sender, EventArgs e)
        {
            lblClinicalFindings.Font = new Font(lblClinicalFindings.Font, FontStyle.Underline);
        }

        private void lblClinicalFindings_MouseLeave(object sender, EventArgs e)
        {
            lblClinicalFindings.Font = new Font(lblClinicalFindings.Font, FontStyle.Bold);
        }

        private void lblHistory_MouseHover(object sender, EventArgs e)
        {
            lblHistory.Font = new Font(lblHistory.Font, FontStyle.Underline);
        }

        private void lblHistory_MouseLeave(object sender, EventArgs e)
        {
            lblHistory.Font = new Font(lblHistory.Font, FontStyle.Bold);
        }

        private void lblNotes_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = txtItemNotes.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(35);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = txtItemNotes.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                txtItemNotes.Text = selectedText;
                txtItemNotes.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblChiefComplaint_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = txtChiefComplaint.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(36);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = txtChiefComplaint.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                txtChiefComplaint.Text = selectedText;
                txtChiefComplaint.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblClinicalFindings_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = txtClinicalFindings.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(37);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = txtClinicalFindings.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                txtClinicalFindings.Text = selectedText;
                txtClinicalFindings.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void lblHistory_DoubleClick(object sender, EventArgs e)
        {
            //UtilitySystem.Sys_SelectedText = txtHistory.Text;

            Form frmPrefix = new EMR_Win.UI.Prefix_Selection(38);
            frmPrefix.ShowDialog();

            if ((!string.IsNullOrEmpty(UtilitySystem.Sys_SelectedText)) && (UtilitySystem.Sys_SelectedText != ""))
            {
                string selectedText = txtClinicalFindings.Text;
                selectedText = selectedText == "" ? selectedText : selectedText + "; ";
                txtHistory.Text = selectedText;
                txtHistory.Text += UtilitySystem.Sys_SelectedText;
            }
        }

        private void txtItemNotes_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = txtItemNotes.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Notes :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=35 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',35)");
                    }
                }
            }
        }

        private void txtChiefComplaint_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = txtChiefComplaint.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Chief Complaint :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=36 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',36)");
                    }
                }
            }
        }

        private void txtClinicalFindings_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = txtClinicalFindings.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Clinical Findings :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=37 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',37)");
                    }
                }
            }
        }

        private void txtHistory_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                string selectedText = txtHistory.SelectedText;
                string result = UtilitySystem.ShowInputBox(this, "Save To Prefix", "Historical Diagnosis :", selectedText);

                if (result != null)
                {
                    if (Convert.ToInt32(UtilitySql.fExecSql("Select Count(*) From Prefix Where PrefixTypeID=38 And Description='" + result + "'")) > 0)
                    {
                        MessageBox.Show("Prefix Already Exist!", UtilitySystem.Msg_Title);
                        return;
                    }
                    else
                    {
                        UtilitySql.ExecSql("Insert Into Prefix (Description, PrefixTypeID) Values('" + result + "',38)");
                    }
                }
            }
        }

        private void lblTitle_DoubleClick(object sender, EventArgs e)
        {
            if (lblTitle.Tag == "1")
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(false);
                }
                lblTitle.Tag = "2";
                lblTitle.Text = ">> " + lblTitle.Text.Substring(3);
            }
            else
            {
                if (_parent != null && !_parent.IsDisposed && _parent.IsHandleCreated)
                {
                    _parent.Left_Show_Hide(true);
                }
                lblTitle.Tag = "1";
                lblTitle.Text = "<< " + lblTitle.Text.Substring(3);
            }
        }

        private void lblTitle_MouseHover(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Underline);
        }

        private void lblTitle_MouseLeave(object sender, EventArgs e)
        {
            lblTitle.Font = new Font(lblTitle.Font, FontStyle.Bold);
        }
    }
}