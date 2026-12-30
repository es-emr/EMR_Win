
namespace EMR_Win.UI.PD
{
    partial class Progress_Note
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
            this.gradientPanelHeader = new EMR_Win.Controls.GradientPanel();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtDocNo = new System.Windows.Forms.TextBox();
            this.btnDocNo = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.lbFileCount = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.dtTime = new System.Windows.Forms.DateTimePicker();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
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
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblANSpecialIncharge = new System.Windows.Forms.Label();
            this.lblRegNoTitle = new System.Windows.Forms.Label();
            this.lblBedNoTitle = new System.Windows.Forms.Label();
            this.lblAdmNo = new System.Windows.Forms.Label();
            this.lblANAdmittedBy = new System.Windows.Forms.Label();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.gradientPanelBody = new EMR_Win.Controls.GradientPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lstPhoto = new System.Windows.Forms.ListView();
            this.txtPNSeenBy = new System.Windows.Forms.TextBox();
            this.cboPNSeenBy = new System.Windows.Forms.ComboBox();
            this.richTextBoxPNFinding = new System.Windows.Forms.RichTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFinding = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.gradientPanelHeader.SuspendLayout();
            this.gradientPanelBody.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gradientPanelHeader
            // 
            this.gradientPanelHeader.Angle = 90F;
            this.gradientPanelHeader.Color1 = System.Drawing.Color.White;
            this.gradientPanelHeader.Color2 = System.Drawing.Color.White;
            this.gradientPanelHeader.Controls.Add(this.chkUpdated);
            this.gradientPanelHeader.Controls.Add(this.lblTitle);
            this.gradientPanelHeader.Controls.Add(this.txtDocNo);
            this.gradientPanelHeader.Controls.Add(this.btnDocNo);
            this.gradientPanelHeader.Controls.Add(this.label16);
            this.gradientPanelHeader.Controls.Add(this.txtPatientID);
            this.gradientPanelHeader.Controls.Add(this.lbFileCount);
            this.gradientPanelHeader.Controls.Add(this.btnReload);
            this.gradientPanelHeader.Controls.Add(this.btnBrowse);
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
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.Location = new System.Drawing.Point(541, 10);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(68, 23);
            this.chkUpdated.TabIndex = 135;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Green;
            this.lblTitle.Location = new System.Drawing.Point(9, 6);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(128, 27);
            this.lblTitle.TabIndex = 134;
            this.lblTitle.Tag = "1";
            this.lblTitle.Text = "<< Progress Note";
            this.toolTip1.SetToolTip(this.lblTitle, "Dbl Click To Show/Hide Patient Info");
            this.lblTitle.DoubleClick += new System.EventHandler(this.lblTitle_DoubleClick);
            this.lblTitle.MouseLeave += new System.EventHandler(this.lblTitle_MouseLeave);
            this.lblTitle.MouseHover += new System.EventHandler(this.lblTitle_MouseHover);
            // 
            // txtDocNo
            // 
            this.txtDocNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.txtDocNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocNo.Location = new System.Drawing.Point(707, 112);
            this.txtDocNo.Multiline = true;
            this.txtDocNo.Name = "txtDocNo";
            this.txtDocNo.Size = new System.Drawing.Size(237, 20);
            this.txtDocNo.TabIndex = 132;
            // 
            // btnDocNo
            // 
            this.btnDocNo.BackgroundImage = global::EMR_Win.Properties.Resources.RefreshBlue;
            this.btnDocNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDocNo.Location = new System.Drawing.Point(950, 109);
            this.btnDocNo.Name = "btnDocNo";
            this.btnDocNo.Size = new System.Drawing.Size(29, 27);
            this.btnDocNo.TabIndex = 133;
            this.btnDocNo.UseVisualStyleBackColor = true;
            this.btnDocNo.Click += new System.EventHandler(this.btnDocNo_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Font = new System.Drawing.Font("Pyidaungsu", 10.2F);
            this.label16.Location = new System.Drawing.Point(623, 110);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(61, 24);
            this.label16.TabIndex = 131;
            this.label16.Text = "Doc No :";
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(541, 84);
            this.txtPatientID.Multiline = true;
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(38, 22);
            this.txtPatientID.TabIndex = 130;
            this.txtPatientID.Visible = false;
            // 
            // lbFileCount
            // 
            this.lbFileCount.AutoSize = true;
            this.lbFileCount.BackColor = System.Drawing.Color.Transparent;
            this.lbFileCount.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFileCount.Location = new System.Drawing.Point(1109, 110);
            this.lbFileCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbFileCount.Name = "lbFileCount";
            this.lbFileCount.Size = new System.Drawing.Size(54, 26);
            this.lbFileCount.TabIndex = 129;
            this.lbFileCount.Text = "File(s).";
            // 
            // btnReload
            // 
            this.btnReload.BackgroundImage = global::EMR_Win.Properties.Resources.Refresh;
            this.btnReload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReload.Location = new System.Drawing.Point(1076, 109);
            this.btnReload.Margin = new System.Windows.Forms.Padding(2);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(29, 28);
            this.btnReload.TabIndex = 128;
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackgroundImage = global::EMR_Win.Properties.Resources.JobStatus2;
            this.btnBrowse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBrowse.Location = new System.Drawing.Point(1043, 108);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(2);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(29, 29);
            this.btnBrowse.TabIndex = 127;
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // dtTime
            // 
            this.dtTime.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtTime.Location = new System.Drawing.Point(405, 108);
            this.dtTime.Name = "dtTime";
            this.dtTime.Size = new System.Drawing.Size(130, 28);
            this.dtTime.TabIndex = 6;
            // 
            // dtDate
            // 
            this.dtDate.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDate.Location = new System.Drawing.Point(302, 108);
            this.dtDate.Name = "dtDate";
            this.dtDate.Size = new System.Drawing.Size(81, 28);
            this.dtDate.TabIndex = 6;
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
            this.txtPatientRegNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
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
            this.cboANSpecialIncharge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.cboANSpecialIncharge.FormattingEnabled = true;
            this.cboANSpecialIncharge.Location = new System.Drawing.Point(302, 56);
            this.cboANSpecialIncharge.Name = "cboANSpecialIncharge";
            this.cboANSpecialIncharge.Size = new System.Drawing.Size(233, 25);
            this.cboANSpecialIncharge.TabIndex = 4;
            // 
            // cboANAdmittedBy
            // 
            this.cboANAdmittedBy.FormattingEnabled = true;
            this.cboANAdmittedBy.Location = new System.Drawing.Point(302, 4);
            this.cboANAdmittedBy.Name = "cboANAdmittedBy";
            this.cboANAdmittedBy.Size = new System.Drawing.Size(233, 25);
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
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.BackColor = System.Drawing.SystemColors.Window;
            this.lblDateTime.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.Location = new System.Drawing.Point(185, 110);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(84, 24);
            this.lblDateTime.TabIndex = 2;
            this.lblDateTime.Text = "Date / Time:";
            // 
            // lblANSpecialIncharge
            // 
            this.lblANSpecialIncharge.AutoSize = true;
            this.lblANSpecialIncharge.BackColor = System.Drawing.SystemColors.Window;
            this.lblANSpecialIncharge.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblANSpecialIncharge.Location = new System.Drawing.Point(185, 57);
            this.lblANSpecialIncharge.Name = "lblANSpecialIncharge";
            this.lblANSpecialIncharge.Size = new System.Drawing.Size(111, 24);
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
            this.lblRegNoTitle.Size = new System.Drawing.Size(63, 24);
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
            this.lblBedNoTitle.Size = new System.Drawing.Size(64, 24);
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
            this.lblAdmNo.Size = new System.Drawing.Size(66, 24);
            this.lblAdmNo.TabIndex = 2;
            this.lblAdmNo.Text = "Adm No :";
            // 
            // lblANAdmittedBy
            // 
            this.lblANAdmittedBy.AutoSize = true;
            this.lblANAdmittedBy.BackColor = System.Drawing.SystemColors.Window;
            this.lblANAdmittedBy.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblANAdmittedBy.Location = new System.Drawing.Point(185, 6);
            this.lblANAdmittedBy.Name = "lblANAdmittedBy";
            this.lblANAdmittedBy.Size = new System.Drawing.Size(88, 24);
            this.lblANAdmittedBy.TabIndex = 2;
            this.lblANAdmittedBy.Text = "Admitted By:";
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(541, 56);
            this.txtDocID.Multiline = true;
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(38, 22);
            this.txtDocID.TabIndex = 5;
            this.txtDocID.Visible = false;
            // 
            // gradientPanelBody
            // 
            this.gradientPanelBody.Angle = 90F;
            this.gradientPanelBody.Color1 = System.Drawing.Color.White;
            this.gradientPanelBody.Color2 = System.Drawing.Color.White;
            this.gradientPanelBody.Controls.Add(this.panel1);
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
            // panel1
            // 
            this.panel1.Controls.Add(this.lstPhoto);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1457, 106);
            this.panel1.TabIndex = 6;
            // 
            // lstPhoto
            // 
            this.lstPhoto.HideSelection = false;
            this.lstPhoto.Location = new System.Drawing.Point(69, 2);
            this.lstPhoto.Margin = new System.Windows.Forms.Padding(2);
            this.lstPhoto.Name = "lstPhoto";
            this.lstPhoto.Size = new System.Drawing.Size(1370, 102);
            this.lstPhoto.TabIndex = 6;
            this.lstPhoto.UseCompatibleStateImageBehavior = false;
            // 
            // txtPNSeenBy
            // 
            this.txtPNSeenBy.Location = new System.Drawing.Point(228, 377);
            this.txtPNSeenBy.Name = "txtPNSeenBy";
            this.txtPNSeenBy.Size = new System.Drawing.Size(750, 25);
            this.txtPNSeenBy.TabIndex = 5;
            // 
            // cboPNSeenBy
            // 
            this.cboPNSeenBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.cboPNSeenBy.FormattingEnabled = true;
            this.cboPNSeenBy.Location = new System.Drawing.Point(228, 326);
            this.cboPNSeenBy.Name = "cboPNSeenBy";
            this.cboPNSeenBy.Size = new System.Drawing.Size(750, 25);
            this.cboPNSeenBy.TabIndex = 4;
            // 
            // richTextBoxPNFinding
            // 
            this.richTextBoxPNFinding.Location = new System.Drawing.Point(228, 178);
            this.richTextBoxPNFinding.Name = "richTextBoxPNFinding";
            this.richTextBoxPNFinding.Size = new System.Drawing.Size(750, 123);
            this.richTextBoxPNFinding.TabIndex = 3;
            this.richTextBoxPNFinding.Text = "";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Window;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(88, 326);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Seen By";
            // 
            // lblFinding
            // 
            this.lblFinding.AutoSize = true;
            this.lblFinding.BackColor = System.Drawing.SystemColors.Window;
            this.lblFinding.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinding.Location = new System.Drawing.Point(93, 186);
            this.lblFinding.Name = "lblFinding";
            this.lblFinding.Size = new System.Drawing.Size(54, 24);
            this.lblFinding.TabIndex = 2;
            this.lblFinding.Text = "Finding";
            // 
            // Progress_Note
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(5F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.gradientPanelBody);
            this.Controls.Add(this.gradientPanelHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Progress_Note";
            this.Text = "Progress_Note";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Progress_Note_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Progress_Note_FormClosed);
            this.Load += new System.EventHandler(this.Progress_Note_Load);
            this.gradientPanelHeader.ResumeLayout(false);
            this.gradientPanelHeader.PerformLayout();
            this.gradientPanelBody.ResumeLayout(false);
            this.gradientPanelBody.PerformLayout();
            this.panel1.ResumeLayout(false);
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListView lstPhoto;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.Label lbFileCount;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtDocNo;
        private System.Windows.Forms.Button btnDocNo;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox chkUpdated;
    }
}