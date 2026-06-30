
namespace EMR_Win.UI
{
    partial class frmMedicalRecordDocument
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
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tslb1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslbUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslbInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.ctxMenuOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripExit = new System.Windows.Forms.ToolStripMenuItem();
            this.settingMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tspMenuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuUser = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMenuBranch = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDepartment = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuPerson = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuMedicine = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDocCategory = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDisease = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuAllergy = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuInfection = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMenuLabTestCode = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuLabTestResultCode = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMenuProcedure = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuPLabel = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuOType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuDType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuSType = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuTProcedure = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuSuggest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tspMenuVillage = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuTownship = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuCity = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuState = new System.Windows.Forms.ToolStripMenuItem();
            this.tspMenuNation = new System.Windows.Forms.ToolStripMenuItem();
            this.panelLeft = new EMR_Win.Controls.GradientPanel();
            this.lblVistConsult = new System.Windows.Forms.Label();
            this.btnVisitSearch = new System.Windows.Forms.Button();
            this.trvDoc = new System.Windows.Forms.TreeView();
            this.dgvVisitConsult = new System.Windows.Forms.DataGridView();
            this.dgVisitTxtConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtConsultType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtCDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtCTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtConsultNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtDoctorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtPatientTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBtnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblDoc = new System.Windows.Forms.Label();
            this.btnTrashBin = new System.Windows.Forms.Button();
            this.btnPatientSearch = new System.Windows.Forms.Button();
            this.lbGenderAge = new System.Windows.Forms.Label();
            this.lbName = new System.Windows.Forms.Label();
            this.lbPatient = new System.Windows.Forms.Label();
            this.txtSearchPatient = new System.Windows.Forms.TextBox();
            this.picPatientImg = new System.Windows.Forms.PictureBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtDocTypeID = new System.Windows.Forms.TextBox();
            this.txtConsultID = new System.Windows.Forms.TextBox();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.lbHome = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.lbSetting = new System.Windows.Forms.Label();
            this.btnSetting = new System.Windows.Forms.Button();
            this.lbBooking = new System.Windows.Forms.Label();
            this.btnBooking = new System.Windows.Forms.Button();
            this.lbRegister = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.statusStrip.SuspendLayout();
            this.ctxMenuOptions.SuspendLayout();
            this.settingMenuStrip.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitConsult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslb1,
            this.tslbUser,
            this.tslbInfo});
            this.statusStrip.Location = new System.Drawing.Point(0, 760);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.statusStrip.Size = new System.Drawing.Size(1665, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // tslb1
            // 
            this.tslb1.Name = "tslb1";
            this.tslb1.Size = new System.Drawing.Size(129, 20);
            this.tslb1.Text = "Patient Registered";
            // 
            // tslbUser
            // 
            this.tslbUser.Name = "tslbUser";
            this.tslbUser.Size = new System.Drawing.Size(82, 20);
            this.tslbUser.Text = "User Name";
            // 
            // tslbInfo
            // 
            this.tslbInfo.Name = "tslbInfo";
            this.tslbInfo.Size = new System.Drawing.Size(102, 20);
            this.tslbInfo.Text = "© 2026 - EMR";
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
            // settingMenuStrip
            // 
            this.settingMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.settingMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tspMenuSystem,
            this.tspMenuUser,
            this.toolStripSeparator3,
            this.tspMenuBranch,
            this.tspMenuDepartment,
            this.tspMenuPerson,
            this.tspMenuMedicine,
            this.tspMenuDocCategory,
            this.tspMenuDisease,
            this.tspMenuAllergy,
            this.tspMenuInfection,
            this.toolStripSeparator4,
            this.tspMenuLabTestCode,
            this.tspMenuLabTestResultCode,
            this.toolStripSeparator1,
            this.tspMenuProcedure,
            this.tspMenuPLabel,
            this.tspMenuOType,
            this.tspMenuDType,
            this.tspMenuSType,
            this.tspMenuTProcedure,
            this.tspMenuSuggest,
            this.toolStripSeparator2,
            this.tspMenuVillage,
            this.tspMenuTownship,
            this.tspMenuCity,
            this.tspMenuState,
            this.tspMenuNation});
            this.settingMenuStrip.Name = "ctxMenuOptions";
            this.settingMenuStrip.Size = new System.Drawing.Size(228, 604);
            this.settingMenuStrip.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.settingMenuStrip_ItemClicked);
            // 
            // tspMenuSystem
            // 
            this.tspMenuSystem.Name = "tspMenuSystem";
            this.tspMenuSystem.Size = new System.Drawing.Size(227, 24);
            this.tspMenuSystem.Text = "System";
            // 
            // tspMenuUser
            // 
            this.tspMenuUser.Name = "tspMenuUser";
            this.tspMenuUser.Size = new System.Drawing.Size(227, 24);
            this.tspMenuUser.Text = "User";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(224, 6);
            // 
            // tspMenuBranch
            // 
            this.tspMenuBranch.Name = "tspMenuBranch";
            this.tspMenuBranch.Size = new System.Drawing.Size(227, 24);
            this.tspMenuBranch.Text = "Branch";
            // 
            // tspMenuDepartment
            // 
            this.tspMenuDepartment.Name = "tspMenuDepartment";
            this.tspMenuDepartment.Size = new System.Drawing.Size(227, 24);
            this.tspMenuDepartment.Text = "Department";
            // 
            // tspMenuPerson
            // 
            this.tspMenuPerson.Name = "tspMenuPerson";
            this.tspMenuPerson.Size = new System.Drawing.Size(227, 24);
            this.tspMenuPerson.Text = "Person";
            // 
            // tspMenuMedicine
            // 
            this.tspMenuMedicine.Name = "tspMenuMedicine";
            this.tspMenuMedicine.Size = new System.Drawing.Size(227, 24);
            this.tspMenuMedicine.Text = "Medicine";
            // 
            // tspMenuDocCategory
            // 
            this.tspMenuDocCategory.Name = "tspMenuDocCategory";
            this.tspMenuDocCategory.Size = new System.Drawing.Size(227, 24);
            this.tspMenuDocCategory.Text = "Document Category";
            // 
            // tspMenuDisease
            // 
            this.tspMenuDisease.Name = "tspMenuDisease";
            this.tspMenuDisease.Size = new System.Drawing.Size(227, 24);
            this.tspMenuDisease.Text = "Disease";
            // 
            // tspMenuAllergy
            // 
            this.tspMenuAllergy.Name = "tspMenuAllergy";
            this.tspMenuAllergy.Size = new System.Drawing.Size(227, 24);
            this.tspMenuAllergy.Text = "Allergy";
            // 
            // tspMenuInfection
            // 
            this.tspMenuInfection.Name = "tspMenuInfection";
            this.tspMenuInfection.Size = new System.Drawing.Size(227, 24);
            this.tspMenuInfection.Text = "Infection";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(224, 6);
            // 
            // tspMenuLabTestCode
            // 
            this.tspMenuLabTestCode.Name = "tspMenuLabTestCode";
            this.tspMenuLabTestCode.Size = new System.Drawing.Size(227, 24);
            this.tspMenuLabTestCode.Text = "Lab Test Code";
            // 
            // tspMenuLabTestResultCode
            // 
            this.tspMenuLabTestResultCode.Name = "tspMenuLabTestResultCode";
            this.tspMenuLabTestResultCode.Size = new System.Drawing.Size(227, 24);
            this.tspMenuLabTestResultCode.Text = "Lab Test Result Code";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(224, 6);
            // 
            // tspMenuProcedure
            // 
            this.tspMenuProcedure.Name = "tspMenuProcedure";
            this.tspMenuProcedure.Size = new System.Drawing.Size(227, 24);
            this.tspMenuProcedure.Text = "Procedure";
            // 
            // tspMenuPLabel
            // 
            this.tspMenuPLabel.Name = "tspMenuPLabel";
            this.tspMenuPLabel.Size = new System.Drawing.Size(227, 24);
            this.tspMenuPLabel.Text = "Procedure Label";
            // 
            // tspMenuOType
            // 
            this.tspMenuOType.Name = "tspMenuOType";
            this.tspMenuOType.Size = new System.Drawing.Size(227, 24);
            this.tspMenuOType.Text = "Oesophagus Type";
            // 
            // tspMenuDType
            // 
            this.tspMenuDType.Name = "tspMenuDType";
            this.tspMenuDType.Size = new System.Drawing.Size(227, 24);
            this.tspMenuDType.Text = "Duodenum Type";
            // 
            // tspMenuSType
            // 
            this.tspMenuSType.Name = "tspMenuSType";
            this.tspMenuSType.Size = new System.Drawing.Size(227, 24);
            this.tspMenuSType.Text = "Stomach Type";
            // 
            // tspMenuTProcedure
            // 
            this.tspMenuTProcedure.Name = "tspMenuTProcedure";
            this.tspMenuTProcedure.Size = new System.Drawing.Size(227, 24);
            this.tspMenuTProcedure.Text = "Therapeutic Procedure";
            // 
            // tspMenuSuggest
            // 
            this.tspMenuSuggest.Name = "tspMenuSuggest";
            this.tspMenuSuggest.Size = new System.Drawing.Size(227, 24);
            this.tspMenuSuggest.Text = "Suggest";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(224, 6);
            // 
            // tspMenuVillage
            // 
            this.tspMenuVillage.Name = "tspMenuVillage";
            this.tspMenuVillage.Size = new System.Drawing.Size(227, 24);
            this.tspMenuVillage.Text = "Village";
            // 
            // tspMenuTownship
            // 
            this.tspMenuTownship.Name = "tspMenuTownship";
            this.tspMenuTownship.Size = new System.Drawing.Size(227, 24);
            this.tspMenuTownship.Text = "Township";
            // 
            // tspMenuCity
            // 
            this.tspMenuCity.Name = "tspMenuCity";
            this.tspMenuCity.Size = new System.Drawing.Size(227, 24);
            this.tspMenuCity.Text = "City";
            // 
            // tspMenuState
            // 
            this.tspMenuState.Name = "tspMenuState";
            this.tspMenuState.Size = new System.Drawing.Size(227, 24);
            this.tspMenuState.Text = "State / Division";
            // 
            // tspMenuNation
            // 
            this.tspMenuNation.Name = "tspMenuNation";
            this.tspMenuNation.Size = new System.Drawing.Size(227, 24);
            this.tspMenuNation.Text = "Nation";
            // 
            // panelLeft
            // 
            this.panelLeft.Angle = 90F;
            this.panelLeft.Color1 = System.Drawing.Color.White;
            this.panelLeft.Color2 = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.lblVistConsult);
            this.panelLeft.Controls.Add(this.btnVisitSearch);
            this.panelLeft.Controls.Add(this.trvDoc);
            this.panelLeft.Controls.Add(this.dgvVisitConsult);
            this.panelLeft.Controls.Add(this.lblDoc);
            this.panelLeft.Controls.Add(this.btnTrashBin);
            this.panelLeft.Controls.Add(this.btnPatientSearch);
            this.panelLeft.Controls.Add(this.lbGenderAge);
            this.panelLeft.Controls.Add(this.lbName);
            this.panelLeft.Controls.Add(this.lbPatient);
            this.panelLeft.Controls.Add(this.txtSearchPatient);
            this.panelLeft.Controls.Add(this.picPatientImg);
            this.panelLeft.Controls.Add(this.txtDocID);
            this.panelLeft.Controls.Add(this.txtPatientID);
            this.panelLeft.Controls.Add(this.txtDocTypeID);
            this.panelLeft.Controls.Add(this.txtConsultID);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 77);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(371, 683);
            this.panelLeft.TabIndex = 0;
            // 
            // lblVistConsult
            // 
            this.lblVistConsult.BackColor = System.Drawing.Color.Transparent;
            this.lblVistConsult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblVistConsult.Font = new System.Drawing.Font("Pyidaungsu", 10F);
            this.lblVistConsult.ForeColor = System.Drawing.Color.Green;
            this.lblVistConsult.Location = new System.Drawing.Point(9, 155);
            this.lblVistConsult.Name = "lblVistConsult";
            this.lblVistConsult.Size = new System.Drawing.Size(162, 33);
            this.lblVistConsult.TabIndex = 51;
            this.lblVistConsult.Text = "Visits / Consults";
            // 
            // btnVisitSearch
            // 
            this.btnVisitSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlueRoundCorner;
            this.btnVisitSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnVisitSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisitSearch.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisitSearch.Location = new System.Drawing.Point(190, 155);
            this.btnVisitSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnVisitSearch.Name = "btnVisitSearch";
            this.btnVisitSearch.Size = new System.Drawing.Size(39, 35);
            this.btnVisitSearch.TabIndex = 52;
            this.btnVisitSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnVisitSearch.UseVisualStyleBackColor = true;
            this.btnVisitSearch.Click += new System.EventHandler(this.btnVisitSearch_Click);
            // 
            // trvDoc
            // 
            this.trvDoc.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvDoc.Location = new System.Drawing.Point(16, 445);
            this.trvDoc.Name = "trvDoc";
            this.trvDoc.Size = new System.Drawing.Size(340, 320);
            this.trvDoc.TabIndex = 56;
            this.trvDoc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvDoc_AfterSelect);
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
            this.dgVisitTxtPatientTypeName,
            this.dgvBtnDelete});
            this.dgvVisitConsult.Location = new System.Drawing.Point(13, 197);
            this.dgvVisitConsult.Name = "dgvVisitConsult";
            this.dgvVisitConsult.ReadOnly = true;
            this.dgvVisitConsult.RowHeadersWidth = 51;
            this.dgvVisitConsult.RowTemplate.Height = 24;
            this.dgvVisitConsult.Size = new System.Drawing.Size(344, 178);
            this.dgvVisitConsult.TabIndex = 53;
            this.dgvVisitConsult.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVisitConsult_CellClick);
            this.dgvVisitConsult.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvVisitConsult_DataError);
            this.dgvVisitConsult.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.dgvVisitConsult_UserDeletingRow);
            // 
            // dgVisitTxtConsultID
            // 
            this.dgVisitTxtConsultID.DataPropertyName = "ConsultID";
            this.dgVisitTxtConsultID.HeaderText = "ConsultID";
            this.dgVisitTxtConsultID.MinimumWidth = 6;
            this.dgVisitTxtConsultID.Name = "dgVisitTxtConsultID";
            this.dgVisitTxtConsultID.ReadOnly = true;
            this.dgVisitTxtConsultID.Visible = false;
            this.dgVisitTxtConsultID.Width = 125;
            // 
            // dgVisitTxtConsultType
            // 
            this.dgVisitTxtConsultType.DataPropertyName = "ConsultType";
            this.dgVisitTxtConsultType.HeaderText = "ConsultType";
            this.dgVisitTxtConsultType.MinimumWidth = 6;
            this.dgVisitTxtConsultType.Name = "dgVisitTxtConsultType";
            this.dgVisitTxtConsultType.ReadOnly = true;
            this.dgVisitTxtConsultType.Visible = false;
            this.dgVisitTxtConsultType.Width = 125;
            // 
            // dgVisitTxtCDate
            // 
            this.dgVisitTxtCDate.DataPropertyName = "CDate";
            this.dgVisitTxtCDate.HeaderText = "CDate";
            this.dgVisitTxtCDate.MinimumWidth = 6;
            this.dgVisitTxtCDate.Name = "dgVisitTxtCDate";
            this.dgVisitTxtCDate.ReadOnly = true;
            this.dgVisitTxtCDate.Visible = false;
            this.dgVisitTxtCDate.Width = 125;
            // 
            // dgVisitTxtCTime
            // 
            this.dgVisitTxtCTime.DataPropertyName = "CTime";
            this.dgVisitTxtCTime.HeaderText = "Date / Time";
            this.dgVisitTxtCTime.MinimumWidth = 6;
            this.dgVisitTxtCTime.Name = "dgVisitTxtCTime";
            this.dgVisitTxtCTime.ReadOnly = true;
            this.dgVisitTxtCTime.Width = 125;
            // 
            // dgVisitTxtConsultNo
            // 
            this.dgVisitTxtConsultNo.DataPropertyName = "ConsultNo";
            this.dgVisitTxtConsultNo.HeaderText = "ConsultNo";
            this.dgVisitTxtConsultNo.MinimumWidth = 6;
            this.dgVisitTxtConsultNo.Name = "dgVisitTxtConsultNo";
            this.dgVisitTxtConsultNo.ReadOnly = true;
            this.dgVisitTxtConsultNo.Visible = false;
            this.dgVisitTxtConsultNo.Width = 125;
            // 
            // dgVisitTxtDoctorName
            // 
            this.dgVisitTxtDoctorName.DataPropertyName = "Doctor_Name";
            this.dgVisitTxtDoctorName.HeaderText = "Doctor";
            this.dgVisitTxtDoctorName.MinimumWidth = 6;
            this.dgVisitTxtDoctorName.Name = "dgVisitTxtDoctorName";
            this.dgVisitTxtDoctorName.ReadOnly = true;
            this.dgVisitTxtDoctorName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitTxtDoctorName.Width = 150;
            // 
            // dgVisitTxtPatientTypeName
            // 
            this.dgVisitTxtPatientTypeName.DataPropertyName = "PatientTypeName";
            this.dgVisitTxtPatientTypeName.HeaderText = "Patient Type";
            this.dgVisitTxtPatientTypeName.MinimumWidth = 6;
            this.dgVisitTxtPatientTypeName.Name = "dgVisitTxtPatientTypeName";
            this.dgVisitTxtPatientTypeName.ReadOnly = true;
            this.dgVisitTxtPatientTypeName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitTxtPatientTypeName.Width = 125;
            // 
            // dgvBtnDelete
            // 
            this.dgvBtnDelete.HeaderText = "Delete";
            this.dgvBtnDelete.MinimumWidth = 6;
            this.dgvBtnDelete.Name = "dgvBtnDelete";
            this.dgvBtnDelete.ReadOnly = true;
            this.dgvBtnDelete.Visible = false;
            this.dgvBtnDelete.Width = 50;
            // 
            // lblDoc
            // 
            this.lblDoc.BackColor = System.Drawing.Color.Transparent;
            this.lblDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoc.Font = new System.Drawing.Font("Pyidaungsu", 10F);
            this.lblDoc.ForeColor = System.Drawing.Color.Green;
            this.lblDoc.Location = new System.Drawing.Point(10, 394);
            this.lblDoc.Name = "lblDoc";
            this.lblDoc.Size = new System.Drawing.Size(162, 33);
            this.lblDoc.TabIndex = 54;
            this.lblDoc.Text = "Documents :";
            // 
            // btnTrashBin
            // 
            this.btnTrashBin.BackgroundImage = global::EMR_Win.Properties.Resources.TrashBinRed;
            this.btnTrashBin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTrashBin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrashBin.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrashBin.Location = new System.Drawing.Point(318, 392);
            this.btnTrashBin.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTrashBin.Name = "btnTrashBin";
            this.btnTrashBin.Size = new System.Drawing.Size(39, 35);
            this.btnTrashBin.TabIndex = 55;
            this.btnTrashBin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTrashBin.UseVisualStyleBackColor = true;
            this.btnTrashBin.Click += new System.EventHandler(this.btnTrashBin_Click);
            // 
            // btnPatientSearch
            // 
            this.btnPatientSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlue;
            this.btnPatientSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPatientSearch.FlatAppearance.BorderSize = 0;
            this.btnPatientSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatientSearch.Location = new System.Drawing.Point(312, 20);
            this.btnPatientSearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnPatientSearch.Name = "btnPatientSearch";
            this.btnPatientSearch.Size = new System.Drawing.Size(45, 38);
            this.btnPatientSearch.TabIndex = 36;
            this.btnPatientSearch.UseVisualStyleBackColor = true;
            this.btnPatientSearch.Click += new System.EventHandler(this.btnPatientSearch_Click);
            // 
            // lbGenderAge
            // 
            this.lbGenderAge.AutoSize = true;
            this.lbGenderAge.BackColor = System.Drawing.Color.Transparent;
            this.lbGenderAge.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGenderAge.Location = new System.Drawing.Point(144, 110);
            this.lbGenderAge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbGenderAge.Name = "lbGenderAge";
            this.lbGenderAge.Size = new System.Drawing.Size(105, 30);
            this.lbGenderAge.TabIndex = 32;
            this.lbGenderAge.Text = "Gender / Age";
            // 
            // lbName
            // 
            this.lbName.AutoSize = true;
            this.lbName.BackColor = System.Drawing.Color.Transparent;
            this.lbName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbName.Location = new System.Drawing.Point(144, 67);
            this.lbName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(55, 30);
            this.lbName.TabIndex = 31;
            this.lbName.Text = "Name";
            // 
            // lbPatient
            // 
            this.lbPatient.AutoSize = true;
            this.lbPatient.BackColor = System.Drawing.Color.Transparent;
            this.lbPatient.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPatient.Location = new System.Drawing.Point(144, 25);
            this.lbPatient.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbPatient.Name = "lbPatient";
            this.lbPatient.Size = new System.Drawing.Size(69, 30);
            this.lbPatient.TabIndex = 30;
            this.lbPatient.Text = "Reg No.";
            this.lbPatient.DoubleClick += new System.EventHandler(this.lbPatient_DoubleClick);
            // 
            // txtSearchPatient
            // 
            this.txtSearchPatient.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPatient.Location = new System.Drawing.Point(216, 18);
            this.txtSearchPatient.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtSearchPatient.Name = "txtSearchPatient";
            this.txtSearchPatient.Size = new System.Drawing.Size(84, 37);
            this.txtSearchPatient.TabIndex = 29;
            // 
            // picPatientImg
            // 
            this.picPatientImg.BackgroundImage = global::EMR_Win.Properties.Resources.Patient_Female;
            this.picPatientImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picPatientImg.Location = new System.Drawing.Point(14, 17);
            this.picPatientImg.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picPatientImg.Name = "picPatientImg";
            this.picPatientImg.Size = new System.Drawing.Size(118, 115);
            this.picPatientImg.TabIndex = 28;
            this.picPatientImg.TabStop = false;
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(78, 58);
            this.txtDocID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(33, 22);
            this.txtDocID.TabIndex = 38;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(39, 58);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(33, 22);
            this.txtPatientID.TabIndex = 37;
            // 
            // txtDocTypeID
            // 
            this.txtDocTypeID.Location = new System.Drawing.Point(39, 101);
            this.txtDocTypeID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtDocTypeID.Name = "txtDocTypeID";
            this.txtDocTypeID.Size = new System.Drawing.Size(33, 22);
            this.txtDocTypeID.TabIndex = 39;
            // 
            // txtConsultID
            // 
            this.txtConsultID.Location = new System.Drawing.Point(76, 101);
            this.txtConsultID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtConsultID.Name = "txtConsultID";
            this.txtConsultID.Size = new System.Drawing.Size(33, 22);
            this.txtConsultID.TabIndex = 57;
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.btnReport);
            this.panelTop.Controls.Add(this.lbHome);
            this.panelTop.Controls.Add(this.btnHome);
            this.panelTop.Controls.Add(this.label14);
            this.panelTop.Controls.Add(this.btnExit);
            this.panelTop.Controls.Add(this.lbSetting);
            this.panelTop.Controls.Add(this.btnSetting);
            this.panelTop.Controls.Add(this.lbBooking);
            this.panelTop.Controls.Add(this.btnBooking);
            this.panelTop.Controls.Add(this.lbRegister);
            this.panelTop.Controls.Add(this.btnRegister);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.pictureBox1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1665, 77);
            this.panelTop.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1314, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 33);
            this.label1.TabIndex = 40;
            this.label1.Text = "Report";
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.Transparent;
            this.btnReport.BackgroundImage = global::EMR_Win.Properties.Resources.PrintPurple;
            this.btnReport.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReport.FlatAppearance.BorderSize = 0;
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Location = new System.Drawing.Point(1257, 18);
            this.btnReport.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(50, 49);
            this.btnReport.TabIndex = 39;
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // lbHome
            // 
            this.lbHome.AutoSize = true;
            this.lbHome.BackColor = System.Drawing.Color.Transparent;
            this.lbHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbHome.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHome.Location = new System.Drawing.Point(610, 27);
            this.lbHome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbHome.Name = "lbHome";
            this.lbHome.Size = new System.Drawing.Size(62, 33);
            this.lbHome.TabIndex = 38;
            this.lbHome.Text = "Home";
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BackgroundImage = global::EMR_Win.Properties.Resources.Village;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Location = new System.Drawing.Point(553, 15);
            this.btnHome.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(50, 49);
            this.btnHome.TabIndex = 37;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label14.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(1480, 28);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(44, 33);
            this.label14.TabIndex = 36;
            this.label14.Text = "Exit";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BackgroundImage = global::EMR_Win.Properties.Resources.Exit;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(1423, 18);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(50, 49);
            this.btnExit.TabIndex = 35;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lbSetting
            // 
            this.lbSetting.AutoSize = true;
            this.lbSetting.BackColor = System.Drawing.Color.Transparent;
            this.lbSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbSetting.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSetting.Location = new System.Drawing.Point(1141, 28);
            this.lbSetting.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbSetting.Name = "lbSetting";
            this.lbSetting.Size = new System.Drawing.Size(71, 33);
            this.lbSetting.TabIndex = 34;
            this.lbSetting.Text = "Setting";
            // 
            // btnSetting
            // 
            this.btnSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnSetting.BackgroundImage = global::EMR_Win.Properties.Resources.Setting;
            this.btnSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSetting.FlatAppearance.BorderSize = 0;
            this.btnSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetting.Location = new System.Drawing.Point(1083, 18);
            this.btnSetting.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(50, 49);
            this.btnSetting.TabIndex = 33;
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // lbBooking
            // 
            this.lbBooking.AutoSize = true;
            this.lbBooking.BackColor = System.Drawing.Color.Transparent;
            this.lbBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbBooking.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBooking.Location = new System.Drawing.Point(960, 28);
            this.lbBooking.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbBooking.Name = "lbBooking";
            this.lbBooking.Size = new System.Drawing.Size(80, 33);
            this.lbBooking.TabIndex = 32;
            this.lbBooking.Text = "Booking";
            // 
            // btnBooking
            // 
            this.btnBooking.BackColor = System.Drawing.Color.Transparent;
            this.btnBooking.BackgroundImage = global::EMR_Win.Properties.Resources.History;
            this.btnBooking.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBooking.FlatAppearance.BorderSize = 0;
            this.btnBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooking.Location = new System.Drawing.Point(904, 18);
            this.btnBooking.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnBooking.Name = "btnBooking";
            this.btnBooking.Size = new System.Drawing.Size(50, 49);
            this.btnBooking.TabIndex = 31;
            this.btnBooking.UseVisualStyleBackColor = false;
            // 
            // lbRegister
            // 
            this.lbRegister.AutoSize = true;
            this.lbRegister.BackColor = System.Drawing.Color.Transparent;
            this.lbRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbRegister.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRegister.Location = new System.Drawing.Point(781, 28);
            this.lbRegister.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbRegister.Name = "lbRegister";
            this.lbRegister.Size = new System.Drawing.Size(80, 33);
            this.lbRegister.TabIndex = 30;
            this.lbRegister.Text = "Register";
            this.lbRegister.Click += new System.EventHandler(this.lbRegister_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnRegister.BackgroundImage = global::EMR_Win.Properties.Resources.Register;
            this.btnRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Location = new System.Drawing.Point(723, 18);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(50, 49);
            this.btnRegister.TabIndex = 29;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(130, 22);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(304, 35);
            this.lblTitle.TabIndex = 28;
            this.lblTitle.Text = "Electronic Medical Record (Demo)";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.ESLogo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(39, 8);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(71, 59);
            this.pictureBox1.TabIndex = 27;
            this.pictureBox1.TabStop = false;
            // 
            // frmMedicalRecordDocument
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1665, 786);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmMedicalRecordDocument";
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMedicalRecordDocument_Load);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ctxMenuOptions.ResumeLayout(false);
            this.settingMenuStrip.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitConsult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tslb1;
        private System.Windows.Forms.ToolTip toolTip;
        private Controls.GradientPanel panelTop;
        private Controls.GradientPanel panelLeft;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lbSetting;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Label lbBooking;
        private System.Windows.Forms.Button btnBooking;
        private System.Windows.Forms.Label lbRegister;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbGenderAge;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.Label lbPatient;
        private System.Windows.Forms.TextBox txtSearchPatient;
        private System.Windows.Forms.PictureBox picPatientImg;
        private System.Windows.Forms.ToolStripStatusLabel tslbUser;
        private System.Windows.Forms.ToolStripStatusLabel tslbInfo;
        private System.Windows.Forms.Button btnPatientSearch;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.Label lbHome;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.TextBox txtDocTypeID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.ContextMenuStrip ctxMenuOptions;
        private System.Windows.Forms.ToolStripMenuItem toolStripLogout;
        private System.Windows.Forms.ToolStripMenuItem toolStripExit;
        private System.Windows.Forms.Label lblVistConsult;
        private System.Windows.Forms.Button btnVisitSearch;
        private System.Windows.Forms.TreeView trvDoc;
        private System.Windows.Forms.DataGridView dgvVisitConsult;
        private System.Windows.Forms.Label lblDoc;
        private System.Windows.Forms.Button btnTrashBin;
        private System.Windows.Forms.TextBox txtConsultID;
        private System.Windows.Forms.ContextMenuStrip settingMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSystem;
        private System.Windows.Forms.ToolStripMenuItem tspMenuUser;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem tspMenuBranch;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDepartment;
        private System.Windows.Forms.ToolStripMenuItem tspMenuPerson;
        private System.Windows.Forms.ToolStripMenuItem tspMenuMedicine;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDocCategory;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDisease;
        private System.Windows.Forms.ToolStripMenuItem tspMenuAllergy;
        private System.Windows.Forms.ToolStripMenuItem tspMenuInfection;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem tspMenuLabTestCode;
        private System.Windows.Forms.ToolStripMenuItem tspMenuLabTestResultCode;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tspMenuProcedure;
        private System.Windows.Forms.ToolStripMenuItem tspMenuPLabel;
        private System.Windows.Forms.ToolStripMenuItem tspMenuOType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuTProcedure;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSuggest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tspMenuVillage;
        private System.Windows.Forms.ToolStripMenuItem tspMenuTownship;
        private System.Windows.Forms.ToolStripMenuItem tspMenuCity;
        private System.Windows.Forms.ToolStripMenuItem tspMenuState;
        private System.Windows.Forms.ToolStripMenuItem tspMenuNation;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtCDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtCTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtDoctorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtPatientTypeName;
        private System.Windows.Forms.DataGridViewButtonColumn dgvBtnDelete;
    }
}



