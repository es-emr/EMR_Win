namespace EMR_Win.UI
{
    partial class frmMedicationEntry
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelHeader = new EMR_Win.Controls.GradientPanel();
            this.lblClose = new System.Windows.Forms.Label();
            this.lblAdd = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gPanelBody = new EMR_Win.Controls.GradientPanel();
            this.dgvMedication = new System.Windows.Forms.DataGridView();
            this.colMedicationID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedicineID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFrequency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFrequencyUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNumOfDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpecification = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMedicineTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdmissionID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gPanelHeader.SuspendLayout();
            this.gPanelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedication)).BeginInit();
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
            this.gPanelHeader.Controls.Add(this.lblTitle);
            this.gPanelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelHeader.Location = new System.Drawing.Point(0, 0);
            this.gPanelHeader.Name = "gPanelHeader";
            this.gPanelHeader.Size = new System.Drawing.Size(1200, 82);
            this.gPanelHeader.TabIndex = 0;
            // 
            // lblClose
            // 
            this.lblClose.AutoSize = true;
            this.lblClose.BackColor = System.Drawing.Color.Transparent;
            this.lblClose.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClose.Location = new System.Drawing.Point(1095, 24);
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(46, 26);
            this.lblClose.TabIndex = 4;
            this.lblClose.Text = "Close";
            this.lblClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblAdd
            // 
            this.lblAdd.AutoSize = true;
            this.lblAdd.BackColor = System.Drawing.Color.Transparent;
            this.lblAdd.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdd.Location = new System.Drawing.Point(965, 24);
            this.lblAdd.Name = "lblAdd";
            this.lblAdd.Size = new System.Drawing.Size(36, 26);
            this.lblAdd.TabIndex = 3;
            this.lblAdd.Text = "Add";
            this.lblAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(1045, 21);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(42, 34);
            this.btnClose.TabIndex = 2;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::EMR_Win.Properties.Resources.Plus;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(915, 21);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(42, 34);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(22, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(151, 33);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Medication Entry";
            // 
            // gPanelBody
            // 
            this.gPanelBody.Angle = 90F;
            this.gPanelBody.Color1 = System.Drawing.Color.White;
            this.gPanelBody.Color2 = System.Drawing.Color.White;
            this.gPanelBody.Controls.Add(this.dgvMedication);
            this.gPanelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelBody.Location = new System.Drawing.Point(0, 82);
            this.gPanelBody.Name = "gPanelBody";
            this.gPanelBody.Size = new System.Drawing.Size(1200, 568);
            this.gPanelBody.TabIndex = 1;
            // 
            // dgvMedication
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Aquamarine;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.dgvMedication.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMedication.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedication.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedication.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMedicationID,
            this.colMedicineID,
            this.colCode,
            this.colDesp,
            this.colDose,
            this.colFrequency,
            this.colFrequencyUnit,
            this.colNumOfDay,
            this.colSpecification,
            this.colMedicineTypeID,
            this.colPatientID,
            this.colRegNo,
            this.colAdmissionID,
            this.colConsultID,
            this.colDeleted,
            this.colUserID,
            this.colUpdated});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMedication.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMedication.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMedication.Location = new System.Drawing.Point(0, 0);
            this.dgvMedication.Name = "dgvMedication";
            this.dgvMedication.RowHeadersWidth = 51;
            this.dgvMedication.RowTemplate.Height = 28;
            this.dgvMedication.Size = new System.Drawing.Size(1200, 568);
            this.dgvMedication.TabIndex = 0;
            // 
            // colMedicationID
            // 
            this.colMedicationID.DataPropertyName = "MedicationID";
            this.colMedicationID.HeaderText = "MedicationID";
            this.colMedicationID.Name = "colMedicationID";
            this.colMedicationID.Visible = false;
            // 
            // colMedicineID
            // 
            this.colMedicineID.DataPropertyName = "MedicineID";
            this.colMedicineID.HeaderText = "MedicineID";
            this.colMedicineID.Name = "colMedicineID";
            this.colMedicineID.Visible = false;
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "Code";
            this.colCode.HeaderText = "Code";
            this.colCode.Name = "colCode";
            // 
            // colDesp
            // 
            this.colDesp.DataPropertyName = "Desp";
            this.colDesp.HeaderText = "Description";
            this.colDesp.Name = "colDesp";
            // 
            // colDose
            // 
            this.colDose.DataPropertyName = "Dose";
            this.colDose.HeaderText = "Dose";
            this.colDose.Name = "colDose";
            // 
            // colFrequency
            // 
            this.colFrequency.DataPropertyName = "Frequency";
            this.colFrequency.HeaderText = "Frequency";
            this.colFrequency.Name = "colFrequency";
            // 
            // colFrequencyUnit
            // 
            this.colFrequencyUnit.DataPropertyName = "Frequency_Unit";
            this.colFrequencyUnit.HeaderText = "Frequency Unit";
            this.colFrequencyUnit.Name = "colFrequencyUnit";
            // 
            // colNumOfDay
            // 
            this.colNumOfDay.DataPropertyName = "NumOfDay";
            this.colNumOfDay.HeaderText = "Num Of Day";
            this.colNumOfDay.Name = "colNumOfDay";
            // 
            // colSpecification
            // 
            this.colSpecification.DataPropertyName = "Specification";
            this.colSpecification.HeaderText = "Specification";
            this.colSpecification.Name = "colSpecification";
            // 
            // colMedicineTypeID
            // 
            this.colMedicineTypeID.DataPropertyName = "Medicine_Type_ID";
            this.colMedicineTypeID.HeaderText = "Medicine_Type_ID";
            this.colMedicineTypeID.Name = "colMedicineTypeID";
            this.colMedicineTypeID.Visible = false;
            // 
            // colPatientID
            // 
            this.colPatientID.DataPropertyName = "PatientID";
            this.colPatientID.HeaderText = "PatientID";
            this.colPatientID.Name = "colPatientID";
            this.colPatientID.Visible = false;
            // 
            // colRegNo
            // 
            this.colRegNo.DataPropertyName = "RegNo";
            this.colRegNo.HeaderText = "RegNo";
            this.colRegNo.Name = "colRegNo";
            this.colRegNo.Visible = false;
            // 
            // colAdmissionID
            // 
            this.colAdmissionID.DataPropertyName = "AdmissionID";
            this.colAdmissionID.HeaderText = "AdmissionID";
            this.colAdmissionID.Name = "colAdmissionID";
            this.colAdmissionID.Visible = false;
            // 
            // colConsultID
            // 
            this.colConsultID.DataPropertyName = "ConsultID";
            this.colConsultID.HeaderText = "ConsultID";
            this.colConsultID.Name = "colConsultID";
            this.colConsultID.Visible = false;
            // 
            // colDeleted
            // 
            this.colDeleted.DataPropertyName = "Deleted";
            this.colDeleted.HeaderText = "Deleted";
            this.colDeleted.Name = "colDeleted";
            this.colDeleted.Visible = false;
            // 
            // colUserID
            // 
            this.colUserID.DataPropertyName = "UserID";
            this.colUserID.HeaderText = "UserID";
            this.colUserID.Name = "colUserID";
            this.colUserID.Visible = false;
            // 
            // colUpdated
            // 
            this.colUpdated.DataPropertyName = "Updated";
            this.colUpdated.HeaderText = "Updated";
            this.colUpdated.Name = "colUpdated";
            this.colUpdated.Visible = false;
            // 
            // frmMedicationEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.gPanelBody);
            this.Controls.Add(this.gPanelHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.Name = "frmMedicationEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Medication Entry";
            this.Load += new System.EventHandler(this.frmMedicationEntry_Load);
            this.gPanelHeader.ResumeLayout(false);
            this.gPanelHeader.PerformLayout();
            this.gPanelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedication)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblAdd;
        private System.Windows.Forms.Label lblClose;
        private Controls.GradientPanel gPanelBody;
        private System.Windows.Forms.DataGridView dgvMedication;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicationID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicineID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDesp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrequency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrequencyUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumOfDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpecification;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMedicineTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAdmissionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdated;
    }
}