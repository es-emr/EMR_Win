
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.PanelHeader = new EMR_Win.Controls.GradientPanel();
            this.lblClose = new System.Windows.Forms.Label();
            this.lblAdd = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblMedBrowser = new System.Windows.Forms.Label();
            this.gradientPanel1 = new EMR_Win.Controls.GradientPanel();
            this.dgvMedication = new System.Windows.Forms.DataGridView();
            this.dgvTxtMedicineID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtMedicineName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboChemical = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboGeneric = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboCountry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtBd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtNumOfDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtOd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gradientPanel2 = new EMR_Win.Controls.GradientPanel();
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
            this.cboFreq = new System.Windows.Forms.ComboBox();
            this.txtSpecification = new System.Windows.Forms.TextBox();
            this.txtNumOfDay = new System.Windows.Forms.TextBox();
            this.txtFreq = new System.Windows.Forms.TextBox();
            this.txtDose = new System.Windows.Forms.TextBox();
            this.txtDesp = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblNumOfDay = new System.Windows.Forms.Label();
            this.lblFreq = new System.Windows.Forms.Label();
            this.lblDose = new System.Windows.Forms.Label();
            this.lblDes = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.PanelHeader.SuspendLayout();
            this.gradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedication)).BeginInit();
            this.gradientPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelHeader
            // 
            this.PanelHeader.Angle = 90F;
            this.PanelHeader.Color1 = System.Drawing.Color.White;
            this.PanelHeader.Color2 = System.Drawing.Color.White;
            this.PanelHeader.Controls.Add(this.lblClose);
            this.PanelHeader.Controls.Add(this.lblAdd);
            this.PanelHeader.Controls.Add(this.btnClose);
            this.PanelHeader.Controls.Add(this.btnAdd);
            this.PanelHeader.Controls.Add(this.lblMedBrowser);
            this.PanelHeader.Location = new System.Drawing.Point(1, 2);
            this.PanelHeader.Name = "PanelHeader";
            this.PanelHeader.Size = new System.Drawing.Size(1180, 100);
            this.PanelHeader.TabIndex = 0;
            // 
            // lblClose
            // 
            this.lblClose.AutoSize = true;
            this.lblClose.BackColor = System.Drawing.Color.Transparent;
            this.lblClose.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClose.Location = new System.Drawing.Point(1053, 31);
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(60, 35);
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
            this.lblAdd.Size = new System.Drawing.Size(48, 35);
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
            // 
            // lblMedBrowser
            // 
            this.lblMedBrowser.AutoSize = true;
            this.lblMedBrowser.BackColor = System.Drawing.Color.Transparent;
            this.lblMedBrowser.Font = new System.Drawing.Font("Pyidaungsu", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedBrowser.Location = new System.Drawing.Point(26, 26);
            this.lblMedBrowser.Name = "lblMedBrowser";
            this.lblMedBrowser.Size = new System.Drawing.Size(229, 43);
            this.lblMedBrowser.TabIndex = 0;
            this.lblMedBrowser.Text = "Medication Browser";
            // 
            // gradientPanel1
            // 
            this.gradientPanel1.Angle = 90F;
            this.gradientPanel1.Color1 = System.Drawing.Color.White;
            this.gradientPanel1.Color2 = System.Drawing.Color.White;
            this.gradientPanel1.Controls.Add(this.dgvMedication);
            this.gradientPanel1.Controls.Add(this.gradientPanel2);
            this.gradientPanel1.Controls.Add(this.cboFreq);
            this.gradientPanel1.Controls.Add(this.txtSpecification);
            this.gradientPanel1.Controls.Add(this.txtNumOfDay);
            this.gradientPanel1.Controls.Add(this.txtFreq);
            this.gradientPanel1.Controls.Add(this.txtDose);
            this.gradientPanel1.Controls.Add(this.txtDesp);
            this.gradientPanel1.Controls.Add(this.txtCode);
            this.gradientPanel1.Controls.Add(this.label6);
            this.gradientPanel1.Controls.Add(this.lblNumOfDay);
            this.gradientPanel1.Controls.Add(this.lblFreq);
            this.gradientPanel1.Controls.Add(this.lblDose);
            this.gradientPanel1.Controls.Add(this.lblDes);
            this.gradientPanel1.Controls.Add(this.lblCode);
            this.gradientPanel1.Location = new System.Drawing.Point(1, 108);
            this.gradientPanel1.Name = "gradientPanel1";
            this.gradientPanel1.Size = new System.Drawing.Size(1180, 595);
            this.gradientPanel1.TabIndex = 1;
            // 
            // dgvMedication
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Aquamarine;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedication.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMedication.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMedication.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedication.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtMedicineID,
            this.dgvTxtCode,
            this.dgvTxtMedicineName,
            this.dgvCboChemical,
            this.dgvCboGeneric,
            this.dgvCboBrand,
            this.dgvCboCountry,
            this.dgvCboType,
            this.dgvTxtActive,
            this.dgvTxtBd,
            this.dgvTxtNumOfDay,
            this.dgvTxtOd});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Transparent;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMedication.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvMedication.Location = new System.Drawing.Point(346, 116);
            this.dgvMedication.Name = "dgvMedication";
            this.dgvMedication.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvMedication.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvMedication.RowTemplate.Height = 24;
            this.dgvMedication.Size = new System.Drawing.Size(823, 474);
            this.dgvMedication.TabIndex = 6;
            // 
            // dgvTxtMedicineID
            // 
            this.dgvTxtMedicineID.HeaderText = "MedicineID";
            this.dgvTxtMedicineID.MinimumWidth = 6;
            this.dgvTxtMedicineID.Name = "dgvTxtMedicineID";
            this.dgvTxtMedicineID.Visible = false;
            this.dgvTxtMedicineID.Width = 125;
            // 
            // dgvTxtCode
            // 
            this.dgvTxtCode.HeaderText = "Code";
            this.dgvTxtCode.MinimumWidth = 6;
            this.dgvTxtCode.Name = "dgvTxtCode";
            this.dgvTxtCode.Width = 125;
            // 
            // dgvTxtMedicineName
            // 
            this.dgvTxtMedicineName.HeaderText = "Medicine Name";
            this.dgvTxtMedicineName.MinimumWidth = 6;
            this.dgvTxtMedicineName.Name = "dgvTxtMedicineName";
            this.dgvTxtMedicineName.Width = 125;
            // 
            // dgvCboChemical
            // 
            this.dgvCboChemical.HeaderText = "Chemical Name";
            this.dgvCboChemical.MinimumWidth = 6;
            this.dgvCboChemical.Name = "dgvCboChemical";
            this.dgvCboChemical.Width = 125;
            // 
            // dgvCboGeneric
            // 
            this.dgvCboGeneric.HeaderText = "Generic Name";
            this.dgvCboGeneric.MinimumWidth = 6;
            this.dgvCboGeneric.Name = "dgvCboGeneric";
            this.dgvCboGeneric.Width = 125;
            // 
            // dgvCboBrand
            // 
            this.dgvCboBrand.HeaderText = "Brand";
            this.dgvCboBrand.MinimumWidth = 6;
            this.dgvCboBrand.Name = "dgvCboBrand";
            this.dgvCboBrand.Width = 125;
            // 
            // dgvCboCountry
            // 
            this.dgvCboCountry.HeaderText = "Country";
            this.dgvCboCountry.MinimumWidth = 6;
            this.dgvCboCountry.Name = "dgvCboCountry";
            this.dgvCboCountry.Width = 125;
            // 
            // dgvCboType
            // 
            this.dgvCboType.HeaderText = "Type";
            this.dgvCboType.MinimumWidth = 6;
            this.dgvCboType.Name = "dgvCboType";
            this.dgvCboType.Width = 125;
            // 
            // dgvTxtActive
            // 
            this.dgvTxtActive.HeaderText = "Active";
            this.dgvTxtActive.MinimumWidth = 6;
            this.dgvTxtActive.Name = "dgvTxtActive";
            this.dgvTxtActive.Width = 125;
            // 
            // dgvTxtBd
            // 
            this.dgvTxtBd.HeaderText = "Def. Bd";
            this.dgvTxtBd.MinimumWidth = 6;
            this.dgvTxtBd.Name = "dgvTxtBd";
            this.dgvTxtBd.Visible = false;
            this.dgvTxtBd.Width = 125;
            // 
            // dgvTxtNumOfDay
            // 
            this.dgvTxtNumOfDay.HeaderText = "Def. Day";
            this.dgvTxtNumOfDay.MinimumWidth = 6;
            this.dgvTxtNumOfDay.Name = "dgvTxtNumOfDay";
            this.dgvTxtNumOfDay.Visible = false;
            this.dgvTxtNumOfDay.Width = 125;
            // 
            // dgvTxtOd
            // 
            this.dgvTxtOd.HeaderText = "Def. Od";
            this.dgvTxtOd.MinimumWidth = 6;
            this.dgvTxtOd.Name = "dgvTxtOd";
            this.dgvTxtOd.Visible = false;
            this.dgvTxtOd.Width = 125;
            // 
            // gradientPanel2
            // 
            this.gradientPanel2.Angle = 90F;
            this.gradientPanel2.AutoScroll = true;
            this.gradientPanel2.Color1 = System.Drawing.Color.White;
            this.gradientPanel2.Color2 = System.Drawing.Color.White;
            this.gradientPanel2.Controls.Add(this.cmbType);
            this.gradientPanel2.Controls.Add(this.cmbCountry);
            this.gradientPanel2.Controls.Add(this.cmbBrand);
            this.gradientPanel2.Controls.Add(this.cmbGeneric);
            this.gradientPanel2.Controls.Add(this.cmbChemical);
            this.gradientPanel2.Controls.Add(this.btnRefresh);
            this.gradientPanel2.Controls.Add(this.btnClear);
            this.gradientPanel2.Controls.Add(this.chkActive);
            this.gradientPanel2.Controls.Add(this.lblFilter);
            this.gradientPanel2.Controls.Add(this.lblType);
            this.gradientPanel2.Controls.Add(this.lblCountry);
            this.gradientPanel2.Controls.Add(this.lblBrandName);
            this.gradientPanel2.Controls.Add(this.txtMedDesc);
            this.gradientPanel2.Controls.Add(this.lblGenericName);
            this.gradientPanel2.Controls.Add(this.lblChemicalName);
            this.gradientPanel2.Controls.Add(this.lblMedDesp);
            this.gradientPanel2.Location = new System.Drawing.Point(21, 116);
            this.gradientPanel2.Name = "gradientPanel2";
            this.gradientPanel2.Size = new System.Drawing.Size(319, 479);
            this.gradientPanel2.TabIndex = 5;
            // 
            // cmbType
            // 
            this.cmbType.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(41, 440);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(261, 34);
            this.cmbType.TabIndex = 5;
            // 
            // cmbCountry
            // 
            this.cmbCountry.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCountry.FormattingEnabled = true;
            this.cmbCountry.Location = new System.Drawing.Point(41, 378);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(261, 34);
            this.cmbCountry.TabIndex = 5;
            // 
            // cmbBrand
            // 
            this.cmbBrand.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBrand.FormattingEnabled = true;
            this.cmbBrand.Location = new System.Drawing.Point(41, 320);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.Size = new System.Drawing.Size(261, 34);
            this.cmbBrand.TabIndex = 5;
            // 
            // cmbGeneric
            // 
            this.cmbGeneric.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGeneric.FormattingEnabled = true;
            this.cmbGeneric.Location = new System.Drawing.Point(41, 261);
            this.cmbGeneric.Name = "cmbGeneric";
            this.cmbGeneric.Size = new System.Drawing.Size(261, 34);
            this.cmbGeneric.TabIndex = 5;
            // 
            // cmbChemical
            // 
            this.cmbChemical.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChemical.FormattingEnabled = true;
            this.cmbChemical.Location = new System.Drawing.Point(41, 195);
            this.cmbChemical.Name = "cmbChemical";
            this.cmbChemical.Size = new System.Drawing.Size(261, 34);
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
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.BackColor = System.Drawing.Color.Transparent;
            this.chkActive.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkActive.Location = new System.Drawing.Point(41, 39);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(72, 30);
            this.chkActive.TabIndex = 3;
            this.chkActive.Text = "Active";
            this.chkActive.UseVisualStyleBackColor = false;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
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
            this.lblType.Location = new System.Drawing.Point(36, 409);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(56, 30);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type :";
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.BackColor = System.Drawing.Color.Transparent;
            this.lblCountry.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.Location = new System.Drawing.Point(36, 353);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(79, 30);
            this.lblCountry.TabIndex = 2;
            this.lblCountry.Text = "Country :";
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandName.Location = new System.Drawing.Point(36, 295);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(112, 30);
            this.lblBrandName.TabIndex = 2;
            this.lblBrandName.Text = "Brand Name :";
            // 
            // txtMedDesc
            // 
            this.txtMedDesc.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMedDesc.Location = new System.Drawing.Point(41, 128);
            this.txtMedDesc.Name = "txtMedDesc";
            this.txtMedDesc.Size = new System.Drawing.Size(261, 36);
            this.txtMedDesc.TabIndex = 3;
            // 
            // lblGenericName
            // 
            this.lblGenericName.AutoSize = true;
            this.lblGenericName.BackColor = System.Drawing.Color.Transparent;
            this.lblGenericName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenericName.Location = new System.Drawing.Point(36, 236);
            this.lblGenericName.Name = "lblGenericName";
            this.lblGenericName.Size = new System.Drawing.Size(122, 30);
            this.lblGenericName.TabIndex = 2;
            this.lblGenericName.Text = "Generic Name :";
            // 
            // lblChemicalName
            // 
            this.lblChemicalName.AutoSize = true;
            this.lblChemicalName.BackColor = System.Drawing.Color.Transparent;
            this.lblChemicalName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChemicalName.Location = new System.Drawing.Point(36, 167);
            this.lblChemicalName.Name = "lblChemicalName";
            this.lblChemicalName.Size = new System.Drawing.Size(135, 30);
            this.lblChemicalName.TabIndex = 2;
            this.lblChemicalName.Text = "Chemical Name :";
            // 
            // lblMedDesp
            // 
            this.lblMedDesp.AutoSize = true;
            this.lblMedDesp.BackColor = System.Drawing.Color.Transparent;
            this.lblMedDesp.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedDesp.Location = new System.Drawing.Point(36, 96);
            this.lblMedDesp.Name = "lblMedDesp";
            this.lblMedDesp.Size = new System.Drawing.Size(238, 30);
            this.lblMedDesp.TabIndex = 2;
            this.lblMedDesp.Text = "Medicine Name ( Description ) :";
            // 
            // cboFreq
            // 
            this.cboFreq.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFreq.FormattingEnabled = true;
            this.cboFreq.IntegralHeight = false;
            this.cboFreq.Location = new System.Drawing.Point(657, 59);
            this.cboFreq.Name = "cboFreq";
            this.cboFreq.Size = new System.Drawing.Size(47, 38);
            this.cboFreq.TabIndex = 4;
            // 
            // txtSpecification
            // 
            this.txtSpecification.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSpecification.Location = new System.Drawing.Point(984, 59);
            this.txtSpecification.Name = "txtSpecification";
            this.txtSpecification.Size = new System.Drawing.Size(185, 36);
            this.txtSpecification.TabIndex = 3;
            // 
            // txtNumOfDay
            // 
            this.txtNumOfDay.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumOfDay.Location = new System.Drawing.Point(787, 59);
            this.txtNumOfDay.Name = "txtNumOfDay";
            this.txtNumOfDay.Size = new System.Drawing.Size(131, 36);
            this.txtNumOfDay.TabIndex = 3;
            // 
            // txtFreq
            // 
            this.txtFreq.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFreq.Location = new System.Drawing.Point(586, 59);
            this.txtFreq.Name = "txtFreq";
            this.txtFreq.Size = new System.Drawing.Size(65, 36);
            this.txtFreq.TabIndex = 3;
            // 
            // txtDose
            // 
            this.txtDose.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDose.Location = new System.Drawing.Point(420, 59);
            this.txtDose.Name = "txtDose";
            this.txtDose.Size = new System.Drawing.Size(126, 36);
            this.txtDose.TabIndex = 3;
            // 
            // txtDesp
            // 
            this.txtDesp.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesp.Location = new System.Drawing.Point(198, 59);
            this.txtDesp.Name = "txtDesp";
            this.txtDesp.Size = new System.Drawing.Size(191, 36);
            this.txtDesp.TabIndex = 3;
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode.Location = new System.Drawing.Point(37, 59);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(128, 36);
            this.txtCode.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(979, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 30);
            this.label6.TabIndex = 2;
            this.label6.Text = "Specification :";
            // 
            // lblNumOfDay
            // 
            this.lblNumOfDay.AutoSize = true;
            this.lblNumOfDay.BackColor = System.Drawing.Color.Transparent;
            this.lblNumOfDay.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumOfDay.Location = new System.Drawing.Point(782, 16);
            this.lblNumOfDay.Name = "lblNumOfDay";
            this.lblNumOfDay.Size = new System.Drawing.Size(109, 30);
            this.lblNumOfDay.TabIndex = 2;
            this.lblNumOfDay.Text = "Num Of Day :";
            // 
            // lblFreq
            // 
            this.lblFreq.AutoSize = true;
            this.lblFreq.BackColor = System.Drawing.Color.Transparent;
            this.lblFreq.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFreq.Location = new System.Drawing.Point(581, 16);
            this.lblFreq.Name = "lblFreq";
            this.lblFreq.Size = new System.Drawing.Size(95, 30);
            this.lblFreq.TabIndex = 2;
            this.lblFreq.Text = "Frequency :";
            // 
            // lblDose
            // 
            this.lblDose.AutoSize = true;
            this.lblDose.BackColor = System.Drawing.Color.Transparent;
            this.lblDose.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDose.Location = new System.Drawing.Point(415, 16);
            this.lblDose.Name = "lblDose";
            this.lblDose.Size = new System.Drawing.Size(56, 30);
            this.lblDose.TabIndex = 2;
            this.lblDose.Text = "Dose :";
            // 
            // lblDes
            // 
            this.lblDes.AutoSize = true;
            this.lblDes.BackColor = System.Drawing.Color.Transparent;
            this.lblDes.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDes.Location = new System.Drawing.Point(193, 16);
            this.lblDes.Name = "lblDes";
            this.lblDes.Size = new System.Drawing.Size(102, 30);
            this.lblDes.TabIndex = 2;
            this.lblDes.Text = "Description :";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.BackColor = System.Drawing.Color.Transparent;
            this.lblCode.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.Location = new System.Drawing.Point(41, 16);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(58, 30);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Code :";
            // 
            // Medication_Browser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 40F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Controls.Add(this.gradientPanel1);
            this.Controls.Add(this.PanelHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 7, 5, 7);
            this.Name = "Medication_Browser";
            this.Text = "Medication_Browser";
            this.PanelHeader.ResumeLayout(false);
            this.PanelHeader.PerformLayout();
            this.gradientPanel1.ResumeLayout(false);
            this.gradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedication)).EndInit();
            this.gradientPanel2.ResumeLayout(false);
            this.gradientPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel PanelHeader;
        private System.Windows.Forms.Label lblMedBrowser;
        private System.Windows.Forms.Label lblClose;
        private System.Windows.Forms.Label lblAdd;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAdd;
        private Controls.GradientPanel gradientPanel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblNumOfDay;
        private System.Windows.Forms.Label lblFreq;
        private System.Windows.Forms.Label lblDose;
        private System.Windows.Forms.Label lblDes;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtDesp;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.ComboBox cboFreq;
        private System.Windows.Forms.TextBox txtFreq;
        private System.Windows.Forms.TextBox txtDose;
        private System.Windows.Forms.TextBox txtSpecification;
        private System.Windows.Forms.TextBox txtNumOfDay;
        private Controls.GradientPanel gradientPanel2;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtMedicineID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtMedicineName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCboChemical;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCboGeneric;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCboBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCboCountry;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCboType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtBd;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtNumOfDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtOd;
    }
}