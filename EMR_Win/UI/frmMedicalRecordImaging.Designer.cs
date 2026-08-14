using EMR_Win.Controls;

namespace EMR_Win.UI
{
    partial class frmMedicalRecordImaging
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
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gPanelLeft = new EMR_Win.Controls.GradientPanel();
            this.panelLeftBody = new System.Windows.Forms.Panel();
            this.trvDoc = new System.Windows.Forms.TreeView();
            this.lblDoc = new System.Windows.Forms.Label();
            this.btnTrashBin = new System.Windows.Forms.Button();
            this.panelLeftTop2 = new System.Windows.Forms.Panel();
            this.lblVistConsult = new System.Windows.Forms.Label();
            this.btnVisitSearch = new System.Windows.Forms.Button();
            this.dgvVisitConsult = new System.Windows.Forms.DataGridView();
            this.dgVisitTxtConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtConsultType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtCDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtCTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtConsultNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtDoctorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtPatientTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelLeftTop = new System.Windows.Forms.Panel();
            this.picPatientImg = new System.Windows.Forms.PictureBox();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblYrs = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblM = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.lblUCode = new System.Windows.Forms.Label();
            this.lblMedium = new System.Windows.Forms.Label();
            this.lblPatientRegNo = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtCategoryID = new System.Windows.Forms.TextBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtConsultID = new System.Windows.Forms.TextBox();
            this.txtAdmissionID = new System.Windows.Forms.TextBox();
            this.txtUPregNo = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.gPanelRightSummary = new EMR_Win.Controls.GradientPanel();
            this.txtEDOB = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.cboEType = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cboEProcedure = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cboEDoctor = new System.Windows.Forms.ComboBox();
            this.txtEAgeM = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpEDOB = new System.Windows.Forms.DateTimePicker();
            this.txtEAgeY = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.dtpEExpDate = new System.Windows.Forms.DateTimePicker();
            this.label16 = new System.Windows.Forms.Label();
            this.dtpEDisDate = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.dtpETranDate = new System.Windows.Forms.DateTimePicker();
            this.label18 = new System.Windows.Forms.Label();
            this.dtpERegDate = new System.Windows.Forms.DateTimePicker();
            this.gBoxEGender = new System.Windows.Forms.GroupBox();
            this.rdoEFemale = new System.Windows.Forms.RadioButton();
            this.rdoEMale = new System.Windows.Forms.RadioButton();
            this.label19 = new System.Windows.Forms.Label();
            this.txtEName = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtERegNo = new System.Windows.Forms.TextBox();
            this.btnSaveSummary = new System.Windows.Forms.Button();
            this.btnPrintSummary = new System.Windows.Forms.Button();
            this.gPanelRightImg = new EMR_Win.Controls.GradientPanel();
            this.lblPhotoTitle = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSaveToFile = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnAddScan = new System.Windows.Forms.Button();
            this.imageSliderPhoto = new EMR_Win.ImageSlider();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBrowse = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.gBoxByType = new System.Windows.Forms.GroupBox();
            this.rdoChoose = new System.Windows.Forms.RadioButton();
            this.rdoScan = new System.Windows.Forms.RadioButton();
            this.lblBrowse = new System.Windows.Forms.Label();
            this.btnPatientSearch = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.txtSearchPatient = new System.Windows.Forms.TextBox();
            this.btnESlogo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.lbHome = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lbSetting = new System.Windows.Forms.Label();
            this.btnSetting = new System.Windows.Forms.Button();
            this.lbRegister = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblSearchPatient = new System.Windows.Forms.Label();
            this.ctxMenuOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripExit = new System.Windows.Forms.ToolStripMenuItem();
            this.lblDocStart = new System.Windows.Forms.Label();
            this.lblSpecialist = new System.Windows.Forms.Label();
            this.lbPatient = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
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
            this.tspMenuBrand = new System.Windows.Forms.ToolStripMenuItem();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.gPanelLeft.SuspendLayout();
            this.panelLeftBody.SuspendLayout();
            this.panelLeftTop2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitConsult)).BeginInit();
            this.panelLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).BeginInit();
            this.gPanelRightSummary.SuspendLayout();
            this.gBoxEGender.SuspendLayout();
            this.gPanelRightImg.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.ctxMenuOptions.SuspendLayout();
            this.settingMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBody
            // 
            this.panelBody.Angle = 90F;
            this.panelBody.AutoScroll = true;
            this.panelBody.Color1 = System.Drawing.Color.White;
            this.panelBody.Color2 = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.splitContainer1);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 77);
            this.panelBody.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1292, 754);
            this.panelBody.TabIndex = 1;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.gPanelLeft);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gPanelRightSummary);
            this.splitContainer1.Panel2.Controls.Add(this.gPanelRightImg);
            this.splitContainer1.Size = new System.Drawing.Size(1292, 754);
            this.splitContainer1.SplitterDistance = 411;
            this.splitContainer1.TabIndex = 45;
            // 
            // gPanelLeft
            // 
            this.gPanelLeft.Angle = 90F;
            this.gPanelLeft.BackColor = System.Drawing.Color.Transparent;
            this.gPanelLeft.Color1 = System.Drawing.Color.Transparent;
            this.gPanelLeft.Color2 = System.Drawing.Color.Transparent;
            this.gPanelLeft.Controls.Add(this.panelLeftBody);
            this.gPanelLeft.Controls.Add(this.panelLeftTop2);
            this.gPanelLeft.Controls.Add(this.panelLeftTop);
            this.gPanelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelLeft.Location = new System.Drawing.Point(0, 0);
            this.gPanelLeft.Name = "gPanelLeft";
            this.gPanelLeft.Size = new System.Drawing.Size(411, 754);
            this.gPanelLeft.TabIndex = 0;
            // 
            // panelLeftBody
            // 
            this.panelLeftBody.Controls.Add(this.trvDoc);
            this.panelLeftBody.Controls.Add(this.lblDoc);
            this.panelLeftBody.Controls.Add(this.btnTrashBin);
            this.panelLeftBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeftBody.Location = new System.Drawing.Point(0, 316);
            this.panelLeftBody.Name = "panelLeftBody";
            this.panelLeftBody.Size = new System.Drawing.Size(411, 438);
            this.panelLeftBody.TabIndex = 44;
            // 
            // trvDoc
            // 
            this.trvDoc.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvDoc.Location = new System.Drawing.Point(38, 74);
            this.trvDoc.Name = "trvDoc";
            this.trvDoc.Size = new System.Drawing.Size(388, 276);
            this.trvDoc.TabIndex = 50;
            this.trvDoc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvDoc_AfterSelect);
            // 
            // lblDoc
            // 
            this.lblDoc.BackColor = System.Drawing.Color.Transparent;
            this.lblDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoc.Font = new System.Drawing.Font("Pyidaungsu", 10F);
            this.lblDoc.ForeColor = System.Drawing.Color.Green;
            this.lblDoc.Location = new System.Drawing.Point(33, 25);
            this.lblDoc.Name = "lblDoc";
            this.lblDoc.Size = new System.Drawing.Size(142, 33);
            this.lblDoc.TabIndex = 45;
            this.lblDoc.Text = "Documents :";
            // 
            // btnTrashBin
            // 
            this.btnTrashBin.BackgroundImage = global::EMR_Win.Properties.Resources.TrashBinRed;
            this.btnTrashBin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTrashBin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrashBin.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrashBin.Location = new System.Drawing.Point(392, 23);
            this.btnTrashBin.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTrashBin.Name = "btnTrashBin";
            this.btnTrashBin.Size = new System.Drawing.Size(34, 35);
            this.btnTrashBin.TabIndex = 49;
            this.btnTrashBin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTrashBin.UseVisualStyleBackColor = true;
            // 
            // panelLeftTop2
            // 
            this.panelLeftTop2.Controls.Add(this.lblVistConsult);
            this.panelLeftTop2.Controls.Add(this.btnVisitSearch);
            this.panelLeftTop2.Controls.Add(this.dgvVisitConsult);
            this.panelLeftTop2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLeftTop2.Location = new System.Drawing.Point(0, 126);
            this.panelLeftTop2.Name = "panelLeftTop2";
            this.panelLeftTop2.Size = new System.Drawing.Size(411, 190);
            this.panelLeftTop2.TabIndex = 45;
            // 
            // lblVistConsult
            // 
            this.lblVistConsult.BackColor = System.Drawing.Color.Transparent;
            this.lblVistConsult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblVistConsult.Font = new System.Drawing.Font("Pyidaungsu", 10F);
            this.lblVistConsult.ForeColor = System.Drawing.Color.Green;
            this.lblVistConsult.Location = new System.Drawing.Point(35, 3);
            this.lblVistConsult.Name = "lblVistConsult";
            this.lblVistConsult.Size = new System.Drawing.Size(142, 33);
            this.lblVistConsult.TabIndex = 42;
            this.lblVistConsult.Text = "Visits / Consults";
            // 
            // btnVisitSearch
            // 
            this.btnVisitSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlueRoundCorner;
            this.btnVisitSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnVisitSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisitSearch.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisitSearch.Location = new System.Drawing.Point(193, 3);
            this.btnVisitSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnVisitSearch.Name = "btnVisitSearch";
            this.btnVisitSearch.Size = new System.Drawing.Size(34, 35);
            this.btnVisitSearch.TabIndex = 43;
            this.btnVisitSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnVisitSearch.UseVisualStyleBackColor = true;
            this.btnVisitSearch.Click += new System.EventHandler(this.btnVisitSearch_Click);
            // 
            // dgvVisitConsult
            // 
            this.dgvVisitConsult.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvVisitConsult.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvVisitConsult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVisitConsult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgVisitTxtConsultID,
            this.dgVisitTxtConsultType,
            this.dgVisitTxtCDate,
            this.dgVisitTxtCTime,
            this.dgVisitTxtConsultNo,
            this.dgVisitTxtDoctorName,
            this.dgVisitTxtPatientTypeName});
            this.dgvVisitConsult.Location = new System.Drawing.Point(38, 45);
            this.dgvVisitConsult.Name = "dgvVisitConsult";
            this.dgvVisitConsult.RowHeadersWidth = 51;
            this.dgvVisitConsult.RowTemplate.Height = 24;
            this.dgvVisitConsult.Size = new System.Drawing.Size(424, 178);
            this.dgvVisitConsult.TabIndex = 44;
            this.dgvVisitConsult.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvVisitConsult_DataError);
            // 
            // dgVisitTxtConsultID
            // 
            this.dgVisitTxtConsultID.DataPropertyName = "ConsultID";
            this.dgVisitTxtConsultID.HeaderText = "ConsultID";
            this.dgVisitTxtConsultID.MinimumWidth = 6;
            this.dgVisitTxtConsultID.Name = "dgVisitTxtConsultID";
            this.dgVisitTxtConsultID.Visible = false;
            this.dgVisitTxtConsultID.Width = 125;
            // 
            // dgVisitTxtConsultType
            // 
            this.dgVisitTxtConsultType.DataPropertyName = "ConsultType";
            this.dgVisitTxtConsultType.HeaderText = "ConsultType";
            this.dgVisitTxtConsultType.MinimumWidth = 6;
            this.dgVisitTxtConsultType.Name = "dgVisitTxtConsultType";
            this.dgVisitTxtConsultType.Visible = false;
            this.dgVisitTxtConsultType.Width = 125;
            // 
            // dgVisitTxtCDate
            // 
            this.dgVisitTxtCDate.DataPropertyName = "CDate";
            this.dgVisitTxtCDate.HeaderText = "CDate";
            this.dgVisitTxtCDate.MinimumWidth = 6;
            this.dgVisitTxtCDate.Name = "dgVisitTxtCDate";
            this.dgVisitTxtCDate.Visible = false;
            this.dgVisitTxtCDate.Width = 125;
            // 
            // dgVisitTxtCTime
            // 
            this.dgVisitTxtCTime.DataPropertyName = "CTime";
            this.dgVisitTxtCTime.HeaderText = "Date / Time";
            this.dgVisitTxtCTime.MinimumWidth = 6;
            this.dgVisitTxtCTime.Name = "dgVisitTxtCTime";
            this.dgVisitTxtCTime.Width = 125;
            // 
            // dgVisitTxtConsultNo
            // 
            this.dgVisitTxtConsultNo.DataPropertyName = "ConsultNo";
            this.dgVisitTxtConsultNo.HeaderText = "ConsultNo";
            this.dgVisitTxtConsultNo.MinimumWidth = 6;
            this.dgVisitTxtConsultNo.Name = "dgVisitTxtConsultNo";
            this.dgVisitTxtConsultNo.Visible = false;
            this.dgVisitTxtConsultNo.Width = 125;
            // 
            // dgVisitTxtDoctorName
            // 
            this.dgVisitTxtDoctorName.DataPropertyName = "Doctor_Name";
            this.dgVisitTxtDoctorName.HeaderText = "Doctor";
            this.dgVisitTxtDoctorName.MinimumWidth = 6;
            this.dgVisitTxtDoctorName.Name = "dgVisitTxtDoctorName";
            this.dgVisitTxtDoctorName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitTxtDoctorName.Width = 150;
            // 
            // dgVisitTxtPatientTypeName
            // 
            this.dgVisitTxtPatientTypeName.DataPropertyName = "PatientTypeName";
            this.dgVisitTxtPatientTypeName.HeaderText = "Patient Type";
            this.dgVisitTxtPatientTypeName.MinimumWidth = 6;
            this.dgVisitTxtPatientTypeName.Name = "dgVisitTxtPatientTypeName";
            this.dgVisitTxtPatientTypeName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitTxtPatientTypeName.Width = 125;
            // 
            // panelLeftTop
            // 
            this.panelLeftTop.BackColor = System.Drawing.Color.Transparent;
            this.panelLeftTop.Controls.Add(this.picPatientImg);
            this.panelLeftTop.Controls.Add(this.lblDoctorName);
            this.panelLeftTop.Controls.Add(this.lblDoctor);
            this.panelLeftTop.Controls.Add(this.lblAddress);
            this.panelLeftTop.Controls.Add(this.lblYrs);
            this.panelLeftTop.Controls.Add(this.lblAge);
            this.panelLeftTop.Controls.Add(this.lblM);
            this.panelLeftTop.Controls.Add(this.lblGender);
            this.panelLeftTop.Controls.Add(this.lblEnd);
            this.panelLeftTop.Controls.Add(this.lblUCode);
            this.panelLeftTop.Controls.Add(this.lblMedium);
            this.panelLeftTop.Controls.Add(this.lblPatientRegNo);
            this.panelLeftTop.Controls.Add(this.lblStart);
            this.panelLeftTop.Controls.Add(this.lblPatientName);
            this.panelLeftTop.Controls.Add(this.txtCategoryID);
            this.panelLeftTop.Controls.Add(this.txtDocID);
            this.panelLeftTop.Controls.Add(this.txtConsultID);
            this.panelLeftTop.Controls.Add(this.txtAdmissionID);
            this.panelLeftTop.Controls.Add(this.txtUPregNo);
            this.panelLeftTop.Controls.Add(this.txtPatientID);
            this.panelLeftTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLeftTop.Location = new System.Drawing.Point(0, 0);
            this.panelLeftTop.Name = "panelLeftTop";
            this.panelLeftTop.Size = new System.Drawing.Size(411, 126);
            this.panelLeftTop.TabIndex = 43;
            // 
            // picPatientImg
            // 
            this.picPatientImg.BackgroundImage = global::EMR_Win.Properties.Resources.Patient_Female;
            this.picPatientImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picPatientImg.Location = new System.Drawing.Point(23, 7);
            this.picPatientImg.Name = "picPatientImg";
            this.picPatientImg.Size = new System.Drawing.Size(118, 115);
            this.picPatientImg.TabIndex = 62;
            this.picPatientImg.TabStop = false;
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctorName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoctorName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoctorName.Location = new System.Drawing.Point(993, 26);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(103, 30);
            this.lblDoctorName.TabIndex = 56;
            this.lblDoctorName.Text = "DoctorName";
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoctor.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.lblDoctor.Location = new System.Drawing.Point(890, 22);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(91, 38);
            this.lblDoctor.TabIndex = 55;
            this.lblDoctor.Text = "Doctor :";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAddress.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddress.Location = new System.Drawing.Point(160, 89);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(79, 33);
            this.lblAddress.TabIndex = 54;
            this.lblAddress.Text = "Address";
            // 
            // lblYrs
            // 
            this.lblYrs.AutoSize = true;
            this.lblYrs.BackColor = System.Drawing.Color.Transparent;
            this.lblYrs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblYrs.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblYrs.Location = new System.Drawing.Point(308, 53);
            this.lblYrs.Name = "lblYrs";
            this.lblYrs.Size = new System.Drawing.Size(39, 33);
            this.lblYrs.TabIndex = 53;
            this.lblYrs.Text = "Yrs";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.BackColor = System.Drawing.Color.Transparent;
            this.lblAge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAge.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblAge.Location = new System.Drawing.Point(258, 53);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(44, 33);
            this.lblAge.TabIndex = 52;
            this.lblAge.Text = "Age";
            // 
            // lblM
            // 
            this.lblM.AutoSize = true;
            this.lblM.BackColor = System.Drawing.Color.Transparent;
            this.lblM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblM.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblM.Location = new System.Drawing.Point(230, 53);
            this.lblM.Name = "lblM";
            this.lblM.Size = new System.Drawing.Size(22, 33);
            this.lblM.TabIndex = 51;
            this.lblM.Text = "/";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblGender.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblGender.Location = new System.Drawing.Point(159, 53);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(73, 33);
            this.lblGender.TabIndex = 50;
            this.lblGender.Text = "Gender";
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.BackColor = System.Drawing.Color.Transparent;
            this.lblEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblEnd.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblEnd.Location = new System.Drawing.Point(623, 20);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(22, 33);
            this.lblEnd.TabIndex = 49;
            this.lblEnd.Text = ")";
            // 
            // lblUCode
            // 
            this.lblUCode.AutoSize = true;
            this.lblUCode.BackColor = System.Drawing.Color.Transparent;
            this.lblUCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUCode.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblUCode.Location = new System.Drawing.Point(557, 20);
            this.lblUCode.Name = "lblUCode";
            this.lblUCode.Size = new System.Drawing.Size(68, 33);
            this.lblUCode.TabIndex = 48;
            this.lblUCode.Text = "UCode";
            // 
            // lblMedium
            // 
            this.lblMedium.AutoSize = true;
            this.lblMedium.BackColor = System.Drawing.Color.Transparent;
            this.lblMedium.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMedium.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblMedium.Location = new System.Drawing.Point(539, 19);
            this.lblMedium.Name = "lblMedium";
            this.lblMedium.Size = new System.Drawing.Size(22, 33);
            this.lblMedium.TabIndex = 47;
            this.lblMedium.Text = "/";
            // 
            // lblPatientRegNo
            // 
            this.lblPatientRegNo.AutoSize = true;
            this.lblPatientRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientRegNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPatientRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblPatientRegNo.Location = new System.Drawing.Point(481, 19);
            this.lblPatientRegNo.Name = "lblPatientRegNo";
            this.lblPatientRegNo.Size = new System.Drawing.Size(67, 33);
            this.lblPatientRegNo.TabIndex = 46;
            this.lblPatientRegNo.Text = "RegNo";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.BackColor = System.Drawing.Color.Transparent;
            this.lblStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblStart.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblStart.Location = new System.Drawing.Point(469, 19);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(22, 33);
            this.lblStart.TabIndex = 45;
            this.lblStart.Text = "(";
            // 
            // lblPatientName
            // 
            this.lblPatientName.AutoSize = true;
            this.lblPatientName.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPatientName.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.lblPatientName.Location = new System.Drawing.Point(159, 15);
            this.lblPatientName.Name = "lblPatientName";
            this.lblPatientName.Size = new System.Drawing.Size(71, 38);
            this.lblPatientName.TabIndex = 44;
            this.lblPatientName.Text = "Name";
            // 
            // txtCategoryID
            // 
            this.txtCategoryID.Location = new System.Drawing.Point(71, 72);
            this.txtCategoryID.Name = "txtCategoryID";
            this.txtCategoryID.Size = new System.Drawing.Size(23, 30);
            this.txtCategoryID.TabIndex = 61;
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(103, 58);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(23, 30);
            this.txtDocID.TabIndex = 60;
            // 
            // txtConsultID
            // 
            this.txtConsultID.Location = new System.Drawing.Point(71, 58);
            this.txtConsultID.Name = "txtConsultID";
            this.txtConsultID.Size = new System.Drawing.Size(26, 30);
            this.txtConsultID.TabIndex = 59;
            // 
            // txtAdmissionID
            // 
            this.txtAdmissionID.Location = new System.Drawing.Point(103, 22);
            this.txtAdmissionID.Name = "txtAdmissionID";
            this.txtAdmissionID.Size = new System.Drawing.Size(23, 30);
            this.txtAdmissionID.TabIndex = 58;
            // 
            // txtUPregNo
            // 
            this.txtUPregNo.Location = new System.Drawing.Point(71, 22);
            this.txtUPregNo.Name = "txtUPregNo";
            this.txtUPregNo.Size = new System.Drawing.Size(26, 30);
            this.txtUPregNo.TabIndex = 57;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(103, 72);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(23, 30);
            this.txtPatientID.TabIndex = 63;
            // 
            // gPanelRightSummary
            // 
            this.gPanelRightSummary.Angle = 90F;
            this.gPanelRightSummary.Color1 = System.Drawing.Color.White;
            this.gPanelRightSummary.Color2 = System.Drawing.Color.White;
            this.gPanelRightSummary.Controls.Add(this.txtEDOB);
            this.gPanelRightSummary.Controls.Add(this.label22);
            this.gPanelRightSummary.Controls.Add(this.cboEType);
            this.gPanelRightSummary.Controls.Add(this.label11);
            this.gPanelRightSummary.Controls.Add(this.cboEProcedure);
            this.gPanelRightSummary.Controls.Add(this.label12);
            this.gPanelRightSummary.Controls.Add(this.cboEDoctor);
            this.gPanelRightSummary.Controls.Add(this.txtEAgeM);
            this.gPanelRightSummary.Controls.Add(this.label13);
            this.gPanelRightSummary.Controls.Add(this.dtpEDOB);
            this.gPanelRightSummary.Controls.Add(this.txtEAgeY);
            this.gPanelRightSummary.Controls.Add(this.label15);
            this.gPanelRightSummary.Controls.Add(this.dtpEExpDate);
            this.gPanelRightSummary.Controls.Add(this.label16);
            this.gPanelRightSummary.Controls.Add(this.dtpEDisDate);
            this.gPanelRightSummary.Controls.Add(this.label17);
            this.gPanelRightSummary.Controls.Add(this.dtpETranDate);
            this.gPanelRightSummary.Controls.Add(this.label18);
            this.gPanelRightSummary.Controls.Add(this.dtpERegDate);
            this.gPanelRightSummary.Controls.Add(this.gBoxEGender);
            this.gPanelRightSummary.Controls.Add(this.label19);
            this.gPanelRightSummary.Controls.Add(this.txtEName);
            this.gPanelRightSummary.Controls.Add(this.label20);
            this.gPanelRightSummary.Controls.Add(this.txtERegNo);
            this.gPanelRightSummary.Controls.Add(this.btnSaveSummary);
            this.gPanelRightSummary.Controls.Add(this.btnPrintSummary);
            this.gPanelRightSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelRightSummary.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gPanelRightSummary.Location = new System.Drawing.Point(0, 0);
            this.gPanelRightSummary.Name = "gPanelRightSummary";
            this.gPanelRightSummary.Size = new System.Drawing.Size(877, 754);
            this.gPanelRightSummary.TabIndex = 1;
            // 
            // txtEDOB
            // 
            this.txtEDOB.Enabled = false;
            this.txtEDOB.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEDOB.Location = new System.Drawing.Point(160, 402);
            this.txtEDOB.Name = "txtEDOB";
            this.txtEDOB.Size = new System.Drawing.Size(257, 37);
            this.txtEDOB.TabIndex = 117;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(74, 287);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(47, 30);
            this.label22.TabIndex = 113;
            this.label22.Text = "Type";
            // 
            // cboEType
            // 
            this.cboEType.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEType.FormattingEnabled = true;
            this.cboEType.Location = new System.Drawing.Point(160, 284);
            this.cboEType.Name = "cboEType";
            this.cboEType.Size = new System.Drawing.Size(256, 38);
            this.cboEType.TabIndex = 112;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(473, 287);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(86, 30);
            this.label11.TabIndex = 111;
            this.label11.Text = "Procedure";
            // 
            // cboEProcedure
            // 
            this.cboEProcedure.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEProcedure.FormattingEnabled = true;
            this.cboEProcedure.Location = new System.Drawing.Point(574, 284);
            this.cboEProcedure.Name = "cboEProcedure";
            this.cboEProcedure.Size = new System.Drawing.Size(256, 38);
            this.cboEProcedure.TabIndex = 110;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(472, 225);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 30);
            this.label12.TabIndex = 109;
            this.label12.Text = "Doctor";
            // 
            // cboEDoctor
            // 
            this.cboEDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEDoctor.FormattingEnabled = true;
            this.cboEDoctor.Location = new System.Drawing.Point(573, 222);
            this.cboEDoctor.Name = "cboEDoctor";
            this.cboEDoctor.Size = new System.Drawing.Size(256, 38);
            this.cboEDoctor.TabIndex = 108;
            // 
            // txtEAgeM
            // 
            this.txtEAgeM.Enabled = false;
            this.txtEAgeM.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEAgeM.Location = new System.Drawing.Point(299, 341);
            this.txtEAgeM.Name = "txtEAgeM";
            this.txtEAgeM.Size = new System.Drawing.Size(118, 37);
            this.txtEAgeM.TabIndex = 107;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(74, 409);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(86, 30);
            this.label13.TabIndex = 106;
            this.label13.Text = "Birth Date";
            // 
            // dtpEDOB
            // 
            this.dtpEDOB.Enabled = false;
            this.dtpEDOB.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEDOB.Location = new System.Drawing.Point(12, 404);
            this.dtpEDOB.Name = "dtpEDOB";
            this.dtpEDOB.Size = new System.Drawing.Size(50, 37);
            this.dtpEDOB.TabIndex = 105;
            this.dtpEDOB.Visible = false;
            // 
            // txtEAgeY
            // 
            this.txtEAgeY.Enabled = false;
            this.txtEAgeY.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEAgeY.Location = new System.Drawing.Point(160, 343);
            this.txtEAgeY.Name = "txtEAgeY";
            this.txtEAgeY.Size = new System.Drawing.Size(119, 37);
            this.txtEAgeY.TabIndex = 103;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(472, 412);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(81, 30);
            this.label15.TabIndex = 102;
            this.label15.Text = "Exp: Date";
            // 
            // dtpEExpDate
            // 
            this.dtpEExpDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEExpDate.Location = new System.Drawing.Point(573, 407);
            this.dtpEExpDate.Name = "dtpEExpDate";
            this.dtpEExpDate.Size = new System.Drawing.Size(257, 37);
            this.dtpEExpDate.TabIndex = 101;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(472, 351);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(76, 30);
            this.label16.TabIndex = 100;
            this.label16.Text = "Dis: Date";
            // 
            // dtpEDisDate
            // 
            this.dtpEDisDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEDisDate.Location = new System.Drawing.Point(573, 346);
            this.dtpEDisDate.Name = "dtpEDisDate";
            this.dtpEDisDate.Size = new System.Drawing.Size(257, 37);
            this.dtpEDisDate.TabIndex = 99;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(472, 163);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(88, 30);
            this.label17.TabIndex = 98;
            this.label17.Text = "Tran: Date";
            // 
            // dtpETranDate
            // 
            this.dtpETranDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpETranDate.Location = new System.Drawing.Point(573, 158);
            this.dtpETranDate.Name = "dtpETranDate";
            this.dtpETranDate.Size = new System.Drawing.Size(257, 37);
            this.dtpETranDate.TabIndex = 97;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(472, 97);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(82, 30);
            this.label18.TabIndex = 96;
            this.label18.Text = "Reg: Date";
            // 
            // dtpERegDate
            // 
            this.dtpERegDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpERegDate.Location = new System.Drawing.Point(573, 92);
            this.dtpERegDate.Name = "dtpERegDate";
            this.dtpERegDate.Size = new System.Drawing.Size(257, 37);
            this.dtpERegDate.TabIndex = 95;
            // 
            // gBoxEGender
            // 
            this.gBoxEGender.Controls.Add(this.rdoEFemale);
            this.gBoxEGender.Controls.Add(this.rdoEMale);
            this.gBoxEGender.Enabled = false;
            this.gBoxEGender.Location = new System.Drawing.Point(79, 198);
            this.gBoxEGender.Name = "gBoxEGender";
            this.gBoxEGender.Size = new System.Drawing.Size(338, 62);
            this.gBoxEGender.TabIndex = 94;
            this.gBoxEGender.TabStop = false;
            this.gBoxEGender.Text = "Gender";
            // 
            // rdoEFemale
            // 
            this.rdoEFemale.AutoSize = true;
            this.rdoEFemale.Location = new System.Drawing.Point(175, 25);
            this.rdoEFemale.Name = "rdoEFemale";
            this.rdoEFemale.Size = new System.Drawing.Size(85, 34);
            this.rdoEFemale.TabIndex = 1;
            this.rdoEFemale.TabStop = true;
            this.rdoEFemale.Text = "Female";
            this.rdoEFemale.UseVisualStyleBackColor = true;
            // 
            // rdoEMale
            // 
            this.rdoEMale.AutoSize = true;
            this.rdoEMale.Location = new System.Drawing.Point(81, 25);
            this.rdoEMale.Name = "rdoEMale";
            this.rdoEMale.Size = new System.Drawing.Size(67, 34);
            this.rdoEMale.TabIndex = 0;
            this.rdoEMale.TabStop = true;
            this.rdoEMale.Text = "Male";
            this.rdoEMale.UseVisualStyleBackColor = true;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(74, 158);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(55, 30);
            this.label19.TabIndex = 93;
            this.label19.Text = "Name";
            // 
            // txtEName
            // 
            this.txtEName.Enabled = false;
            this.txtEName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEName.Location = new System.Drawing.Point(160, 155);
            this.txtEName.Name = "txtEName";
            this.txtEName.Size = new System.Drawing.Size(257, 37);
            this.txtEName.TabIndex = 92;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(74, 92);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(73, 30);
            this.label20.TabIndex = 91;
            this.label20.Text = "Reg: No.";
            // 
            // txtERegNo
            // 
            this.txtERegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtERegNo.Location = new System.Drawing.Point(160, 89);
            this.txtERegNo.Name = "txtERegNo";
            this.txtERegNo.Size = new System.Drawing.Size(257, 37);
            this.txtERegNo.TabIndex = 90;
            // 
            // btnSaveSummary
            // 
            this.btnSaveSummary.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSaveSummary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveSummary.Location = new System.Drawing.Point(691, 21);
            this.btnSaveSummary.Name = "btnSaveSummary";
            this.btnSaveSummary.Size = new System.Drawing.Size(54, 48);
            this.btnSaveSummary.TabIndex = 115;
            this.btnSaveSummary.UseVisualStyleBackColor = true;
            // 
            // btnPrintSummary
            // 
            this.btnPrintSummary.BackgroundImage = global::EMR_Win.Properties.Resources.PrintWhite;
            this.btnPrintSummary.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrintSummary.Location = new System.Drawing.Point(775, 21);
            this.btnPrintSummary.Name = "btnPrintSummary";
            this.btnPrintSummary.Size = new System.Drawing.Size(54, 48);
            this.btnPrintSummary.TabIndex = 116;
            this.btnPrintSummary.UseVisualStyleBackColor = true;
            // 
            // gPanelRightImg
            // 
            this.gPanelRightImg.Angle = 90F;
            this.gPanelRightImg.BackColor = System.Drawing.Color.Transparent;
            this.gPanelRightImg.Color1 = System.Drawing.Color.Transparent;
            this.gPanelRightImg.Color2 = System.Drawing.Color.Transparent;
            this.gPanelRightImg.Controls.Add(this.lblPhotoTitle);
            this.gPanelRightImg.Controls.Add(this.label5);
            this.gPanelRightImg.Controls.Add(this.btnSaveToFile);
            this.gPanelRightImg.Controls.Add(this.btnPrint);
            this.gPanelRightImg.Controls.Add(this.btnAddScan);
            this.gPanelRightImg.Controls.Add(this.imageSliderPhoto);
            this.gPanelRightImg.Controls.Add(this.label3);
            this.gPanelRightImg.Controls.Add(this.txtBrowse);
            this.gPanelRightImg.Controls.Add(this.btnBrowse);
            this.gPanelRightImg.Controls.Add(this.gBoxByType);
            this.gPanelRightImg.Controls.Add(this.rdoChoose);
            this.gPanelRightImg.Controls.Add(this.rdoScan);
            this.gPanelRightImg.Controls.Add(this.lblBrowse);
            this.gPanelRightImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelRightImg.Location = new System.Drawing.Point(0, 0);
            this.gPanelRightImg.Name = "gPanelRightImg";
            this.gPanelRightImg.Size = new System.Drawing.Size(877, 754);
            this.gPanelRightImg.TabIndex = 0;
            // 
            // lblPhotoTitle
            // 
            this.lblPhotoTitle.AutoSize = true;
            this.lblPhotoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPhotoTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPhotoTitle.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhotoTitle.Location = new System.Drawing.Point(209, 49);
            this.lblPhotoTitle.Name = "lblPhotoTitle";
            this.lblPhotoTitle.Size = new System.Drawing.Size(141, 30);
            this.lblPhotoTitle.TabIndex = 116;
            this.lblPhotoTitle.Text = "Photo Description";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(405, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(164, 38);
            this.label5.TabIndex = 115;
            this.label5.Text = "Document Scan";
            // 
            // btnSaveToFile
            // 
            this.btnSaveToFile.BackgroundImage = global::EMR_Win.Properties.Resources.SaveGray;
            this.btnSaveToFile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveToFile.Location = new System.Drawing.Point(595, 342);
            this.btnSaveToFile.Name = "btnSaveToFile";
            this.btnSaveToFile.Size = new System.Drawing.Size(57, 48);
            this.btnSaveToFile.TabIndex = 62;
            this.btnSaveToFile.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintWhite;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrint.Location = new System.Drawing.Point(595, 271);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(57, 48);
            this.btnPrint.TabIndex = 61;
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnAddScan
            // 
            this.btnAddScan.BackgroundImage = global::EMR_Win.Properties.Resources.Scanner;
            this.btnAddScan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddScan.Location = new System.Drawing.Point(595, 202);
            this.btnAddScan.Name = "btnAddScan";
            this.btnAddScan.Size = new System.Drawing.Size(57, 48);
            this.btnAddScan.TabIndex = 60;
            this.btnAddScan.UseVisualStyleBackColor = true;
            // 
            // imageSliderPhoto
            // 
            this.imageSliderPhoto.Animation = true;
            this.imageSliderPhoto.CaptionAnimationSpeed = 1;
            this.imageSliderPhoto.CaptionBackgrounColor = System.Drawing.Color.Black;
            this.imageSliderPhoto.CaptionHeight = 50;
            this.imageSliderPhoto.CaptionOpacity = 100;
            this.imageSliderPhoto.CaptionTextLeft = 20;
            this.imageSliderPhoto.CurrentCaption = null;
            this.imageSliderPhoto.CurrentImage = null;
            this.imageSliderPhoto.Location = new System.Drawing.Point(214, 202);
            this.imageSliderPhoto.Name = "imageSliderPhoto";
            this.imageSliderPhoto.PhotoIndex = 0;
            this.imageSliderPhoto.Size = new System.Drawing.Size(347, 396);
            this.imageSliderPhoto.TabIndex = 59;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(100, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 26);
            this.label3.TabIndex = 58;
            this.label3.Text = "Image Source";
            // 
            // txtBrowse
            // 
            this.txtBrowse.Location = new System.Drawing.Point(214, 151);
            this.txtBrowse.Name = "txtBrowse";
            this.txtBrowse.Size = new System.Drawing.Size(347, 30);
            this.txtBrowse.TabIndex = 2;
            this.txtBrowse.Visible = false;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBrowse.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(595, 148);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(57, 33);
            this.btnBrowse.TabIndex = 1;
            this.btnBrowse.Text = ". . .";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Visible = false;
            // 
            // gBoxByType
            // 
            this.gBoxByType.Location = new System.Drawing.Point(214, 78);
            this.gBoxByType.Name = "gBoxByType";
            this.gBoxByType.Size = new System.Drawing.Size(347, 57);
            this.gBoxByType.TabIndex = 0;
            this.gBoxByType.TabStop = false;
            // 
            // rdoChoose
            // 
            this.rdoChoose.AutoSize = true;
            this.rdoChoose.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoChoose.Location = new System.Drawing.Point(164, 23);
            this.rdoChoose.Name = "rdoChoose";
            this.rdoChoose.Size = new System.Drawing.Size(122, 30);
            this.rdoChoose.TabIndex = 1;
            this.rdoChoose.Text = "Choose Image";
            this.rdoChoose.UseVisualStyleBackColor = true;
            // 
            // rdoScan
            // 
            this.rdoScan.AutoSize = true;
            this.rdoScan.Checked = true;
            this.rdoScan.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoScan.Location = new System.Drawing.Point(80, 23);
            this.rdoScan.Name = "rdoScan";
            this.rdoScan.Size = new System.Drawing.Size(64, 30);
            this.rdoScan.TabIndex = 0;
            this.rdoScan.TabStop = true;
            this.rdoScan.Text = "Scan";
            this.rdoScan.UseVisualStyleBackColor = true;
            // 
            // lblBrowse
            // 
            this.lblBrowse.AutoSize = true;
            this.lblBrowse.BackColor = System.Drawing.Color.Transparent;
            this.lblBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblBrowse.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrowse.Location = new System.Drawing.Point(100, 151);
            this.lblBrowse.Name = "lblBrowse";
            this.lblBrowse.Size = new System.Drawing.Size(108, 26);
            this.lblBrowse.TabIndex = 57;
            this.lblBrowse.Text = "Selected Image";
            this.lblBrowse.Visible = false;
            // 
            // btnPatientSearch
            // 
            this.btnPatientSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlue;
            this.btnPatientSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPatientSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatientSearch.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPatientSearch.Location = new System.Drawing.Point(376, 26);
            this.btnPatientSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPatientSearch.Name = "btnPatientSearch";
            this.btnPatientSearch.Size = new System.Drawing.Size(34, 35);
            this.btnPatientSearch.TabIndex = 3;
            this.btnPatientSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPatientSearch.UseVisualStyleBackColor = true;
            this.btnPatientSearch.Click += new System.EventHandler(this.btnPatientSearch_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(74, 343);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(32, 24);
            this.label14.TabIndex = 104;
            this.label14.Text = "Age";
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnPatientSearch);
            this.panelTop.Controls.Add(this.txtSearchPatient);
            this.panelTop.Controls.Add(this.btnESlogo);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.btnReport);
            this.panelTop.Controls.Add(this.lbHome);
            this.panelTop.Controls.Add(this.btnHome);
            this.panelTop.Controls.Add(this.label14);
            this.panelTop.Controls.Add(this.btnExit);
            this.panelTop.Controls.Add(this.lbSetting);
            this.panelTop.Controls.Add(this.btnSetting);
            this.panelTop.Controls.Add(this.lbRegister);
            this.panelTop.Controls.Add(this.btnRegister);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.label6);
            this.panelTop.Controls.Add(this.lblSearchPatient);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1292, 77);
            this.panelTop.TabIndex = 4;
            // 
            // txtSearchPatient
            // 
            this.txtSearchPatient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchPatient.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPatient.Location = new System.Drawing.Point(251, 24);
            this.txtSearchPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearchPatient.Name = "txtSearchPatient";
            this.txtSearchPatient.Size = new System.Drawing.Size(119, 42);
            this.txtSearchPatient.TabIndex = 2;
            this.txtSearchPatient.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnESlogo
            // 
            this.btnESlogo.BackColor = System.Drawing.Color.Transparent;
            this.btnESlogo.BackgroundImage = global::EMR_Win.Properties.Resources.ES;
            this.btnESlogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnESlogo.FlatAppearance.BorderSize = 0;
            this.btnESlogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnESlogo.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnESlogo.Location = new System.Drawing.Point(23, 13);
            this.btnESlogo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnESlogo.Name = "btnESlogo";
            this.btnESlogo.Size = new System.Drawing.Size(53, 52);
            this.btnESlogo.TabIndex = 0;
            this.btnESlogo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnESlogo.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.label1.Location = new System.Drawing.Point(1491, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 33);
            this.label1.TabIndex = 36;
            this.label1.Text = ")";
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.Transparent;
            this.btnReport.BackgroundImage = global::EMR_Win.Properties.Resources.PrintPurple;
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReport.FlatAppearance.BorderSize = 0;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Location = new System.Drawing.Point(1001, 23);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(51, 49);
            this.btnReport.TabIndex = 51;
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // lbHome
            // 
            this.lbHome.AutoSize = true;
            this.lbHome.BackColor = System.Drawing.Color.Transparent;
            this.lbHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbHome.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHome.Location = new System.Drawing.Point(532, 30);
            this.lbHome.Name = "lbHome";
            this.lbHome.Size = new System.Drawing.Size(62, 33);
            this.lbHome.TabIndex = 50;
            this.lbHome.Text = "Home";
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BackgroundImage = global::EMR_Win.Properties.Resources.Village;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Location = new System.Drawing.Point(475, 18);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(51, 49);
            this.btnHome.TabIndex = 49;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BackgroundImage = global::EMR_Win.Properties.Resources.Exit;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1166, 23);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(51, 49);
            this.btnExit.TabIndex = 47;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lbSetting
            // 
            this.lbSetting.AutoSize = true;
            this.lbSetting.BackColor = System.Drawing.Color.Transparent;
            this.lbSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbSetting.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSetting.Location = new System.Drawing.Point(884, 33);
            this.lbSetting.Name = "lbSetting";
            this.lbSetting.Size = new System.Drawing.Size(71, 33);
            this.lbSetting.TabIndex = 46;
            this.lbSetting.Text = "Setting";
            // 
            // btnSetting
            // 
            this.btnSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnSetting.BackgroundImage = global::EMR_Win.Properties.Resources.Setting;
            this.btnSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSetting.FlatAppearance.BorderSize = 0;
            this.btnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetting.Location = new System.Drawing.Point(827, 23);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(51, 49);
            this.btnSetting.TabIndex = 45;
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // lbRegister
            // 
            this.lbRegister.AutoSize = true;
            this.lbRegister.BackColor = System.Drawing.Color.Transparent;
            this.lbRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbRegister.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegister.Location = new System.Drawing.Point(702, 31);
            this.lbRegister.Name = "lbRegister";
            this.lbRegister.Size = new System.Drawing.Size(80, 33);
            this.lbRegister.TabIndex = 42;
            this.lbRegister.Text = "Register";
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BackgroundImage = global::EMR_Win.Properties.Resources.Register;
            this.btnRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Location = new System.Drawing.Point(645, 21);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(51, 49);
            this.btnRegister.TabIndex = 41;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1058, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 33);
            this.label2.TabIndex = 52;
            this.label2.Text = "Report";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(1223, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 33);
            this.label6.TabIndex = 48;
            this.label6.Text = "Exit";
            // 
            // lblSearchPatient
            // 
            this.lblSearchPatient.AutoSize = true;
            this.lblSearchPatient.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSearchPatient.Font = new System.Drawing.Font("Pyidaungsu", 13F);
            this.lblSearchPatient.Location = new System.Drawing.Point(82, 27);
            this.lblSearchPatient.Name = "lblSearchPatient";
            this.lblSearchPatient.Size = new System.Drawing.Size(170, 38);
            this.lblSearchPatient.TabIndex = 105;
            this.lblSearchPatient.Text = "Search Patient #";
            this.lblSearchPatient.DoubleClick += new System.EventHandler(this.lblSearchPatient_DoubleClick);
            // 
            // ctxMenuOptions
            // 
            this.ctxMenuOptions.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctxMenuOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLogout,
            this.toolStripExit});
            this.ctxMenuOptions.Name = "ctxMenuOptions";
            this.ctxMenuOptions.Size = new System.Drawing.Size(126, 52);
            this.ctxMenuOptions.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.ctxMenuOptions_ItemClicked);
            // 
            // toolStripLogout
            // 
            this.toolStripLogout.Name = "toolStripLogout";
            this.toolStripLogout.Size = new System.Drawing.Size(125, 24);
            this.toolStripLogout.Text = "Logout";
            // 
            // toolStripExit
            // 
            this.toolStripExit.Name = "toolStripExit";
            this.toolStripExit.Size = new System.Drawing.Size(125, 24);
            this.toolStripExit.Text = "Exit";
            // 
            // lblDocStart
            // 
            this.lblDocStart.AutoSize = true;
            this.lblDocStart.BackColor = System.Drawing.Color.Transparent;
            this.lblDocStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDocStart.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblDocStart.Location = new System.Drawing.Point(1327, 55);
            this.lblDocStart.Name = "lblDocStart";
            this.lblDocStart.Size = new System.Drawing.Size(22, 33);
            this.lblDocStart.TabIndex = 35;
            this.lblDocStart.Text = "(";
            // 
            // lblSpecialist
            // 
            this.lblSpecialist.AutoSize = true;
            this.lblSpecialist.BackColor = System.Drawing.Color.Transparent;
            this.lblSpecialist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblSpecialist.Font = new System.Drawing.Font("Pyidaungsu", 9F);
            this.lblSpecialist.Location = new System.Drawing.Point(1346, 59);
            this.lblSpecialist.Name = "lblSpecialist";
            this.lblSpecialist.Size = new System.Drawing.Size(73, 26);
            this.lblSpecialist.TabIndex = 8;
            this.lblSpecialist.Text = "Specialist";
            // 
            // lbPatient
            // 
            this.lbPatient.AutoSize = true;
            this.lbPatient.BackColor = System.Drawing.Color.Transparent;
            this.lbPatient.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPatient.Location = new System.Drawing.Point(82, 29);
            this.lbPatient.Name = "lbPatient";
            this.lbPatient.Size = new System.Drawing.Size(69, 30);
            this.lbPatient.TabIndex = 53;
            this.lbPatient.Text = "Reg No.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(408, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(161, 38);
            this.label4.TabIndex = 114;
            this.label4.Text = "Summary Form";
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
            this.settingMenuStrip.Size = new System.Drawing.Size(211, 194);
            // 
            // tspMSystem
            // 
            this.tspMSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuSystem,
            this.tspMenuBranch,
            this.tspMenuDepartment});
            this.tspMSystem.Name = "tspMSystem";
            this.tspMSystem.Size = new System.Drawing.Size(210, 24);
            this.tspMSystem.Text = "System Setting";
            // 
            // tspMenuSystem
            // 
            this.tspMenuSystem.Name = "tspMenuSystem";
            this.tspMenuSystem.Size = new System.Drawing.Size(207, 26);
            this.tspMenuSystem.Text = "System";
            // 
            // tspMenuBranch
            // 
            this.tspMenuBranch.Name = "tspMenuBranch";
            this.tspMenuBranch.Size = new System.Drawing.Size(207, 26);
            this.tspMenuBranch.Text = "Hospital (Branch)";
            // 
            // tspMenuDepartment
            // 
            this.tspMenuDepartment.Name = "tspMenuDepartment";
            this.tspMenuDepartment.Size = new System.Drawing.Size(207, 26);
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
            this.tspMPerson.Size = new System.Drawing.Size(210, 24);
            this.tspMPerson.Text = "Person Setting";
            // 
            // tspMenuPerson
            // 
            this.tspMenuPerson.Name = "tspMenuPerson";
            this.tspMenuPerson.Size = new System.Drawing.Size(190, 26);
            this.tspMenuPerson.Text = "Person";
            // 
            // tspMenuUser
            // 
            this.tspMenuUser.Name = "tspMenuUser";
            this.tspMenuUser.Size = new System.Drawing.Size(190, 26);
            this.tspMenuUser.Text = "User";
            // 
            // tspMenuDoctorInitial
            // 
            this.tspMenuDoctorInitial.Name = "tspMenuDoctorInitial";
            this.tspMenuDoctorInitial.Size = new System.Drawing.Size(190, 26);
            this.tspMenuDoctorInitial.Text = "Doctor Initial";
            // 
            // tspMenuDoctorSpecial
            // 
            this.tspMenuDoctorSpecial.Name = "tspMenuDoctorSpecial";
            this.tspMenuDoctorSpecial.Size = new System.Drawing.Size(190, 26);
            this.tspMenuDoctorSpecial.Text = "Doctor Special";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(207, 6);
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
            this.tspMMedicine.Size = new System.Drawing.Size(210, 24);
            this.tspMMedicine.Text = "Medicine Setting";
            // 
            // tspMenuMedicine
            // 
            this.tspMenuMedicine.Name = "tspMenuMedicine";
            this.tspMenuMedicine.Size = new System.Drawing.Size(224, 26);
            this.tspMenuMedicine.Text = "Medicine";
            // 
            // tspMenuChemical
            // 
            this.tspMenuChemical.Name = "tspMenuChemical";
            this.tspMenuChemical.Size = new System.Drawing.Size(224, 26);
            this.tspMenuChemical.Text = "Chemical";
            // 
            // tspMenuGeneric
            // 
            this.tspMenuGeneric.Name = "tspMenuGeneric";
            this.tspMenuGeneric.Size = new System.Drawing.Size(224, 26);
            this.tspMenuGeneric.Text = "Generic";
            // 
            // tspMenuMedicineType
            // 
            this.tspMenuMedicineType.Name = "tspMenuMedicineType";
            this.tspMenuMedicineType.Size = new System.Drawing.Size(224, 26);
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
            this.tspMenuSuggest});
            this.tspMDiagnosis.Name = "tspMDiagnosis";
            this.tspMDiagnosis.Size = new System.Drawing.Size(210, 24);
            this.tspMDiagnosis.Text = "Diagnosis Setting";
            // 
            // tspMenuDocCategory
            // 
            this.tspMenuDocCategory.Name = "tspMenuDocCategory";
            this.tspMenuDocCategory.Size = new System.Drawing.Size(241, 26);
            this.tspMenuDocCategory.Text = "Document Category";
            // 
            // tspMenuDisease
            // 
            this.tspMenuDisease.Name = "tspMenuDisease";
            this.tspMenuDisease.Size = new System.Drawing.Size(241, 26);
            this.tspMenuDisease.Text = "Disease";
            // 
            // tspMenuAllergy
            // 
            this.tspMenuAllergy.Name = "tspMenuAllergy";
            this.tspMenuAllergy.Size = new System.Drawing.Size(241, 26);
            this.tspMenuAllergy.Text = "Allergy";
            // 
            // tspMenuInfection
            // 
            this.tspMenuInfection.Name = "tspMenuInfection";
            this.tspMenuInfection.Size = new System.Drawing.Size(241, 26);
            this.tspMenuInfection.Text = "Infection";
            // 
            // iCDCodeToolStripMenuItem
            // 
            this.iCDCodeToolStripMenuItem.Name = "iCDCodeToolStripMenuItem";
            this.iCDCodeToolStripMenuItem.Size = new System.Drawing.Size(241, 26);
            this.iCDCodeToolStripMenuItem.Text = "ICD Code";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(238, 6);
            // 
            // tspMenuProcedure
            // 
            this.tspMenuProcedure.Name = "tspMenuProcedure";
            this.tspMenuProcedure.Size = new System.Drawing.Size(241, 26);
            this.tspMenuProcedure.Text = "Procedure";
            // 
            // tspMenuPLabel
            // 
            this.tspMenuPLabel.Name = "tspMenuPLabel";
            this.tspMenuPLabel.Size = new System.Drawing.Size(241, 26);
            this.tspMenuPLabel.Text = "Procedure Label";
            // 
            // tspMenuOType
            // 
            this.tspMenuOType.Name = "tspMenuOType";
            this.tspMenuOType.Size = new System.Drawing.Size(241, 26);
            this.tspMenuOType.Text = "Oesophagus Type";
            // 
            // tspMenuDType
            // 
            this.tspMenuDType.Name = "tspMenuDType";
            this.tspMenuDType.Size = new System.Drawing.Size(241, 26);
            this.tspMenuDType.Text = "Duodenum Type";
            // 
            // tspMenuSType
            // 
            this.tspMenuSType.Name = "tspMenuSType";
            this.tspMenuSType.Size = new System.Drawing.Size(241, 26);
            this.tspMenuSType.Text = "Stomach Type";
            // 
            // tspMenuTProcedure
            // 
            this.tspMenuTProcedure.Name = "tspMenuTProcedure";
            this.tspMenuTProcedure.Size = new System.Drawing.Size(241, 26);
            this.tspMenuTProcedure.Text = "Therapeutic Procedure";
            // 
            // tspMenuSuggest
            // 
            this.tspMenuSuggest.Name = "tspMenuSuggest";
            this.tspMenuSuggest.Size = new System.Drawing.Size(241, 26);
            this.tspMenuSuggest.Text = "Suggest";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(207, 6);
            // 
            // tspMLab
            // 
            this.tspMLab.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuLabTestCode,
            this.tspMenuLabTestResultCode});
            this.tspMLab.Name = "tspMLab";
            this.tspMLab.Size = new System.Drawing.Size(210, 24);
            this.tspMLab.Text = "Lab Setting";
            // 
            // tspMenuLabTestCode
            // 
            this.tspMenuLabTestCode.Name = "tspMenuLabTestCode";
            this.tspMenuLabTestCode.Size = new System.Drawing.Size(229, 26);
            this.tspMenuLabTestCode.Text = "Lab Test Code";
            // 
            // tspMenuLabTestResultCode
            // 
            this.tspMenuLabTestResultCode.Name = "tspMenuLabTestResultCode";
            this.tspMenuLabTestResultCode.Size = new System.Drawing.Size(229, 26);
            this.tspMenuLabTestResultCode.Text = "Lab Test Result Code";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(207, 6);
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
            this.tspMLocation.Size = new System.Drawing.Size(210, 24);
            this.tspMLocation.Text = "Location Setting";
            // 
            // tspMenuVillage
            // 
            this.tspMenuVillage.Name = "tspMenuVillage";
            this.tspMenuVillage.Size = new System.Drawing.Size(193, 26);
            this.tspMenuVillage.Text = "Village";
            // 
            // tspMenuTownship
            // 
            this.tspMenuTownship.Name = "tspMenuTownship";
            this.tspMenuTownship.Size = new System.Drawing.Size(193, 26);
            this.tspMenuTownship.Text = "Township";
            // 
            // tspMenuCity
            // 
            this.tspMenuCity.Name = "tspMenuCity";
            this.tspMenuCity.Size = new System.Drawing.Size(193, 26);
            this.tspMenuCity.Text = "City";
            // 
            // tspMenuState
            // 
            this.tspMenuState.Name = "tspMenuState";
            this.tspMenuState.Size = new System.Drawing.Size(193, 26);
            this.tspMenuState.Text = "State / Division";
            // 
            // tspMenuNation
            // 
            this.tspMenuNation.Name = "tspMenuNation";
            this.tspMenuNation.Size = new System.Drawing.Size(193, 26);
            this.tspMenuNation.Text = "Nation";
            // 
            // tspMenuBrand
            // 
            this.tspMenuBrand.Name = "tspMenuBrand";
            this.tspMenuBrand.Size = new System.Drawing.Size(224, 26);
            this.tspMenuBrand.Text = "Brand";
            // 
            // frmMedicalRecordImaging
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1292, 831);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmMedicalRecordImaging";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Medical Record";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMedicalRecordImaging_Load);
            this.panelBody.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.gPanelLeft.ResumeLayout(false);
            this.panelLeftBody.ResumeLayout(false);
            this.panelLeftTop2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitConsult)).EndInit();
            this.panelLeftTop.ResumeLayout(false);
            this.panelLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).EndInit();
            this.gPanelRightSummary.ResumeLayout(false);
            this.gPanelRightSummary.PerformLayout();
            this.gBoxEGender.ResumeLayout(false);
            this.gBoxEGender.PerformLayout();
            this.gPanelRightImg.ResumeLayout(false);
            this.gPanelRightImg.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ctxMenuOptions.ResumeLayout(false);
            this.settingMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private GradientPanel panelTop;
        private GradientPanel panelBody;
        private System.Windows.Forms.Button btnESlogo;
        public System.Windows.Forms.TextBox txtSearchPatient;
        private System.Windows.Forms.Button btnPatientSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDocStart;
        private System.Windows.Forms.Label lblSpecialist;
        private System.Windows.Forms.Panel panelLeftTop;
        private System.Windows.Forms.TextBox txtConsultID;
        private System.Windows.Forms.TextBox txtAdmissionID;
        private System.Windows.Forms.TextBox txtUPregNo;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblYrs;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblM;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Label lblUCode;
        private System.Windows.Forms.Label lblMedium;
        private System.Windows.Forms.Label lblPatientRegNo;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.TextBox txtCategoryID;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Label lbHome;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lbSetting;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Label lbRegister;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.PictureBox picPatientImg;
        private System.Windows.Forms.Label lbPatient;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private GradientPanel gPanelLeft;
        private System.Windows.Forms.Label lblVistConsult;
        private System.Windows.Forms.Button btnVisitSearch;
        private System.Windows.Forms.TreeView trvDoc;
        private System.Windows.Forms.DataGridView dgvVisitConsult;
        private System.Windows.Forms.Label lblDoc;
        private System.Windows.Forms.Button btnTrashBin;
        private GradientPanel gPanelRightImg;
        private System.Windows.Forms.Label lblPhotoTitle;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSaveToFile;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnAddScan;
        private ImageSlider imageSliderPhoto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBrowse;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox gBoxByType;
        private System.Windows.Forms.RadioButton rdoChoose;
        private System.Windows.Forms.RadioButton rdoScan;
        private System.Windows.Forms.Label lblBrowse;
        private GradientPanel gPanelRightSummary;
        private System.Windows.Forms.Button btnPrintSummary;
        private System.Windows.Forms.Button btnSaveSummary;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cboEType;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboEProcedure;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cboEDoctor;
        private System.Windows.Forms.TextBox txtEAgeM;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpEDOB;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtEAgeY;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DateTimePicker dtpEExpDate;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DateTimePicker dtpEDisDate;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DateTimePicker dtpETranDate;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.DateTimePicker dtpERegDate;
        private System.Windows.Forms.GroupBox gBoxEGender;
        private System.Windows.Forms.RadioButton rdoEFemale;
        private System.Windows.Forms.RadioButton rdoEMale;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtEName;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtERegNo;
        private System.Windows.Forms.TextBox txtEDOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtCDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtCTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtDoctorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtPatientTypeName;
        private System.Windows.Forms.ContextMenuStrip ctxMenuOptions;
        private System.Windows.Forms.ToolStripMenuItem toolStripLogout;
        private System.Windows.Forms.ToolStripMenuItem toolStripExit;
        private System.Windows.Forms.Panel panelLeftBody;
        private System.Windows.Forms.Panel panelLeftTop2;
        private System.Windows.Forms.Label lblSearchPatient;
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
    }
}