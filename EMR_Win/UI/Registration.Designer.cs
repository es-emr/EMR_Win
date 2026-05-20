
namespace EMR_Win.UI
{
    partial class Registration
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnSaveClose = new System.Windows.Forms.Button();
            this.lblNew = new System.Windows.Forms.Label();
            this.lblDelete = new System.Windows.Forms.Label();
            this.lblPrint = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lblSaveClose = new System.Windows.Forms.Label();
            this.picPatient = new System.Windows.Forms.PictureBox();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.lblUniqueCode = new System.Windows.Forms.Label();
            this.lblUPregNo = new System.Windows.Forms.Label();
            this.lblAdmissionNo = new System.Windows.Forms.Label();
            this.lblRegDate = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.txtRegNo = new System.Windows.Forms.TextBox();
            this.txtUniqueCode = new System.Windows.Forms.TextBox();
            this.txtAdmissionNo = new System.Windows.Forms.TextBox();
            this.txtUPregNo = new System.Windows.Forms.TextBox();
            this.dtRegDate = new System.Windows.Forms.DateTimePicker();
            this.cboDoctor = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatient)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cboDoctor);
            this.panel1.Controls.Add(this.dtRegDate);
            this.panel1.Controls.Add(this.txtUPregNo);
            this.panel1.Controls.Add(this.txtAdmissionNo);
            this.panel1.Controls.Add(this.txtUniqueCode);
            this.panel1.Controls.Add(this.txtRegNo);
            this.panel1.Controls.Add(this.picPatient);
            this.panel1.Controls.Add(this.lblDoctor);
            this.panel1.Controls.Add(this.lblRegDate);
            this.panel1.Controls.Add(this.lblAdmissionNo);
            this.panel1.Controls.Add(this.lblUPregNo);
            this.panel1.Controls.Add(this.lblUniqueCode);
            this.panel1.Controls.Add(this.lblRegNo);
            this.panel1.Location = new System.Drawing.Point(-4, 125);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1556, 120);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(39, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "Registeration";
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.Transparent;
            this.btnNew.BackgroundImage = global::EMR_Win.Properties.Resources.New;
            this.btnNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.Location = new System.Drawing.Point(518, 35);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(50, 34);
            this.btnNew.TabIndex = 2;
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(713, 31);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(50, 35);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.Transparent;
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintBlue;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Location = new System.Drawing.Point(918, 31);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(50, 35);
            this.btnPrint.TabIndex = 2;
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.Transparent;
            this.btnHistory.BackgroundImage = global::EMR_Win.Properties.Resources.History;
            this.btnHistory.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Location = new System.Drawing.Point(1107, 31);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(50, 35);
            this.btnHistory.TabIndex = 2;
            this.btnHistory.UseVisualStyleBackColor = false;
            // 
            // btnSaveClose
            // 
            this.btnSaveClose.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnSaveClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveClose.FlatAppearance.BorderSize = 0;
            this.btnSaveClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveClose.Location = new System.Drawing.Point(1306, 31);
            this.btnSaveClose.Name = "btnSaveClose";
            this.btnSaveClose.Size = new System.Drawing.Size(50, 35);
            this.btnSaveClose.TabIndex = 2;
            this.btnSaveClose.UseVisualStyleBackColor = false;
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblNew.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblNew.Location = new System.Drawing.Point(591, 35);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(50, 33);
            this.lblNew.TabIndex = 1;
            this.lblNew.Text = "New";
            this.lblNew.UseMnemonic = false;
            // 
            // lblDelete
            // 
            this.lblDelete.AutoSize = true;
            this.lblDelete.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblDelete.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDelete.Location = new System.Drawing.Point(778, 35);
            this.lblDelete.Name = "lblDelete";
            this.lblDelete.Size = new System.Drawing.Size(65, 33);
            this.lblDelete.TabIndex = 1;
            this.lblDelete.Text = "Delete";
            this.lblDelete.UseMnemonic = false;
            // 
            // lblPrint
            // 
            this.lblPrint.AutoSize = true;
            this.lblPrint.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblPrint.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPrint.Location = new System.Drawing.Point(995, 35);
            this.lblPrint.Name = "lblPrint";
            this.lblPrint.Size = new System.Drawing.Size(54, 33);
            this.lblPrint.TabIndex = 1;
            this.lblPrint.Text = "Print";
            this.lblPrint.UseMnemonic = false;
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblHistory.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblHistory.Location = new System.Drawing.Point(1180, 35);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(72, 33);
            this.lblHistory.TabIndex = 1;
            this.lblHistory.Text = "History";
            this.lblHistory.UseMnemonic = false;
            // 
            // lblSaveClose
            // 
            this.lblSaveClose.AutoSize = true;
            this.lblSaveClose.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblSaveClose.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSaveClose.Location = new System.Drawing.Point(1375, 35);
            this.lblSaveClose.Name = "lblSaveClose";
            this.lblSaveClose.Size = new System.Drawing.Size(113, 33);
            this.lblSaveClose.TabIndex = 1;
            this.lblSaveClose.Text = "Save / Close";
            this.lblSaveClose.UseMnemonic = false;
            // 
            // picPatient
            // 
            this.picPatient.BackgroundImage = global::EMR_Win.Properties.Resources.Patient_Female;
            this.picPatient.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picPatient.Location = new System.Drawing.Point(70, 15);
            this.picPatient.Name = "picPatient";
            this.picPatient.Size = new System.Drawing.Size(100, 85);
            this.picPatient.TabIndex = 0;
            this.picPatient.TabStop = false;
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblRegNo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRegNo.Location = new System.Drawing.Point(243, 15);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(146, 33);
            this.lblRegNo.TabIndex = 1;
            this.lblRegNo.Text = "Reg No.            #";
            this.lblRegNo.UseMnemonic = false;
            // 
            // lblUniqueCode
            // 
            this.lblUniqueCode.AutoSize = true;
            this.lblUniqueCode.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblUniqueCode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblUniqueCode.Location = new System.Drawing.Point(243, 67);
            this.lblUniqueCode.Name = "lblUniqueCode";
            this.lblUniqueCode.Size = new System.Drawing.Size(146, 33);
            this.lblUniqueCode.TabIndex = 1;
            this.lblUniqueCode.Text = "Unique Code    #";
            this.lblUniqueCode.UseMnemonic = false;
            // 
            // lblUPregNo
            // 
            this.lblUPregNo.AutoSize = true;
            this.lblUPregNo.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblUPregNo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblUPregNo.Location = new System.Drawing.Point(664, 15);
            this.lblUPregNo.Name = "lblUPregNo";
            this.lblUPregNo.Size = new System.Drawing.Size(150, 33);
            this.lblUPregNo.TabIndex = 1;
            this.lblUPregNo.Text = "U Preg No.        #";
            this.lblUPregNo.UseMnemonic = false;
            // 
            // lblAdmissionNo
            // 
            this.lblAdmissionNo.AutoSize = true;
            this.lblAdmissionNo.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblAdmissionNo.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblAdmissionNo.Location = new System.Drawing.Point(664, 67);
            this.lblAdmissionNo.Name = "lblAdmissionNo";
            this.lblAdmissionNo.Size = new System.Drawing.Size(149, 33);
            this.lblAdmissionNo.TabIndex = 1;
            this.lblAdmissionNo.Text = "Admission No.  #";
            this.lblAdmissionNo.UseMnemonic = false;
            // 
            // lblRegDate
            // 
            this.lblRegDate.AutoSize = true;
            this.lblRegDate.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblRegDate.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblRegDate.Location = new System.Drawing.Point(1094, 15);
            this.lblRegDate.Name = "lblRegDate";
            this.lblRegDate.Size = new System.Drawing.Size(87, 33);
            this.lblRegDate.TabIndex = 1;
            this.lblRegDate.Text = "Reg Date";
            this.lblRegDate.UseMnemonic = false;
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblDoctor.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDoctor.Location = new System.Drawing.Point(1094, 67);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(69, 33);
            this.lblDoctor.TabIndex = 1;
            this.lblDoctor.Text = "Doctor";
            this.lblDoctor.UseMnemonic = false;
            // 
            // txtRegNo
            // 
            this.txtRegNo.Location = new System.Drawing.Point(411, 18);
            this.txtRegNo.Name = "txtRegNo";
            this.txtRegNo.Size = new System.Drawing.Size(201, 30);
            this.txtRegNo.TabIndex = 2;
            // 
            // txtUniqueCode
            // 
            this.txtUniqueCode.Location = new System.Drawing.Point(411, 67);
            this.txtUniqueCode.Name = "txtUniqueCode";
            this.txtUniqueCode.Size = new System.Drawing.Size(201, 30);
            this.txtUniqueCode.TabIndex = 2;
            // 
            // txtAdmissionNo
            // 
            this.txtAdmissionNo.Location = new System.Drawing.Point(834, 67);
            this.txtAdmissionNo.Name = "txtAdmissionNo";
            this.txtAdmissionNo.Size = new System.Drawing.Size(201, 30);
            this.txtAdmissionNo.TabIndex = 2;
            // 
            // txtUPregNo
            // 
            this.txtUPregNo.Location = new System.Drawing.Point(834, 18);
            this.txtUPregNo.Name = "txtUPregNo";
            this.txtUPregNo.Size = new System.Drawing.Size(201, 30);
            this.txtUPregNo.TabIndex = 2;
            // 
            // dtRegDate
            // 
            this.dtRegDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRegDate.Location = new System.Drawing.Point(1211, 18);
            this.dtRegDate.MaxDate = new System.DateTime(2026, 5, 20, 0, 0, 0, 0);
            this.dtRegDate.Name = "dtRegDate";
            this.dtRegDate.Size = new System.Drawing.Size(281, 30);
            this.dtRegDate.TabIndex = 3;
            this.dtRegDate.Value = new System.DateTime(2026, 5, 20, 0, 0, 0, 0);
            // 
            // cboDoctor
            // 
            this.cboDoctor.FormattingEnabled = true;
            this.cboDoctor.Location = new System.Drawing.Point(1211, 71);
            this.cboDoctor.Name = "cboDoctor";
            this.cboDoctor.Size = new System.Drawing.Size(217, 30);
            this.cboDoctor.TabIndex = 4;
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1550, 1055);
            this.Controls.Add(this.btnSaveClose);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.lblSaveClose);
            this.Controls.Add(this.lblHistory);
            this.Controls.Add(this.lblPrint);
            this.Controls.Add(this.lblDelete);
            this.Controls.Add(this.lblNew);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Registration";
            this.Text = "Registration";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatient)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnSaveClose;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label lblDelete;
        private System.Windows.Forms.Label lblPrint;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.Label lblSaveClose;
        private System.Windows.Forms.PictureBox picPatient;
        private System.Windows.Forms.Label lblAdmissionNo;
        private System.Windows.Forms.Label lblUPregNo;
        private System.Windows.Forms.Label lblUniqueCode;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblRegDate;
        public System.Windows.Forms.TextBox txtUPregNo;
        public System.Windows.Forms.TextBox txtAdmissionNo;
        public System.Windows.Forms.TextBox txtUniqueCode;
        public System.Windows.Forms.TextBox txtRegNo;
        private System.Windows.Forms.DateTimePicker dtRegDate;
        private System.Windows.Forms.ComboBox cboDoctor;
    }
}