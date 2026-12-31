using System;
using System.Drawing;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    partial class Dental_Exam_Entry
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblPatientInfo;
        private Label lblVisitInfo;
        private Label lblDoctorHeader;
        private ComboBox cboDoctor;
        private Label lblAlert;
        private DateTimePicker dtpExamDate;

        private SplitContainer splitMain;
        private SplitContainer splitLeftRight;
        private Label lblChartTitle;
        private CheckBox chkPrimaryTeeth;
        private Label lblEntryTitle;
        private Label lblTooth;
        private TextBox txtToothCode;
        private Label lblSurface;
        private TextBox txtSurfaces;
        private Label lblDiagnosis;
        private ComboBox cboDiagnosis;
        private Label lblProcedure;
        private ComboBox cboProcedure;
        private Label lblStatus;
        private ComboBox cboItemStatus;
        private Label lblFee;
        private TextBox txtFee;
        private Label lblNotes;
        private TextBox txtItemNotes;
        private Button btnAddToChart;
        private Button btnUpdateRow;
        private Button btnRemoveItem;

        private Controls.GradientPanel pnlGridArea;
        private Label lblGridTitle;
        private DataGridView dgvExamItems;
        private Controls.GradientPanel pnlSummary;
        private Label lblTotalPlanned;
        private Label lblTotalDone;
        private Button btnSaveDraft;
        private Button btnFinalize;
        private Button btnPrescription;

        private Controls.GradientPanel pnlClinicalNotes;
        private Label lblChiefComplaint;
        private TextBox txtChiefComplaint;
        private Label lblClinicalFindings;
        private TextBox txtClinicalFindings;
        private Label lblHistory;
        private TextBox txtHistory;

        private DataGridViewTextBoxColumn colItemId;
        private DataGridViewTextBoxColumn colTooth;
        private DataGridViewTextBoxColumn colSurface;
        private DataGridViewTextBoxColumn colDiagCode;
        private DataGridViewTextBoxColumn colProcCode;
        private DataGridViewTextBoxColumn colProcName;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colFee;
        private DataGridViewTextBoxColumn colItemNotes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitLeftRight = new System.Windows.Forms.SplitContainer();
            this.pnlEntryArea = new EMR_Win.Controls.GradientPanel();
            this.lblEntryTitle = new System.Windows.Forms.Label();
            this.lblTooth = new System.Windows.Forms.Label();
            this.txtToothCode = new System.Windows.Forms.TextBox();
            this.lblSurface = new System.Windows.Forms.Label();
            this.txtSurfaces = new System.Windows.Forms.TextBox();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.cboDiagnosis = new System.Windows.Forms.ComboBox();
            this.lblProcedure = new System.Windows.Forms.Label();
            this.cboProcedure = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboItemStatus = new System.Windows.Forms.ComboBox();
            this.lblFee = new System.Windows.Forms.Label();
            this.txtFee = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtItemNotes = new System.Windows.Forms.TextBox();
            this.btnAddToChart = new System.Windows.Forms.Button();
            this.btnUpdateRow = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.pnlChartArea = new EMR_Win.Controls.GradientPanel();
            this.pnlArchCanvas = new EMR_Win.Controls.GradientPanel();
            this.chkPrimaryTeeth = new System.Windows.Forms.CheckBox();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlGridArea = new EMR_Win.Controls.GradientPanel();
            this.dgvExamItems = new System.Windows.Forms.DataGridView();
            this.pnlSummary = new EMR_Win.Controls.GradientPanel();
            this.lblTotalPlanned = new System.Windows.Forms.Label();
            this.lblTotalDone = new System.Windows.Forms.Label();
            this.btnSaveDraft = new System.Windows.Forms.Button();
            this.btnFinalize = new System.Windows.Forms.Button();
            this.btnPrescription = new System.Windows.Forms.Button();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.pnlClinicalNotes = new EMR_Win.Controls.GradientPanel();
            this.txtHistory = new System.Windows.Forms.TextBox();
            this.lblHistory = new System.Windows.Forms.Label();
            this.txtClinicalFindings = new System.Windows.Forms.TextBox();
            this.lblClinicalFindings = new System.Windows.Forms.Label();
            this.txtChiefComplaint = new System.Windows.Forms.TextBox();
            this.lblChiefComplaint = new System.Windows.Forms.Label();
            this.pnlHeader = new EMR_Win.Controls.GradientPanel();
            this.btnNewVisit = new System.Windows.Forms.Button();
            this.btnPrintVisit = new System.Windows.Forms.Button();
            this.btnDeleteVisit = new System.Windows.Forms.Button();
            this.txtConsultID = new System.Windows.Forms.TextBox();
            this.btnSaveVisit = new System.Windows.Forms.Button();
            this.txtConsultNo = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPatientInfo = new System.Windows.Forms.Label();
            this.lblVisitInfo = new System.Windows.Forms.Label();
            this.lblDoctorHeader = new System.Windows.Forms.Label();
            this.cboDoctor = new System.Windows.Forms.ComboBox();
            this.lblAlert = new System.Windows.Forms.Label();
            this.dtpExamDate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLeftRight)).BeginInit();
            this.splitLeftRight.Panel1.SuspendLayout();
            this.splitLeftRight.Panel2.SuspendLayout();
            this.splitLeftRight.SuspendLayout();
            this.pnlEntryArea.SuspendLayout();
            this.pnlChartArea.SuspendLayout();
            this.pnlGridArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExamItems)).BeginInit();
            this.pnlSummary.SuspendLayout();
            this.pnlClinicalNotes.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 78);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.splitLeftRight);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.pnlClinicalNotes);
            this.splitMain.Size = new System.Drawing.Size(1370, 603);
            this.splitMain.SplitterDistance = 1104;
            this.splitMain.TabIndex = 0;
            // 
            // splitLeftRight
            // 
            this.splitLeftRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLeftRight.Location = new System.Drawing.Point(0, 0);
            this.splitLeftRight.Name = "splitLeftRight";
            // 
            // splitLeftRight.Panel1
            // 
            this.splitLeftRight.Panel1.Controls.Add(this.pnlEntryArea);
            this.splitLeftRight.Panel1.Controls.Add(this.pnlChartArea);
            // 
            // splitLeftRight.Panel2
            // 
            this.splitLeftRight.Panel2.Controls.Add(this.pnlGridArea);
            this.splitLeftRight.Size = new System.Drawing.Size(1104, 603);
            this.splitLeftRight.SplitterDistance = 652;
            this.splitLeftRight.TabIndex = 0;
            // 
            // pnlEntryArea
            // 
            this.pnlEntryArea.Angle = 90F;
            this.pnlEntryArea.AutoScroll = true;
            this.pnlEntryArea.Color1 = System.Drawing.Color.White;
            this.pnlEntryArea.Color2 = System.Drawing.Color.White;
            this.pnlEntryArea.Controls.Add(this.lblEntryTitle);
            this.pnlEntryArea.Controls.Add(this.lblTooth);
            this.pnlEntryArea.Controls.Add(this.txtToothCode);
            this.pnlEntryArea.Controls.Add(this.lblSurface);
            this.pnlEntryArea.Controls.Add(this.txtSurfaces);
            this.pnlEntryArea.Controls.Add(this.lblDiagnosis);
            this.pnlEntryArea.Controls.Add(this.cboDiagnosis);
            this.pnlEntryArea.Controls.Add(this.lblProcedure);
            this.pnlEntryArea.Controls.Add(this.cboProcedure);
            this.pnlEntryArea.Controls.Add(this.lblStatus);
            this.pnlEntryArea.Controls.Add(this.cboItemStatus);
            this.pnlEntryArea.Controls.Add(this.lblFee);
            this.pnlEntryArea.Controls.Add(this.txtFee);
            this.pnlEntryArea.Controls.Add(this.lblNotes);
            this.pnlEntryArea.Controls.Add(this.txtItemNotes);
            this.pnlEntryArea.Controls.Add(this.btnAddToChart);
            this.pnlEntryArea.Controls.Add(this.btnUpdateRow);
            this.pnlEntryArea.Controls.Add(this.btnRemoveItem);
            this.pnlEntryArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEntryArea.Location = new System.Drawing.Point(373, 0);
            this.pnlEntryArea.Name = "pnlEntryArea";
            this.pnlEntryArea.Padding = new System.Windows.Forms.Padding(6);
            this.pnlEntryArea.Size = new System.Drawing.Size(279, 603);
            this.pnlEntryArea.TabIndex = 0;
            // 
            // lblEntryTitle
            // 
            this.lblEntryTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            this.lblEntryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEntryTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntryTitle.Location = new System.Drawing.Point(6, 6);
            this.lblEntryTitle.Name = "lblEntryTitle";
            this.lblEntryTitle.Size = new System.Drawing.Size(267, 27);
            this.lblEntryTitle.TabIndex = 0;
            this.lblEntryTitle.Text = "CHARTING ENTRY";
            // 
            // lblTooth
            // 
            this.lblTooth.AutoSize = true;
            this.lblTooth.BackColor = System.Drawing.Color.Transparent;
            this.lblTooth.Location = new System.Drawing.Point(10, 49);
            this.lblTooth.Name = "lblTooth";
            this.lblTooth.Size = new System.Drawing.Size(64, 26);
            this.lblTooth.TabIndex = 1;
            this.lblTooth.Text = "Tooth #:";
            // 
            // txtToothCode
            // 
            this.txtToothCode.BackColor = System.Drawing.Color.AliceBlue;
            this.txtToothCode.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtToothCode.Location = new System.Drawing.Point(72, 46);
            this.txtToothCode.Name = "txtToothCode";
            this.txtToothCode.Size = new System.Drawing.Size(62, 33);
            this.txtToothCode.TabIndex = 2;
            // 
            // lblSurface
            // 
            this.lblSurface.AutoSize = true;
            this.lblSurface.BackColor = System.Drawing.Color.Transparent;
            this.lblSurface.Location = new System.Drawing.Point(153, 49);
            this.lblSurface.Name = "lblSurface";
            this.lblSurface.Size = new System.Drawing.Size(41, 26);
            this.lblSurface.TabIndex = 3;
            this.lblSurface.Text = "Surf:";
            // 
            // txtSurfaces
            // 
            this.txtSurfaces.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSurfaces.Location = new System.Drawing.Point(198, 46);
            this.txtSurfaces.Name = "txtSurfaces";
            this.txtSurfaces.Size = new System.Drawing.Size(66, 33);
            this.txtSurfaces.TabIndex = 4;
            // 
            // lblDiagnosis
            // 
            this.lblDiagnosis.AutoSize = true;
            this.lblDiagnosis.BackColor = System.Drawing.Color.Transparent;
            this.lblDiagnosis.Location = new System.Drawing.Point(10, 88);
            this.lblDiagnosis.Name = "lblDiagnosis";
            this.lblDiagnosis.Size = new System.Drawing.Size(45, 26);
            this.lblDiagnosis.TabIndex = 5;
            this.lblDiagnosis.Text = "Diag:";
            // 
            // cboDiagnosis
            // 
            this.cboDiagnosis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDiagnosis.Location = new System.Drawing.Point(72, 85);
            this.cboDiagnosis.Name = "cboDiagnosis";
            this.cboDiagnosis.Size = new System.Drawing.Size(194, 34);
            this.cboDiagnosis.TabIndex = 6;
            // 
            // lblProcedure
            // 
            this.lblProcedure.AutoSize = true;
            this.lblProcedure.BackColor = System.Drawing.Color.Transparent;
            this.lblProcedure.Location = new System.Drawing.Point(10, 128);
            this.lblProcedure.Name = "lblProcedure";
            this.lblProcedure.Size = new System.Drawing.Size(45, 26);
            this.lblProcedure.TabIndex = 7;
            this.lblProcedure.Text = "Proc:";
            // 
            // cboProcedure
            // 
            this.cboProcedure.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProcedure.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboProcedure.Location = new System.Drawing.Point(72, 125);
            this.cboProcedure.Name = "cboProcedure";
            this.cboProcedure.Size = new System.Drawing.Size(194, 34);
            this.cboProcedure.TabIndex = 8;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Location = new System.Drawing.Point(10, 168);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(56, 26);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Status:";
            // 
            // cboItemStatus
            // 
            this.cboItemStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemStatus.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboItemStatus.Location = new System.Drawing.Point(72, 165);
            this.cboItemStatus.Name = "cboItemStatus";
            this.cboItemStatus.Size = new System.Drawing.Size(80, 34);
            this.cboItemStatus.TabIndex = 10;
            // 
            // lblFee
            // 
            this.lblFee.AutoSize = true;
            this.lblFee.BackColor = System.Drawing.Color.Transparent;
            this.lblFee.Location = new System.Drawing.Point(153, 168);
            this.lblFee.Name = "lblFee";
            this.lblFee.Size = new System.Drawing.Size(37, 26);
            this.lblFee.TabIndex = 11;
            this.lblFee.Text = "Fee:";
            // 
            // txtFee
            // 
            this.txtFee.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFee.Location = new System.Drawing.Point(198, 165);
            this.txtFee.Name = "txtFee";
            this.txtFee.Size = new System.Drawing.Size(68, 33);
            this.txtFee.TabIndex = 12;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.BackColor = System.Drawing.Color.Transparent;
            this.lblNotes.Location = new System.Drawing.Point(10, 208);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(52, 26);
            this.lblNotes.TabIndex = 13;
            this.lblNotes.Text = "Notes:";
            this.lblNotes.DoubleClick += new System.EventHandler(this.lblNotes_DoubleClick);
            this.lblNotes.MouseLeave += new System.EventHandler(this.lblNotes_MouseLeave);
            this.lblNotes.MouseHover += new System.EventHandler(this.lblNotes_MouseHover);
            // 
            // txtItemNotes
            // 
            this.txtItemNotes.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemNotes.Location = new System.Drawing.Point(72, 205);
            this.txtItemNotes.Multiline = true;
            this.txtItemNotes.Name = "txtItemNotes";
            this.txtItemNotes.Size = new System.Drawing.Size(192, 46);
            this.txtItemNotes.TabIndex = 14;
            this.txtItemNotes.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtItemNotes_MouseUp);
            // 
            // btnAddToChart
            // 
            this.btnAddToChart.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddToChart.FlatAppearance.BorderSize = 0;
            this.btnAddToChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToChart.ForeColor = System.Drawing.Color.White;
            this.btnAddToChart.Location = new System.Drawing.Point(72, 260);
            this.btnAddToChart.Name = "btnAddToChart";
            this.btnAddToChart.Size = new System.Drawing.Size(80, 28);
            this.btnAddToChart.TabIndex = 15;
            this.btnAddToChart.Text = "Add";
            this.btnAddToChart.UseVisualStyleBackColor = false;
            this.btnAddToChart.Click += new System.EventHandler(this.btnAddToChart_Click);
            // 
            // btnUpdateRow
            // 
            this.btnUpdateRow.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnUpdateRow.FlatAppearance.BorderSize = 0;
            this.btnUpdateRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateRow.ForeColor = System.Drawing.Color.White;
            this.btnUpdateRow.Location = new System.Drawing.Point(184, 260);
            this.btnUpdateRow.Name = "btnUpdateRow";
            this.btnUpdateRow.Size = new System.Drawing.Size(80, 28);
            this.btnUpdateRow.TabIndex = 16;
            this.btnUpdateRow.Text = "Update";
            this.btnUpdateRow.UseVisualStyleBackColor = false;
            this.btnUpdateRow.Click += new System.EventHandler(this.btnUpdateRow_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.BackColor = System.Drawing.Color.Crimson;
            this.btnRemoveItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(72, 294);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(192, 28);
            this.btnRemoveItem.TabIndex = 17;
            this.btnRemoveItem.Text = "Remove Row";
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // pnlChartArea
            // 
            this.pnlChartArea.Angle = 90F;
            this.pnlChartArea.Color1 = System.Drawing.Color.White;
            this.pnlChartArea.Color2 = System.Drawing.Color.White;
            this.pnlChartArea.Controls.Add(this.pnlArchCanvas);
            this.pnlChartArea.Controls.Add(this.chkPrimaryTeeth);
            this.pnlChartArea.Controls.Add(this.lblChartTitle);
            this.pnlChartArea.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlChartArea.Location = new System.Drawing.Point(0, 0);
            this.pnlChartArea.Name = "pnlChartArea";
            this.pnlChartArea.Padding = new System.Windows.Forms.Padding(6);
            this.pnlChartArea.Size = new System.Drawing.Size(373, 603);
            this.pnlChartArea.TabIndex = 1;
            // 
            // pnlArchCanvas
            // 
            this.pnlArchCanvas.Angle = 90F;
            this.pnlArchCanvas.BackColor = System.Drawing.Color.White;
            this.pnlArchCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlArchCanvas.Color1 = System.Drawing.Color.White;
            this.pnlArchCanvas.Color2 = System.Drawing.Color.White;
            this.pnlArchCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlArchCanvas.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlArchCanvas.Location = new System.Drawing.Point(6, 53);
            this.pnlArchCanvas.Name = "pnlArchCanvas";
            this.pnlArchCanvas.Size = new System.Drawing.Size(361, 544);
            this.pnlArchCanvas.TabIndex = 0;
            // 
            // chkPrimaryTeeth
            // 
            this.chkPrimaryTeeth.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkPrimaryTeeth.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkPrimaryTeeth.Location = new System.Drawing.Point(6, 33);
            this.chkPrimaryTeeth.Name = "chkPrimaryTeeth";
            this.chkPrimaryTeeth.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.chkPrimaryTeeth.Size = new System.Drawing.Size(361, 20);
            this.chkPrimaryTeeth.TabIndex = 1;
            this.chkPrimaryTeeth.Text = "Primary Teeth";
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            this.lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChartTitle.Location = new System.Drawing.Point(6, 6);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(361, 27);
            this.lblChartTitle.TabIndex = 2;
            this.lblChartTitle.Text = "Tooth Chart (Ctrl+Click Multi)";
            this.lblChartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlGridArea
            // 
            this.pnlGridArea.Angle = 90F;
            this.pnlGridArea.Color1 = System.Drawing.Color.White;
            this.pnlGridArea.Color2 = System.Drawing.Color.White;
            this.pnlGridArea.Controls.Add(this.dgvExamItems);
            this.pnlGridArea.Controls.Add(this.pnlSummary);
            this.pnlGridArea.Controls.Add(this.lblGridTitle);
            this.pnlGridArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridArea.Location = new System.Drawing.Point(0, 0);
            this.pnlGridArea.Name = "pnlGridArea";
            this.pnlGridArea.Padding = new System.Windows.Forms.Padding(6);
            this.pnlGridArea.Size = new System.Drawing.Size(448, 603);
            this.pnlGridArea.TabIndex = 0;
            // 
            // dgvExamItems
            // 
            this.dgvExamItems.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvExamItems.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvExamItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvExamItems.ColumnHeadersHeight = 30;
            this.dgvExamItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExamItems.Location = new System.Drawing.Point(6, 30);
            this.dgvExamItems.MultiSelect = false;
            this.dgvExamItems.Name = "dgvExamItems";
            this.dgvExamItems.ReadOnly = true;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvExamItems.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvExamItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvExamItems.RowTemplate.Height = 26;
            this.dgvExamItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExamItems.Size = new System.Drawing.Size(436, 459);
            this.dgvExamItems.TabIndex = 0;
            this.dgvExamItems.SelectionChanged += new System.EventHandler(this.dgvExamItems_SelectionChanged);
            // 
            // pnlSummary
            // 
            this.pnlSummary.Angle = 90F;
            this.pnlSummary.Color1 = System.Drawing.Color.White;
            this.pnlSummary.Color2 = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.lblTotalPlanned);
            this.pnlSummary.Controls.Add(this.lblTotalDone);
            this.pnlSummary.Controls.Add(this.btnSaveDraft);
            this.pnlSummary.Controls.Add(this.btnFinalize);
            this.pnlSummary.Controls.Add(this.btnPrescription);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSummary.Location = new System.Drawing.Point(6, 489);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Padding = new System.Windows.Forms.Padding(6);
            this.pnlSummary.Size = new System.Drawing.Size(436, 108);
            this.pnlSummary.TabIndex = 1;
            // 
            // lblTotalPlanned
            // 
            this.lblTotalPlanned.AutoSize = true;
            this.lblTotalPlanned.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPlanned.Location = new System.Drawing.Point(8, 6);
            this.lblTotalPlanned.Name = "lblTotalPlanned";
            this.lblTotalPlanned.Size = new System.Drawing.Size(126, 17);
            this.lblTotalPlanned.TabIndex = 0;
            this.lblTotalPlanned.Text = "Total Planned: 0.00";
            // 
            // lblTotalDone
            // 
            this.lblTotalDone.AutoSize = true;
            this.lblTotalDone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalDone.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalDone.Location = new System.Drawing.Point(210, 6);
            this.lblTotalDone.Name = "lblTotalDone";
            this.lblTotalDone.Size = new System.Drawing.Size(109, 17);
            this.lblTotalDone.TabIndex = 1;
            this.lblTotalDone.Text = "Total Done: 0.00";
            // 
            // btnSaveDraft
            // 
            this.btnSaveDraft.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnSaveDraft.FlatAppearance.BorderSize = 0;
            this.btnSaveDraft.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDraft.Location = new System.Drawing.Point(8, 32);
            this.btnSaveDraft.Name = "btnSaveDraft";
            this.btnSaveDraft.Size = new System.Drawing.Size(115, 32);
            this.btnSaveDraft.TabIndex = 2;
            this.btnSaveDraft.Text = "Save Draft";
            this.btnSaveDraft.UseVisualStyleBackColor = false;
            this.btnSaveDraft.Click += new System.EventHandler(this.btnSaveDraft_Click);
            // 
            // btnFinalize
            // 
            this.btnFinalize.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnFinalize.FlatAppearance.BorderSize = 0;
            this.btnFinalize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFinalize.ForeColor = System.Drawing.Color.White;
            this.btnFinalize.Location = new System.Drawing.Point(130, 32);
            this.btnFinalize.Name = "btnFinalize";
            this.btnFinalize.Size = new System.Drawing.Size(140, 32);
            this.btnFinalize.TabIndex = 3;
            this.btnFinalize.Text = "Finalize Save";
            this.btnFinalize.UseVisualStyleBackColor = false;
            this.btnFinalize.Click += new System.EventHandler(this.btnFinalize_Click);
            // 
            // btnPrescription
            // 
            this.btnPrescription.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btnPrescription.FlatAppearance.BorderSize = 0;
            this.btnPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrescription.Location = new System.Drawing.Point(276, 32);
            this.btnPrescription.Name = "btnPrescription";
            this.btnPrescription.Size = new System.Drawing.Size(132, 32);
            this.btnPrescription.TabIndex = 4;
            this.btnPrescription.Text = "Add Prescription";
            this.btnPrescription.UseVisualStyleBackColor = false;
            this.btnPrescription.Click += new System.EventHandler(this.btnPrescription_Click);
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.Location = new System.Drawing.Point(6, 6);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(436, 24);
            this.lblGridTitle.TabIndex = 2;
            this.lblGridTitle.Text = "VISIT PROCEDURES && DIAGNOSIS (Click row to edit)";
            // 
            // pnlClinicalNotes
            // 
            this.pnlClinicalNotes.Angle = 90F;
            this.pnlClinicalNotes.Color1 = System.Drawing.Color.White;
            this.pnlClinicalNotes.Color2 = System.Drawing.Color.White;
            this.pnlClinicalNotes.Controls.Add(this.txtHistory);
            this.pnlClinicalNotes.Controls.Add(this.lblHistory);
            this.pnlClinicalNotes.Controls.Add(this.txtClinicalFindings);
            this.pnlClinicalNotes.Controls.Add(this.lblClinicalFindings);
            this.pnlClinicalNotes.Controls.Add(this.txtChiefComplaint);
            this.pnlClinicalNotes.Controls.Add(this.lblChiefComplaint);
            this.pnlClinicalNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlClinicalNotes.Location = new System.Drawing.Point(0, 0);
            this.pnlClinicalNotes.Name = "pnlClinicalNotes";
            this.pnlClinicalNotes.Padding = new System.Windows.Forms.Padding(10);
            this.pnlClinicalNotes.Size = new System.Drawing.Size(262, 603);
            this.pnlClinicalNotes.TabIndex = 0;
            // 
            // txtHistory
            // 
            this.txtHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHistory.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHistory.Location = new System.Drawing.Point(10, 264);
            this.txtHistory.Multiline = true;
            this.txtHistory.Name = "txtHistory";
            this.txtHistory.ReadOnly = true;
            this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHistory.Size = new System.Drawing.Size(242, 329);
            this.txtHistory.TabIndex = 0;
            this.txtHistory.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtHistory_MouseUp);
            // 
            // lblHistory
            // 
            this.lblHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            this.lblHistory.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHistory.Location = new System.Drawing.Point(10, 242);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(242, 22);
            this.lblHistory.TabIndex = 1;
            this.lblHistory.Text = "HISTORICAL DIAGNOSIS:";
            this.lblHistory.DoubleClick += new System.EventHandler(this.lblHistory_DoubleClick);
            this.lblHistory.MouseLeave += new System.EventHandler(this.lblHistory_MouseLeave);
            this.lblHistory.MouseHover += new System.EventHandler(this.lblHistory_MouseHover);
            // 
            // txtClinicalFindings
            // 
            this.txtClinicalFindings.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtClinicalFindings.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClinicalFindings.Location = new System.Drawing.Point(10, 132);
            this.txtClinicalFindings.Multiline = true;
            this.txtClinicalFindings.Name = "txtClinicalFindings";
            this.txtClinicalFindings.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtClinicalFindings.Size = new System.Drawing.Size(242, 110);
            this.txtClinicalFindings.TabIndex = 2;
            this.txtClinicalFindings.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtClinicalFindings_MouseUp);
            // 
            // lblClinicalFindings
            // 
            this.lblClinicalFindings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            this.lblClinicalFindings.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblClinicalFindings.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClinicalFindings.Location = new System.Drawing.Point(10, 110);
            this.lblClinicalFindings.Name = "lblClinicalFindings";
            this.lblClinicalFindings.Size = new System.Drawing.Size(242, 22);
            this.lblClinicalFindings.TabIndex = 3;
            this.lblClinicalFindings.Text = "CLINICAL FINDINGS:";
            this.lblClinicalFindings.DoubleClick += new System.EventHandler(this.lblClinicalFindings_DoubleClick);
            this.lblClinicalFindings.MouseLeave += new System.EventHandler(this.lblClinicalFindings_MouseLeave);
            this.lblClinicalFindings.MouseHover += new System.EventHandler(this.lblClinicalFindings_MouseHover);
            // 
            // txtChiefComplaint
            // 
            this.txtChiefComplaint.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtChiefComplaint.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChiefComplaint.Location = new System.Drawing.Point(10, 30);
            this.txtChiefComplaint.Multiline = true;
            this.txtChiefComplaint.Name = "txtChiefComplaint";
            this.txtChiefComplaint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtChiefComplaint.Size = new System.Drawing.Size(242, 80);
            this.txtChiefComplaint.TabIndex = 4;
            this.txtChiefComplaint.MouseUp += new System.Windows.Forms.MouseEventHandler(this.txtChiefComplaint_MouseUp);
            // 
            // lblChiefComplaint
            // 
            this.lblChiefComplaint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            this.lblChiefComplaint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChiefComplaint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChiefComplaint.Location = new System.Drawing.Point(10, 10);
            this.lblChiefComplaint.Name = "lblChiefComplaint";
            this.lblChiefComplaint.Size = new System.Drawing.Size(242, 20);
            this.lblChiefComplaint.TabIndex = 5;
            this.lblChiefComplaint.Text = "CHIEF COMPLAINT:";
            this.lblChiefComplaint.DoubleClick += new System.EventHandler(this.lblChiefComplaint_DoubleClick);
            this.lblChiefComplaint.MouseLeave += new System.EventHandler(this.lblChiefComplaint_MouseLeave);
            this.lblChiefComplaint.MouseHover += new System.EventHandler(this.lblChiefComplaint_MouseHover);
            // 
            // pnlHeader
            // 
            this.pnlHeader.Angle = 90F;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlHeader.Color1 = System.Drawing.Color.White;
            this.pnlHeader.Color2 = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnNewVisit);
            this.pnlHeader.Controls.Add(this.btnPrintVisit);
            this.pnlHeader.Controls.Add(this.btnDeleteVisit);
            this.pnlHeader.Controls.Add(this.txtConsultID);
            this.pnlHeader.Controls.Add(this.btnSaveVisit);
            this.pnlHeader.Controls.Add(this.txtConsultNo);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblPatientInfo);
            this.pnlHeader.Controls.Add(this.lblVisitInfo);
            this.pnlHeader.Controls.Add(this.lblDoctorHeader);
            this.pnlHeader.Controls.Add(this.cboDoctor);
            this.pnlHeader.Controls.Add(this.lblAlert);
            this.pnlHeader.Controls.Add(this.dtpExamDate);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlHeader.Size = new System.Drawing.Size(1370, 78);
            this.pnlHeader.TabIndex = 1;
            // 
            // btnNewVisit
            // 
            this.btnNewVisit.BackColor = System.Drawing.Color.ForestGreen;
            this.btnNewVisit.FlatAppearance.BorderSize = 0;
            this.btnNewVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewVisit.ForeColor = System.Drawing.Color.White;
            this.btnNewVisit.Location = new System.Drawing.Point(1271, 37);
            this.btnNewVisit.Name = "btnNewVisit";
            this.btnNewVisit.Size = new System.Drawing.Size(103, 34);
            this.btnNewVisit.TabIndex = 12;
            this.btnNewVisit.Text = "New Visit";
            this.btnNewVisit.UseVisualStyleBackColor = false;
            this.btnNewVisit.Click += new System.EventHandler(this.btnNewVisit_Click);
            // 
            // btnPrintVisit
            // 
            this.btnPrintVisit.BackColor = System.Drawing.Color.Olive;
            this.btnPrintVisit.FlatAppearance.BorderSize = 0;
            this.btnPrintVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintVisit.ForeColor = System.Drawing.Color.White;
            this.btnPrintVisit.Location = new System.Drawing.Point(1162, 37);
            this.btnPrintVisit.Name = "btnPrintVisit";
            this.btnPrintVisit.Size = new System.Drawing.Size(103, 34);
            this.btnPrintVisit.TabIndex = 11;
            this.btnPrintVisit.Text = "Print Visit";
            this.btnPrintVisit.UseVisualStyleBackColor = false;
            this.btnPrintVisit.Click += new System.EventHandler(this.btnPrintVisit_Click);
            // 
            // btnDeleteVisit
            // 
            this.btnDeleteVisit.BackColor = System.Drawing.Color.Crimson;
            this.btnDeleteVisit.FlatAppearance.BorderSize = 0;
            this.btnDeleteVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteVisit.ForeColor = System.Drawing.Color.White;
            this.btnDeleteVisit.Location = new System.Drawing.Point(1053, 37);
            this.btnDeleteVisit.Name = "btnDeleteVisit";
            this.btnDeleteVisit.Size = new System.Drawing.Size(103, 34);
            this.btnDeleteVisit.TabIndex = 10;
            this.btnDeleteVisit.Text = "Delete Visit";
            this.btnDeleteVisit.UseVisualStyleBackColor = false;
            this.btnDeleteVisit.Click += new System.EventHandler(this.btnDeleteVisit_Click);
            // 
            // txtConsultID
            // 
            this.txtConsultID.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConsultID.Location = new System.Drawing.Point(369, 39);
            this.txtConsultID.Name = "txtConsultID";
            this.txtConsultID.ReadOnly = true;
            this.txtConsultID.Size = new System.Drawing.Size(66, 33);
            this.txtConsultID.TabIndex = 9;
            this.txtConsultID.Visible = false;
            // 
            // btnSaveVisit
            // 
            this.btnSaveVisit.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnSaveVisit.FlatAppearance.BorderSize = 0;
            this.btnSaveVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveVisit.ForeColor = System.Drawing.Color.White;
            this.btnSaveVisit.Location = new System.Drawing.Point(944, 38);
            this.btnSaveVisit.Name = "btnSaveVisit";
            this.btnSaveVisit.Size = new System.Drawing.Size(103, 34);
            this.btnSaveVisit.TabIndex = 8;
            this.btnSaveVisit.Text = "Save Visit";
            this.btnSaveVisit.UseVisualStyleBackColor = false;
            this.btnSaveVisit.Click += new System.EventHandler(this.btnSaveVisit_Click);
            // 
            // txtConsultNo
            // 
            this.txtConsultNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConsultNo.Location = new System.Drawing.Point(443, 39);
            this.txtConsultNo.Name = "txtConsultNo";
            this.txtConsultNo.ReadOnly = true;
            this.txtConsultNo.Size = new System.Drawing.Size(66, 33);
            this.txtConsultNo.TabIndex = 7;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(12, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(411, 33);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "<< Dental Clinic - Patient Diagnosis && Exam Entry";
            this.lblTitle.DoubleClick += new System.EventHandler(this.lblTitle_DoubleClick);
            this.lblTitle.MouseLeave += new System.EventHandler(this.lblTitle_MouseLeave);
            this.lblTitle.MouseHover += new System.EventHandler(this.lblTitle_MouseHover);
            // 
            // lblPatientInfo
            // 
            this.lblPatientInfo.AutoSize = true;
            this.lblPatientInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientInfo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInfo.Location = new System.Drawing.Point(15, 42);
            this.lblPatientInfo.Name = "lblPatientInfo";
            this.lblPatientInfo.Size = new System.Drawing.Size(171, 26);
            this.lblPatientInfo.TabIndex = 1;
            this.lblPatientInfo.Text = "PATIENT: - | ID: - | Sex: -";
            // 
            // lblVisitInfo
            // 
            this.lblVisitInfo.AutoSize = true;
            this.lblVisitInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblVisitInfo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVisitInfo.Location = new System.Drawing.Point(440, 12);
            this.lblVisitInfo.Name = "lblVisitInfo";
            this.lblVisitInfo.Size = new System.Drawing.Size(76, 26);
            this.lblVisitInfo.TabIndex = 2;
            this.lblVisitInfo.Text = "Visit No. #";
            // 
            // lblDoctorHeader
            // 
            this.lblDoctorHeader.AutoSize = true;
            this.lblDoctorHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctorHeader.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorHeader.Location = new System.Drawing.Point(522, 12);
            this.lblDoctorHeader.Name = "lblDoctorHeader";
            this.lblDoctorHeader.Size = new System.Drawing.Size(58, 26);
            this.lblDoctorHeader.TabIndex = 3;
            this.lblDoctorHeader.Text = "Doctor:";
            // 
            // cboDoctor
            // 
            this.cboDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoctor.Location = new System.Drawing.Point(527, 38);
            this.cboDoctor.Name = "cboDoctor";
            this.cboDoctor.Size = new System.Drawing.Size(237, 34);
            this.cboDoctor.TabIndex = 4;
            // 
            // lblAlert
            // 
            this.lblAlert.AutoSize = true;
            this.lblAlert.BackColor = System.Drawing.Color.Transparent;
            this.lblAlert.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlert.ForeColor = System.Drawing.Color.Crimson;
            this.lblAlert.Location = new System.Drawing.Point(784, 15);
            this.lblAlert.Name = "lblAlert";
            this.lblAlert.Size = new System.Drawing.Size(85, 15);
            this.lblAlert.TabIndex = 5;
            this.lblAlert.Text = "ALERTS: None";
            // 
            // dtpExamDate
            // 
            this.dtpExamDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExamDate.Location = new System.Drawing.Point(787, 39);
            this.dtpExamDate.Name = "dtpExamDate";
            this.dtpExamDate.Size = new System.Drawing.Size(120, 33);
            this.dtpExamDate.TabIndex = 6;
            // 
            // Dental_Exam_Entry
            // 
            this.ClientSize = new System.Drawing.Size(1370, 681);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Dental_Exam_Entry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dental Diagnosis & Exam Entry";
            this.Load += new System.EventHandler(this.Dental_Exam_Entry_Load);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitLeftRight.Panel1.ResumeLayout(false);
            this.splitLeftRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitLeftRight)).EndInit();
            this.splitLeftRight.ResumeLayout(false);
            this.pnlEntryArea.ResumeLayout(false);
            this.pnlEntryArea.PerformLayout();
            this.pnlChartArea.ResumeLayout(false);
            this.pnlGridArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExamItems)).EndInit();
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.pnlClinicalNotes.ResumeLayout(false);
            this.pnlClinicalNotes.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        private TextBox txtConsultNo;
        private Button btnSaveVisit;
        private TextBox txtConsultID;
        private Button btnNewVisit;
        private Button btnPrintVisit;
        private Button btnDeleteVisit;
        private Controls.GradientPanel pnlHeader;
        private Controls.GradientPanel pnlChartArea;
        private Controls.GradientPanel pnlArchCanvas;
        private Controls.GradientPanel pnlEntryArea;
    }
}