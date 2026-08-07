
namespace EMR_Win.UI.Setting
{
    partial class Setting_Medicine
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelLeft = new EMR_Win.Controls.GradientPanel();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvAutoID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvMedicineName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBrandName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvChemicalName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Generic_Name = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvCountry = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvDefbd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDefDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDefFreq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDefUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDefNumOfDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDefOD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDefSpecification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvMedicineID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gPanelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).BeginInit();
            this.gPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gPanelLeft
            // 
            this.gPanelLeft.Angle = 90F;
            this.gPanelLeft.Color1 = System.Drawing.Color.White;
            this.gPanelLeft.Color2 = System.Drawing.Color.White;
            this.gPanelLeft.Controls.Add(this.dgvSetup);
            this.gPanelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.gPanelLeft.Location = new System.Drawing.Point(0, 76);
            this.gPanelLeft.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelLeft.Name = "gPanelLeft";
            this.gPanelLeft.Size = new System.Drawing.Size(1441, 574);
            this.gPanelLeft.TabIndex = 1;
            // 
            // dgvSetup
            // 
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 9F);
            this.dgvSetup.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSetup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSetup.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvSetup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvAutoID,
            this.dgvMedicineName,
            this.dgvCode,
            this.dgvBrandName,
            this.dgvChemicalName,
            this.Generic_Name,
            this.dgvCountry,
            this.dgvDefbd,
            this.dgvDefDose,
            this.dgvDefFreq,
            this.dgvDefUnit,
            this.dgvDefNumOfDay,
            this.dgvDefOD,
            this.dgvDefSpecification,
            this.dgvType,
            this.dgvActive,
            this.dgvMedicineID,
            this.dgvUserID,
            this.dgvUpdated});
            this.dgvSetup.Location = new System.Drawing.Point(0, 0);
            this.dgvSetup.Name = "dgvSetup";
            this.dgvSetup.RowHeadersWidth = 51;
            this.dgvSetup.RowTemplate.Height = 24;
            this.dgvSetup.Size = new System.Drawing.Size(1441, 571);
            this.dgvSetup.TabIndex = 0;
            this.dgvSetup.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetup_CellBeginEdit);
            this.dgvSetup.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetup_CellContentClick);
            this.dgvSetup.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetup_CellEndEdit);
            this.dgvSetup.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvSetup_DataError);
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.pictureBox1);
            this.gPanelTop.Controls.Add(this.btnSave);
            this.gPanelTop.Controls.Add(this.btnDelete);
            this.gPanelTop.Controls.Add(this.label1);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(1441, 76);
            this.gPanelTop.TabIndex = 0;
            this.gPanelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.gPanelTop_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Medicine;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(40, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(59, 51);
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(1377, 28);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(42, 33);
            this.btnSave.TabIndex = 29;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(1239, 28);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(42, 33);
            this.btnDelete.TabIndex = 28;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(115, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Medicine";
            // 
            // dgvAutoID
            // 
            this.dgvAutoID.DataPropertyName = "AutoID";
            this.dgvAutoID.HeaderText = "AutoID";
            this.dgvAutoID.MinimumWidth = 6;
            this.dgvAutoID.Name = "dgvAutoID";
            this.dgvAutoID.Visible = false;
            // 
            // dgvMedicineName
            // 
            this.dgvMedicineName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvMedicineName.DataPropertyName = "Medicine_Name";
            this.dgvMedicineName.HeaderText = "NAME";
            this.dgvMedicineName.MinimumWidth = 6;
            this.dgvMedicineName.Name = "dgvMedicineName";
            this.dgvMedicineName.Width = 125;
            // 
            // dgvCode
            // 
            this.dgvCode.DataPropertyName = "Code";
            this.dgvCode.HeaderText = "CODE";
            this.dgvCode.MinimumWidth = 6;
            this.dgvCode.Name = "dgvCode";
            // 
            // dgvBrandName
            // 
            this.dgvBrandName.DataPropertyName = "Brand_Id";
            this.dgvBrandName.HeaderText = "BRAND NAME";
            this.dgvBrandName.MinimumWidth = 6;
            this.dgvBrandName.Name = "dgvBrandName";
            this.dgvBrandName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBrandName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dgvChemicalName
            // 
            this.dgvChemicalName.DataPropertyName = "Chemical_id";
            this.dgvChemicalName.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dgvChemicalName.HeaderText = "CHEMICAL NAME";
            this.dgvChemicalName.MinimumWidth = 6;
            this.dgvChemicalName.Name = "dgvChemicalName";
            this.dgvChemicalName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChemicalName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Generic_Name
            // 
            this.Generic_Name.DataPropertyName = "Generic_id";
            this.Generic_Name.HeaderText = "GENERIC NAME";
            this.Generic_Name.MinimumWidth = 6;
            this.Generic_Name.Name = "Generic_Name";
            this.Generic_Name.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Generic_Name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dgvCountry
            // 
            this.dgvCountry.DataPropertyName = "Country_id";
            this.dgvCountry.HeaderText = "COUNTRY";
            this.dgvCountry.MinimumWidth = 6;
            this.dgvCountry.Name = "dgvCountry";
            this.dgvCountry.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCountry.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dgvDefbd
            // 
            this.dgvDefbd.DataPropertyName = "Def_bd";
            this.dgvDefbd.HeaderText = "DEF : BD";
            this.dgvDefbd.MinimumWidth = 6;
            this.dgvDefbd.Name = "dgvDefbd";
            // 
            // dgvDefDose
            // 
            this.dgvDefDose.DataPropertyName = "Def_Dose";
            this.dgvDefDose.HeaderText = "DEF : DOSE";
            this.dgvDefDose.MinimumWidth = 6;
            this.dgvDefDose.Name = "dgvDefDose";
            // 
            // dgvDefFreq
            // 
            this.dgvDefFreq.DataPropertyName = "Def_Frequency";
            this.dgvDefFreq.HeaderText = "DEF : FREQ:";
            this.dgvDefFreq.MinimumWidth = 6;
            this.dgvDefFreq.Name = "dgvDefFreq";
            // 
            // dgvDefUnit
            // 
            this.dgvDefUnit.DataPropertyName = "Def_Frequency_Unit";
            this.dgvDefUnit.HeaderText = "DEF : UNIT";
            this.dgvDefUnit.MinimumWidth = 6;
            this.dgvDefUnit.Name = "dgvDefUnit";
            // 
            // dgvDefNumOfDay
            // 
            this.dgvDefNumOfDay.DataPropertyName = "Def_NumOfDay";
            this.dgvDefNumOfDay.HeaderText = "DEF : DAY";
            this.dgvDefNumOfDay.MinimumWidth = 6;
            this.dgvDefNumOfDay.Name = "dgvDefNumOfDay";
            // 
            // dgvDefOD
            // 
            this.dgvDefOD.DataPropertyName = "Def_Od";
            this.dgvDefOD.HeaderText = "DEF : OD";
            this.dgvDefOD.MinimumWidth = 6;
            this.dgvDefOD.Name = "dgvDefOD";
            // 
            // dgvDefSpecification
            // 
            this.dgvDefSpecification.DataPropertyName = "Def_Specification";
            this.dgvDefSpecification.HeaderText = "DEF : SPEC:";
            this.dgvDefSpecification.MinimumWidth = 6;
            this.dgvDefSpecification.Name = "dgvDefSpecification";
            // 
            // dgvType
            // 
            this.dgvType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvType.DataPropertyName = "Type_id";
            this.dgvType.HeaderText = "MED : TYPE";
            this.dgvType.MinimumWidth = 6;
            this.dgvType.Name = "dgvType";
            this.dgvType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvType.Width = 125;
            // 
            // dgvActive
            // 
            this.dgvActive.DataPropertyName = "ACTIVE";
            this.dgvActive.HeaderText = "Active";
            this.dgvActive.MinimumWidth = 6;
            this.dgvActive.Name = "dgvActive";
            this.dgvActive.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dgvMedicineID
            // 
            this.dgvMedicineID.DataPropertyName = "Medicine_ID";
            this.dgvMedicineID.HeaderText = "MedicineID";
            this.dgvMedicineID.MinimumWidth = 6;
            this.dgvMedicineID.Name = "dgvMedicineID";
            this.dgvMedicineID.Visible = false;
            // 
            // dgvUserID
            // 
            this.dgvUserID.DataPropertyName = "UserID";
            this.dgvUserID.HeaderText = "UserID";
            this.dgvUserID.MinimumWidth = 6;
            this.dgvUserID.Name = "dgvUserID";
            this.dgvUserID.Visible = false;
            // 
            // dgvUpdated
            // 
            this.dgvUpdated.DataPropertyName = "Updated";
            this.dgvUpdated.HeaderText = "Update";
            this.dgvUpdated.MinimumWidth = 6;
            this.dgvUpdated.Name = "dgvUpdated";
            this.dgvUpdated.Visible = false;
            // 
            // Setting_Medicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1441, 650);
            this.Controls.Add(this.gPanelLeft);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Medicine";
            this.Text = "Medicine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Medicine_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Medicine_Load);
            this.gPanelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).EndInit();
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private System.Windows.Forms.Label label1;
        private Controls.GradientPanel gPanelLeft;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvSetup;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAutoID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMedicineName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCode;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvBrandName;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvChemicalName;
        private System.Windows.Forms.DataGridViewComboBoxColumn Generic_Name;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvCountry;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefbd;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefDose;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefFreq;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefNumOfDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefOD;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDefSpecification;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvType;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvMedicineID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUpdated;
    }
}