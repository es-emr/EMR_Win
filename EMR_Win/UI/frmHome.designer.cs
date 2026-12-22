using EMR_Win.Controls;

namespace EMR_Win.UI
{
    partial class frmHome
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ctxMenuOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripExit = new System.Windows.Forms.ToolStripMenuItem();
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
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.txtFilICDCode = new System.Windows.Forms.TextBox();
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.dgvAppointment = new System.Windows.Forms.DataGridView();
            this.colAppID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppPatientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiagName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProcName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppContactEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppDoctorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPatient = new System.Windows.Forms.DataGridView();
            this.colPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDocument = new System.Windows.Forms.DataGridView();
            this.dgvTxtConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDocID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDDocTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUAdmissionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtFather = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtNRC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtConsultant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtProcedure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvChkRecovered = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvChkImproved = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvChkNotImproved = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvChkExpired = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvTxtPCodeText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtC1Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtC2Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCOD1aCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCOD1bCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCOD1cCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCOD1dCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCOD2Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtPhotoCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelFilter = new EMR_Win.Controls.GradientPanel();
            this.gboxByType = new System.Windows.Forms.GroupBox();
            this.rdoByAppointment = new System.Windows.Forms.RadioButton();
            this.rdoByRegister = new System.Windows.Forms.RadioButton();
            this.lblAdmNo = new System.Windows.Forms.Label();
            this.txtFilAdmissionNo = new System.Windows.Forms.TextBox();
            this.lblTownship = new System.Windows.Forms.Label();
            this.cboFilTownship = new System.Windows.Forms.ComboBox();
            this.lblState = new System.Windows.Forms.Label();
            this.cboFilStateDivision = new System.Windows.Forms.ComboBox();
            this.lblNRC = new System.Windows.Forms.Label();
            this.txtFilNRC = new System.Windows.Forms.TextBox();
            this.lblFather = new System.Windows.Forms.Label();
            this.txtFilFatherName = new System.Windows.Forms.TextBox();
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.rdoAll = new System.Windows.Forms.RadioButton();
            this.rdoDisNotImproved = new System.Windows.Forms.RadioButton();
            this.rdoDisImproved = new System.Windows.Forms.RadioButton();
            this.rdoExpire = new System.Windows.Forms.RadioButton();
            this.rdoDisRecovered = new System.Windows.Forms.RadioButton();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtFilPatientName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtFilPhone = new System.Windows.Forms.TextBox();
            this.lblAgeRange = new System.Windows.Forms.Label();
            this.cboFilAge = new System.Windows.Forms.ComboBox();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.txtFilRegNo = new System.Windows.Forms.TextBox();
            this.lblICDCode = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cboFilDoctor = new System.Windows.Forms.ComboBox();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.btnReport = new System.Windows.Forms.Button();
            this.lbHome = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.lbSetting = new System.Windows.Forms.Label();
            this.btnSetting = new System.Windows.Forms.Button();
            this.lbRegister = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDocNo = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.txtFilDocNo = new System.Windows.Forms.TextBox();
            this.txtFilDiagnosis = new System.Windows.Forms.TextBox();
            this.lbDiagnosis = new System.Windows.Forms.Label();
            this.rdoByDocument = new System.Windows.Forms.RadioButton();
            this.ctxMenuOptions.SuspendLayout();
            this.settingMenuStrip.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocument)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.gboxByType.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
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
            // txtFilICDCode
            // 
            this.txtFilICDCode.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilICDCode.Location = new System.Drawing.Point(218, 100);
            this.txtFilICDCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilICDCode.Name = "txtFilICDCode";
            this.txtFilICDCode.Size = new System.Drawing.Size(108, 31);
            this.txtFilICDCode.TabIndex = 28;
            this.toolTip1.SetToolTip(this.txtFilICDCode, "Dbl Click To Show Code Filter");
            this.txtFilICDCode.Visible = false;
            this.txtFilICDCode.DoubleClick += new System.EventHandler(this.txtFilICDCode_DoubleClick);
            // 
            // panelBody
            // 
            this.panelBody.Angle = 90F;
            this.panelBody.Color1 = System.Drawing.Color.White;
            this.panelBody.Color2 = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.dgvAppointment);
            this.panelBody.Controls.Add(this.dgvPatient);
            this.panelBody.Controls.Add(this.dgvDocument);
            this.panelBody.Controls.Add(this.panelFilter);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 63);
            this.panelBody.Margin = new System.Windows.Forms.Padding(2);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1177, 576);
            this.panelBody.TabIndex = 1;
            // 
            // dgvAppointment
            // 
            this.dgvAppointment.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAppointment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAppointment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAppointment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAppID,
            this.colAppPatientID,
            this.colAppDate,
            this.colAppTime,
            this.colAppRegNo,
            this.colAppPatientName,
            this.colAppAge,
            this.colDiagName,
            this.colProcName,
            this.colAppContactNo,
            this.colAppContactEmail,
            this.colAppDoctorName});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAppointment.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAppointment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointment.Location = new System.Drawing.Point(0, 145);
            this.dgvAppointment.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAppointment.Name = "dgvAppointment";
            this.dgvAppointment.ReadOnly = true;
            this.dgvAppointment.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAppointment.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvAppointment.RowTemplate.Height = 24;
            this.dgvAppointment.Size = new System.Drawing.Size(1177, 431);
            this.dgvAppointment.TabIndex = 4;
            this.dgvAppointment.Visible = false;
            this.dgvAppointment.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointment_CellDoubleClick);
            // 
            // colAppID
            // 
            this.colAppID.DataPropertyName = "AppID";
            this.colAppID.HeaderText = "AppID";
            this.colAppID.Name = "colAppID";
            this.colAppID.ReadOnly = true;
            this.colAppID.Visible = false;
            // 
            // colAppPatientID
            // 
            this.colAppPatientID.DataPropertyName = "PatientID";
            this.colAppPatientID.HeaderText = "Patient ID";
            this.colAppPatientID.MinimumWidth = 6;
            this.colAppPatientID.Name = "colAppPatientID";
            this.colAppPatientID.ReadOnly = true;
            this.colAppPatientID.Visible = false;
            this.colAppPatientID.Width = 125;
            // 
            // colAppDate
            // 
            this.colAppDate.DataPropertyName = "AppDate";
            this.colAppDate.HeaderText = "Date";
            this.colAppDate.MinimumWidth = 6;
            this.colAppDate.Name = "colAppDate";
            this.colAppDate.ReadOnly = true;
            this.colAppDate.Width = 125;
            // 
            // colAppTime
            // 
            this.colAppTime.DataPropertyName = "AppTime";
            this.colAppTime.HeaderText = "Time";
            this.colAppTime.MinimumWidth = 6;
            this.colAppTime.Name = "colAppTime";
            this.colAppTime.ReadOnly = true;
            this.colAppTime.Width = 80;
            // 
            // colAppRegNo
            // 
            this.colAppRegNo.DataPropertyName = "RegNo";
            this.colAppRegNo.HeaderText = "Reg No.";
            this.colAppRegNo.MinimumWidth = 6;
            this.colAppRegNo.Name = "colAppRegNo";
            this.colAppRegNo.ReadOnly = true;
            this.colAppRegNo.Width = 125;
            // 
            // colAppPatientName
            // 
            this.colAppPatientName.DataPropertyName = "PatientName";
            this.colAppPatientName.HeaderText = "Patient Name";
            this.colAppPatientName.MinimumWidth = 6;
            this.colAppPatientName.Name = "colAppPatientName";
            this.colAppPatientName.ReadOnly = true;
            this.colAppPatientName.Width = 150;
            // 
            // colAppAge
            // 
            this.colAppAge.DataPropertyName = "Age";
            this.colAppAge.HeaderText = "Age";
            this.colAppAge.Name = "colAppAge";
            this.colAppAge.ReadOnly = true;
            // 
            // colDiagName
            // 
            this.colDiagName.DataPropertyName = "DiagName";
            this.colDiagName.HeaderText = "Diag Name";
            this.colDiagName.MinimumWidth = 6;
            this.colDiagName.Name = "colDiagName";
            this.colDiagName.ReadOnly = true;
            this.colDiagName.Width = 150;
            // 
            // colProcName
            // 
            this.colProcName.DataPropertyName = "ProcName";
            this.colProcName.HeaderText = "Proc Name";
            this.colProcName.MinimumWidth = 6;
            this.colProcName.Name = "colProcName";
            this.colProcName.ReadOnly = true;
            this.colProcName.Width = 150;
            // 
            // colAppContactNo
            // 
            this.colAppContactNo.DataPropertyName = "ContactNo";
            this.colAppContactNo.HeaderText = "Phone";
            this.colAppContactNo.MinimumWidth = 6;
            this.colAppContactNo.Name = "colAppContactNo";
            this.colAppContactNo.ReadOnly = true;
            this.colAppContactNo.Width = 125;
            // 
            // colAppContactEmail
            // 
            this.colAppContactEmail.DataPropertyName = "ContactEmail";
            this.colAppContactEmail.HeaderText = "Email";
            this.colAppContactEmail.MinimumWidth = 6;
            this.colAppContactEmail.Name = "colAppContactEmail";
            this.colAppContactEmail.ReadOnly = true;
            this.colAppContactEmail.Visible = false;
            this.colAppContactEmail.Width = 125;
            // 
            // colAppDoctorName
            // 
            this.colAppDoctorName.DataPropertyName = "DoctorName";
            this.colAppDoctorName.HeaderText = "Doctor";
            this.colAppDoctorName.MinimumWidth = 6;
            this.colAppDoctorName.Name = "colAppDoctorName";
            this.colAppDoctorName.ReadOnly = true;
            this.colAppDoctorName.Width = 150;
            // 
            // dgvPatient
            // 
            this.dgvPatient.AllowUserToAddRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPatient.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPatient.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvPatient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPatientID,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn15});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPatient.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgvPatient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatient.Location = new System.Drawing.Point(0, 145);
            this.dgvPatient.Margin = new System.Windows.Forms.Padding(2);
            this.dgvPatient.Name = "dgvPatient";
            this.dgvPatient.ReadOnly = true;
            this.dgvPatient.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPatient.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvPatient.RowTemplate.Height = 24;
            this.dgvPatient.Size = new System.Drawing.Size(1177, 431);
            this.dgvPatient.TabIndex = 3;
            this.dgvPatient.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatient_CellDoubleClick);
            // 
            // colPatientID
            // 
            this.colPatientID.DataPropertyName = "PatientID";
            this.colPatientID.HeaderText = "Patient ID";
            this.colPatientID.MinimumWidth = 6;
            this.colPatientID.Name = "colPatientID";
            this.colPatientID.ReadOnly = true;
            this.colPatientID.Visible = false;
            this.colPatientID.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "RegDate";
            this.dataGridViewTextBoxColumn5.HeaderText = "Date";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "RegNo";
            this.dataGridViewTextBoxColumn7.HeaderText = "Reg No.";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "U_ADMISSION_ID";
            this.dataGridViewTextBoxColumn8.HeaderText = "Admission No.";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 125;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "PatientName";
            this.dataGridViewTextBoxColumn9.HeaderText = "Patient Name";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 150;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Age";
            this.dataGridViewTextBoxColumn10.HeaderText = "Age";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.Width = 80;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "FatherName";
            this.dataGridViewTextBoxColumn11.HeaderText = "Father Name";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Width = 150;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.DataPropertyName = "NRC";
            this.dataGridViewTextBoxColumn12.HeaderText = "NRC";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            this.dataGridViewTextBoxColumn12.Width = 150;
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.DataPropertyName = "Phone";
            this.dataGridViewTextBoxColumn13.HeaderText = "Phone";
            this.dataGridViewTextBoxColumn13.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.ReadOnly = true;
            this.dataGridViewTextBoxColumn13.Width = 125;
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.DataPropertyName = "Email";
            this.dataGridViewTextBoxColumn14.HeaderText = "Email";
            this.dataGridViewTextBoxColumn14.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.ReadOnly = true;
            this.dataGridViewTextBoxColumn14.Visible = false;
            this.dataGridViewTextBoxColumn14.Width = 125;
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.DataPropertyName = "Doctor_Name";
            this.dataGridViewTextBoxColumn15.HeaderText = "Doctor";
            this.dataGridViewTextBoxColumn15.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.ReadOnly = true;
            this.dataGridViewTextBoxColumn15.Width = 150;
            // 
            // dgvDocument
            // 
            this.dgvDocument.AllowUserToAddRows = false;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDocument.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvDocument.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocument.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtConsultID,
            this.dgvDTxtDocID,
            this.dgvDDocTypeID,
            this.dgvDTxtPatientID,
            this.dgvDTxtDate,
            this.dgvDTxtDocNo,
            this.dgvDTxtRegNo,
            this.dgvTxtUAdmissionID,
            this.dgvDTxtName,
            this.dgvTxtAge,
            this.dgvTxtFather,
            this.dgvTxtNRC,
            this.dgvTxtPhone,
            this.dgvTxtEmail,
            this.dgvDTxtConsultant,
            this.dgvDTxtProcedure,
            this.dgvChkRecovered,
            this.dgvChkImproved,
            this.dgvChkNotImproved,
            this.dgvChkExpired,
            this.dgvTxtPCodeText,
            this.dgvTxtC1Code,
            this.dgvTxtC2Code,
            this.dgvTxtCOD1aCode,
            this.dgvTxtCOD1bCode,
            this.dgvTxtCOD1cCode,
            this.dgvTxtCOD1dCode,
            this.dgvTxtCOD2Code,
            this.dgvDTxtPhotoCount,
            this.dgvDTxtDiagnosis});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDocument.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgvDocument.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDocument.Location = new System.Drawing.Point(0, 145);
            this.dgvDocument.Margin = new System.Windows.Forms.Padding(2);
            this.dgvDocument.Name = "dgvDocument";
            this.dgvDocument.ReadOnly = true;
            this.dgvDocument.RowHeadersWidth = 51;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvDocument.RowTemplate.Height = 24;
            this.dgvDocument.Size = new System.Drawing.Size(1177, 431);
            this.dgvDocument.TabIndex = 1;
            this.dgvDocument.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDocument_CellDoubleClick);
            // 
            // dgvTxtConsultID
            // 
            this.dgvTxtConsultID.DataPropertyName = "ConsultID";
            this.dgvTxtConsultID.HeaderText = "ConsultID";
            this.dgvTxtConsultID.MinimumWidth = 6;
            this.dgvTxtConsultID.Name = "dgvTxtConsultID";
            this.dgvTxtConsultID.ReadOnly = true;
            this.dgvTxtConsultID.Visible = false;
            this.dgvTxtConsultID.Width = 125;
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
            // dgvTxtUAdmissionID
            // 
            this.dgvTxtUAdmissionID.DataPropertyName = "U_ADMISSION_ID";
            this.dgvTxtUAdmissionID.HeaderText = "Admission No.";
            this.dgvTxtUAdmissionID.MinimumWidth = 6;
            this.dgvTxtUAdmissionID.Name = "dgvTxtUAdmissionID";
            this.dgvTxtUAdmissionID.ReadOnly = true;
            this.dgvTxtUAdmissionID.Width = 125;
            // 
            // dgvDTxtName
            // 
            this.dgvDTxtName.DataPropertyName = "PatientName";
            this.dgvDTxtName.HeaderText = "Patient Name";
            this.dgvDTxtName.MinimumWidth = 6;
            this.dgvDTxtName.Name = "dgvDTxtName";
            this.dgvDTxtName.ReadOnly = true;
            this.dgvDTxtName.Width = 150;
            // 
            // dgvTxtAge
            // 
            this.dgvTxtAge.DataPropertyName = "Age";
            this.dgvTxtAge.HeaderText = "Age";
            this.dgvTxtAge.MinimumWidth = 6;
            this.dgvTxtAge.Name = "dgvTxtAge";
            this.dgvTxtAge.ReadOnly = true;
            this.dgvTxtAge.Width = 80;
            // 
            // dgvTxtFather
            // 
            this.dgvTxtFather.DataPropertyName = "FatherName";
            this.dgvTxtFather.HeaderText = "Father Name";
            this.dgvTxtFather.MinimumWidth = 6;
            this.dgvTxtFather.Name = "dgvTxtFather";
            this.dgvTxtFather.ReadOnly = true;
            this.dgvTxtFather.Width = 150;
            // 
            // dgvTxtNRC
            // 
            this.dgvTxtNRC.DataPropertyName = "NRC";
            this.dgvTxtNRC.HeaderText = "NRC";
            this.dgvTxtNRC.MinimumWidth = 6;
            this.dgvTxtNRC.Name = "dgvTxtNRC";
            this.dgvTxtNRC.ReadOnly = true;
            this.dgvTxtNRC.Width = 150;
            // 
            // dgvTxtPhone
            // 
            this.dgvTxtPhone.DataPropertyName = "Phone";
            this.dgvTxtPhone.HeaderText = "Phone";
            this.dgvTxtPhone.MinimumWidth = 6;
            this.dgvTxtPhone.Name = "dgvTxtPhone";
            this.dgvTxtPhone.ReadOnly = true;
            this.dgvTxtPhone.Width = 125;
            // 
            // dgvTxtEmail
            // 
            this.dgvTxtEmail.DataPropertyName = "Email";
            this.dgvTxtEmail.HeaderText = "Email";
            this.dgvTxtEmail.MinimumWidth = 6;
            this.dgvTxtEmail.Name = "dgvTxtEmail";
            this.dgvTxtEmail.ReadOnly = true;
            this.dgvTxtEmail.Visible = false;
            this.dgvTxtEmail.Width = 125;
            // 
            // dgvDTxtConsultant
            // 
            this.dgvDTxtConsultant.DataPropertyName = "Consultant";
            this.dgvDTxtConsultant.HeaderText = "Consultant";
            this.dgvDTxtConsultant.MinimumWidth = 6;
            this.dgvDTxtConsultant.Name = "dgvDTxtConsultant";
            this.dgvDTxtConsultant.ReadOnly = true;
            this.dgvDTxtConsultant.Width = 150;
            // 
            // dgvDTxtProcedure
            // 
            this.dgvDTxtProcedure.DataPropertyName = "Procedure_Name";
            this.dgvDTxtProcedure.HeaderText = "Document Type";
            this.dgvDTxtProcedure.MinimumWidth = 6;
            this.dgvDTxtProcedure.Name = "dgvDTxtProcedure";
            this.dgvDTxtProcedure.ReadOnly = true;
            this.dgvDTxtProcedure.Visible = false;
            this.dgvDTxtProcedure.Width = 125;
            // 
            // dgvChkRecovered
            // 
            this.dgvChkRecovered.DataPropertyName = "DCRecovered";
            this.dgvChkRecovered.HeaderText = "Recovered";
            this.dgvChkRecovered.MinimumWidth = 6;
            this.dgvChkRecovered.Name = "dgvChkRecovered";
            this.dgvChkRecovered.ReadOnly = true;
            this.dgvChkRecovered.Width = 80;
            // 
            // dgvChkImproved
            // 
            this.dgvChkImproved.DataPropertyName = "DCImproved";
            this.dgvChkImproved.HeaderText = "Improved";
            this.dgvChkImproved.MinimumWidth = 6;
            this.dgvChkImproved.Name = "dgvChkImproved";
            this.dgvChkImproved.ReadOnly = true;
            this.dgvChkImproved.Width = 80;
            // 
            // dgvChkNotImproved
            // 
            this.dgvChkNotImproved.DataPropertyName = "DCNotImproved";
            this.dgvChkNotImproved.HeaderText = "Not Improved";
            this.dgvChkNotImproved.MinimumWidth = 6;
            this.dgvChkNotImproved.Name = "dgvChkNotImproved";
            this.dgvChkNotImproved.ReadOnly = true;
            this.dgvChkNotImproved.Width = 80;
            // 
            // dgvChkExpired
            // 
            this.dgvChkExpired.DataPropertyName = "DCDied";
            this.dgvChkExpired.HeaderText = "Expired";
            this.dgvChkExpired.MinimumWidth = 6;
            this.dgvChkExpired.Name = "dgvChkExpired";
            this.dgvChkExpired.ReadOnly = true;
            this.dgvChkExpired.Width = 80;
            // 
            // dgvTxtPCodeText
            // 
            this.dgvTxtPCodeText.DataPropertyName = "PCodeText";
            this.dgvTxtPCodeText.HeaderText = "Principal Diagnosis";
            this.dgvTxtPCodeText.MinimumWidth = 6;
            this.dgvTxtPCodeText.Name = "dgvTxtPCodeText";
            this.dgvTxtPCodeText.ReadOnly = true;
            this.dgvTxtPCodeText.Width = 125;
            // 
            // dgvTxtC1Code
            // 
            this.dgvTxtC1Code.DataPropertyName = "C1CodeText";
            this.dgvTxtC1Code.HeaderText = "Co-morbidity 1";
            this.dgvTxtC1Code.MinimumWidth = 6;
            this.dgvTxtC1Code.Name = "dgvTxtC1Code";
            this.dgvTxtC1Code.ReadOnly = true;
            this.dgvTxtC1Code.Width = 125;
            // 
            // dgvTxtC2Code
            // 
            this.dgvTxtC2Code.DataPropertyName = "C2CodeText";
            this.dgvTxtC2Code.HeaderText = "Co-morbidity 2";
            this.dgvTxtC2Code.MinimumWidth = 6;
            this.dgvTxtC2Code.Name = "dgvTxtC2Code";
            this.dgvTxtC2Code.ReadOnly = true;
            this.dgvTxtC2Code.Width = 125;
            // 
            // dgvTxtCOD1aCode
            // 
            this.dgvTxtCOD1aCode.DataPropertyName = "COD1aCodeText";
            this.dgvTxtCOD1aCode.HeaderText = "COD I(a)";
            this.dgvTxtCOD1aCode.MinimumWidth = 6;
            this.dgvTxtCOD1aCode.Name = "dgvTxtCOD1aCode";
            this.dgvTxtCOD1aCode.ReadOnly = true;
            this.dgvTxtCOD1aCode.Width = 125;
            // 
            // dgvTxtCOD1bCode
            // 
            this.dgvTxtCOD1bCode.DataPropertyName = "COD1bCodeText";
            this.dgvTxtCOD1bCode.HeaderText = "COD I(b)";
            this.dgvTxtCOD1bCode.MinimumWidth = 6;
            this.dgvTxtCOD1bCode.Name = "dgvTxtCOD1bCode";
            this.dgvTxtCOD1bCode.ReadOnly = true;
            this.dgvTxtCOD1bCode.Width = 125;
            // 
            // dgvTxtCOD1cCode
            // 
            this.dgvTxtCOD1cCode.DataPropertyName = "COD1cCodeText";
            this.dgvTxtCOD1cCode.HeaderText = "COD I(c)";
            this.dgvTxtCOD1cCode.MinimumWidth = 6;
            this.dgvTxtCOD1cCode.Name = "dgvTxtCOD1cCode";
            this.dgvTxtCOD1cCode.ReadOnly = true;
            this.dgvTxtCOD1cCode.Width = 125;
            // 
            // dgvTxtCOD1dCode
            // 
            this.dgvTxtCOD1dCode.DataPropertyName = "COD1dCodeText";
            this.dgvTxtCOD1dCode.HeaderText = "COD I(d)";
            this.dgvTxtCOD1dCode.MinimumWidth = 6;
            this.dgvTxtCOD1dCode.Name = "dgvTxtCOD1dCode";
            this.dgvTxtCOD1dCode.ReadOnly = true;
            this.dgvTxtCOD1dCode.Width = 125;
            // 
            // dgvTxtCOD2Code
            // 
            this.dgvTxtCOD2Code.DataPropertyName = "COD2CodeText";
            this.dgvTxtCOD2Code.HeaderText = "COD II";
            this.dgvTxtCOD2Code.MinimumWidth = 6;
            this.dgvTxtCOD2Code.Name = "dgvTxtCOD2Code";
            this.dgvTxtCOD2Code.ReadOnly = true;
            this.dgvTxtCOD2Code.Width = 125;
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
            this.dgvDTxtDiagnosis.Visible = false;
            this.dgvDTxtDiagnosis.Width = 550;
            // 
            // panelFilter
            // 
            this.panelFilter.Angle = 90F;
            this.panelFilter.Color1 = System.Drawing.Color.White;
            this.panelFilter.Color2 = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.gboxByType);
            this.panelFilter.Controls.Add(this.lblAdmNo);
            this.panelFilter.Controls.Add(this.txtFilAdmissionNo);
            this.panelFilter.Controls.Add(this.lblTownship);
            this.panelFilter.Controls.Add(this.cboFilTownship);
            this.panelFilter.Controls.Add(this.lblState);
            this.panelFilter.Controls.Add(this.cboFilStateDivision);
            this.panelFilter.Controls.Add(this.lblNRC);
            this.panelFilter.Controls.Add(this.txtFilNRC);
            this.panelFilter.Controls.Add(this.lblFather);
            this.panelFilter.Controls.Add(this.txtFilFatherName);
            this.panelFilter.Controls.Add(this.txtFilICDCode);
            this.panelFilter.Controls.Add(this.groupBoxStatus);
            this.panelFilter.Controls.Add(this.chkAll);
            this.panelFilter.Controls.Add(this.btnNew);
            this.panelFilter.Controls.Add(this.btnPrint);
            this.panelFilter.Controls.Add(this.btnClear);
            this.panelFilter.Controls.Add(this.txtFilPatientName);
            this.panelFilter.Controls.Add(this.lblName);
            this.panelFilter.Controls.Add(this.btnSearch);
            this.panelFilter.Controls.Add(this.lblPhone);
            this.panelFilter.Controls.Add(this.txtFilPhone);
            this.panelFilter.Controls.Add(this.lblAgeRange);
            this.panelFilter.Controls.Add(this.cboFilAge);
            this.panelFilter.Controls.Add(this.lblRegNo);
            this.panelFilter.Controls.Add(this.txtFilRegNo);
            this.panelFilter.Controls.Add(this.lblICDCode);
            this.panelFilter.Controls.Add(this.lblDoctor);
            this.panelFilter.Controls.Add(this.lblTo);
            this.panelFilter.Controls.Add(this.lblFrom);
            this.panelFilter.Controls.Add(this.cboFilDoctor);
            this.panelFilter.Controls.Add(this.dtpEndDate);
            this.panelFilter.Controls.Add(this.dtpStartDate);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Margin = new System.Windows.Forms.Padding(2);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1177, 145);
            this.panelFilter.TabIndex = 0;
            // 
            // gboxByType
            // 
            this.gboxByType.BackColor = System.Drawing.Color.Transparent;
            this.gboxByType.Controls.Add(this.rdoByDocument);
            this.gboxByType.Controls.Add(this.rdoByAppointment);
            this.gboxByType.Controls.Add(this.rdoByRegister);
            this.gboxByType.Location = new System.Drawing.Point(880, 11);
            this.gboxByType.Margin = new System.Windows.Forms.Padding(2);
            this.gboxByType.Name = "gboxByType";
            this.gboxByType.Padding = new System.Windows.Forms.Padding(2);
            this.gboxByType.Size = new System.Drawing.Size(294, 82);
            this.gboxByType.TabIndex = 39;
            this.gboxByType.TabStop = false;
            this.gboxByType.Visible = false;
            this.gboxByType.Validated += new System.EventHandler(this.gboxByType_Validated);
            // 
            // rdoByAppointment
            // 
            this.rdoByAppointment.AutoSize = true;
            this.rdoByAppointment.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByAppointment.Location = new System.Drawing.Point(53, 47);
            this.rdoByAppointment.Margin = new System.Windows.Forms.Padding(2);
            this.rdoByAppointment.Name = "rdoByAppointment";
            this.rdoByAppointment.Size = new System.Drawing.Size(131, 30);
            this.rdoByAppointment.TabIndex = 1;
            this.rdoByAppointment.Text = "By Appointment";
            this.rdoByAppointment.UseVisualStyleBackColor = true;
            this.rdoByAppointment.CheckedChanged += new System.EventHandler(this.gboxByType_Validated);
            // 
            // rdoByRegister
            // 
            this.rdoByRegister.AutoSize = true;
            this.rdoByRegister.Checked = true;
            this.rdoByRegister.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByRegister.Location = new System.Drawing.Point(53, 13);
            this.rdoByRegister.Margin = new System.Windows.Forms.Padding(2);
            this.rdoByRegister.Name = "rdoByRegister";
            this.rdoByRegister.Size = new System.Drawing.Size(151, 30);
            this.rdoByRegister.TabIndex = 0;
            this.rdoByRegister.TabStop = true;
            this.rdoByRegister.Text = "By Patient Register";
            this.rdoByRegister.UseVisualStyleBackColor = true;
            this.rdoByRegister.CheckedChanged += new System.EventHandler(this.gboxByType_Validated);
            // 
            // lblAdmNo
            // 
            this.lblAdmNo.AutoSize = true;
            this.lblAdmNo.BackColor = System.Drawing.Color.Transparent;
            this.lblAdmNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAdmNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmNo.Location = new System.Drawing.Point(493, 15);
            this.lblAdmNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAdmNo.Name = "lblAdmNo";
            this.lblAdmNo.Size = new System.Drawing.Size(62, 24);
            this.lblAdmNo.TabIndex = 38;
            this.lblAdmNo.Text = "Adm No.";
            // 
            // txtFilAdmissionNo
            // 
            this.txtFilAdmissionNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilAdmissionNo.Location = new System.Drawing.Point(496, 40);
            this.txtFilAdmissionNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilAdmissionNo.Name = "txtFilAdmissionNo";
            this.txtFilAdmissionNo.Size = new System.Drawing.Size(72, 31);
            this.txtFilAdmissionNo.TabIndex = 37;
            // 
            // lblTownship
            // 
            this.lblTownship.AutoSize = true;
            this.lblTownship.BackColor = System.Drawing.Color.Transparent;
            this.lblTownship.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTownship.Location = new System.Drawing.Point(750, 76);
            this.lblTownship.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTownship.Name = "lblTownship";
            this.lblTownship.Size = new System.Drawing.Size(69, 24);
            this.lblTownship.TabIndex = 36;
            this.lblTownship.Text = "Township";
            this.lblTownship.DoubleClick += new System.EventHandler(this.lbTownship_DoubleClick);
            // 
            // cboFilTownship
            // 
            this.cboFilTownship.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilTownship.FormattingEnabled = true;
            this.cboFilTownship.Location = new System.Drawing.Point(753, 101);
            this.cboFilTownship.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilTownship.Name = "cboFilTownship";
            this.cboFilTownship.Size = new System.Drawing.Size(120, 32);
            this.cboFilTownship.TabIndex = 35;
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.BackColor = System.Drawing.Color.Transparent;
            this.lblState.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblState.Location = new System.Drawing.Point(657, 76);
            this.lblState.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(93, 24);
            this.lblState.TabIndex = 34;
            this.lblState.Text = "State/Division";
            this.lblState.DoubleClick += new System.EventHandler(this.lbState_DoubleClick);
            // 
            // cboFilStateDivision
            // 
            this.cboFilStateDivision.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilStateDivision.FormattingEnabled = true;
            this.cboFilStateDivision.Location = new System.Drawing.Point(660, 101);
            this.cboFilStateDivision.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilStateDivision.Name = "cboFilStateDivision";
            this.cboFilStateDivision.Size = new System.Drawing.Size(88, 32);
            this.cboFilStateDivision.TabIndex = 33;
            this.cboFilStateDivision.SelectedValueChanged += new System.EventHandler(this.cboFilStateDivision_SelectedValueChanged);
            // 
            // lblNRC
            // 
            this.lblNRC.AutoSize = true;
            this.lblNRC.BackColor = System.Drawing.Color.Transparent;
            this.lblNRC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblNRC.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNRC.Location = new System.Drawing.Point(576, 15);
            this.lblNRC.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNRC.Name = "lblNRC";
            this.lblNRC.Size = new System.Drawing.Size(35, 24);
            this.lblNRC.TabIndex = 32;
            this.lblNRC.Text = "NRC";
            this.lblNRC.DoubleClick += new System.EventHandler(this.lbNRC_DoubleClick);
            // 
            // txtFilNRC
            // 
            this.txtFilNRC.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilNRC.Location = new System.Drawing.Point(580, 40);
            this.txtFilNRC.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilNRC.Name = "txtFilNRC";
            this.txtFilNRC.Size = new System.Drawing.Size(71, 31);
            this.txtFilNRC.TabIndex = 31;
            // 
            // lblFather
            // 
            this.lblFather.AutoSize = true;
            this.lblFather.BackColor = System.Drawing.Color.Transparent;
            this.lblFather.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblFather.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFather.Location = new System.Drawing.Point(492, 76);
            this.lblFather.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFather.Name = "lblFather";
            this.lblFather.Size = new System.Drawing.Size(88, 24);
            this.lblFather.TabIndex = 30;
            this.lblFather.Text = "Father Name";
            this.lblFather.DoubleClick += new System.EventHandler(this.lbFather_DoubleClick);
            // 
            // txtFilFatherName
            // 
            this.txtFilFatherName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilFatherName.Location = new System.Drawing.Point(496, 101);
            this.txtFilFatherName.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilFatherName.Name = "txtFilFatherName";
            this.txtFilFatherName.Size = new System.Drawing.Size(156, 31);
            this.txtFilFatherName.TabIndex = 29;
            // 
            // groupBoxStatus
            // 
            this.groupBoxStatus.BackColor = System.Drawing.Color.Transparent;
            this.groupBoxStatus.Controls.Add(this.rdoAll);
            this.groupBoxStatus.Controls.Add(this.rdoDisNotImproved);
            this.groupBoxStatus.Controls.Add(this.rdoDisImproved);
            this.groupBoxStatus.Controls.Add(this.rdoExpire);
            this.groupBoxStatus.Controls.Add(this.rdoDisRecovered);
            this.groupBoxStatus.Location = new System.Drawing.Point(880, 12);
            this.groupBoxStatus.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxStatus.Size = new System.Drawing.Size(294, 82);
            this.groupBoxStatus.TabIndex = 27;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Visible = false;
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Checked = true;
            this.rdoAll.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoAll.Location = new System.Drawing.Point(196, 34);
            this.rdoAll.Margin = new System.Windows.Forms.Padding(2);
            this.rdoAll.Name = "rdoAll";
            this.rdoAll.Size = new System.Drawing.Size(44, 28);
            this.rdoAll.TabIndex = 2;
            this.rdoAll.TabStop = true;
            this.rdoAll.Text = "All";
            this.rdoAll.UseVisualStyleBackColor = true;
            // 
            // rdoDisNotImproved
            // 
            this.rdoDisNotImproved.AutoSize = true;
            this.rdoDisNotImproved.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDisNotImproved.Location = new System.Drawing.Point(39, 58);
            this.rdoDisNotImproved.Margin = new System.Windows.Forms.Padding(2);
            this.rdoDisNotImproved.Name = "rdoDisNotImproved";
            this.rdoDisNotImproved.Size = new System.Drawing.Size(185, 28);
            this.rdoDisNotImproved.TabIndex = 4;
            this.rdoDisNotImproved.TabStop = true;
            this.rdoDisNotImproved.Text = "Discharge - Not Improved";
            this.rdoDisNotImproved.UseVisualStyleBackColor = true;
            // 
            // rdoDisImproved
            // 
            this.rdoDisImproved.AutoSize = true;
            this.rdoDisImproved.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDisImproved.Location = new System.Drawing.Point(39, 34);
            this.rdoDisImproved.Margin = new System.Windows.Forms.Padding(2);
            this.rdoDisImproved.Name = "rdoDisImproved";
            this.rdoDisImproved.Size = new System.Drawing.Size(159, 28);
            this.rdoDisImproved.TabIndex = 3;
            this.rdoDisImproved.TabStop = true;
            this.rdoDisImproved.Text = "Discharge - Improved";
            this.rdoDisImproved.UseVisualStyleBackColor = true;
            // 
            // rdoExpire
            // 
            this.rdoExpire.AutoSize = true;
            this.rdoExpire.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoExpire.Location = new System.Drawing.Point(196, 10);
            this.rdoExpire.Margin = new System.Windows.Forms.Padding(2);
            this.rdoExpire.Name = "rdoExpire";
            this.rdoExpire.Size = new System.Drawing.Size(72, 28);
            this.rdoExpire.TabIndex = 1;
            this.rdoExpire.Text = "Expired";
            this.rdoExpire.UseVisualStyleBackColor = true;
            // 
            // rdoDisRecovered
            // 
            this.rdoDisRecovered.AutoSize = true;
            this.rdoDisRecovered.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoDisRecovered.Location = new System.Drawing.Point(39, 9);
            this.rdoDisRecovered.Margin = new System.Windows.Forms.Padding(2);
            this.rdoDisRecovered.Name = "rdoDisRecovered";
            this.rdoDisRecovered.Size = new System.Drawing.Size(163, 28);
            this.rdoDisRecovered.TabIndex = 0;
            this.rdoDisRecovered.Text = "Discharge - Recovered";
            this.rdoDisRecovered.UseVisualStyleBackColor = true;
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.BackColor = System.Drawing.Color.Transparent;
            this.chkAll.Checked = true;
            this.chkAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAll.Location = new System.Drawing.Point(368, 18);
            this.chkAll.Margin = new System.Windows.Forms.Padding(2);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(37, 17);
            this.chkAll.TabIndex = 26;
            this.chkAll.Text = "All";
            this.chkAll.UseVisualStyleBackColor = false;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnNew.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(1103, 106);
            this.btnNew.Margin = new System.Windows.Forms.Padding(2);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(71, 28);
            this.btnNew.TabIndex = 21;
            this.btnNew.Text = "&New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.LightBlue;
            this.btnPrint.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(1029, 106);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(71, 28);
            this.btnPrint.TabIndex = 20;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(955, 106);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(71, 28);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtFilPatientName
            // 
            this.txtFilPatientName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPatientName.Location = new System.Drawing.Point(332, 101);
            this.txtFilPatientName.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilPatientName.Name = "txtFilPatientName";
            this.txtFilPatientName.Size = new System.Drawing.Size(156, 31);
            this.txtFilPatientName.TabIndex = 8;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(329, 76);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(92, 24);
            this.lblName.TabIndex = 9;
            this.lblName.Text = "Patient Name";
            this.lblName.DoubleClick += new System.EventHandler(this.lbName_DoubleClick);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSearch.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(880, 106);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(71, 28);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPhone.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(749, 15);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(49, 24);
            this.lblPhone.TabIndex = 17;
            this.lblPhone.Text = "Phone";
            this.lblPhone.DoubleClick += new System.EventHandler(this.lbPhone_DoubleClick);
            // 
            // txtFilPhone
            // 
            this.txtFilPhone.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPhone.Location = new System.Drawing.Point(752, 40);
            this.txtFilPhone.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilPhone.Name = "txtFilPhone";
            this.txtFilPhone.Size = new System.Drawing.Size(120, 31);
            this.txtFilPhone.TabIndex = 16;
            // 
            // lblAgeRange
            // 
            this.lblAgeRange.AutoSize = true;
            this.lblAgeRange.BackColor = System.Drawing.Color.Transparent;
            this.lblAgeRange.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAgeRange.Location = new System.Drawing.Point(658, 15);
            this.lblAgeRange.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAgeRange.Name = "lblAgeRange";
            this.lblAgeRange.Size = new System.Drawing.Size(32, 24);
            this.lblAgeRange.TabIndex = 15;
            this.lblAgeRange.Text = "Age";
            this.lblAgeRange.DoubleClick += new System.EventHandler(this.lbAge_DoubleClick);
            // 
            // cboFilAge
            // 
            this.cboFilAge.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilAge.FormattingEnabled = true;
            this.cboFilAge.Location = new System.Drawing.Point(661, 40);
            this.cboFilAge.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilAge.Name = "cboFilAge";
            this.cboFilAge.Size = new System.Drawing.Size(88, 32);
            this.cboFilAge.TabIndex = 14;
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblRegNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(410, 15);
            this.lblRegNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(56, 24);
            this.lblRegNo.TabIndex = 11;
            this.lblRegNo.Text = "Reg No.";
            this.lblRegNo.DoubleClick += new System.EventHandler(this.lblRegNo_DoubleClick);
            // 
            // txtFilRegNo
            // 
            this.txtFilRegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilRegNo.Location = new System.Drawing.Point(413, 41);
            this.txtFilRegNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilRegNo.Name = "txtFilRegNo";
            this.txtFilRegNo.Size = new System.Drawing.Size(72, 31);
            this.txtFilRegNo.TabIndex = 10;
            // 
            // lblICDCode
            // 
            this.lblICDCode.AutoSize = true;
            this.lblICDCode.BackColor = System.Drawing.Color.Transparent;
            this.lblICDCode.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblICDCode.Location = new System.Drawing.Point(214, 76);
            this.lblICDCode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblICDCode.Name = "lblICDCode";
            this.lblICDCode.Size = new System.Drawing.Size(66, 24);
            this.lblICDCode.TabIndex = 7;
            this.lblICDCode.Text = "ICD Code";
            this.lblICDCode.Visible = false;
            this.lblICDCode.DoubleClick += new System.EventHandler(this.lbICDCode_DoubleClick);
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctor.Location = new System.Drawing.Point(25, 76);
            this.lblDoctor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(51, 24);
            this.lblDoctor.TabIndex = 5;
            this.lblDoctor.Text = "Doctor";
            this.lblDoctor.DoubleClick += new System.EventHandler(this.lbDoctor_DoubleClick);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.Location = new System.Drawing.Point(214, 15);
            this.lblTo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(26, 24);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "To";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.Color.Transparent;
            this.lblFrom.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.Location = new System.Drawing.Point(25, 15);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(42, 24);
            this.lblFrom.TabIndex = 3;
            this.lblFrom.Text = "From";
            // 
            // cboFilDoctor
            // 
            this.cboFilDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilDoctor.FormattingEnabled = true;
            this.cboFilDoctor.Location = new System.Drawing.Point(29, 100);
            this.cboFilDoctor.Margin = new System.Windows.Forms.Padding(2);
            this.cboFilDoctor.Name = "cboFilDoctor";
            this.cboFilDoctor.Size = new System.Drawing.Size(185, 32);
            this.cboFilDoctor.TabIndex = 2;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(218, 40);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(185, 31);
            this.dtpEndDate.TabIndex = 1;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(29, 40);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(185, 31);
            this.dtpStartDate.TabIndex = 0;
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
            this.panelTop.Controls.Add(this.lbRegister);
            this.panelTop.Controls.Add(this.btnRegister);
            this.panelTop.Controls.Add(this.label14);
            this.panelTop.Controls.Add(this.btnExit);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblDocNo);
            this.panelTop.Controls.Add(this.picLogo);
            this.panelTop.Controls.Add(this.txtFilDocNo);
            this.panelTop.Controls.Add(this.txtFilDiagnosis);
            this.panelTop.Controls.Add(this.lbDiagnosis);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(2);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1177, 63);
            this.panelTop.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(829, 24);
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
            this.btnReport.Location = new System.Drawing.Point(786, 16);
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
            this.lbSetting.Location = new System.Drawing.Point(702, 24);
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
            this.btnSetting.Location = new System.Drawing.Point(660, 16);
            this.btnSetting.Margin = new System.Windows.Forms.Padding(2);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Size = new System.Drawing.Size(38, 40);
            this.btnSetting.TabIndex = 43;
            this.btnSetting.UseVisualStyleBackColor = false;
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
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
            this.label14.Location = new System.Drawing.Point(962, 24);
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
            this.btnExit.Location = new System.Drawing.Point(920, 16);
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
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(95, 16);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(291, 33);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Electronic Medical Record (Demo)";
            // 
            // lblDocNo
            // 
            this.lblDocNo.AutoSize = true;
            this.lblDocNo.BackColor = System.Drawing.Color.Transparent;
            this.lblDocNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDocNo.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDocNo.Location = new System.Drawing.Point(328, 4);
            this.lblDocNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDocNo.Name = "lblDocNo";
            this.lblDocNo.Size = new System.Drawing.Size(53, 21);
            this.lblDocNo.TabIndex = 24;
            this.lblDocNo.Text = "Doc: No.";
            this.lblDocNo.Visible = false;
            this.lblDocNo.DoubleClick += new System.EventHandler(this.lbDocNo_DoubleClick);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picLogo.Location = new System.Drawing.Point(29, 6);
            this.picLogo.Margin = new System.Windows.Forms.Padding(2);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(53, 48);
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // txtFilDocNo
            // 
            this.txtFilDocNo.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilDocNo.Location = new System.Drawing.Point(328, 28);
            this.txtFilDocNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilDocNo.Name = "txtFilDocNo";
            this.txtFilDocNo.Size = new System.Drawing.Size(72, 28);
            this.txtFilDocNo.TabIndex = 23;
            this.txtFilDocNo.Visible = false;
            // 
            // txtFilDiagnosis
            // 
            this.txtFilDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilDiagnosis.Location = new System.Drawing.Point(1103, 24);
            this.txtFilDiagnosis.Margin = new System.Windows.Forms.Padding(2);
            this.txtFilDiagnosis.Name = "txtFilDiagnosis";
            this.txtFilDiagnosis.Size = new System.Drawing.Size(38, 28);
            this.txtFilDiagnosis.TabIndex = 12;
            this.txtFilDiagnosis.Visible = false;
            // 
            // lbDiagnosis
            // 
            this.lbDiagnosis.AutoSize = true;
            this.lbDiagnosis.BackColor = System.Drawing.Color.Transparent;
            this.lbDiagnosis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDiagnosis.Location = new System.Drawing.Point(1046, 26);
            this.lbDiagnosis.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbDiagnosis.Name = "lbDiagnosis";
            this.lbDiagnosis.Size = new System.Drawing.Size(59, 21);
            this.lbDiagnosis.TabIndex = 13;
            this.lbDiagnosis.Text = "Diagnosis";
            this.lbDiagnosis.Visible = false;
            // 
            // rdoByDocument
            // 
            this.rdoByDocument.AutoSize = true;
            this.rdoByDocument.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByDocument.Location = new System.Drawing.Point(53, 48);
            this.rdoByDocument.Name = "rdoByDocument";
            this.rdoByDocument.Size = new System.Drawing.Size(164, 30);
            this.rdoByDocument.TabIndex = 2;
            this.rdoByDocument.TabStop = true;
            this.rdoByDocument.Text = "By Patient Document";
            this.rdoByDocument.UseVisualStyleBackColor = true;
            this.rdoByDocument.CheckedChanged += new System.EventHandler(this.gboxByType_Validated);
            // 
            // frmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1177, 639);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmHome";
            this.Text = "Home";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmHomeImaging_Load);
            this.ctxMenuOptions.ResumeLayout(false);
            this.settingMenuStrip.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocument)).EndInit();
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.gboxByType.ResumeLayout(false);
            this.gboxByType.PerformLayout();
            this.groupBoxStatus.ResumeLayout(false);
            this.groupBoxStatus.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GradientPanel panelTop;
        private GradientPanel panelBody;
        private GradientPanel panelFilter;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cboFilDoctor;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblICDCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtFilPatientName;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtFilPhone;
        private System.Windows.Forms.Label lblAgeRange;
        private System.Windows.Forms.ComboBox cboFilAge;
        private System.Windows.Forms.Label lbDiagnosis;
        private System.Windows.Forms.TextBox txtFilDiagnosis;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.TextBox txtFilRegNo;
        private System.Windows.Forms.DataGridView dgvDocument;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lbHome;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Label lbSetting;
        private System.Windows.Forms.Button btnSetting;
        private System.Windows.Forms.Label lbRegister;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Label lblDocNo;
        private System.Windows.Forms.TextBox txtFilDocNo;
        private System.Windows.Forms.ContextMenuStrip ctxMenuOptions;
        private System.Windows.Forms.ToolStripMenuItem toolStripLogout;
        private System.Windows.Forms.ToolStripMenuItem toolStripExit;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.ContextMenuStrip settingMenuStrip;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.GroupBox groupBoxStatus;
        private System.Windows.Forms.RadioButton rdoAll;
        private System.Windows.Forms.RadioButton rdoExpire;
        private System.Windows.Forms.RadioButton rdoDisRecovered;
        private System.Windows.Forms.RadioButton rdoDisNotImproved;
        private System.Windows.Forms.RadioButton rdoDisImproved;
        private System.Windows.Forms.TextBox txtFilICDCode;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label lblNRC;
        private System.Windows.Forms.TextBox txtFilNRC;
        private System.Windows.Forms.Label lblFather;
        private System.Windows.Forms.TextBox txtFilFatherName;
        private System.Windows.Forms.Label lblTownship;
        private System.Windows.Forms.ComboBox cboFilTownship;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.ComboBox cboFilStateDivision;
        private System.Windows.Forms.ToolStripMenuItem tspMSystem;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSystem;
        private System.Windows.Forms.ToolStripMenuItem tspMenuBranch;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDepartment;
        private System.Windows.Forms.ToolStripMenuItem tspMPerson;
        private System.Windows.Forms.ToolStripMenuItem tspMenuPerson;
        private System.Windows.Forms.ToolStripMenuItem tspMenuUser;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDoctorInitial;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDoctorSpecial;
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
        private System.Windows.Forms.ToolStripMenuItem tspMLab;
        private System.Windows.Forms.ToolStripMenuItem tspMenuLabTestCode;
        private System.Windows.Forms.ToolStripMenuItem tspMenuLabTestResultCode;
        private System.Windows.Forms.ToolStripMenuItem tspMLocation;
        private System.Windows.Forms.ToolStripMenuItem tspMenuPLabel;
        private System.Windows.Forms.ToolStripMenuItem tspMenuOType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuDType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSType;
        private System.Windows.Forms.ToolStripMenuItem tspMenuTProcedure;
        private System.Windows.Forms.ToolStripMenuItem tspMenuSuggest;
        private System.Windows.Forms.ToolStripMenuItem tspMenuVillage;
        private System.Windows.Forms.ToolStripMenuItem tspMenuTownship;
        private System.Windows.Forms.ToolStripMenuItem tspMenuCity;
        private System.Windows.Forms.ToolStripMenuItem tspMenuState;
        private System.Windows.Forms.ToolStripMenuItem tspMenuNation;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem tspMenuProcedure;
        private System.Windows.Forms.ToolStripMenuItem tspMenuBrand;
        private System.Windows.Forms.Label lblAdmNo;
        private System.Windows.Forms.TextBox txtFilAdmissionNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDocID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDDocTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUAdmissionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtFather;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtNRC;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtConsultant;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtProcedure;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkRecovered;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkImproved;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkNotImproved;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkExpired;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtPCodeText;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtC1Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtC2Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCOD1aCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCOD1bCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCOD1cCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCOD1dCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCOD2Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtPhotoCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDiagnosis;
        private System.Windows.Forms.DataGridView dgvPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private System.Windows.Forms.GroupBox gboxByType;
        private System.Windows.Forms.RadioButton rdoByAppointment;
        private System.Windows.Forms.RadioButton rdoByRegister;
        private System.Windows.Forms.DataGridView dgvAppointment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppPatientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiagName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProcName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppContactEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppDoctorName;
        private System.Windows.Forms.ToolStripMenuItem prefixToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem dentalProcedureToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dentalDiagnosisToolStripMenuItem;
        private System.Windows.Forms.RadioButton rdoByDocument;
    }
}