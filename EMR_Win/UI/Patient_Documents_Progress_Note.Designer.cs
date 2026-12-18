
namespace EMR_Win.UI
{
    partial class Patient_Documents_Progress_Note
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
            this.gradientPanelHeader = new EMR_Win.Controls.GradientPanel();
            this.txtPatientBedNo = new System.Windows.Forms.TextBox();
            this.txtPatientRegNo = new System.Windows.Forms.TextBox();
            this.txtAdmissionID = new System.Windows.Forms.TextBox();
            this.cboANSpecialIncharge = new System.Windows.Forms.ComboBox();
            this.cboANAdmittedBy = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSaveAn = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.lblANSpecialIncharge = new System.Windows.Forms.Label();
            this.lblRegNoTitle = new System.Windows.Forms.Label();
            this.lblBedNoTitle = new System.Windows.Forms.Label();
            this.lblAdmNo = new System.Windows.Forms.Label();
            this.lblANAdmittedBy = new System.Windows.Forms.Label();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.gradientPanelBody = new EMR_Win.Controls.GradientPanel();
            this.lblFinding = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.dtTime = new System.Windows.Forms.DateTimePicker();
            this.richTextBoxPNFinding = new System.Windows.Forms.RichTextBox();
            this.cboPNSeenBy = new System.Windows.Forms.ComboBox();
            this.txtPNSeenBy = new System.Windows.Forms.TextBox();
            this.gradientPanelHeader.SuspendLayout();
            this.gradientPanelBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // gradientPanelHeader
            // 
            this.gradientPanelHeader.Angle = 90F;
            this.gradientPanelHeader.Color1 = System.Drawing.Color.White;
            this.gradientPanelHeader.Color2 = System.Drawing.Color.White;
            this.gradientPanelHeader.Controls.Add(this.dtTime);
            this.gradientPanelHeader.Controls.Add(this.dtDate);
            this.gradientPanelHeader.Controls.Add(this.txtPatientBedNo);
            this.gradientPanelHeader.Controls.Add(this.txtPatientRegNo);
            this.gradientPanelHeader.Controls.Add(this.txtAdmissionID);
            this.gradientPanelHeader.Controls.Add(this.cboANSpecialIncharge);
            this.gradientPanelHeader.Controls.Add(this.cboANAdmittedBy);
            this.gradientPanelHeader.Controls.Add(this.btnClose);
            this.gradientPanelHeader.Controls.Add(this.btnPrint);
            this.gradientPanelHeader.Controls.Add(this.btnDelete);
            this.gradientPanelHeader.Controls.Add(this.btnSaveAn);
            this.gradientPanelHeader.Controls.Add(this.btnNew);
            this.gradientPanelHeader.Controls.Add(this.lblDateTime);
            this.gradientPanelHeader.Controls.Add(this.lblANSpecialIncharge);
            this.gradientPanelHeader.Controls.Add(this.lblRegNoTitle);
            this.gradientPanelHeader.Controls.Add(this.lblBedNoTitle);
            this.gradientPanelHeader.Controls.Add(this.lblAdmNo);
            this.gradientPanelHeader.Controls.Add(this.lblANAdmittedBy);
            this.gradientPanelHeader.Controls.Add(this.txtDocID);
            this.gradientPanelHeader.Location = new System.Drawing.Point(2, 2);
            this.gradientPanelHeader.Name = "gradientPanelHeader";
            this.gradientPanelHeader.Size = new System.Drawing.Size(1460, 154);
            this.gradientPanelHeader.TabIndex = 1;
            // 
            // txtPatientBedNo
            // 
            this.txtPatientBedNo.Location = new System.Drawing.Point(707, 68);
            this.txtPatientBedNo.Multiline = true;
            this.txtPatientBedNo.Name = "txtPatientBedNo";
            this.txtPatientBedNo.Size = new System.Drawing.Size(272, 23);
            this.txtPatientBedNo.TabIndex = 5;
            // 
            // txtPatientRegNo
            // 
            this.txtPatientRegNo.Location = new System.Drawing.Point(707, 38);
            this.txtPatientRegNo.Multiline = true;
            this.txtPatientRegNo.Name = "txtPatientRegNo";
            this.txtPatientRegNo.Size = new System.Drawing.Size(272, 26);
            this.txtPatientRegNo.TabIndex = 5;
            // 
            // txtAdmissionID
            // 
            this.txtAdmissionID.Location = new System.Drawing.Point(707, 7);
            this.txtAdmissionID.Multiline = true;
            this.txtAdmissionID.Name = "txtAdmissionID";
            this.txtAdmissionID.Size = new System.Drawing.Size(272, 29);
            this.txtAdmissionID.TabIndex = 5;
            // 
            // cboANSpecialIncharge
            // 
            this.cboANSpecialIncharge.FormattingEnabled = true;
            this.cboANSpecialIncharge.Location = new System.Drawing.Point(229, 56);
            this.cboANSpecialIncharge.Name = "cboANSpecialIncharge";
            this.cboANSpecialIncharge.Size = new System.Drawing.Size(306, 30);
            this.cboANSpecialIncharge.TabIndex = 4;
            // 
            // cboANAdmittedBy
            // 
            this.cboANAdmittedBy.FormattingEnabled = true;
            this.cboANAdmittedBy.Location = new System.Drawing.Point(229, 4);
            this.cboANAdmittedBy.Name = "cboANAdmittedBy";
            this.cboANAdmittedBy.Size = new System.Drawing.Size(306, 30);
            this.cboANAdmittedBy.TabIndex = 4;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.Location = new System.Drawing.Point(1381, 21);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(59, 44);
            this.btnClose.TabIndex = 3;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintWhite;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrint.Location = new System.Drawing.Point(1290, 21);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(59, 44);
            this.btnPrint.TabIndex = 3;
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.delete_bin_red;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.Location = new System.Drawing.Point(1198, 20);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(59, 44);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSaveAn
            // 
            this.btnSaveAn.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSaveAn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveAn.Location = new System.Drawing.Point(1125, 20);
            this.btnSaveAn.Name = "btnSaveAn";
            this.btnSaveAn.Size = new System.Drawing.Size(59, 44);
            this.btnSaveAn.TabIndex = 3;
            this.btnSaveAn.UseVisualStyleBackColor = true;
            this.btnSaveAn.Click += new System.EventHandler(this.btnSaveAn_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackgroundImage = global::EMR_Win.Properties.Resources.New;
            this.btnNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNew.Location = new System.Drawing.Point(1043, 20);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(59, 44);
            this.btnNew.TabIndex = 3;
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // lblANSpecialIncharge
            // 
            this.lblANSpecialIncharge.AutoSize = true;
            this.lblANSpecialIncharge.BackColor = System.Drawing.SystemColors.Window;
            this.lblANSpecialIncharge.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblANSpecialIncharge.Location = new System.Drawing.Point(66, 64);
            this.lblANSpecialIncharge.Name = "lblANSpecialIncharge";
            this.lblANSpecialIncharge.Size = new System.Drawing.Size(135, 30);
            this.lblANSpecialIncharge.TabIndex = 2;
            this.lblANSpecialIncharge.Text = "Special Incharge:";
            // 
            // lblRegNoTitle
            // 
            this.lblRegNoTitle.AutoSize = true;
            this.lblRegNoTitle.BackColor = System.Drawing.SystemColors.Window;
            this.lblRegNoTitle.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNoTitle.Location = new System.Drawing.Point(623, 35);
            this.lblRegNoTitle.Name = "lblRegNoTitle";
            this.lblRegNoTitle.Size = new System.Drawing.Size(78, 30);
            this.lblRegNoTitle.TabIndex = 2;
            this.lblRegNoTitle.Text = "Reg No. :";
            // 
            // lblBedNoTitle
            // 
            this.lblBedNoTitle.AutoSize = true;
            this.lblBedNoTitle.BackColor = System.Drawing.SystemColors.Window;
            this.lblBedNoTitle.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBedNoTitle.Location = new System.Drawing.Point(623, 64);
            this.lblBedNoTitle.Name = "lblBedNoTitle";
            this.lblBedNoTitle.Size = new System.Drawing.Size(78, 30);
            this.lblBedNoTitle.TabIndex = 2;
            this.lblBedNoTitle.Text = "Bed No. :";
            // 
            // lblAdmNo
            // 
            this.lblAdmNo.AutoSize = true;
            this.lblAdmNo.BackColor = System.Drawing.SystemColors.Window;
            this.lblAdmNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdmNo.Location = new System.Drawing.Point(623, 5);
            this.lblAdmNo.Name = "lblAdmNo";
            this.lblAdmNo.Size = new System.Drawing.Size(79, 30);
            this.lblAdmNo.TabIndex = 2;
            this.lblAdmNo.Text = "Adm No :";
            // 
            // lblANAdmittedBy
            // 
            this.lblANAdmittedBy.AutoSize = true;
            this.lblANAdmittedBy.BackColor = System.Drawing.SystemColors.Window;
            this.lblANAdmittedBy.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblANAdmittedBy.Location = new System.Drawing.Point(66, 7);
            this.lblANAdmittedBy.Name = "lblANAdmittedBy";
            this.lblANAdmittedBy.Size = new System.Drawing.Size(105, 30);
            this.lblANAdmittedBy.TabIndex = 2;
            this.lblANAdmittedBy.Text = "Admitted By:";
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(541, 56);
            this.txtDocID.Multiline = true;
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(74, 22);
            this.txtDocID.TabIndex = 5;
            // 
            // gradientPanelBody
            // 
            this.gradientPanelBody.Angle = 90F;
            this.gradientPanelBody.Color1 = System.Drawing.Color.White;
            this.gradientPanelBody.Color2 = System.Drawing.Color.White;
            this.gradientPanelBody.Controls.Add(this.txtPNSeenBy);
            this.gradientPanelBody.Controls.Add(this.cboPNSeenBy);
            this.gradientPanelBody.Controls.Add(this.richTextBoxPNFinding);
            this.gradientPanelBody.Controls.Add(this.label2);
            this.gradientPanelBody.Controls.Add(this.lblFinding);
            this.gradientPanelBody.Location = new System.Drawing.Point(3, 161);
            this.gradientPanelBody.Name = "gradientPanelBody";
            this.gradientPanelBody.Size = new System.Drawing.Size(1457, 600);
            this.gradientPanelBody.TabIndex = 2;
            // 
            // lblFinding
            // 
            this.lblFinding.AutoSize = true;
            this.lblFinding.BackColor = System.Drawing.SystemColors.Window;
            this.lblFinding.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinding.Location = new System.Drawing.Point(227, 40);
            this.lblFinding.Name = "lblFinding";
            this.lblFinding.Size = new System.Drawing.Size(65, 30);
            this.lblFinding.TabIndex = 2;
            this.lblFinding.Text = "Finding";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(222, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "Seen By";
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.BackColor = System.Drawing.SystemColors.Window;
            this.lblDateTime.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.Location = new System.Drawing.Point(66, 108);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(101, 30);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.Text = "Date / Time:";
            // 
            // dtDate
            // 
            this.dtDate.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDate.Location = new System.Drawing.Point(229, 108);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(200, 33);
            this.dtDate.TabIndex = 6;
            // 
            // dtTime
            // 
            this.dtTime.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtTime.Location = new System.Drawing.Point(449, 108);
            this.dtTime.Name = "dtTime";
            this.dtTime.Size = new System.Drawing.Size(130, 33);
            this.dtTime.TabIndex = 6;
            // 
            // richTextBoxPNFinding
            // 
            this.richTextBoxPNFinding.Location = new System.Drawing.Point(362, 32);
            this.richTextBoxPNFinding.Name = "richTextBoxPNFinding";
            this.richTextBoxPNFinding.Size = new System.Drawing.Size(641, 123);
            this.richTextBoxPNFinding.TabIndex = 3;
            this.richTextBoxPNFinding.Text = "";
            // 
            // cboPNSeenBy
            // 
            this.cboPNSeenBy.FormattingEnabled = true;
            this.cboPNSeenBy.Location = new System.Drawing.Point(362, 180);
            this.cboPNSeenBy.Name = "cboPNSeenBy";
            this.cboPNSeenBy.Size = new System.Drawing.Size(373, 30);
            this.cboPNSeenBy.TabIndex = 4;
            // 
            // txtPNSeenBy
            // 
            this.txtPNSeenBy.Location = new System.Drawing.Point(362, 231);
            this.txtPNSeenBy.Name = "txtPNSeenBy";
            this.txtPNSeenBy.Size = new System.Drawing.Size(373, 30);
            this.txtPNSeenBy.TabIndex = 5;
            // 
            // Patient_Documents_Progress_Note
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1458, 775);
            this.Controls.Add(this.gradientPanelBody);
            this.Controls.Add(this.gradientPanelHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Patient_Documents_Progress_Note";
            this.Text = "Patient_Documents_Progress_Note";
            this.Load += new System.EventHandler(this.Patient_Documents_Progress_Note_Load);
            this.gradientPanelHeader.ResumeLayout(false);
            this.gradientPanelHeader.PerformLayout();
            this.gradientPanelBody.ResumeLayout(false);
            this.gradientPanelBody.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gradientPanelHeader;
        private System.Windows.Forms.TextBox txtPatientBedNo;
        private System.Windows.Forms.TextBox txtPatientRegNo;
        private System.Windows.Forms.TextBox txtAdmissionID;
        private System.Windows.Forms.ComboBox cboANSpecialIncharge;
        private System.Windows.Forms.ComboBox cboANAdmittedBy;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSaveAn;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Label lblANSpecialIncharge;
        private System.Windows.Forms.Label lblRegNoTitle;
        private System.Windows.Forms.Label lblBedNoTitle;
        private System.Windows.Forms.Label lblAdmNo;
        private System.Windows.Forms.Label lblANAdmittedBy;
        private System.Windows.Forms.TextBox txtDocID;
        private Controls.GradientPanel gradientPanelBody;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFinding;
        private System.Windows.Forms.DateTimePicker dtTime;
        private System.Windows.Forms.DateTimePicker dtDate;
        private System.Windows.Forms.RichTextBox richTextBoxPNFinding;
        private System.Windows.Forms.ComboBox cboPNSeenBy;
        private System.Windows.Forms.TextBox txtPNSeenBy;
    }
}