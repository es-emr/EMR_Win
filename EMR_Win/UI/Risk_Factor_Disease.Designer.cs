
namespace EMR_Win.UI
{
    partial class Risk_Factor_Disease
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
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.btnSaveClose = new System.Windows.Forms.Button();
            this.lblSaveClose = new System.Windows.Forms.Label();
            this.lblPrevHis = new System.Windows.Forms.Label();
            this.gPanelLeft = new EMR_Win.Controls.GradientPanel();
            this.chkListLeft = new System.Windows.Forms.CheckedListBox();
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.dgvExam = new System.Windows.Forms.DataGridView();
            this.dgvETxtPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtExamID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtExamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvEChkNA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvEChkNor = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvEChkAbn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvETxtDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvETxtRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtDiseaseID = new System.Windows.Forms.TextBox();
            this.txtExamID = new System.Windows.Forms.TextBox();
            this.gPanelTop.SuspendLayout();
            this.gPanelLeft.SuspendLayout();
            this.gPanelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExam)).BeginInit();
            this.SuspendLayout();
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.btnSaveClose);
            this.gPanelTop.Controls.Add(this.lblSaveClose);
            this.gPanelTop.Controls.Add(this.lblPrevHis);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(1232, 100);
            this.gPanelTop.TabIndex = 0;
            // 
            // btnSaveClose
            // 
            this.btnSaveClose.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnSaveClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveClose.FlatAppearance.BorderSize = 0;
            this.btnSaveClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveClose.Location = new System.Drawing.Point(1032, 30);
            this.btnSaveClose.Name = "btnSaveClose";
            this.btnSaveClose.Size = new System.Drawing.Size(50, 35);
            this.btnSaveClose.TabIndex = 4;
            this.btnSaveClose.UseVisualStyleBackColor = false;
            this.btnSaveClose.Click += new System.EventHandler(this.btnSaveClose_Click);
            // 
            // lblSaveClose
            // 
            this.lblSaveClose.AutoSize = true;
            this.lblSaveClose.BackColor = System.Drawing.Color.Transparent;
            this.lblSaveClose.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblSaveClose.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSaveClose.Location = new System.Drawing.Point(1101, 34);
            this.lblSaveClose.Name = "lblSaveClose";
            this.lblSaveClose.Size = new System.Drawing.Size(113, 33);
            this.lblSaveClose.TabIndex = 3;
            this.lblSaveClose.Text = "Save / Close";
            this.lblSaveClose.UseMnemonic = false;
            // 
            // lblPrevHis
            // 
            this.lblPrevHis.AutoSize = true;
            this.lblPrevHis.BackColor = System.Drawing.Color.Transparent;
            this.lblPrevHis.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrevHis.ForeColor = System.Drawing.Color.Green;
            this.lblPrevHis.Location = new System.Drawing.Point(33, 30);
            this.lblPrevHis.Name = "lblPrevHis";
            this.lblPrevHis.Size = new System.Drawing.Size(196, 38);
            this.lblPrevHis.TabIndex = 1;
            this.lblPrevHis.Text = "Risk Factor Disease";
            // 
            // gPanelLeft
            // 
            this.gPanelLeft.Angle = 90F;
            this.gPanelLeft.Color1 = System.Drawing.Color.White;
            this.gPanelLeft.Color2 = System.Drawing.Color.White;
            this.gPanelLeft.Controls.Add(this.chkListLeft);
            this.gPanelLeft.Controls.Add(this.txtExamID);
            this.gPanelLeft.Controls.Add(this.txtDiseaseID);
            this.gPanelLeft.Controls.Add(this.txtPatientID);
            this.gPanelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.gPanelLeft.Location = new System.Drawing.Point(0, 100);
            this.gPanelLeft.Name = "gPanelLeft";
            this.gPanelLeft.Size = new System.Drawing.Size(300, 614);
            this.gPanelLeft.TabIndex = 1;
            // 
            // chkListLeft
            // 
            this.chkListLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkListLeft.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkListLeft.FormattingEnabled = true;
            this.chkListLeft.Location = new System.Drawing.Point(0, 0);
            this.chkListLeft.Name = "chkListLeft";
            this.chkListLeft.Size = new System.Drawing.Size(300, 614);
            this.chkListLeft.TabIndex = 0;
            this.chkListLeft.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.chkListLeft_ItemCheck);
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.dgvExam);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(300, 100);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(932, 614);
            this.gPanelFill.TabIndex = 2;
            // 
            // dgvExam
            // 
            this.dgvExam.AllowUserToAddRows = false;
            this.dgvExam.AllowUserToDeleteRows = false;
            this.dgvExam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvETxtPatientID,
            this.dgvETxtConsultID,
            this.dgvETxtUserID,
            this.dgvETxtUpdated,
            this.dgvETxtExamID,
            this.dgvETxtExamName,
            this.dgvEChkNA,
            this.dgvEChkNor,
            this.dgvEChkAbn,
            this.dgvETxtDate,
            this.dgvETxtNote,
            this.dgvETxtRemark});
            this.dgvExam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExam.Location = new System.Drawing.Point(0, 0);
            this.dgvExam.Name = "dgvExam";
            this.dgvExam.RowHeadersWidth = 51;
            this.dgvExam.RowTemplate.Height = 24;
            this.dgvExam.Size = new System.Drawing.Size(932, 614);
            this.dgvExam.TabIndex = 0;
            // 
            // dgvETxtPatientID
            // 
            this.dgvETxtPatientID.DataPropertyName = "PatientID";
            this.dgvETxtPatientID.HeaderText = "PatientID";
            this.dgvETxtPatientID.MinimumWidth = 6;
            this.dgvETxtPatientID.Name = "dgvETxtPatientID";
            this.dgvETxtPatientID.Visible = false;
            this.dgvETxtPatientID.Width = 125;
            // 
            // dgvETxtConsultID
            // 
            this.dgvETxtConsultID.DataPropertyName = "ConsultID";
            this.dgvETxtConsultID.HeaderText = "ConsultID";
            this.dgvETxtConsultID.MinimumWidth = 6;
            this.dgvETxtConsultID.Name = "dgvETxtConsultID";
            this.dgvETxtConsultID.Visible = false;
            this.dgvETxtConsultID.Width = 125;
            // 
            // dgvETxtUserID
            // 
            this.dgvETxtUserID.DataPropertyName = "UserID";
            this.dgvETxtUserID.HeaderText = "UserID";
            this.dgvETxtUserID.MinimumWidth = 6;
            this.dgvETxtUserID.Name = "dgvETxtUserID";
            this.dgvETxtUserID.Visible = false;
            this.dgvETxtUserID.Width = 125;
            // 
            // dgvETxtUpdated
            // 
            this.dgvETxtUpdated.DataPropertyName = "Updated";
            this.dgvETxtUpdated.HeaderText = "Updated";
            this.dgvETxtUpdated.MinimumWidth = 6;
            this.dgvETxtUpdated.Name = "dgvETxtUpdated";
            this.dgvETxtUpdated.Visible = false;
            this.dgvETxtUpdated.Width = 125;
            // 
            // dgvETxtExamID
            // 
            this.dgvETxtExamID.DataPropertyName = "ExamID";
            this.dgvETxtExamID.HeaderText = "ExamID";
            this.dgvETxtExamID.MinimumWidth = 6;
            this.dgvETxtExamID.Name = "dgvETxtExamID";
            this.dgvETxtExamID.Visible = false;
            this.dgvETxtExamID.Width = 125;
            // 
            // dgvETxtExamName
            // 
            this.dgvETxtExamName.DataPropertyName = "ExamName";
            this.dgvETxtExamName.HeaderText = "Exam";
            this.dgvETxtExamName.MinimumWidth = 6;
            this.dgvETxtExamName.Name = "dgvETxtExamName";
            this.dgvETxtExamName.Width = 125;
            // 
            // dgvEChkNA
            // 
            this.dgvEChkNA.DataPropertyName = "NA";
            this.dgvEChkNA.HeaderText = "N/A";
            this.dgvEChkNA.MinimumWidth = 6;
            this.dgvEChkNA.Name = "dgvEChkNA";
            this.dgvEChkNA.Width = 125;
            // 
            // dgvEChkNor
            // 
            this.dgvEChkNor.DataPropertyName = "Nor";
            this.dgvEChkNor.HeaderText = "Nor";
            this.dgvEChkNor.MinimumWidth = 6;
            this.dgvEChkNor.Name = "dgvEChkNor";
            this.dgvEChkNor.Width = 125;
            // 
            // dgvEChkAbn
            // 
            this.dgvEChkAbn.DataPropertyName = "Abn";
            this.dgvEChkAbn.HeaderText = "Abn";
            this.dgvEChkAbn.MinimumWidth = 6;
            this.dgvEChkAbn.Name = "dgvEChkAbn";
            this.dgvEChkAbn.Width = 125;
            // 
            // dgvETxtDate
            // 
            this.dgvETxtDate.DataPropertyName = "Date";
            this.dgvETxtDate.HeaderText = "Date";
            this.dgvETxtDate.MinimumWidth = 6;
            this.dgvETxtDate.Name = "dgvETxtDate";
            this.dgvETxtDate.Width = 125;
            // 
            // dgvETxtNote
            // 
            this.dgvETxtNote.DataPropertyName = "Note";
            this.dgvETxtNote.HeaderText = "Notes";
            this.dgvETxtNote.MinimumWidth = 6;
            this.dgvETxtNote.Name = "dgvETxtNote";
            this.dgvETxtNote.Width = 125;
            // 
            // dgvETxtRemark
            // 
            this.dgvETxtRemark.DataPropertyName = "Remark";
            this.dgvETxtRemark.HeaderText = "Remark";
            this.dgvETxtRemark.MinimumWidth = 6;
            this.dgvETxtRemark.Name = "dgvETxtRemark";
            this.dgvETxtRemark.Width = 125;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(89, 152);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(29, 22);
            this.txtPatientID.TabIndex = 5;
            // 
            // txtDiseaseID
            // 
            this.txtDiseaseID.Location = new System.Drawing.Point(124, 152);
            this.txtDiseaseID.Name = "txtDiseaseID";
            this.txtDiseaseID.Size = new System.Drawing.Size(29, 22);
            this.txtDiseaseID.TabIndex = 6;
            // 
            // txtExamID
            // 
            this.txtExamID.Location = new System.Drawing.Point(159, 152);
            this.txtExamID.Name = "txtExamID";
            this.txtExamID.Size = new System.Drawing.Size(29, 22);
            this.txtExamID.TabIndex = 7;
            // 
            // Risk_Factor_Disease
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1232, 714);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelLeft);
            this.Controls.Add(this.gPanelTop);
            this.Name = "Risk_Factor_Disease";
            this.Text = "Risk Factor Disease";
            this.Load += new System.EventHandler(this.Risk_Factor_Disease_Load);
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            this.gPanelLeft.ResumeLayout(false);
            this.gPanelLeft.PerformLayout();
            this.gPanelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExam)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private Controls.GradientPanel gPanelLeft;
        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.Label lblPrevHis;
        private System.Windows.Forms.CheckedListBox chkListLeft;
        private System.Windows.Forms.DataGridView dgvExam;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtUpdated;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtExamID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtExamName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvEChkNA;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvEChkNor;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvEChkAbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvETxtRemark;
        private System.Windows.Forms.Button btnSaveClose;
        private System.Windows.Forms.Label lblSaveClose;
        private System.Windows.Forms.TextBox txtExamID;
        private System.Windows.Forms.TextBox txtDiseaseID;
        private System.Windows.Forms.TextBox txtPatientID;
    }
}