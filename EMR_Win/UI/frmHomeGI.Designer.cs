using EMR_Win.Controls;

namespace EMR_Win.UI
{
    partial class frmHomeGI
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ctxMenuOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripExit = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.dgvDocument = new System.Windows.Forms.DataGridView();
            this.dgvDTxtDocID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDDocTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtEndoscopist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtProcedure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtPhotoCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBooking = new System.Windows.Forms.DataGridView();
            this.dgvBTxtBookID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtBranchID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtDeptID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtGenderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtProcedureID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtPersonID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtAppDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtSex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtEndoscopist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtProcedure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBBtnAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelFilter = new EMR_Win.Controls.GradientPanel();
            this.txtFilDocNo = new System.Windows.Forms.TextBox();
            this.txtFilPhone = new System.Windows.Forms.TextBox();
            this.cboFilAge = new System.Windows.Forms.ComboBox();
            this.txtFilDiagnosis = new System.Windows.Forms.TextBox();
            this.txtFilRegNo = new System.Windows.Forms.TextBox();
            this.txtFilPatientName = new System.Windows.Forms.TextBox();
            this.cboFilProcedure = new System.Windows.Forms.ComboBox();
            this.cboFilDoctor = new System.Windows.Forms.ComboBox();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.gboxByType = new System.Windows.Forms.GroupBox();
            this.rdoByBookingDate = new System.Windows.Forms.RadioButton();
            this.rdoByDocumentDate = new System.Windows.Forms.RadioButton();
            this.gboxStatus = new System.Windows.Forms.GroupBox();
            this.rdoAll = new System.Windows.Forms.RadioButton();
            this.rdoRegistered = new System.Windows.Forms.RadioButton();
            this.rdoNew = new System.Windows.Forms.RadioButton();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.lbHome = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.lbSetting = new System.Windows.Forms.Label();
            this.btnSetting = new System.Windows.Forms.Button();
            this.lbBooking = new System.Windows.Forms.Label();
            this.btnBooking = new System.Windows.Forms.Button();
            this.lbRegister = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.settingMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tspMSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuBranch = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDepartment = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMPerson = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuPerson = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuUser = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDoctorInitial = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDoctorSpecial = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMMedicine = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuMedicine = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuChemical = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuBrand = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuGeneric = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuMedicineType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMDiagnosis = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDocCategory = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDisease = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuAllergy = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuInfection = new System.Windows.Forms.ToolStripMenuItem();
            this.iCDCodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMenuProcedure = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuPLabel = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuOType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuSType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuTProcedure = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuSuggest = new System.Windows.Forms.ToolStripMenuItem();
            this.prefixToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.dentalProcedureToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dentalDiagnosisToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMLab = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuLabTestCode = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuLabTestResultCode = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMLocation = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuVillage = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuTownship = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuCity = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuState = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuNation = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxMenuOptions.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocument)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooking)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.gboxByType.SuspendLayout();
            this.gboxStatus.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.settingMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // ctxMenuOptions
            // 
            this.ctxMenuOptions.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctxMenuOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLogout,
            this.toolStripExit});
            this.ctxMenuOptions.Name = "ctxMenuOptions";
            this.ctxMenuOptions.Size = new System.Drawing.Size(113, 48);
            this.ctxMenuOptions.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.ctxMenuOptions_ItemClicked);
            // 
            // toolStripLogout
            // 
            this.toolStripLogout.Name = "toolStripLogout";
            this.toolStripLogout.Size = new System.Drawing.Size(112, 22);
            this.toolStripLogout.Text = "Logout";
            // 
            // toolStripExit
            // 
            this.toolStripExit.Name = "toolStripExit";
            this.toolStripExit.Size = new System.Drawing.Size(112, 22);
            this.toolStripExit.Text = "Exit";
            // 
            // panelBody
            // 
            this.panelBody.Angle = 90F;
            this.panelBody.Color1 = System.Drawing.Color.White;
            this.panelBody.Color2 = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.dgvDocument);
            this.panelBody.Controls.Add(this.dgvBooking);
            this.panelBody.Controls.Add(this.panelFilter);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 63);
            this.panelBody.Margin = new System.Windows.Forms.Padding(2);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1317, 585);
            this.panelBody.TabIndex = 1;
            // 
            // dgvDocument
            // 
            this.dgvDocument.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDocument.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDocument.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocument.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvDTxtDocID,
            this.dgvDDocTypeID,
            this.dgvDTxtPatientID,
            this.dgvDTxtDate,
            this.dgvDTxtDocNo,
            this.dgvDTxtRegNo,
            this.dgvDTxtName,
            this.dgvDTxtEndoscopist,
            this.dgvDTxtProcedure,
            this.dgvDTxtPhotoCount,
            this.dgvDTxtDiagnosis});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDocument.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDocument.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDocument.Location = new System.Drawing.Point(0, 184);
            this.dgvDocument.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDocument.Name = "dgvDocument";
            this.dgvDocument.ReadOnly = true;
            this.dgvDocument.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDocument.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.RowTemplate.Height = 24;
            this.dgvDocument.Size = new System.Drawing.Size(1317, 401);
            this.dgvDocument.TabIndex = 1;
            this.dgvDocument.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocument_CellDoubleClick);
            // 
            // dgvDTxtDocID
            // 
            this.dgvDTxtDocID.DataPropertyName = "DocID";
            this.dgvDTxtDocID.HeaderText = "DocID";
            this.dgvDTxtDocID.MinimumWidth = 6;
            this.dgvDTxtDocID.Name = "dgvDTxtDocID";
            this.dgvDTxtDocID.ReadOnly = true;
            this.dgvDTxtDocID.Visible = false;
            this.dgvDTxtDocID.Width = 125;
            // 
            // dgvDDocTypeID
            // 
            this.dgvDDocTypeID.DataPropertyName = "DocTypeID";
            this.dgvDDocTypeID.HeaderText = "DocTypeID";
            this.dgvDDocTypeID.MinimumWidth = 6;
            this.dgvDDocTypeID.Name = "dgvDDocTypeID";
            this.dgvDDocTypeID.ReadOnly = true;
            this.dgvDDocTypeID.Visible = false;
            this.dgvDDocTypeID.Width = 125;
            // 
            // dgvDTxtPatientID
            // 
            this.dgvDTxtPatientID.DataPropertyName = "PatientID";
            this.dgvDTxtPatientID.HeaderText = "Patient ID";
            this.dgvDTxtPatientID.MinimumWidth = 6;
            this.dgvDTxtPatientID.Name = "dgvDTxtPatientID";
            this.dgvDTxtPatientID.ReadOnly = true;
            this.dgvDTxtPatientID.Visible = false;
            this.dgvDTxtPatientID.Width = 125;
            // 
            // dgvDTxtDate
            // 
            this.dgvDTxtDate.DataPropertyName = "DocDate";
            this.dgvDTxtDate.HeaderText = "Date";
            this.dgvDTxtDate.MinimumWidth = 6;
            this.dgvDTxtDate.Name = "dgvDTxtDate";
            this.dgvDTxtDate.ReadOnly = true;
            this.dgvDTxtDate.Width = 125;
            // 
            // dgvDTxtDocNo
            // 
            this.dgvDTxtDocNo.DataPropertyName = "DocNo";
            this.dgvDTxtDocNo.HeaderText = "Doc No.";
            this.dgvDTxtDocNo.MinimumWidth = 6;
            this.dgvDTxtDocNo.Name = "dgvDTxtDocNo";
            this.dgvDTxtDocNo.ReadOnly = true;
            this.dgvDTxtDocNo.Width = 125;
            // 
            // dgvDTxtRegNo
            // 
            this.dgvDTxtRegNo.DataPropertyName = "RegNo";
            this.dgvDTxtRegNo.HeaderText = "Reg No.";
            this.dgvDTxtRegNo.MinimumWidth = 6;
            this.dgvDTxtRegNo.Name = "dgvDTxtRegNo";
            this.dgvDTxtRegNo.ReadOnly = true;
            this.dgvDTxtRegNo.Width = 125;
            // 
            // dgvDTxtName
            // 
            this.dgvDTxtName.DataPropertyName = "PatientName";
            this.dgvDTxtName.HeaderText = "Patient Name";
            this.dgvDTxtName.MinimumWidth = 6;
            this.dgvDTxtName.Name = "dgvDTxtName";
            this.dgvDTxtName.ReadOnly = true;
            this.dgvDTxtName.Width = 200;
            // 
            // dgvDTxtEndoscopist
            // 
            this.dgvDTxtEndoscopist.DataPropertyName = "Endoscopist";
            this.dgvDTxtEndoscopist.HeaderText = "Endoscopist";
            this.dgvDTxtEndoscopist.MinimumWidth = 6;
            this.dgvDTxtEndoscopist.Name = "dgvDTxtEndoscopist";
            this.dgvDTxtEndoscopist.ReadOnly = true;
            this.dgvDTxtEndoscopist.Width = 200;
            // 
            // dgvDTxtProcedure
            // 
            this.dgvDTxtProcedure.DataPropertyName = "Procedure_Name";
            this.dgvDTxtProcedure.HeaderText = "Procedure";
            this.dgvDTxtProcedure.MinimumWidth = 6;
            this.dgvDTxtProcedure.Name = "dgvDTxtProcedure";
            this.dgvDTxtProcedure.ReadOnly = true;
            this.dgvDTxtProcedure.Width = 150;
            // 
            // dgvDTxtPhotoCount
            // 
            this.dgvDTxtPhotoCount.DataPropertyName = "PhotoCount";
            this.dgvDTxtPhotoCount.HeaderText = "Photo";
            this.dgvDTxtPhotoCount.MinimumWidth = 6;
            this.dgvDTxtPhotoCount.Name = "dgvDTxtPhotoCount";
            this.dgvDTxtPhotoCount.ReadOnly = true;
            this.dgvDTxtPhotoCount.Width = 125;
            // 
            // dgvDTxtDiagnosis
            // 
            this.dgvDTxtDiagnosis.DataPropertyName = "Diagnosis";
            this.dgvDTxtDiagnosis.HeaderText = "Diagnosis";
            this.dgvDTxtDiagnosis.MinimumWidth = 6;
            this.dgvDTxtDiagnosis.Name = "dgvDTxtDiagnosis";
            this.dgvDTxtDiagnosis.ReadOnly = true;
            this.dgvDTxtDiagnosis.Width = 550;
            // 
            // dgvBooking
            // 
            this.dgvBooking.AllowUserToAddRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooking.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBooking.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvBooking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooking.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvBTxtBookID,
            this.dgvBTxtBranchID,
            this.dgvBTxtDeptID,
            this.dgvBTxtGenderID,
            this.dgvBTxtProcedureID,
            this.dgvBTxtPersonID,
            this.dgvBTxtAppDate,
            this.dgvBTxtName,
            this.dgvBTxtSex,
            this.dgvBTxtAge,
            this.dgvBTxtPhone,
            this.dgvBTxtEndoscopist,
            this.dgvBTxtProcedure,
            this.dgvBTxtDiagnosis,
            this.dgvBBtnAction});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBooking.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgvBooking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBooking.Location = new System.Drawing.Point(0, 184);
            this.dgvBooking.Margin = new System.Windows.Forms.Padding(2);
            this.dgvBooking.Name = "dgvBooking";
            this.dgvBooking.ReadOnly = true;
            this.dgvBooking.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooking.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvBooking.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooking.RowTemplate.Height = 24;
            this.dgvBooking.Size = new System.Drawing.Size(1317, 401);
            this.dgvBooking.TabIndex = 2;
            this.dgvBooking.Visible = false;
            // 
            // dgvBTxtBookID
            // 
            this.dgvBTxtBookID.DataPropertyName = "Book_ID";
            this.dgvBTxtBookID.HeaderText = "Book_ID";
            this.dgvBTxtBookID.MinimumWidth = 6;
            this.dgvBTxtBookID.Name = "dgvBTxtBookID";
            this.dgvBTxtBookID.ReadOnly = true;
            this.dgvBTxtBookID.Visible = false;
            this.dgvBTxtBookID.Width = 125;
            // 
            // dgvBTxtBranchID
            // 
            this.dgvBTxtBranchID.DataPropertyName = "BranchID";
            this.dgvBTxtBranchID.HeaderText = "BranchID";
            this.dgvBTxtBranchID.MinimumWidth = 6;
            this.dgvBTxtBranchID.Name = "dgvBTxtBranchID";
            this.dgvBTxtBranchID.ReadOnly = true;
            this.dgvBTxtBranchID.Visible = false;
            this.dgvBTxtBranchID.Width = 125;
            // 
            // dgvBTxtDeptID
            // 
            this.dgvBTxtDeptID.DataPropertyName = "DeptID";
            this.dgvBTxtDeptID.HeaderText = "DeptID";
            this.dgvBTxtDeptID.MinimumWidth = 6;
            this.dgvBTxtDeptID.Name = "dgvBTxtDeptID";
            this.dgvBTxtDeptID.ReadOnly = true;
            this.dgvBTxtDeptID.Visible = false;
            this.dgvBTxtDeptID.Width = 125;
            // 
            // dgvBTxtGenderID
            // 
            this.dgvBTxtGenderID.DataPropertyName = "Gender_ID";
            this.dgvBTxtGenderID.HeaderText = "Gender_ID";
            this.dgvBTxtGenderID.MinimumWidth = 6;
            this.dgvBTxtGenderID.Name = "dgvBTxtGenderID";
            this.dgvBTxtGenderID.ReadOnly = true;
            this.dgvBTxtGenderID.Visible = false;
            this.dgvBTxtGenderID.Width = 125;
            // 
            // dgvBTxtProcedureID
            // 
            this.dgvBTxtProcedureID.DataPropertyName = "Procedure_ID";
            this.dgvBTxtProcedureID.HeaderText = "Procedure_ID";
            this.dgvBTxtProcedureID.MinimumWidth = 6;
            this.dgvBTxtProcedureID.Name = "dgvBTxtProcedureID";
            this.dgvBTxtProcedureID.ReadOnly = true;
            this.dgvBTxtProcedureID.Visible = false;
            this.dgvBTxtProcedureID.Width = 125;
            // 
            // dgvBTxtPersonID
            // 
            this.dgvBTxtPersonID.DataPropertyName = "Person_ID";
            this.dgvBTxtPersonID.HeaderText = "Person_ID";
            this.dgvBTxtPersonID.MinimumWidth = 6;
            this.dgvBTxtPersonID.Name = "dgvBTxtPersonID";
            this.dgvBTxtPersonID.ReadOnly = true;
            this.dgvBTxtPersonID.Visible = false;
            this.dgvBTxtPersonID.Width = 125;
            // 
            // dgvBTxtAppDate
            // 
            this.dgvBTxtAppDate.DataPropertyName = "Appoint_Date";
            this.dgvBTxtAppDate.HeaderText = "Appoint Date";
            this.dgvBTxtAppDate.MinimumWidth = 6;
            this.dgvBTxtAppDate.Name = "dgvBTxtAppDate";
            this.dgvBTxtAppDate.ReadOnly = true;
            this.dgvBTxtAppDate.Width = 125;
            // 
            // dgvBTxtName
            // 
            this.dgvBTxtName.DataPropertyName = "Patient_Name";
            this.dgvBTxtName.HeaderText = "Patient Name";
            this.dgvBTxtName.MinimumWidth = 6;
            this.dgvBTxtName.Name = "dgvBTxtName";
            this.dgvBTxtName.ReadOnly = true;
            this.dgvBTxtName.Width = 200;
            // 
            // dgvBTxtSex
            // 
            this.dgvBTxtSex.DataPropertyName = "Gender_Name";
            this.dgvBTxtSex.HeaderText = "Sex";
            this.dgvBTxtSex.MinimumWidth = 6;
            this.dgvBTxtSex.Name = "dgvBTxtSex";
            this.dgvBTxtSex.ReadOnly = true;
            this.dgvBTxtSex.Width = 75;
            // 
            // dgvBTxtAge
            // 
            this.dgvBTxtAge.DataPropertyName = "Age";
            this.dgvBTxtAge.HeaderText = "Age";
            this.dgvBTxtAge.MinimumWidth = 6;
            this.dgvBTxtAge.Name = "dgvBTxtAge";
            this.dgvBTxtAge.ReadOnly = true;
            this.dgvBTxtAge.Width = 75;
            // 
            // dgvBTxtPhone
            // 
            this.dgvBTxtPhone.DataPropertyName = "Phone";
            this.dgvBTxtPhone.HeaderText = "Phone";
            this.dgvBTxtPhone.MinimumWidth = 6;
            this.dgvBTxtPhone.Name = "dgvBTxtPhone";
            this.dgvBTxtPhone.ReadOnly = true;
            this.dgvBTxtPhone.Width = 150;
            // 
            // dgvBTxtEndoscopist
            // 
            this.dgvBTxtEndoscopist.DataPropertyName = "Person_Name";
            this.dgvBTxtEndoscopist.HeaderText = "Endoscopist";
            this.dgvBTxtEndoscopist.MinimumWidth = 6;
            this.dgvBTxtEndoscopist.Name = "dgvBTxtEndoscopist";
            this.dgvBTxtEndoscopist.ReadOnly = true;
            this.dgvBTxtEndoscopist.Width = 200;
            // 
            // dgvBTxtProcedure
            // 
            this.dgvBTxtProcedure.DataPropertyName = "Procedure_Name";
            this.dgvBTxtProcedure.HeaderText = "Procedure";
            this.dgvBTxtProcedure.MinimumWidth = 6;
            this.dgvBTxtProcedure.Name = "dgvBTxtProcedure";
            this.dgvBTxtProcedure.ReadOnly = true;
            this.dgvBTxtProcedure.Width = 125;
            // 
            // dgvBTxtDiagnosis
            // 
            this.dgvBTxtDiagnosis.DataPropertyName = "Diagnosis";
            this.dgvBTxtDiagnosis.HeaderText = "Diagnosis";
            this.dgvBTxtDiagnosis.MinimumWidth = 6;
            this.dgvBTxtDiagnosis.Name = "dgvBTxtDiagnosis";
            this.dgvBTxtDiagnosis.ReadOnly = true;
            this.dgvBTxtDiagnosis.Width = 450;
            // 
            // dgvBBtnAction
            // 
            this.dgvBBtnAction.HeaderText = "Action";
            this.dgvBBtnAction.MinimumWidth = 6;
            this.dgvBBtnAction.Name = "dgvBBtnAction";
            this.dgvBBtnAction.ReadOnly = true;
            this.dgvBBtnAction.Text = "Register";
            this.dgvBBtnAction.Width = 70;
            // 
            // panelFilter
            // 
            this.panelFilter.Angle = 90F;
            this.panelFilter.Color1 = System.Drawing.Color.White;
            this.panelFilter.Color2 = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.txtFilDocNo);
            this.panelFilter.Controls.Add(this.txtFilPhone);
            this.panelFilter.Controls.Add(this.cboFilAge);
            this.panelFilter.Controls.Add(this.txtFilDiagnosis);
            this.panelFilter.Controls.Add(this.txtFilRegNo);
            this.panelFilter.Controls.Add(this.txtFilPatientName);
            this.panelFilter.Controls.Add(this.cboFilProcedure);
            this.panelFilter.Controls.Add(this.cboFilDoctor);
            this.panelFilter.Controls.Add(this.dtpEndDate);
            this.panelFilter.Controls.Add(this.dtpStartDate);
            this.panelFilter.Controls.Add(this.chkAll);
            this.panelFilter.Controls.Add(this.label10);
            this.panelFilter.Controls.Add(this.gboxByType);
            this.panelFilter.Controls.Add(this.gboxStatus);
            this.panelFilter.Controls.Add(this.btnNew);
            this.panelFilter.Controls.Add(this.btnPrint);
            this.panelFilter.Controls.Add(this.btnClear);
            this.panelFilter.Controls.Add(this.btnSearch);
            this.panelFilter.Controls.Add(this.label9);
            this.panelFilter.Controls.Add(this.label8);
            this.panelFilter.Controls.Add(this.label7);
            this.panelFilter.Controls.Add(this.lblRegNo);
            this.panelFilter.Controls.Add(this.label5);
            this.panelFilter.Controls.Add(this.label4);
            this.panelFilter.Controls.Add(this.label3);
            this.panelFilter.Controls.Add(this.label2);
            this.panelFilter.Controls.Add(this.label1);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Margin = new System.Windows.Forms.Padding(2);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1317, 184);
            this.panelFilter.TabIndex = 0;
            // 
            // txtFilDocNo
            // 
            this.txtFilDocNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilDocNo.Location = new System.Drawing.Point(576, 143);
            this.txtFilDocNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilDocNo.Name = "txtFilDocNo";
            this.txtFilDocNo.Size = new System.Drawing.Size(72, 33);
            this.txtFilDocNo.TabIndex = 23;
            // 
            // txtFilPhone
            // 
            this.txtFilPhone.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPhone.Location = new System.Drawing.Point(751, 86);
            this.txtFilPhone.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilPhone.Name = "txtFilPhone";
            this.txtFilPhone.Size = new System.Drawing.Size(147, 33);
            this.txtFilPhone.TabIndex = 16;
            // 
            // cboFilAge
            // 
            this.cboFilAge.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilAge.FormattingEnabled = true;
            this.cboFilAge.Location = new System.Drawing.Point(660, 86);
            this.cboFilAge.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilAge.Name = "cboFilAge";
            this.cboFilAge.Size = new System.Drawing.Size(88, 34);
            this.cboFilAge.TabIndex = 14;
            // 
            // txtFilDiagnosis
            // 
            this.txtFilDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilDiagnosis.Location = new System.Drawing.Point(415, 143);
            this.txtFilDiagnosis.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilDiagnosis.Name = "txtFilDiagnosis";
            this.txtFilDiagnosis.Size = new System.Drawing.Size(156, 33);
            this.txtFilDiagnosis.TabIndex = 12;
            // 
            // txtFilRegNo
            // 
            this.txtFilRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilRegNo.Location = new System.Drawing.Point(576, 86);
            this.txtFilRegNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilRegNo.Name = "txtFilRegNo";
            this.txtFilRegNo.Size = new System.Drawing.Size(72, 33);
            this.txtFilRegNo.TabIndex = 10;
            // 
            // txtFilPatientName
            // 
            this.txtFilPatientName.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPatientName.Location = new System.Drawing.Point(415, 86);
            this.txtFilPatientName.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilPatientName.Name = "txtFilPatientName";
            this.txtFilPatientName.Size = new System.Drawing.Size(156, 33);
            this.txtFilPatientName.TabIndex = 8;
            // 
            // cboFilProcedure
            // 
            this.cboFilProcedure.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilProcedure.FormattingEnabled = true;
            this.cboFilProcedure.Location = new System.Drawing.Point(216, 143);
            this.cboFilProcedure.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilProcedure.Name = "cboFilProcedure";
            this.cboFilProcedure.Size = new System.Drawing.Size(185, 34);
            this.cboFilProcedure.TabIndex = 6;
            // 
            // cboFilDoctor
            // 
            this.cboFilDoctor.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilDoctor.FormattingEnabled = true;
            this.cboFilDoctor.Location = new System.Drawing.Point(28, 143);
            this.cboFilDoctor.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilDoctor.Name = "cboFilDoctor";
            this.cboFilDoctor.Size = new System.Drawing.Size(185, 34);
            this.cboFilDoctor.TabIndex = 2;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(216, 86);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(185, 33);
            this.dtpEndDate.TabIndex = 1;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(28, 86);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(185, 33);
            this.dtpStartDate.TabIndex = 0;
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.BackColor = System.Drawing.Color.Transparent;
            this.chkAll.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAll.Location = new System.Drawing.Point(367, 64);
            this.chkAll.Margin = new System.Windows.Forms.Padding(2);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(47, 30);
            this.chkAll.TabIndex = 25;
            this.chkAll.Text = "All";
            this.chkAll.UseVisualStyleBackColor = false;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label10.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(572, 119);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 26);
            this.label10.TabIndex = 24;
            this.label10.Text = "Doc: No.";
            // 
            // gboxByType
            // 
            this.gboxByType.BackColor = System.Drawing.Color.Transparent;
            this.gboxByType.Controls.Add(this.rdoByBookingDate);
            this.gboxByType.Controls.Add(this.rdoByDocumentDate);
            this.gboxByType.Location = new System.Drawing.Point(26, 12);
            this.gboxByType.Margin = new System.Windows.Forms.Padding(2);
            this.gboxByType.Name = "gboxByType";
            this.gboxByType.Padding = new System.Windows.Forms.Padding(2);
            this.gboxByType.Size = new System.Drawing.Size(871, 48);
            this.gboxByType.TabIndex = 0;
            this.gboxByType.TabStop = false;
            this.gboxByType.Validated += new System.EventHandler(this.gboxByType_Validated);
            // 
            // rdoByBookingDate
            // 
            this.rdoByBookingDate.AutoSize = true;
            this.rdoByBookingDate.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByBookingDate.Location = new System.Drawing.Point(198, 13);
            this.rdoByBookingDate.Margin = new System.Windows.Forms.Padding(2);
            this.rdoByBookingDate.Name = "rdoByBookingDate";
            this.rdoByBookingDate.Size = new System.Drawing.Size(180, 30);
            this.rdoByBookingDate.TabIndex = 1;
            this.rdoByBookingDate.Text = "By Booking Target Date";
            this.rdoByBookingDate.UseVisualStyleBackColor = true;
            this.rdoByBookingDate.Validated += new System.EventHandler(this.gboxByType_Validated);
            // 
            // rdoByDocumentDate
            // 
            this.rdoByDocumentDate.AutoSize = true;
            this.rdoByDocumentDate.Checked = true;
            this.rdoByDocumentDate.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByDocumentDate.Location = new System.Drawing.Point(18, 13);
            this.rdoByDocumentDate.Margin = new System.Windows.Forms.Padding(2);
            this.rdoByDocumentDate.Name = "rdoByDocumentDate";
            this.rdoByDocumentDate.Size = new System.Drawing.Size(147, 30);
            this.rdoByDocumentDate.TabIndex = 0;
            this.rdoByDocumentDate.TabStop = true;
            this.rdoByDocumentDate.Text = "By Document Date";
            this.rdoByDocumentDate.UseVisualStyleBackColor = true;
            this.rdoByDocumentDate.Validated += new System.EventHandler(this.gboxByType_Validated);
            // 
            // gboxStatus
            // 
            this.gboxStatus.BackColor = System.Drawing.Color.Transparent;
            this.gboxStatus.Controls.Add(this.rdoAll);
            this.gboxStatus.Controls.Add(this.rdoRegistered);
            this.gboxStatus.Controls.Add(this.rdoNew);
            this.gboxStatus.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gboxStatus.Location = new System.Drawing.Point(911, 72);
            this.gboxStatus.Margin = new System.Windows.Forms.Padding(2);
            this.gboxStatus.Name = "gboxStatus";
            this.gboxStatus.Padding = new System.Windows.Forms.Padding(2);
            this.gboxStatus.Size = new System.Drawing.Size(236, 51);
            this.gboxStatus.TabIndex = 22;
            this.gboxStatus.TabStop = false;
            this.gboxStatus.Visible = false;
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Location = new System.Drawing.Point(173, 20);
            this.rdoAll.Margin = new System.Windows.Forms.Padding(2);
            this.rdoAll.Name = "rdoAll";
            this.rdoAll.Size = new System.Drawing.Size(46, 30);
            this.rdoAll.TabIndex = 2;
            this.rdoAll.Text = "All";
            this.rdoAll.UseVisualStyleBackColor = true;
            // 
            // rdoRegistered
            // 
            this.rdoRegistered.AutoSize = true;
            this.rdoRegistered.Location = new System.Drawing.Point(73, 20);
            this.rdoRegistered.Margin = new System.Windows.Forms.Padding(2);
            this.rdoRegistered.Name = "rdoRegistered";
            this.rdoRegistered.Size = new System.Drawing.Size(96, 30);
            this.rdoRegistered.TabIndex = 1;
            this.rdoRegistered.Text = "Registered";
            this.rdoRegistered.UseVisualStyleBackColor = true;
            // 
            // rdoNew
            // 
            this.rdoNew.AutoSize = true;
            this.rdoNew.Checked = true;
            this.rdoNew.Location = new System.Drawing.Point(18, 21);
            this.rdoNew.Margin = new System.Windows.Forms.Padding(2);
            this.rdoNew.Name = "rdoNew";
            this.rdoNew.Size = new System.Drawing.Size(58, 30);
            this.rdoNew.TabIndex = 0;
            this.rdoNew.TabStop = true;
            this.rdoNew.Text = "New";
            this.rdoNew.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnNew.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(911, 143);
            this.btnNew.Margin = new System.Windows.Forms.Padding(2);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(71, 33);
            this.btnNew.TabIndex = 21;
            this.btnNew.Text = "&New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.LightBlue;
            this.btnPrint.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(826, 143);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(71, 33);
            this.btnPrint.TabIndex = 20;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(744, 143);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(71, 33);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSearch.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(660, 143);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(71, 33);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(748, 63);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 26);
            this.label9.TabIndex = 17;
            this.label9.Text = "Phone";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(656, 63);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 26);
            this.label8.TabIndex = 15;
            this.label8.Text = "Age";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(412, 119);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 26);
            this.label7.TabIndex = 13;
            this.label7.Text = "Diagnosis";
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblRegNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(572, 63);
            this.lblRegNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(62, 26);
            this.lblRegNo.TabIndex = 11;
            this.lblRegNo.Text = "Reg No.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(412, 63);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 26);
            this.label5.TabIndex = 9;
            this.label5.Text = "Patient Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(212, 119);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "Procedure";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 119);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 26);
            this.label3.TabIndex = 5;
            this.label3.Text = "Doctor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(212, 63);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 26);
            this.label2.TabIndex = 4;
            this.label2.Text = "To";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 63);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 26);
            this.label1.TabIndex = 3;
            this.label1.Text = "From";
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.label6);
            this.panelTop.Controls.Add(this.btnReport);
            this.panelTop.Controls.Add(this.lbHome);
            this.panelTop.Controls.Add(this.btnHome);
            this.panelTop.Controls.Add(this.lbSetting);
            this.panelTop.Controls.Add(this.btnSetting);
            this.panelTop.Controls.Add(this.lbBooking);
            this.panelTop.Controls.Add(this.btnBooking);
            this.panelTop.Controls.Add(this.lbRegister);
            this.panelTop.Controls.Add(this.btnRegister);
            this.panelTop.Controls.Add(this.label14);
            this.panelTop.Controls.Add(this.btnExit);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.pictureBox1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(2);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1317, 63);
            this.panelTop.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(972, 23);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 26);
            this.label6.TabIndex = 48;
            this.label6.Text = "Report";
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.Transparent;
            this.btnReport.BackgroundImage = global::EMR_Win.Properties.Resources.PrintPurple;
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReport.FlatAppearance.BorderSize = 0;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Location = new System.Drawing.Point(929, 15);
            this.btnReport.Margin = new System.Windows.Forms.Padding(2);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(38, 40);
            this.btnReport.TabIndex = 47;
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // lbHome
            // 
            this.lbHome.AutoSize = true;
            this.lbHome.BackColor = System.Drawing.Color.Transparent;
            this.lbHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbHome.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHome.Location = new System.Drawing.Point(448, 23);
            this.lbHome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbHome.Name = "lbHome";
            this.lbHome.Size = new System.Drawing.Size(49, 26);
            this.lbHome.TabIndex = 46;
            this.lbHome.Text = "Home";
            this.lbHome.Visible = false;
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BackgroundImage = global::EMR_Win.Properties.Resources.Village;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Location = new System.Drawing.Point(404, 13);
            this.btnHome.Margin = new System.Windows.Forms.Padding(2);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(38, 40);
            this.btnHome.TabIndex = 45;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Visible = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lbSetting
            // 
            this.lbSetting.AutoSize = true;
            this.lbSetting.BackColor = System.Drawing.Color.Transparent;
            this.lbSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbSetting.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSetting.Location = new System.Drawing.Point(845, 23);
            this.lbSetting.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbSetting.Name = "lbSetting";
            this.lbSetting.Size = new System.Drawing.Size(57, 26);
            this.lbSetting.TabIndex = 44;
            this.lbSetting.Text = "Setting";
            // 
            // btnSetting
            // 
            this.btnSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnSetting.BackgroundImage = global::EMR_Win.Properties.Resources.Setting;
            this.btnSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSetting.FlatAppearance.BorderSize = 0;
            this.btnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetting.Location = new System.Drawing.Point(802, 15);
            this.btnSetting.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(38, 40);
            this.btnSetting.TabIndex = 43;
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // lbBooking
            // 
            this.lbBooking.AutoSize = true;
            this.lbBooking.BackColor = System.Drawing.Color.Transparent;
            this.lbBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbBooking.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBooking.Location = new System.Drawing.Point(710, 24);
            this.lbBooking.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbBooking.Name = "lbBooking";
            this.lbBooking.Size = new System.Drawing.Size(64, 26);
            this.lbBooking.TabIndex = 42;
            this.lbBooking.Text = "Booking";
            // 
            // btnBooking
            // 
            this.btnBooking.BackColor = System.Drawing.Color.Transparent;
            this.btnBooking.BackgroundImage = global::EMR_Win.Properties.Resources.History;
            this.btnBooking.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBooking.FlatAppearance.BorderSize = 0;
            this.btnBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooking.Location = new System.Drawing.Point(667, 15);
            this.btnBooking.Margin = new System.Windows.Forms.Padding(2);
            this.btnBooking.Name = "btnBooking";
            this.btnBooking.Size = new System.Drawing.Size(38, 40);
            this.btnBooking.TabIndex = 41;
            this.btnBooking.UseVisualStyleBackColor = false;
            // 
            // lbRegister
            // 
            this.lbRegister.AutoSize = true;
            this.lbRegister.BackColor = System.Drawing.Color.Transparent;
            this.lbRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbRegister.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegister.Location = new System.Drawing.Point(575, 24);
            this.lbRegister.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbRegister.Name = "lbRegister";
            this.lbRegister.Size = new System.Drawing.Size(63, 26);
            this.lbRegister.TabIndex = 40;
            this.lbRegister.Text = "Register";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BackgroundImage = global::EMR_Win.Properties.Resources.Register;
            this.btnRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Location = new System.Drawing.Point(532, 15);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(2);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(38, 40);
            this.btnRegister.TabIndex = 39;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label14.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(1105, 23);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(36, 26);
            this.label14.TabIndex = 16;
            this.label14.Text = "Exit";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BackgroundImage = global::EMR_Win.Properties.Resources.Exit;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1062, 15);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(38, 40);
            this.btnExit.TabIndex = 15;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(98, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(243, 27);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Electronic Medical Record (Demo)";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.ESLogo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(29, 6);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(53, 48);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // settingMenuStrip
            // 
            this.settingMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.settingMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMSystem,
            this.tspMPerson,
            this.toolStripSeparator3,
            this.tspMMedicine,
            this.tspMDiagnosis,
            this.toolStripSeparator4,
            this.tspMLab,
            this.toolStripSeparator1,
            this.tspMLocation});
            this.settingMenuStrip.Name = "ctxMenuOptions";
            this.settingMenuStrip.Size = new System.Drawing.Size(166, 154);
            // 
            // tspMSystem
            // 
            this.tspMSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuSystem,
            this.tspMenuBranch,
            this.tspMenuDepartment});
            this.tspMSystem.Name = "tspMSystem";
            this.tspMSystem.Size = new System.Drawing.Size(165, 22);
            this.tspMSystem.Text = "System Setting";
            // 
            // tspMenuSystem
            // 
            this.tspMenuSystem.Name = "tspMenuSystem";
            this.tspMenuSystem.Size = new System.Drawing.Size(166, 22);
            this.tspMenuSystem.Text = "System";
            // 
            // tspMenuBranch
            // 
            this.tspMenuBranch.Name = "tspMenuBranch";
            this.tspMenuBranch.Size = new System.Drawing.Size(166, 22);
            this.tspMenuBranch.Text = "Hospital (Branch)";
            // 
            // tspMenuDepartment
            // 
            this.tspMenuDepartment.Name = "tspMenuDepartment";
            this.tspMenuDepartment.Size = new System.Drawing.Size(166, 22);
            this.tspMenuDepartment.Text = "Department";
            // 
            // tspMPerson
            // 
            this.tspMPerson.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuPerson,
            this.tspMenuUser,
            this.tspMenuDoctorInitial,
            this.tspMenuDoctorSpecial});
            this.tspMPerson.Name = "tspMPerson";
            this.tspMPerson.Size = new System.Drawing.Size(165, 22);
            this.tspMPerson.Text = "Person Setting";
            // 
            // tspMenuPerson
            // 
            this.tspMenuPerson.Name = "tspMenuPerson";
            this.tspMenuPerson.Size = new System.Drawing.Size(150, 22);
            this.tspMenuPerson.Text = "Person";
            // 
            // tspMenuUser
            // 
            this.tspMenuUser.Name = "tspMenuUser";
            this.tspMenuUser.Size = new System.Drawing.Size(150, 22);
            this.tspMenuUser.Text = "User";
            // 
            // tspMenuDoctorInitial
            // 
            this.tspMenuDoctorInitial.Name = "tspMenuDoctorInitial";
            this.tspMenuDoctorInitial.Size = new System.Drawing.Size(150, 22);
            this.tspMenuDoctorInitial.Text = "Doctor Initial";
            // 
            // tspMenuDoctorSpecial
            // 
            this.tspMenuDoctorSpecial.Name = "tspMenuDoctorSpecial";
            this.tspMenuDoctorSpecial.Size = new System.Drawing.Size(150, 22);
            this.tspMenuDoctorSpecial.Text = "Doctor Special";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(162, 6);
            // 
            // tspMMedicine
            // 
            this.tspMMedicine.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuMedicine,
            this.tspMenuChemical,
            this.tspMenuBrand,
            this.tspMenuGeneric,
            this.tspMenuMedicineType});
            this.tspMMedicine.Name = "tspMMedicine";
            this.tspMMedicine.Size = new System.Drawing.Size(165, 22);
            this.tspMMedicine.Text = "Medicine Setting";
            // 
            // tspMenuMedicine
            // 
            this.tspMenuMedicine.Name = "tspMenuMedicine";
            this.tspMenuMedicine.Size = new System.Drawing.Size(151, 22);
            this.tspMenuMedicine.Text = "Medicine";
            // 
            // tspMenuChemical
            // 
            this.tspMenuChemical.Name = "tspMenuChemical";
            this.tspMenuChemical.Size = new System.Drawing.Size(151, 22);
            this.tspMenuChemical.Text = "Chemical";
            // 
            // tspMenuBrand
            // 
            this.tspMenuBrand.Name = "tspMenuBrand";
            this.tspMenuBrand.Size = new System.Drawing.Size(151, 22);
            this.tspMenuBrand.Text = "Brand";
            // 
            // tspMenuGeneric
            // 
            this.tspMenuGeneric.Name = "tspMenuGeneric";
            this.tspMenuGeneric.Size = new System.Drawing.Size(151, 22);
            this.tspMenuGeneric.Text = "Generic";
            // 
            // tspMenuMedicineType
            // 
            this.tspMenuMedicineType.Name = "tspMenuMedicineType";
            this.tspMenuMedicineType.Size = new System.Drawing.Size(151, 22);
            this.tspMenuMedicineType.Text = "Medicine Type";
            // 
            // tspMDiagnosis
            // 
            this.tspMDiagnosis.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuDocCategory,
            this.tspMenuDisease,
            this.tspMenuAllergy,
            this.tspMenuInfection,
            this.iCDCodeToolStripMenuItem,
            this.toolStripSeparator5,
            this.tspMenuProcedure,
            this.tspMenuPLabel,
            this.tspMenuOType,
            this.tspMenuDType,
            this.tspMenuSType,
            this.tspMenuTProcedure,
            this.tspMenuSuggest,
            this.prefixToolStripMenuItem,
            this.toolStripSeparator2,
            this.dentalProcedureToolStripMenuItem,
            this.dentalDiagnosisToolStripMenuItem});
            this.tspMDiagnosis.Name = "tspMDiagnosis";
            this.tspMDiagnosis.Size = new System.Drawing.Size(165, 22);
            this.tspMDiagnosis.Text = "Diagnosis Setting";
            // 
            // tspMenuDocCategory
            // 
            this.tspMenuDocCategory.Name = "tspMenuDocCategory";
            this.tspMenuDocCategory.Size = new System.Drawing.Size(194, 22);
            this.tspMenuDocCategory.Text = "Document Category";
            // 
            // tspMenuDisease
            // 
            this.tspMenuDisease.Name = "tspMenuDisease";
            this.tspMenuDisease.Size = new System.Drawing.Size(194, 22);
            this.tspMenuDisease.Text = "Disease";
            // 
            // tspMenuAllergy
            // 
            this.tspMenuAllergy.Name = "tspMenuAllergy";
            this.tspMenuAllergy.Size = new System.Drawing.Size(194, 22);
            this.tspMenuAllergy.Text = "Allergy";
            // 
            // tspMenuInfection
            // 
            this.tspMenuInfection.Name = "tspMenuInfection";
            this.tspMenuInfection.Size = new System.Drawing.Size(194, 22);
            this.tspMenuInfection.Text = "Infection";
            // 
            // iCDCodeToolStripMenuItem
            // 
            this.iCDCodeToolStripMenuItem.Name = "iCDCodeToolStripMenuItem";
            this.iCDCodeToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.iCDCodeToolStripMenuItem.Text = "ICD Code";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(191, 6);
            // 
            // tspMenuProcedure
            // 
            this.tspMenuProcedure.Name = "tspMenuProcedure";
            this.tspMenuProcedure.Size = new System.Drawing.Size(194, 22);
            this.tspMenuProcedure.Text = "Procedure";
            // 
            // tspMenuPLabel
            // 
            this.tspMenuPLabel.Name = "tspMenuPLabel";
            this.tspMenuPLabel.Size = new System.Drawing.Size(194, 22);
            this.tspMenuPLabel.Text = "Procedure Label";
            // 
            // tspMenuOType
            // 
            this.tspMenuOType.Name = "tspMenuOType";
            this.tspMenuOType.Size = new System.Drawing.Size(194, 22);
            this.tspMenuOType.Text = "Oesophagus Type";
            // 
            // tspMenuDType
            // 
            this.tspMenuDType.Name = "tspMenuDType";
            this.tspMenuDType.Size = new System.Drawing.Size(194, 22);
            this.tspMenuDType.Text = "Duodenum Type";
            // 
            // tspMenuSType
            // 
            this.tspMenuSType.Name = "tspMenuSType";
            this.tspMenuSType.Size = new System.Drawing.Size(194, 22);
            this.tspMenuSType.Text = "Stomach Type";
            // 
            // tspMenuTProcedure
            // 
            this.tspMenuTProcedure.Name = "tspMenuTProcedure";
            this.tspMenuTProcedure.Size = new System.Drawing.Size(194, 22);
            this.tspMenuTProcedure.Text = "Therapeutic Procedure";
            // 
            // tspMenuSuggest
            // 
            this.tspMenuSuggest.Name = "tspMenuSuggest";
            this.tspMenuSuggest.Size = new System.Drawing.Size(194, 22);
            this.tspMenuSuggest.Text = "Suggest";
            // 
            // prefixToolStripMenuItem
            // 
            this.prefixToolStripMenuItem.Name = "prefixToolStripMenuItem";
            this.prefixToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.prefixToolStripMenuItem.Text = "Prefix";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(191, 6);
            // 
            // dentalProcedureToolStripMenuItem
            // 
            this.dentalProcedureToolStripMenuItem.Name = "dentalProcedureToolStripMenuItem";
            this.dentalProcedureToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.dentalProcedureToolStripMenuItem.Text = "Dental Procedure";
            // 
            // dentalDiagnosisToolStripMenuItem
            // 
            this.dentalDiagnosisToolStripMenuItem.Name = "dentalDiagnosisToolStripMenuItem";
            this.dentalDiagnosisToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.dentalDiagnosisToolStripMenuItem.Text = "Dental Diagnosis";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(162, 6);
            // 
            // tspMLab
            // 
            this.tspMLab.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuLabTestCode,
            this.tspMenuLabTestResultCode});
            this.tspMLab.Name = "tspMLab";
            this.tspMLab.Size = new System.Drawing.Size(165, 22);
            this.tspMLab.Text = "Lab Setting";
            // 
            // tspMenuLabTestCode
            // 
            this.tspMenuLabTestCode.Name = "tspMenuLabTestCode";
            this.tspMenuLabTestCode.Size = new System.Drawing.Size(183, 22);
            this.tspMenuLabTestCode.Text = "Lab Test Code";
            // 
            // tspMenuLabTestResultCode
            // 
            this.tspMenuLabTestResultCode.Name = "tspMenuLabTestResultCode";
            this.tspMenuLabTestResultCode.Size = new System.Drawing.Size(183, 22);
            this.tspMenuLabTestResultCode.Text = "Lab Test Result Code";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(162, 6);
            // 
            // tspMLocation
            // 
            this.tspMLocation.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuVillage,
            this.tspMenuTownship,
            this.tspMenuCity,
            this.tspMenuState,
            this.tspMenuNation});
            this.tspMLocation.Name = "tspMLocation";
            this.tspMLocation.Size = new System.Drawing.Size(165, 22);
            this.tspMLocation.Text = "Location Setting";
            // 
            // tspMenuVillage
            // 
            this.tspMenuVillage.Name = "tspMenuVillage";
            this.tspMenuVillage.Size = new System.Drawing.Size(153, 22);
            this.tspMenuVillage.Text = "Village";
            // 
            // tspMenuTownship
            // 
            this.tspMenuTownship.Name = "tspMenuTownship";
            this.tspMenuTownship.Size = new System.Drawing.Size(153, 22);
            this.tspMenuTownship.Text = "Township";
            // 
            // tspMenuCity
            // 
            this.tspMenuCity.Name = "tspMenuCity";
            this.tspMenuCity.Size = new System.Drawing.Size(153, 22);
            this.tspMenuCity.Text = "City";
            // 
            // tspMenuState
            // 
            this.tspMenuState.Name = "tspMenuState";
            this.tspMenuState.Size = new System.Drawing.Size(153, 22);
            this.tspMenuState.Text = "State / Division";
            // 
            // tspMenuNation
            // 
            this.tspMenuNation.Name = "tspMenuNation";
            this.tspMenuNation.Size = new System.Drawing.Size(153, 22);
            this.tspMenuNation.Text = "Nation";
            // 
            // frmHomeGI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1317, 648);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmHomeGI";
            this.Text = "Home";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmHomeGI_Load);
            this.ctxMenuOptions.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocument)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooking)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.gboxByType.ResumeLayout(false);
            this.gboxByType.PerformLayout();
            this.gboxStatus.ResumeLayout(false);
            this.gboxStatus.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.settingMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GradientPanel panelTop;
        private GradientPanel panelBody;
        private GradientPanel panelFilter;
        private System.Windows.Forms.GroupBox gboxByType;
        private System.Windows.Forms.RadioButton rdoByBookingDate;
        private System.Windows.Forms.RadioButton rdoByDocumentDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboFilDoctor;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboFilProcedure;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFilPatientName;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtFilPhone;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboFilAge;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtFilDiagnosis;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.TextBox txtFilRegNo;
        private System.Windows.Forms.DataGridView dgvDocument;
        private System.Windows.Forms.DataGridView dgvBooking;
        private System.Windows.Forms.GroupBox gboxStatus;
        private System.Windows.Forms.RadioButton rdoAll;
        private System.Windows.Forms.RadioButton rdoRegistered;
        private System.Windows.Forms.RadioButton rdoNew;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lbHome;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lbSetting;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Label lbBooking;
        private System.Windows.Forms.Button btnBooking;
        private System.Windows.Forms.Label lbRegister;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtBookID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtBranchID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtDeptID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtGenderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtProcedureID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtPersonID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtAppDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtSex;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtEndoscopist;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtProcedure;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtDiagnosis;
        private System.Windows.Forms.DataGridViewButtonColumn dgvBBtnAction;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtFilDocNo;
        private System.Windows.Forms.ContextMenuStrip ctxMenuOptions;
        private System.Windows.Forms.ToolStripMenuItem toolStripLogout;
        private System.Windows.Forms.ToolStripMenuItem toolStripExit;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.ContextMenuStrip settingMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem tspMSystem;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSystem;
        private System.Windows.Forms.ToolStripMenuItem tspMenuBranch;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDepartment;
        private System.Windows.Forms.ToolStripMenuItem tspMPerson;
        private System.Windows.Forms.ToolStripMenuItem tspMenuPerson;
        private System.Windows.Forms.ToolStripMenuItem tspMenuUser;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDoctorInitial;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDoctorSpecial;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem tspMMedicine;
        private System.Windows.Forms.ToolStripMenuItem tspMenuMedicine;
        private System.Windows.Forms.ToolStripMenuItem tspMenuChemical;
        private System.Windows.Forms.ToolStripMenuItem tspMenuGeneric;
        private System.Windows.Forms.ToolStripMenuItem tspMenuMedicineType;
        private System.Windows.Forms.ToolStripMenuItem tspMDiagnosis;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDocCategory;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDisease;
        private System.Windows.Forms.ToolStripMenuItem tspMenuAllergy;
        private System.Windows.Forms.ToolStripMenuItem tspMenuInfection;
        private System.Windows.Forms.ToolStripMenuItem iCDCodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem tspMenuProcedure;
        private System.Windows.Forms.ToolStripMenuItem tspMenuPLabel;
        private System.Windows.Forms.ToolStripMenuItem tspMenuOType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuTProcedure;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSuggest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem tspMLab;
        private System.Windows.Forms.ToolStripMenuItem tspMenuLabTestCode;
        private System.Windows.Forms.ToolStripMenuItem tspMenuLabTestResultCode;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tspMLocation;
        private System.Windows.Forms.ToolStripMenuItem tspMenuVillage;
        private System.Windows.Forms.ToolStripMenuItem tspMenuTownship;
        private System.Windows.Forms.ToolStripMenuItem tspMenuCity;
        private System.Windows.Forms.ToolStripMenuItem tspMenuState;
        private System.Windows.Forms.ToolStripMenuItem tspMenuNation;
        private System.Windows.Forms.ToolStripMenuItem tspMenuBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDocID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDDocTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtEndoscopist;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtProcedure;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtPhotoCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDiagnosis;
        private System.Windows.Forms.ToolStripMenuItem prefixToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem dentalProcedureToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dentalDiagnosisToolStripMenuItem;
    }
}