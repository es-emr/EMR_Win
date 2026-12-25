
namespace EMR_Win.UI
{
    partial class Medication_Browser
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelHeader = new EMR_Win.Controls.GradientPanel();
            this.lblClose = new System.Windows.Forms.Label();
            this.lblAdd = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblMedBrowser = new System.Windows.Forms.Label();
            this.gPanelBody = new EMR_Win.Controls.GradientPanel();
            this.pBFill = new System.Windows.Forms.Panel();
            this.dgvMedication = new System.Windows.Forms.DataGridView();
            this.colMedicineID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedicineName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChemicalName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGenericName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCountryName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colBd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNumOfDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtMedicineID = new System.Windows.Forms.TextBox();
            this.txtMedicineType = new System.Windows.Forms.TextBox();
            this.pBTop = new System.Windows.Forms.Panel();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblDes = new System.Windows.Forms.Label();
            this.lblDose = new System.Windows.Forms.Label();
            this.cboFUnit = new System.Windows.Forms.ComboBox();
            this.lblFreq = new System.Windows.Forms.Label();
            this.txtSpecification = new System.Windows.Forms.TextBox();
            this.lblNumOfDay = new System.Windows.Forms.Label();
            this.txtNumOfDay = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFreq = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtDose = new System.Windows.Forms.TextBox();
            this.txtDesp = new System.Windows.Forms.TextBox();
            this.pBLeft = new EMR_Win.Controls.GradientPanel();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.cmbCountry = new System.Windows.Forms.ComboBox();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.cmbGeneric = new System.Windows.Forms.ComboBox();
            this.cmbChemical = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.txtMedDesc = new System.Windows.Forms.TextBox();
            this.lblGenericName = new System.Windows.Forms.Label();
            this.lblChemicalName = new System.Windows.Forms.Label();
            this.lblMedDesp = new System.Windows.Forms.Label();
            this.txtMedCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gPanelHeader.SuspendLayout();
            this.gPanelBody.SuspendLayout();
            this.pBFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedication)).BeginInit();
            this.pBTop.SuspendLayout();
            this.pBLeft.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelHeader
            // 
            this.gPanelHeader.Angle = 90F;
            this.gPanelHeader.Color1 = System.Drawing.Color.White;
            this.gPanelHeader.Color2 = System.Drawing.Color.White;
            this.gPanelHeader.Controls.Add(this.lblClose);
            this.gPanelHeader.Controls.Add(this.lblAdd);
            this.gPanelHeader.Controls.Add(this.btnClose);
            this.gPanelHeader.Controls.Add(this.btnAdd);
            this.gPanelHeader.Controls.Add(this.lblMedBrowser);
            this.gPanelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelHeader.Location = new System.Drawing.Point(0, 0);
            this.gPanelHeader.Name = "gPanelHeader";
            this.gPanelHeader.Size = new System.Drawing.Size(1529, 100);
            this.gPanelHeader.TabIndex = 0;
            // 
            // lblClose
            // 
            this.lblClose.AutoSize = true;
            this.lblClose.BackColor = System.Drawing.Color.Transparent;
            this.lblClose.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClose.Location = new System.Drawing.Point(1053, 31);
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(49, 27);
            this.lblClose.TabIndex = 2;
            this.lblClose.Text = "Close";
            // 
            // lblAdd
            // 
            this.lblAdd.AutoSize = true;
            this.lblAdd.BackColor = System.Drawing.Color.Transparent;
            this.lblAdd.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdd.Location = new System.Drawing.Point(918, 31);
            this.lblAdd.Name = "lblAdd";
            this.lblAdd.Size = new System.Drawing.Size(39, 27);
            this.lblAdd.TabIndex = 2;
            this.lblAdd.Text = "Add";
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(994, 28);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(44, 35);
            this.btnClose.TabIndex = 1;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::EMR_Win.Properties.Resources.Plus;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(858, 28);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(44, 35);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblMedBrowser
            // 
            this.lblMedBrowser.AutoSize = true;
            this.lblMedBrowser.BackColor = System.Drawing.Color.Transparent;
            this.lblMedBrowser.Font = new System.Drawing.Font("Pyidaungsu", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedBrowser.Location = new System.Drawing.Point(26, 26);
            this.lblMedBrowser.Name = "lblMedBrowser";
            this.lblMedBrowser.Size = new System.Drawing.Size(183, 35);
            this.lblMedBrowser.TabIndex = 0;
            this.lblMedBrowser.Text = "Medication Browser";
            // 
            // gPanelBody
            // 
            this.gPanelBody.Angle = 90F;
            this.gPanelBody.Color1 = System.Drawing.Color.White;
            this.gPanelBody.Color2 = System.Drawing.Color.White;
            this.gPanelBody.Controls.Add(this.pBFill);
            this.gPanelBody.Controls.Add(this.pBTop);
            this.gPanelBody.Controls.Add(this.pBLeft);
            this.gPanelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelBody.Location = new System.Drawing.Point(0, 100);
            this.gPanelBody.Name = "gPanelBody";
            this.gPanelBody.Size = new System.Drawing.Size(1529, 603);
            this.gPanelBody.TabIndex = 1;
            // 
            // pBFill
            // 
            this.pBFill.Controls.Add(this.dgvMedication);
            this.pBFill.Controls.Add(this.txtMedicineID);
            this.pBFill.Controls.Add(this.txtMedicineType);
            this.pBFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pBFill.Location = new System.Drawing.Point(319, 94);
            this.pBFill.Name = "pBFill";
            this.pBFill.Size = new System.Drawing.Size(1210, 509);
            this.pBFill.TabIndex = 8;
            // 
            // dgvMedication
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Aquamarine;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedication.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMedication.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedication.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMedication.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMedication.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedication.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMedicineID,
            this.colCode,
            this.colMedicineName,
            this.colChemicalName,
            this.colGenericName,
            this.colBrandName,
            this.colCountryName,
            this.colTypeID,
            this.colTypeName,
            this.colActive,
            this.colBd,
            this.colNumOfDay,
            this.colOd});
            this.dgvMedication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMedication.Location = new System.Drawing.Point(0, 0);
            this.dgvMedication.Name = "dgvMedication";
            this.dgvMedication.RowHeadersWidth = 51;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedication.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMedication.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedication.RowTemplate.Height = 24;
            this.dgvMedication.Size = new System.Drawing.Size(1210, 509);
            this.dgvMedication.TabIndex = 6;
            this.dgvMedication.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedication_CellClick);
            this.dgvMedication.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMedication_CellDoubleClick);
            // 
            // colMedicineID
            // 
            this.colMedicineID.DataPropertyName = "Medicine_ID";
            this.colMedicineID.HeaderText = "MedicineID";
            this.colMedicineID.MinimumWidth = 6;
            this.colMedicineID.Name = "colMedicineID";
            this.colMedicineID.Visible = false;
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "Code";
            this.colCode.HeaderText = "Code";
            this.colCode.MinimumWidth = 6;
            this.colCode.Name = "colCode";
            // 
            // colMedicineName
            // 
            this.colMedicineName.DataPropertyName = "Medicine_Name";
            this.colMedicineName.HeaderText = "Medicine Name";
            this.colMedicineName.MinimumWidth = 6;
            this.colMedicineName.Name = "colMedicineName";
            // 
            // colChemicalName
            // 
            this.colChemicalName.DataPropertyName = "Chemical_Name";
            this.colChemicalName.HeaderText = "Chemical Name";
            this.colChemicalName.MinimumWidth = 6;
            this.colChemicalName.Name = "colChemicalName";
            // 
            // colGenericName
            // 
            this.colGenericName.DataPropertyName = "Generic_Name";
            this.colGenericName.HeaderText = "Generic Name";
            this.colGenericName.MinimumWidth = 6;
            this.colGenericName.Name = "colGenericName";
            // 
            // colBrandName
            // 
            this.colBrandName.DataPropertyName = "Brand_Name";
            this.colBrandName.HeaderText = "Brand";
            this.colBrandName.MinimumWidth = 6;
            this.colBrandName.Name = "colBrandName";
            // 
            // colCountryName
            // 
            this.colCountryName.DataPropertyName = "Country_Name";
            this.colCountryName.HeaderText = "Country";
            this.colCountryName.MinimumWidth = 6;
            this.colCountryName.Name = "colCountryName";
            // 
            // colTypeID
            // 
            this.colTypeID.DataPropertyName = "Type_ID";
            this.colTypeID.HeaderText = "TypeID";
            this.colTypeID.MinimumWidth = 6;
            this.colTypeID.Name = "colTypeID";
            this.colTypeID.Visible = false;
            // 
            // colTypeName
            // 
            this.colTypeName.DataPropertyName = "Type_Name";
            this.colTypeName.HeaderText = "Type";
            this.colTypeName.MinimumWidth = 6;
            this.colTypeName.Name = "colTypeName";
            // 
            // colActive
            // 
            this.colActive.DataPropertyName = "Active";
            this.colActive.HeaderText = "Active";
            this.colActive.MinimumWidth = 6;
            this.colActive.Name = "colActive";
            this.colActive.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colBd
            // 
            this.colBd.DataPropertyName = "Def_Bd";
            this.colBd.HeaderText = "Def. Bd";
            this.colBd.MinimumWidth = 6;
            this.colBd.Name = "colBd";
            this.colBd.Visible = false;
            // 
            // colNumOfDay
            // 
            this.colNumOfDay.DataPropertyName = "Def_NumOfDay";
            this.colNumOfDay.HeaderText = "Def. Day";
            this.colNumOfDay.MinimumWidth = 6;
            this.colNumOfDay.Name = "colNumOfDay";
            this.colNumOfDay.Visible = false;
            // 
            // colOd
            // 
            this.colOd.DataPropertyName = "Def_Od";
            this.colOd.HeaderText = "Def. Od";
            this.colOd.MinimumWidth = 6;
            this.colOd.Name = "colOd";
            this.colOd.Visible = false;
            // 
            // txtMedicineID
            // 
            this.txtMedicineID.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedicineID.Location = new System.Drawing.Point(233, 167);
            this.txtMedicineID.Name = "txtMedicineID";
            this.txtMedicineID.Size = new System.Drawing.Size(40, 30);
            this.txtMedicineID.TabIndex = 5;
            // 
            // txtMedicineType
            // 
            this.txtMedicineType.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedicineType.Location = new System.Drawing.Point(580, 136);
            this.txtMedicineType.Name = "txtMedicineType";
            this.txtMedicineType.Size = new System.Drawing.Size(29, 30);
            this.txtMedicineType.TabIndex = 5;
            // 
            // pBTop
            // 
            this.pBTop.Controls.Add(this.lblCode);
            this.pBTop.Controls.Add(this.lblDes);
            this.pBTop.Controls.Add(this.lblDose);
            this.pBTop.Controls.Add(this.cboFUnit);
            this.pBTop.Controls.Add(this.lblFreq);
            this.pBTop.Controls.Add(this.txtSpecification);
            this.pBTop.Controls.Add(this.lblNumOfDay);
            this.pBTop.Controls.Add(this.txtNumOfDay);
            this.pBTop.Controls.Add(this.label6);
            this.pBTop.Controls.Add(this.txtFreq);
            this.pBTop.Controls.Add(this.txtCode);
            this.pBTop.Controls.Add(this.txtDose);
            this.pBTop.Controls.Add(this.txtDesp);
            this.pBTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pBTop.Location = new System.Drawing.Point(319, 0);
            this.pBTop.Name = "pBTop";
            this.pBTop.Size = new System.Drawing.Size(1210, 94);
            this.pBTop.TabIndex = 7;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.BackColor = System.Drawing.Color.Transparent;
            this.lblCode.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.Location = new System.Drawing.Point(36, 17);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(48, 24);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Code :";
            // 
            // lblDes
            // 
            this.lblDes.AutoSize = true;
            this.lblDes.BackColor = System.Drawing.Color.Transparent;
            this.lblDes.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDes.Location = new System.Drawing.Point(188, 17);
            this.lblDes.Name = "lblDes";
            this.lblDes.Size = new System.Drawing.Size(85, 24);
            this.lblDes.TabIndex = 2;
            this.lblDes.Text = "Description :";
            // 
            // lblDose
            // 
            this.lblDose.AutoSize = true;
            this.lblDose.BackColor = System.Drawing.Color.Transparent;
            this.lblDose.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDose.Location = new System.Drawing.Point(410, 17);
            this.lblDose.Name = "lblDose";
            this.lblDose.Size = new System.Drawing.Size(47, 24);
            this.lblDose.TabIndex = 2;
            this.lblDose.Text = "Dose :";
            // 
            // cboFUnit
            // 
            this.cboFUnit.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFUnit.FormattingEnabled = true;
            this.cboFUnit.IntegralHeight = false;
            this.cboFUnit.Location = new System.Drawing.Point(651, 44);
            this.cboFUnit.Name = "cboFUnit";
            this.cboFUnit.Size = new System.Drawing.Size(47, 30);
            this.cboFUnit.TabIndex = 4;
            // 
            // lblFreq
            // 
            this.lblFreq.AutoSize = true;
            this.lblFreq.BackColor = System.Drawing.Color.Transparent;
            this.lblFreq.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFreq.Location = new System.Drawing.Point(576, 17);
            this.lblFreq.Name = "lblFreq";
            this.lblFreq.Size = new System.Drawing.Size(80, 24);
            this.lblFreq.TabIndex = 2;
            this.lblFreq.Text = "Frequency :";
            // 
            // txtSpecification
            // 
            this.txtSpecification.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSpecification.Location = new System.Drawing.Point(978, 44);
            this.txtSpecification.Name = "txtSpecification";
            this.txtSpecification.Size = new System.Drawing.Size(185, 30);
            this.txtSpecification.TabIndex = 3;
            // 
            // lblNumOfDay
            // 
            this.lblNumOfDay.AutoSize = true;
            this.lblNumOfDay.BackColor = System.Drawing.Color.Transparent;
            this.lblNumOfDay.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumOfDay.Location = new System.Drawing.Point(777, 17);
            this.lblNumOfDay.Name = "lblNumOfDay";
            this.lblNumOfDay.Size = new System.Drawing.Size(90, 24);
            this.lblNumOfDay.TabIndex = 2;
            this.lblNumOfDay.Text = "Num Of Day :";
            // 
            // txtNumOfDay
            // 
            this.txtNumOfDay.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumOfDay.Location = new System.Drawing.Point(781, 44);
            this.txtNumOfDay.Name = "txtNumOfDay";
            this.txtNumOfDay.Size = new System.Drawing.Size(131, 30);
            this.txtNumOfDay.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(974, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 24);
            this.label6.TabIndex = 2;
            this.label6.Text = "Specification :";
            // 
            // txtFreq
            // 
            this.txtFreq.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFreq.Location = new System.Drawing.Point(580, 44);
            this.txtFreq.Name = "txtFreq";
            this.txtFreq.Size = new System.Drawing.Size(65, 30);
            this.txtFreq.TabIndex = 3;
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode.Location = new System.Drawing.Point(31, 44);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(128, 30);
            this.txtCode.TabIndex = 3;
            // 
            // txtDose
            // 
            this.txtDose.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDose.Location = new System.Drawing.Point(414, 44);
            this.txtDose.Name = "txtDose";
            this.txtDose.Size = new System.Drawing.Size(126, 30);
            this.txtDose.TabIndex = 3;
            // 
            // txtDesp
            // 
            this.txtDesp.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesp.Location = new System.Drawing.Point(192, 44);
            this.txtDesp.Name = "txtDesp";
            this.txtDesp.Size = new System.Drawing.Size(191, 30);
            this.txtDesp.TabIndex = 3;
            // 
            // pBLeft
            // 
            this.pBLeft.Angle = 90F;
            this.pBLeft.AutoScroll = true;
            this.pBLeft.Color1 = System.Drawing.Color.White;
            this.pBLeft.Color2 = System.Drawing.Color.White;
            this.pBLeft.Controls.Add(this.txtMedCode);
            this.pBLeft.Controls.Add(this.label1);
            this.pBLeft.Controls.Add(this.cmbType);
            this.pBLeft.Controls.Add(this.cmbCountry);
            this.pBLeft.Controls.Add(this.cmbBrand);
            this.pBLeft.Controls.Add(this.cmbGeneric);
            this.pBLeft.Controls.Add(this.cmbChemical);
            this.pBLeft.Controls.Add(this.btnRefresh);
            this.pBLeft.Controls.Add(this.btnClear);
            this.pBLeft.Controls.Add(this.chkActive);
            this.pBLeft.Controls.Add(this.lblFilter);
            this.pBLeft.Controls.Add(this.lblType);
            this.pBLeft.Controls.Add(this.lblCountry);
            this.pBLeft.Controls.Add(this.lblBrandName);
            this.pBLeft.Controls.Add(this.txtMedDesc);
            this.pBLeft.Controls.Add(this.lblGenericName);
            this.pBLeft.Controls.Add(this.lblChemicalName);
            this.pBLeft.Controls.Add(this.lblMedDesp);
            this.pBLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pBLeft.Location = new System.Drawing.Point(0, 0);
            this.pBLeft.Name = "pBLeft";
            this.pBLeft.Size = new System.Drawing.Size(319, 603);
            this.pBLeft.TabIndex = 5;
            // 
            // cmbType
            // 
            this.cmbType.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(42, 511);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(261, 29);
            this.cmbType.TabIndex = 5;
            // 
            // cmbCountry
            // 
            this.cmbCountry.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCountry.FormattingEnabled = true;
            this.cmbCountry.Location = new System.Drawing.Point(42, 449);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(261, 29);
            this.cmbCountry.TabIndex = 5;
            // 
            // cmbBrand
            // 
            this.cmbBrand.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBrand.FormattingEnabled = true;
            this.cmbBrand.Location = new System.Drawing.Point(42, 391);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.Size = new System.Drawing.Size(261, 29);
            this.cmbBrand.TabIndex = 5;
            // 
            // cmbGeneric
            // 
            this.cmbGeneric.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGeneric.FormattingEnabled = true;
            this.cmbGeneric.Location = new System.Drawing.Point(42, 332);
            this.cmbGeneric.Name = "cmbGeneric";
            this.cmbGeneric.Size = new System.Drawing.Size(261, 29);
            this.cmbGeneric.TabIndex = 5;
            // 
            // cmbChemical
            // 
            this.cmbChemical.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChemical.FormattingEnabled = true;
            this.cmbChemical.Location = new System.Drawing.Point(42, 266);
            this.cmbChemical.Name = "cmbChemical";
            this.cmbChemical.Size = new System.Drawing.Size(261, 29);
            this.cmbChemical.TabIndex = 5;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.BackgroundImage = global::EMR_Win.Properties.Resources.RefreshBlue;
            this.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Location = new System.Drawing.Point(247, 39);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(37, 41);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Transparent;
            this.btnClear.BackgroundImage = global::EMR_Win.Properties.Resources.Clear_Filter;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(150, 39);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(37, 41);
            this.btnClear.TabIndex = 4;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.BackColor = System.Drawing.Color.Transparent;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkActive.Location = new System.Drawing.Point(42, 47);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(61, 26);
            this.chkActive.TabIndex = 3;
            this.chkActive.Text = "Active";
            this.chkActive.UseVisualStyleBackColor = false;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilter.Location = new System.Drawing.Point(11, 10);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(135, 26);
            this.lblFilter.TabIndex = 2;
            this.lblFilter.Text = "Code Search Filter :";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.BackColor = System.Drawing.Color.Transparent;
            this.lblType.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(37, 480);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(47, 24);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type :";
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.BackColor = System.Drawing.Color.Transparent;
            this.lblCountry.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.Location = new System.Drawing.Point(37, 424);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(66, 24);
            this.lblCountry.TabIndex = 2;
            this.lblCountry.Text = "Country :";
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandName.Location = new System.Drawing.Point(37, 366);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(92, 24);
            this.lblBrandName.TabIndex = 2;
            this.lblBrandName.Text = "Brand Name :";
            // 
            // txtMedDesc
            // 
            this.txtMedDesc.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedDesc.Location = new System.Drawing.Point(42, 199);
            this.txtMedDesc.Name = "txtMedDesc";
            this.txtMedDesc.Size = new System.Drawing.Size(261, 30);
            this.txtMedDesc.TabIndex = 3;
            // 
            // lblGenericName
            // 
            this.lblGenericName.AutoSize = true;
            this.lblGenericName.BackColor = System.Drawing.Color.Transparent;
            this.lblGenericName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenericName.Location = new System.Drawing.Point(37, 307);
            this.lblGenericName.Name = "lblGenericName";
            this.lblGenericName.Size = new System.Drawing.Size(101, 24);
            this.lblGenericName.TabIndex = 2;
            this.lblGenericName.Text = "Generic Name :";
            // 
            // lblChemicalName
            // 
            this.lblChemicalName.AutoSize = true;
            this.lblChemicalName.BackColor = System.Drawing.Color.Transparent;
            this.lblChemicalName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChemicalName.Location = new System.Drawing.Point(37, 238);
            this.lblChemicalName.Name = "lblChemicalName";
            this.lblChemicalName.Size = new System.Drawing.Size(111, 24);
            this.lblChemicalName.TabIndex = 2;
            this.lblChemicalName.Text = "Chemical Name :";
            // 
            // lblMedDesp
            // 
            this.lblMedDesp.AutoSize = true;
            this.lblMedDesp.BackColor = System.Drawing.Color.Transparent;
            this.lblMedDesp.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedDesp.Location = new System.Drawing.Point(37, 167);
            this.lblMedDesp.Name = "lblMedDesp";
            this.lblMedDesp.Size = new System.Drawing.Size(198, 24);
            this.lblMedDesp.TabIndex = 2;
            this.lblMedDesp.Text = "Medicine Name ( Description ) :";
            // 
            // txtMedCode
            // 
            this.txtMedCode.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedCode.Location = new System.Drawing.Point(41, 129);
            this.txtMedCode.Name = "txtMedCode";
            this.txtMedCode.Size = new System.Drawing.Size(261, 30);
            this.txtMedCode.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(36, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 24);
            this.label1.TabIndex = 6;
            this.label1.Text = "Medicine Code :";
            // 
            // Medication_Browser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1529, 703);
            this.Controls.Add(this.gPanelBody);
            this.Controls.Add(this.gPanelHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            this.Name = "Medication_Browser";
            this.Text = "Medication_Browser";
            this.Load += new System.EventHandler(this.Medication_Browser_Load);
            this.gPanelHeader.ResumeLayout(false);
            this.gPanelHeader.PerformLayout();
            this.gPanelBody.ResumeLayout(false);
            this.pBFill.ResumeLayout(false);
            this.pBFill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedication)).EndInit();
            this.pBTop.ResumeLayout(false);
            this.pBTop.PerformLayout();
            this.pBLeft.ResumeLayout(false);
            this.pBLeft.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelHeader;
        private System.Windows.Forms.Label lblMedBrowser;
        private System.Windows.Forms.Label lblClose;
        private System.Windows.Forms.Label lblAdd;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private Controls.GradientPanel gPanelBody;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNumOfDay;
        private System.Windows.Forms.Label lblFreq;
        private System.Windows.Forms.Label lblDose;
        private System.Windows.Forms.Label lblDes;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtDesp;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.ComboBox cboFUnit;
        private System.Windows.Forms.TextBox txtFreq;
        private System.Windows.Forms.TextBox txtDose;
        private System.Windows.Forms.TextBox txtSpecification;
        private System.Windows.Forms.TextBox txtNumOfDay;
        private Controls.GradientPanel pBLeft;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblGenericName;
        private System.Windows.Forms.Label lblChemicalName;
        private System.Windows.Forms.Label lblMedDesp;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.ComboBox cmbCountry;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.ComboBox cmbGeneric;
        private System.Windows.Forms.ComboBox cmbChemical;
        private System.Windows.Forms.TextBox txtMedDesc;
        private System.Windows.Forms.DataGridView dgvMedication;
        private System.Windows.Forms.Panel pBTop;
        private System.Windows.Forms.Panel pBFill;
        private System.Windows.Forms.TextBox txtMedicineID;
        private System.Windows.Forms.TextBox txtMedicineType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicineID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicineName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChemicalName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGenericName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCountryName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumOfDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOd;
        private System.Windows.Forms.TextBox txtMedCode;
        private System.Windows.Forms.Label label1;
    }
}