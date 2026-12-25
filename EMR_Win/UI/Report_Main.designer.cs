
namespace EMR_Win.UI
{
    partial class Report_Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelBody = new EMR_Win.Controls.GradientPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.ReportID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReportName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.materialLabel5 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.lbProcedure = new System.Windows.Forms.Label();
            this.cboProcedure = new System.Windows.Forms.ComboBox();
            this.groupBoxByDate = new System.Windows.Forms.GroupBox();
            this.rdoByDischargeDate = new System.Windows.Forms.RadioButton();
            this.rdoByAdmissionDate = new System.Windows.Forms.RadioButton();
            this.rdoByDocumentDate = new System.Windows.Forms.RadioButton();
            this.lbState = new System.Windows.Forms.Label();
            this.cboStateDivision = new System.Windows.Forms.ComboBox();
            this.lbTownship = new System.Windows.Forms.Label();
            this.cboTownship = new System.Windows.Forms.ComboBox();
            this.txtNRC = new System.Windows.Forms.TextBox();
            this.lbNRC = new System.Windows.Forms.Label();
            this.lbDischargeStatus = new System.Windows.Forms.Label();
            this.cboDischargeStatus = new System.Windows.Forms.ComboBox();
            this.txtICDCode = new System.Windows.Forms.TextBox();
            this.lbICDCode = new System.Windows.Forms.Label();
            this.lbFather = new System.Windows.Forms.Label();
            this.txtFatherName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lbPhone = new System.Windows.Forms.Label();
            this.lbGender = new System.Windows.Forms.Label();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.lbAge = new System.Windows.Forms.Label();
            this.cboAge = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.lbName = new System.Windows.Forms.Label();
            this.lbDateFrom = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.Label();
            this.lbBranch = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.lbDepartment = new System.Windows.Forms.Label();
            this.cboDate = new System.Windows.Forms.ComboBox();
            this.lbDoctor = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.cboDoctor = new System.Windows.Forms.ComboBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.txtRegNo = new System.Windows.Forms.TextBox();
            this.lbRegNo = new System.Windows.Forms.Label();
            this.lbDateTo = new System.Windows.Forms.Label();
            this.txtVisitNo = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExcel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cboMO = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboAssistant = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboEndoscopist = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.cboTechnician = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtAdmissionNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.gPanelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBoxByDate.SuspendLayout();
            this.gPanelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelBody
            // 
            this.gPanelBody.Angle = 90F;
            this.gPanelBody.Color1 = System.Drawing.Color.White;
            this.gPanelBody.Color2 = System.Drawing.Color.White;
            this.gPanelBody.Controls.Add(this.splitContainer1);
            this.gPanelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelBody.Location = new System.Drawing.Point(3, 75);
            this.gPanelBody.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gPanelBody.Name = "gPanelBody";
            this.gPanelBody.Padding = new System.Windows.Forms.Padding(8, 12, 8, 12);
            this.gPanelBody.Size = new System.Drawing.Size(1261, 710);
            this.gPanelBody.TabIndex = 1;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(8, 12);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel2);
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.txtAdmissionNo);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.lbProcedure);
            this.splitContainer1.Panel2.Controls.Add(this.cboProcedure);
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxByDate);
            this.splitContainer1.Panel2.Controls.Add(this.lbState);
            this.splitContainer1.Panel2.Controls.Add(this.cboStateDivision);
            this.splitContainer1.Panel2.Controls.Add(this.lbTownship);
            this.splitContainer1.Panel2.Controls.Add(this.cboTownship);
            this.splitContainer1.Panel2.Controls.Add(this.txtNRC);
            this.splitContainer1.Panel2.Controls.Add(this.lbNRC);
            this.splitContainer1.Panel2.Controls.Add(this.lbDischargeStatus);
            this.splitContainer1.Panel2.Controls.Add(this.cboDischargeStatus);
            this.splitContainer1.Panel2.Controls.Add(this.txtICDCode);
            this.splitContainer1.Panel2.Controls.Add(this.lbICDCode);
            this.splitContainer1.Panel2.Controls.Add(this.lbFather);
            this.splitContainer1.Panel2.Controls.Add(this.txtFatherName);
            this.splitContainer1.Panel2.Controls.Add(this.txtPhone);
            this.splitContainer1.Panel2.Controls.Add(this.lbPhone);
            this.splitContainer1.Panel2.Controls.Add(this.lbGender);
            this.splitContainer1.Panel2.Controls.Add(this.cboGender);
            this.splitContainer1.Panel2.Controls.Add(this.lbAge);
            this.splitContainer1.Panel2.Controls.Add(this.cboAge);
            this.splitContainer1.Panel2.Controls.Add(this.label6);
            this.splitContainer1.Panel2.Controls.Add(this.cboCategory);
            this.splitContainer1.Panel2.Controls.Add(this.txtPatientName);
            this.splitContainer1.Panel2.Controls.Add(this.lbName);
            this.splitContainer1.Panel2.Controls.Add(this.lbDateFrom);
            this.splitContainer1.Panel2.Controls.Add(this.lbDate);
            this.splitContainer1.Panel2.Controls.Add(this.lbBranch);
            this.splitContainer1.Panel2.Controls.Add(this.cboDepartment);
            this.splitContainer1.Panel2.Controls.Add(this.cboBranch);
            this.splitContainer1.Panel2.Controls.Add(this.lbDepartment);
            this.splitContainer1.Panel2.Controls.Add(this.cboDate);
            this.splitContainer1.Panel2.Controls.Add(this.lbDoctor);
            this.splitContainer1.Panel2.Controls.Add(this.dtpFrom);
            this.splitContainer1.Panel2.Controls.Add(this.cboDoctor);
            this.splitContainer1.Panel2.Controls.Add(this.dtpTo);
            this.splitContainer1.Panel2.Controls.Add(this.txtRegNo);
            this.splitContainer1.Panel2.Controls.Add(this.lbRegNo);
            this.splitContainer1.Panel2.Controls.Add(this.lbDateTo);
            this.splitContainer1.Panel2.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.splitContainer1.Size = new System.Drawing.Size(1245, 686);
            this.splitContainer1.SplitterDistance = 471;
            this.splitContainer1.TabIndex = 120;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvReport);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(10, 60);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(5);
            this.panel2.Size = new System.Drawing.Size(451, 616);
            this.panel2.TabIndex = 121;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.AliceBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReport.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ReportID,
            this.ReportName});
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(5, 5);
            this.dgvReport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersWidth = 51;
            this.dgvReport.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.dgvReport.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvReport.RowTemplate.Height = 49;
            this.dgvReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvReport.Size = new System.Drawing.Size(441, 606);
            this.dgvReport.TabIndex = 0;
            this.dgvReport.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReport_CellClick);
            this.dgvReport.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReport_CellDoubleClick);
            this.dgvReport.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvReport_DataError);
            // 
            // ReportID
            // 
            this.ReportID.DataPropertyName = "Rpt_ID";
            this.ReportID.HeaderText = "ReportID";
            this.ReportID.MinimumWidth = 6;
            this.ReportID.Name = "ReportID";
            this.ReportID.ReadOnly = true;
            this.ReportID.Visible = false;
            this.ReportID.Width = 125;
            // 
            // ReportName
            // 
            this.ReportName.DataPropertyName = "Rpt_Name";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReportName.DefaultCellStyle = dataGridViewCellStyle2;
            this.ReportName.HeaderText = "Available Report";
            this.ReportName.MinimumWidth = 6;
            this.ReportName.Name = "ReportName";
            this.ReportName.ReadOnly = true;
            this.ReportName.Width = 350;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.materialLabel5);
            this.panel1.Controls.Add(this.txtID);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(451, 50);
            this.panel1.TabIndex = 120;
            // 
            // materialLabel5
            // 
            this.materialLabel5.AutoSize = true;
            this.materialLabel5.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.materialLabel5.Location = new System.Drawing.Point(20, 7);
            this.materialLabel5.Name = "materialLabel5";
            this.materialLabel5.Size = new System.Drawing.Size(136, 35);
            this.materialLabel5.TabIndex = 119;
            this.materialLabel5.Text = "Select Report!";
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.SystemColors.Control;
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtID.Enabled = false;
            this.txtID.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.ForeColor = System.Drawing.Color.Gray;
            this.txtID.Location = new System.Drawing.Point(379, 7);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(42, 35);
            this.txtID.TabIndex = 117;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Gray;
            this.label15.Location = new System.Drawing.Point(358, 7);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(25, 35);
            this.label15.TabIndex = 118;
            this.label15.Text = "#";
            // 
            // lbProcedure
            // 
            this.lbProcedure.AutoSize = true;
            this.lbProcedure.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProcedure.Location = new System.Drawing.Point(450, 265);
            this.lbProcedure.Name = "lbProcedure";
            this.lbProcedure.Size = new System.Drawing.Size(86, 30);
            this.lbProcedure.TabIndex = 59;
            this.lbProcedure.Text = "Procedure";
            this.lbProcedure.DoubleClick += new System.EventHandler(this.lbProcedure_DoubleClick);
            // 
            // cboProcedure
            // 
            this.cboProcedure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboProcedure.DropDownHeight = 174;
            this.cboProcedure.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProcedure.DropDownWidth = 121;
            this.cboProcedure.Enabled = false;
            this.cboProcedure.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboProcedure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboProcedure.FormattingEnabled = true;
            this.cboProcedure.IntegralHeight = false;
            this.cboProcedure.ItemHeight = 30;
            this.cboProcedure.Location = new System.Drawing.Point(453, 296);
            this.cboProcedure.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboProcedure.MaxDropDownItems = 4;
            this.cboProcedure.Name = "cboProcedure";
            this.cboProcedure.Size = new System.Drawing.Size(250, 38);
            this.cboProcedure.TabIndex = 60;
            // 
            // groupBoxByDate
            // 
            this.groupBoxByDate.Controls.Add(this.rdoByDischargeDate);
            this.groupBoxByDate.Controls.Add(this.rdoByAdmissionDate);
            this.groupBoxByDate.Controls.Add(this.rdoByDocumentDate);
            this.groupBoxByDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxByDate.Location = new System.Drawing.Point(454, 3);
            this.groupBoxByDate.Name = "groupBoxByDate";
            this.groupBoxByDate.Size = new System.Drawing.Size(255, 104);
            this.groupBoxByDate.TabIndex = 58;
            this.groupBoxByDate.TabStop = false;
            // 
            // rdoByDischargeDate
            // 
            this.rdoByDischargeDate.AutoSize = true;
            this.rdoByDischargeDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByDischargeDate.Location = new System.Drawing.Point(58, 70);
            this.rdoByDischargeDate.Name = "rdoByDischargeDate";
            this.rdoByDischargeDate.Size = new System.Drawing.Size(142, 34);
            this.rdoByDischargeDate.TabIndex = 2;
            this.rdoByDischargeDate.Text = "Discharge Date";
            this.rdoByDischargeDate.UseVisualStyleBackColor = true;
            // 
            // rdoByAdmissionDate
            // 
            this.rdoByAdmissionDate.AutoSize = true;
            this.rdoByAdmissionDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByAdmissionDate.Location = new System.Drawing.Point(58, 45);
            this.rdoByAdmissionDate.Name = "rdoByAdmissionDate";
            this.rdoByAdmissionDate.Size = new System.Drawing.Size(144, 34);
            this.rdoByAdmissionDate.TabIndex = 1;
            this.rdoByAdmissionDate.Text = "Admission Date";
            this.rdoByAdmissionDate.UseVisualStyleBackColor = true;
            // 
            // rdoByDocumentDate
            // 
            this.rdoByDocumentDate.AutoSize = true;
            this.rdoByDocumentDate.Checked = true;
            this.rdoByDocumentDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByDocumentDate.Location = new System.Drawing.Point(58, 19);
            this.rdoByDocumentDate.Name = "rdoByDocumentDate";
            this.rdoByDocumentDate.Size = new System.Drawing.Size(145, 34);
            this.rdoByDocumentDate.TabIndex = 0;
            this.rdoByDocumentDate.TabStop = true;
            this.rdoByDocumentDate.Text = "Document Date";
            this.rdoByDocumentDate.UseVisualStyleBackColor = true;
            // 
            // lbState
            // 
            this.lbState.AutoSize = true;
            this.lbState.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbState.Location = new System.Drawing.Point(142, 344);
            this.lbState.Name = "lbState";
            this.lbState.Size = new System.Drawing.Size(122, 30);
            this.lbState.TabIndex = 56;
            this.lbState.Text = "State / Division";
            this.lbState.DoubleClick += new System.EventHandler(this.lbState_DoubleClick);
            // 
            // cboStateDivision
            // 
            this.cboStateDivision.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboStateDivision.DropDownHeight = 174;
            this.cboStateDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStateDivision.DropDownWidth = 121;
            this.cboStateDivision.Enabled = false;
            this.cboStateDivision.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStateDivision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboStateDivision.FormattingEnabled = true;
            this.cboStateDivision.IntegralHeight = false;
            this.cboStateDivision.ItemHeight = 30;
            this.cboStateDivision.Location = new System.Drawing.Point(148, 375);
            this.cboStateDivision.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboStateDivision.MaxDropDownItems = 4;
            this.cboStateDivision.Name = "cboStateDivision";
            this.cboStateDivision.Size = new System.Drawing.Size(250, 38);
            this.cboStateDivision.TabIndex = 57;
            this.cboStateDivision.SelectedValueChanged += new System.EventHandler(this.cboStateDivision_SelectedValueChanged);
            // 
            // lbTownship
            // 
            this.lbTownship.AutoSize = true;
            this.lbTownship.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTownship.Location = new System.Drawing.Point(452, 345);
            this.lbTownship.Name = "lbTownship";
            this.lbTownship.Size = new System.Drawing.Size(81, 30);
            this.lbTownship.TabIndex = 54;
            this.lbTownship.Text = "Township";
            this.lbTownship.DoubleClick += new System.EventHandler(this.lbTownship_DoubleClick);
            // 
            // cboTownship
            // 
            this.cboTownship.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboTownship.DropDownHeight = 174;
            this.cboTownship.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTownship.DropDownWidth = 121;
            this.cboTownship.Enabled = false;
            this.cboTownship.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTownship.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboTownship.FormattingEnabled = true;
            this.cboTownship.IntegralHeight = false;
            this.cboTownship.ItemHeight = 30;
            this.cboTownship.Location = new System.Drawing.Point(454, 375);
            this.cboTownship.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboTownship.MaxDropDownItems = 4;
            this.cboTownship.Name = "cboTownship";
            this.cboTownship.Size = new System.Drawing.Size(250, 38);
            this.cboTownship.TabIndex = 55;
            // 
            // txtNRC
            // 
            this.txtNRC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNRC.Enabled = false;
            this.txtNRC.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNRC.Location = new System.Drawing.Point(149, 610);
            this.txtNRC.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtNRC.MaxLength = 50;
            this.txtNRC.Name = "txtNRC";
            this.txtNRC.Size = new System.Drawing.Size(250, 37);
            this.txtNRC.TabIndex = 53;
            // 
            // lbNRC
            // 
            this.lbNRC.AutoSize = true;
            this.lbNRC.BackColor = System.Drawing.Color.Transparent;
            this.lbNRC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbNRC.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNRC.Location = new System.Drawing.Point(144, 583);
            this.lbNRC.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbNRC.Name = "lbNRC";
            this.lbNRC.Size = new System.Drawing.Size(44, 30);
            this.lbNRC.TabIndex = 52;
            this.lbNRC.Text = "NRC";
            this.lbNRC.DoubleClick += new System.EventHandler(this.lbNRC_DoubleClick);
            // 
            // lbDischargeStatus
            // 
            this.lbDischargeStatus.AutoSize = true;
            this.lbDischargeStatus.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDischargeStatus.Location = new System.Drawing.Point(451, 187);
            this.lbDischargeStatus.Name = "lbDischargeStatus";
            this.lbDischargeStatus.Size = new System.Drawing.Size(134, 30);
            this.lbDischargeStatus.TabIndex = 49;
            this.lbDischargeStatus.Text = "Discharge Status";
            this.lbDischargeStatus.DoubleClick += new System.EventHandler(this.lbDischargeStatus_DoubleClick);
            // 
            // cboDischargeStatus
            // 
            this.cboDischargeStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboDischargeStatus.DropDownHeight = 174;
            this.cboDischargeStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDischargeStatus.DropDownWidth = 121;
            this.cboDischargeStatus.Enabled = false;
            this.cboDischargeStatus.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDischargeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboDischargeStatus.FormattingEnabled = true;
            this.cboDischargeStatus.IntegralHeight = false;
            this.cboDischargeStatus.ItemHeight = 30;
            this.cboDischargeStatus.Location = new System.Drawing.Point(454, 218);
            this.cboDischargeStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboDischargeStatus.MaxDropDownItems = 4;
            this.cboDischargeStatus.Name = "cboDischargeStatus";
            this.cboDischargeStatus.Size = new System.Drawing.Size(250, 38);
            this.cboDischargeStatus.TabIndex = 50;
            // 
            // txtICDCode
            // 
            this.txtICDCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtICDCode.Enabled = false;
            this.txtICDCode.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtICDCode.Location = new System.Drawing.Point(147, 297);
            this.txtICDCode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtICDCode.MaxLength = 50;
            this.txtICDCode.Name = "txtICDCode";
            this.txtICDCode.Size = new System.Drawing.Size(250, 37);
            this.txtICDCode.TabIndex = 48;
            this.txtICDCode.DoubleClick += new System.EventHandler(this.txtICDCode_DoubleClick);
            // 
            // lbICDCode
            // 
            this.lbICDCode.AutoSize = true;
            this.lbICDCode.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbICDCode.Location = new System.Drawing.Point(141, 262);
            this.lbICDCode.Name = "lbICDCode";
            this.lbICDCode.Size = new System.Drawing.Size(78, 30);
            this.lbICDCode.TabIndex = 47;
            this.lbICDCode.Text = "ICD Code";
            this.lbICDCode.DoubleClick += new System.EventHandler(this.lbICDCode_DoubleClick);
            // 
            // lbFather
            // 
            this.lbFather.AutoSize = true;
            this.lbFather.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFather.Location = new System.Drawing.Point(457, 502);
            this.lbFather.Name = "lbFather";
            this.lbFather.Size = new System.Drawing.Size(106, 30);
            this.lbFather.TabIndex = 46;
            this.lbFather.Text = "Father Name";
            this.lbFather.DoubleClick += new System.EventHandler(this.lbFather_DoubleClick);
            // 
            // txtFatherName
            // 
            this.txtFatherName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFatherName.Enabled = false;
            this.txtFatherName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFatherName.Location = new System.Drawing.Point(457, 535);
            this.txtFatherName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFatherName.MaxLength = 50;
            this.txtFatherName.Name = "txtFatherName";
            this.txtFatherName.Size = new System.Drawing.Size(253, 37);
            this.txtFatherName.TabIndex = 45;
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Enabled = false;
            this.txtPhone.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.Location = new System.Drawing.Point(453, 455);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPhone.MaxLength = 50;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(250, 37);
            this.txtPhone.TabIndex = 44;
            // 
            // lbPhone
            // 
            this.lbPhone.AutoSize = true;
            this.lbPhone.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPhone.Location = new System.Drawing.Point(453, 425);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(58, 30);
            this.lbPhone.TabIndex = 43;
            this.lbPhone.Text = "Phone";
            this.lbPhone.DoubleClick += new System.EventHandler(this.lbPhone_DoubleClick);
            // 
            // lbGender
            // 
            this.lbGender.AutoSize = true;
            this.lbGender.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGender.Location = new System.Drawing.Point(453, 579);
            this.lbGender.Name = "lbGender";
            this.lbGender.Size = new System.Drawing.Size(63, 30);
            this.lbGender.TabIndex = 41;
            this.lbGender.Text = "Gender";
            this.lbGender.DoubleClick += new System.EventHandler(this.lbGender_DoubleClick);
            // 
            // cboGender
            // 
            this.cboGender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboGender.DropDownHeight = 174;
            this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGender.DropDownWidth = 121;
            this.cboGender.Enabled = false;
            this.cboGender.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboGender.FormattingEnabled = true;
            this.cboGender.IntegralHeight = false;
            this.cboGender.ItemHeight = 30;
            this.cboGender.Location = new System.Drawing.Point(459, 610);
            this.cboGender.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboGender.MaxDropDownItems = 4;
            this.cboGender.Name = "cboGender";
            this.cboGender.Size = new System.Drawing.Size(117, 38);
            this.cboGender.TabIndex = 42;
            // 
            // lbAge
            // 
            this.lbAge.AutoSize = true;
            this.lbAge.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAge.Location = new System.Drawing.Point(594, 575);
            this.lbAge.Name = "lbAge";
            this.lbAge.Size = new System.Drawing.Size(89, 30);
            this.lbAge.TabIndex = 39;
            this.lbAge.Text = "Age Range";
            this.lbAge.DoubleClick += new System.EventHandler(this.lbAge_DoubleClick);
            // 
            // cboAge
            // 
            this.cboAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboAge.DropDownHeight = 174;
            this.cboAge.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAge.DropDownWidth = 121;
            this.cboAge.Enabled = false;
            this.cboAge.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboAge.FormattingEnabled = true;
            this.cboAge.IntegralHeight = false;
            this.cboAge.ItemHeight = 30;
            this.cboAge.Location = new System.Drawing.Point(597, 609);
            this.cboAge.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboAge.MaxDropDownItems = 4;
            this.cboAge.Name = "cboAge";
            this.cboAge.Size = new System.Drawing.Size(113, 38);
            this.cboAge.TabIndex = 40;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(43, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 26);
            this.label6.TabIndex = 35;
            this.label6.Text = "Category";
            this.label6.Visible = false;
            // 
            // cboCategory
            // 
            this.cboCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboCategory.DropDownHeight = 174;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.DropDownWidth = 121;
            this.cboCategory.Enabled = false;
            this.cboCategory.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboCategory.FormattingEnabled = true;
            this.cboCategory.IntegralHeight = false;
            this.cboCategory.ItemHeight = 26;
            this.cboCategory.Location = new System.Drawing.Point(46, 63);
            this.cboCategory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboCategory.MaxDropDownItems = 4;
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(54, 34);
            this.cboCategory.TabIndex = 36;
            this.cboCategory.Visible = false;
            // 
            // txtPatientName
            // 
            this.txtPatientName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPatientName.Enabled = false;
            this.txtPatientName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientName.Location = new System.Drawing.Point(146, 535);
            this.txtPatientName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPatientName.MaxLength = 50;
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(253, 37);
            this.txtPatientName.TabIndex = 34;
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbName.Location = new System.Drawing.Point(140, 502);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(112, 30);
            this.lbName.TabIndex = 33;
            this.lbName.Text = "Patient Name";
            this.lbName.DoubleClick += new System.EventHandler(this.lbName_DoubleClick);
            // 
            // lbDateFrom
            // 
            this.lbDateFrom.AutoSize = true;
            this.lbDateFrom.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDateFrom.Location = new System.Drawing.Point(221, 22);
            this.lbDateFrom.Name = "lbDateFrom";
            this.lbDateFrom.Size = new System.Drawing.Size(50, 30);
            this.lbDateFrom.TabIndex = 25;
            this.lbDateFrom.Text = "From";
            this.lbDateFrom.Visible = false;
            this.lbDateFrom.DoubleClick += new System.EventHandler(this.lbDate_DoubleClick);
            // 
            // lbDate
            // 
            this.lbDate.AutoSize = true;
            this.lbDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDate.Location = new System.Drawing.Point(143, 22);
            this.lbDate.Name = "lbDate";
            this.lbDate.Size = new System.Drawing.Size(46, 30);
            this.lbDate.TabIndex = 15;
            this.lbDate.Text = "Date";
            this.lbDate.Click += new System.EventHandler(this.lbDate_DoubleClick);
            // 
            // lbBranch
            // 
            this.lbBranch.AutoSize = true;
            this.lbBranch.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBranch.Location = new System.Drawing.Point(143, 112);
            this.lbBranch.Name = "lbBranch";
            this.lbBranch.Size = new System.Drawing.Size(64, 30);
            this.lbBranch.TabIndex = 22;
            this.lbBranch.Text = "Branch";
            this.lbBranch.DoubleClick += new System.EventHandler(this.lbBranch_DoubleClick);
            // 
            // cboDepartment
            // 
            this.cboDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboDepartment.DropDownHeight = 174;
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.DropDownWidth = 121;
            this.cboDepartment.Enabled = false;
            this.cboDepartment.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.IntegralHeight = false;
            this.cboDepartment.ItemHeight = 30;
            this.cboDepartment.Location = new System.Drawing.Point(457, 142);
            this.cboDepartment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboDepartment.MaxDropDownItems = 4;
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(250, 38);
            this.cboDepartment.TabIndex = 20;
            // 
            // cboBranch
            // 
            this.cboBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboBranch.DropDownHeight = 174;
            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.DropDownWidth = 121;
            this.cboBranch.Enabled = false;
            this.cboBranch.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboBranch.FormattingEnabled = true;
            this.cboBranch.IntegralHeight = false;
            this.cboBranch.ItemHeight = 30;
            this.cboBranch.Location = new System.Drawing.Point(146, 142);
            this.cboBranch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboBranch.MaxDropDownItems = 4;
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.Size = new System.Drawing.Size(250, 38);
            this.cboBranch.TabIndex = 23;
            // 
            // lbDepartment
            // 
            this.lbDepartment.AutoSize = true;
            this.lbDepartment.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDepartment.Location = new System.Drawing.Point(457, 112);
            this.lbDepartment.Name = "lbDepartment";
            this.lbDepartment.Size = new System.Drawing.Size(98, 30);
            this.lbDepartment.TabIndex = 17;
            this.lbDepartment.Text = "Department";
            this.lbDepartment.DoubleClick += new System.EventHandler(this.lbDepartment_DoubleClick);
            // 
            // cboDate
            // 
            this.cboDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboDate.DropDownHeight = 862;
            this.cboDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDate.DropDownWidth = 121;
            this.cboDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboDate.FormattingEnabled = true;
            this.cboDate.IntegralHeight = false;
            this.cboDate.ItemHeight = 30;
            this.cboDate.Location = new System.Drawing.Point(146, 53);
            this.cboDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboDate.MaxDropDownItems = 20;
            this.cboDate.Name = "cboDate";
            this.cboDate.Size = new System.Drawing.Size(250, 38);
            this.cboDate.TabIndex = 14;
            this.cboDate.SelectedIndexChanged += new System.EventHandler(this.cboDate_SelectedIndexChanged);
            // 
            // lbDoctor
            // 
            this.lbDoctor.AutoSize = true;
            this.lbDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDoctor.Location = new System.Drawing.Point(140, 187);
            this.lbDoctor.Name = "lbDoctor";
            this.lbDoctor.Size = new System.Drawing.Size(61, 30);
            this.lbDoctor.TabIndex = 18;
            this.lbDoctor.Text = "Doctor";
            this.lbDoctor.DoubleClick += new System.EventHandler(this.lbDoctor_DoubleClick);
            // 
            // dtpFrom
            // 
            this.dtpFrom.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(146, 53);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpFrom.MinimumSize = new System.Drawing.Size(4, 49);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(119, 49);
            this.dtpFrom.TabIndex = 3;
            this.dtpFrom.Visible = false;
            // 
            // cboDoctor
            // 
            this.cboDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboDoctor.DropDownHeight = 174;
            this.cboDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoctor.DropDownWidth = 121;
            this.cboDoctor.Enabled = false;
            this.cboDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboDoctor.FormattingEnabled = true;
            this.cboDoctor.IntegralHeight = false;
            this.cboDoctor.ItemHeight = 30;
            this.cboDoctor.Location = new System.Drawing.Point(146, 218);
            this.cboDoctor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboDoctor.MaxDropDownItems = 4;
            this.cboDoctor.Name = "cboDoctor";
            this.cboDoctor.Size = new System.Drawing.Size(250, 38);
            this.cboDoctor.TabIndex = 21;
            // 
            // dtpTo
            // 
            this.dtpTo.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(276, 53);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpTo.MinimumSize = new System.Drawing.Size(4, 49);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(119, 49);
            this.dtpTo.TabIndex = 4;
            this.dtpTo.Visible = false;
            // 
            // txtRegNo
            // 
            this.txtRegNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegNo.Enabled = false;
            this.txtRegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegNo.Location = new System.Drawing.Point(148, 455);
            this.txtRegNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRegNo.MaxLength = 50;
            this.txtRegNo.Name = "txtRegNo";
            this.txtRegNo.Size = new System.Drawing.Size(117, 37);
            this.txtRegNo.TabIndex = 22;
            // 
            // lbRegNo
            // 
            this.lbRegNo.AutoSize = true;
            this.lbRegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegNo.Location = new System.Drawing.Point(142, 425);
            this.lbRegNo.Name = "lbRegNo";
            this.lbRegNo.Size = new System.Drawing.Size(69, 30);
            this.lbRegNo.TabIndex = 19;
            this.lbRegNo.Text = "Reg No.";
            this.lbRegNo.DoubleClick += new System.EventHandler(this.lbRegNo_DoubleClick);
            // 
            // lbDateTo
            // 
            this.lbDateTo.AutoSize = true;
            this.lbDateTo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDateTo.Location = new System.Drawing.Point(367, 22);
            this.lbDateTo.Name = "lbDateTo";
            this.lbDateTo.Size = new System.Drawing.Size(31, 30);
            this.lbDateTo.TabIndex = 16;
            this.lbDateTo.Text = "To";
            this.lbDateTo.Visible = false;
            this.lbDateTo.DoubleClick += new System.EventHandler(this.lbDate_DoubleClick);
            // 
            // txtVisitNo
            // 
            this.txtVisitNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVisitNo.Enabled = false;
            this.txtVisitNo.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVisitNo.Location = new System.Drawing.Point(631, 21);
            this.txtVisitNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtVisitNo.MaxLength = 50;
            this.txtVisitNo.Name = "txtVisitNo";
            this.txtVisitNo.Size = new System.Drawing.Size(57, 42);
            this.txtVisitNo.TabIndex = 50;
            this.txtVisitNo.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label13.Location = new System.Drawing.Point(628, 3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(63, 18);
            this.label13.TabIndex = 49;
            this.label13.Text = "Visit No.";
            this.label13.Visible = false;
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiagnosis.Enabled = false;
            this.txtDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiagnosis.Location = new System.Drawing.Point(508, 25);
            this.txtDiagnosis.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtDiagnosis.MaxLength = 50;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.Size = new System.Drawing.Size(75, 42);
            this.txtDiagnosis.TabIndex = 48;
            this.txtDiagnosis.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label11.Location = new System.Drawing.Point(505, 3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(74, 18);
            this.label11.TabIndex = 47;
            this.label11.Text = "Diagnosis";
            this.label11.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnPrint.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Image = global::EMR_Win.Properties.Resources.Print_White_Icon;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnPrint.Location = new System.Drawing.Point(940, 10);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(113, 48);
            this.btnPrint.TabIndex = 45;
            this.btnPrint.Text = "&Print";
            this.btnPrint.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExcel.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcel.Image = global::EMR_Win.Properties.Resources.Excel_Icon;
            this.btnExcel.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnExcel.Location = new System.Drawing.Point(1080, 9);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(113, 48);
            this.btnExcel.TabIndex = 24;
            this.btnExcel.Text = "&Excel";
            this.btnExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Visible = false;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label2.Location = new System.Drawing.Point(505, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 18);
            this.label2.TabIndex = 31;
            this.label2.Text = "Medical Officer";
            this.label2.Visible = false;
            // 
            // cboMO
            // 
            this.cboMO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboMO.DropDownHeight = 174;
            this.cboMO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMO.DropDownWidth = 121;
            this.cboMO.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboMO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboMO.FormattingEnabled = true;
            this.cboMO.IntegralHeight = false;
            this.cboMO.ItemHeight = 35;
            this.cboMO.Location = new System.Drawing.Point(605, 15);
            this.cboMO.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboMO.MaxDropDownItems = 4;
            this.cboMO.Name = "cboMO";
            this.cboMO.Size = new System.Drawing.Size(23, 43);
            this.cboMO.TabIndex = 32;
            this.cboMO.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label3.Location = new System.Drawing.Point(414, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 18);
            this.label3.TabIndex = 29;
            this.label3.Text = "Assistant";
            this.label3.Visible = false;
            // 
            // cboAssistant
            // 
            this.cboAssistant.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboAssistant.DropDownHeight = 174;
            this.cboAssistant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssistant.DropDownWidth = 121;
            this.cboAssistant.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboAssistant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboAssistant.FormattingEnabled = true;
            this.cboAssistant.IntegralHeight = false;
            this.cboAssistant.ItemHeight = 35;
            this.cboAssistant.Location = new System.Drawing.Point(478, 13);
            this.cboAssistant.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboAssistant.MaxDropDownItems = 4;
            this.cboAssistant.Name = "cboAssistant";
            this.cboAssistant.Size = new System.Drawing.Size(21, 43);
            this.cboAssistant.TabIndex = 30;
            this.cboAssistant.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label1.Location = new System.Drawing.Point(196, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 18);
            this.label1.TabIndex = 27;
            this.label1.Text = "Endoscopist";
            this.label1.Visible = false;
            // 
            // cboEndoscopist
            // 
            this.cboEndoscopist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboEndoscopist.DropDownHeight = 174;
            this.cboEndoscopist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEndoscopist.DropDownWidth = 121;
            this.cboEndoscopist.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboEndoscopist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboEndoscopist.FormattingEnabled = true;
            this.cboEndoscopist.IntegralHeight = false;
            this.cboEndoscopist.ItemHeight = 35;
            this.cboEndoscopist.Location = new System.Drawing.Point(282, 10);
            this.cboEndoscopist.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboEndoscopist.MaxDropDownItems = 4;
            this.cboEndoscopist.Name = "cboEndoscopist";
            this.cboEndoscopist.Size = new System.Drawing.Size(26, 43);
            this.cboEndoscopist.TabIndex = 28;
            this.cboEndoscopist.Visible = false;
            // 
            // btnClear
            // 
            this.btnClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnClear.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Image = global::EMR_Win.Properties.Resources.Clear_Filter_Icon;
            this.btnClear.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnClear.Location = new System.Drawing.Point(768, 9);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(111, 48);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "&Clear";
            this.btnClear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.txtVisitNo);
            this.gPanelTop.Controls.Add(this.label13);
            this.gPanelTop.Controls.Add(this.txtDiagnosis);
            this.gPanelTop.Controls.Add(this.label11);
            this.gPanelTop.Controls.Add(this.btnPrint);
            this.gPanelTop.Controls.Add(this.label12);
            this.gPanelTop.Controls.Add(this.cboTechnician);
            this.gPanelTop.Controls.Add(this.label10);
            this.gPanelTop.Controls.Add(this.btnExcel);
            this.gPanelTop.Controls.Add(this.btnClear);
            this.gPanelTop.Controls.Add(this.label1);
            this.gPanelTop.Controls.Add(this.cboEndoscopist);
            this.gPanelTop.Controls.Add(this.label3);
            this.gPanelTop.Controls.Add(this.cboAssistant);
            this.gPanelTop.Controls.Add(this.label2);
            this.gPanelTop.Controls.Add(this.cboMO);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(3, 3);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(1261, 72);
            this.gPanelTop.TabIndex = 50;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Pyidaungsu", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(49, 10);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(141, 41);
            this.label12.TabIndex = 49;
            this.label12.Text = "Main Report";
            // 
            // cboTechnician
            // 
            this.cboTechnician.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboTechnician.DropDownHeight = 174;
            this.cboTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTechnician.DropDownWidth = 121;
            this.cboTechnician.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboTechnician.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboTechnician.FormattingEnabled = true;
            this.cboTechnician.IntegralHeight = false;
            this.cboTechnician.ItemHeight = 35;
            this.cboTechnician.Location = new System.Drawing.Point(386, 10);
            this.cboTechnician.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboTechnician.MaxDropDownItems = 4;
            this.cboTechnician.Name = "cboTechnician";
            this.cboTechnician.Size = new System.Drawing.Size(22, 43);
            this.cboTechnician.TabIndex = 46;
            this.cboTechnician.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.label10.Location = new System.Drawing.Point(314, 21);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(79, 18);
            this.label10.TabIndex = 45;
            this.label10.Text = "Technician";
            this.label10.Visible = false;
            // 
            // txtAdmissionNo
            // 
            this.txtAdmissionNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdmissionNo.Enabled = false;
            this.txtAdmissionNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdmissionNo.Location = new System.Drawing.Point(279, 455);
            this.txtAdmissionNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAdmissionNo.MaxLength = 50;
            this.txtAdmissionNo.Name = "txtAdmissionNo";
            this.txtAdmissionNo.Size = new System.Drawing.Size(117, 37);
            this.txtAdmissionNo.TabIndex = 62;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(273, 425);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 30);
            this.label4.TabIndex = 61;
            this.label4.Text = "Admission No.";
            // 
            // Report_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 35F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1267, 789);
            this.Controls.Add(this.gPanelBody);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Report_Main";
            this.Padding = new System.Windows.Forms.Padding(3, 3, 3, 4);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report";
            this.Load += new System.EventHandler(this.Report_Main_Load);
            this.gPanelBody.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBoxByDate.ResumeLayout(false);
            this.groupBoxByDate.PerformLayout();
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Controls.GradientPanel gPanelBody;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lbDateTo;
        private System.Windows.Forms.Label lbDate;
        private System.Windows.Forms.ComboBox cboDate;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.TextBox txtRegNo;
        private System.Windows.Forms.ComboBox cboDoctor;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Label lbRegNo;
        private System.Windows.Forms.Label lbDoctor;
        private System.Windows.Forms.Label lbDepartment;
        private System.Windows.Forms.Label lbBranch;
        private System.Windows.Forms.ComboBox cboBranch;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label materialLabel5;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbDateFrom;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboMO;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboAssistant;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboEndoscopist;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lbPhone;
        private System.Windows.Forms.Label lbGender;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.Label lbAge;
        private System.Windows.Forms.ComboBox cboAge;
        private Controls.GradientPanel gPanelTop;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboTechnician;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReportID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReportName;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtVisitNo;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtICDCode;
        private System.Windows.Forms.Label lbICDCode;
        private System.Windows.Forms.Label lbFather;
        private System.Windows.Forms.TextBox txtFatherName;
        private System.Windows.Forms.Label lbDischargeStatus;
        private System.Windows.Forms.ComboBox cboDischargeStatus;
        private System.Windows.Forms.TextBox txtNRC;
        private System.Windows.Forms.Label lbNRC;
        private System.Windows.Forms.Label lbTownship;
        private System.Windows.Forms.ComboBox cboTownship;
        private System.Windows.Forms.Label lbState;
        private System.Windows.Forms.ComboBox cboStateDivision;
        private System.Windows.Forms.Label lbProcedure;
        private System.Windows.Forms.ComboBox cboProcedure;
        private System.Windows.Forms.GroupBox groupBoxByDate;
        private System.Windows.Forms.RadioButton rdoByDischargeDate;
        private System.Windows.Forms.RadioButton rdoByAdmissionDate;
        private System.Windows.Forms.RadioButton rdoByDocumentDate;
        private System.Windows.Forms.TextBox txtAdmissionNo;
        private System.Windows.Forms.Label label4;
    }
}