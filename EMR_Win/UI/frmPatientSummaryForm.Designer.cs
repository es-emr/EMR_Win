
namespace EMR_Win.UI
{
    partial class frmPatientSummaryForm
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
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.splitContainerBody = new System.Windows.Forms.SplitContainer();
            this.gPanelRightSummary = new EMR_Win.Controls.GradientPanel();
            this.txtEDOB = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.cboEType = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cboEProcedure = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cboEDoctor = new System.Windows.Forms.ComboBox();
            this.txtEAgeM = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.dtpEDOB = new System.Windows.Forms.DateTimePicker();
            this.label14 = new System.Windows.Forms.Label();
            this.txtEAgeY = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.dtpEExpDate = new System.Windows.Forms.DateTimePicker();
            this.label16 = new System.Windows.Forms.Label();
            this.dtpEDisDate = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.dtpETranDate = new System.Windows.Forms.DateTimePicker();
            this.label18 = new System.Windows.Forms.Label();
            this.dtpERegDate = new System.Windows.Forms.DateTimePicker();
            this.gBoxEGender = new System.Windows.Forms.GroupBox();
            this.rdoEFemale = new System.Windows.Forms.RadioButton();
            this.rdoEMale = new System.Windows.Forms.RadioButton();
            this.label19 = new System.Windows.Forms.Label();
            this.txtEName = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtERegNo = new System.Windows.Forms.TextBox();
            this.picPatientImg = new System.Windows.Forms.PictureBox();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerBody)).BeginInit();
            this.splitContainerBody.Panel1.SuspendLayout();
            this.splitContainerBody.Panel2.SuspendLayout();
            this.splitContainerBody.SuspendLayout();
            this.gPanelRightSummary.SuspendLayout();
            this.gBoxEGender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.label4);
            this.panelTop.Controls.Add(this.btnPrint);
            this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1123, 57);
            this.panelTop.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Location = new System.Drawing.Point(967, 3);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(52, 44);
            this.btnSave.TabIndex = 32;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintYellow;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrint.Location = new System.Drawing.Point(896, 3);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(52, 44);
            this.btnPrint.TabIndex = 31;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::EMR_Win.Properties.Resources.AddDoc;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAdd.Location = new System.Drawing.Point(827, 4);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(52, 44);
            this.btnAdd.TabIndex = 30;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtDocID
            // 
            this.txtDocID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocID.Location = new System.Drawing.Point(82, 64);
            this.txtDocID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(13, 33);
            this.txtDocID.TabIndex = 79;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(118, 64);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(19, 33);
            this.txtPatientID.TabIndex = 80;
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.Location = new System.Drawing.Point(82, 109);
            this.chkUpdated.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(84, 21);
            this.chkUpdated.TabIndex = 81;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = true;
            // 
            // splitContainerBody
            // 
            this.splitContainerBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerBody.Location = new System.Drawing.Point(0, 0);
            this.splitContainerBody.Name = "splitContainerBody";
            this.splitContainerBody.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerBody.Panel1
            // 
            this.splitContainerBody.Panel1.Controls.Add(this.picPatientImg);
            this.splitContainerBody.Panel1.Controls.Add(this.txtDocID);
            this.splitContainerBody.Panel1.Controls.Add(this.txtPatientID);
            this.splitContainerBody.Panel1.Controls.Add(this.chkUpdated);
            // 
            // splitContainerBody.Panel2
            // 
            this.splitContainerBody.Panel2.Controls.Add(this.gPanelRightSummary);
            this.splitContainerBody.Size = new System.Drawing.Size(1123, 1055);
            this.splitContainerBody.SplitterDistance = 149;
            this.splitContainerBody.TabIndex = 79;
            // 
            // gPanelRightSummary
            // 
            this.gPanelRightSummary.Angle = 90F;
            this.gPanelRightSummary.Color1 = System.Drawing.Color.White;
            this.gPanelRightSummary.Color2 = System.Drawing.Color.White;
            this.gPanelRightSummary.Controls.Add(this.txtEDOB);
            this.gPanelRightSummary.Controls.Add(this.label22);
            this.gPanelRightSummary.Controls.Add(this.cboEType);
            this.gPanelRightSummary.Controls.Add(this.label11);
            this.gPanelRightSummary.Controls.Add(this.cboEProcedure);
            this.gPanelRightSummary.Controls.Add(this.label12);
            this.gPanelRightSummary.Controls.Add(this.cboEDoctor);
            this.gPanelRightSummary.Controls.Add(this.txtEAgeM);
            this.gPanelRightSummary.Controls.Add(this.label13);
            this.gPanelRightSummary.Controls.Add(this.dtpEDOB);
            this.gPanelRightSummary.Controls.Add(this.label14);
            this.gPanelRightSummary.Controls.Add(this.txtEAgeY);
            this.gPanelRightSummary.Controls.Add(this.label15);
            this.gPanelRightSummary.Controls.Add(this.dtpEExpDate);
            this.gPanelRightSummary.Controls.Add(this.label16);
            this.gPanelRightSummary.Controls.Add(this.dtpEDisDate);
            this.gPanelRightSummary.Controls.Add(this.label17);
            this.gPanelRightSummary.Controls.Add(this.dtpETranDate);
            this.gPanelRightSummary.Controls.Add(this.label18);
            this.gPanelRightSummary.Controls.Add(this.dtpERegDate);
            this.gPanelRightSummary.Controls.Add(this.gBoxEGender);
            this.gPanelRightSummary.Controls.Add(this.label19);
            this.gPanelRightSummary.Controls.Add(this.txtEName);
            this.gPanelRightSummary.Controls.Add(this.label20);
            this.gPanelRightSummary.Controls.Add(this.txtERegNo);
            this.gPanelRightSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelRightSummary.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gPanelRightSummary.Location = new System.Drawing.Point(0, 0);
            this.gPanelRightSummary.Name = "gPanelRightSummary";
            this.gPanelRightSummary.Size = new System.Drawing.Size(1123, 902);
            this.gPanelRightSummary.TabIndex = 2;
            // 
            // txtEDOB
            // 
            this.txtEDOB.Enabled = false;
            this.txtEDOB.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEDOB.Location = new System.Drawing.Point(160, 402);
            this.txtEDOB.Name = "txtEDOB";
            this.txtEDOB.Size = new System.Drawing.Size(257, 37);
            this.txtEDOB.TabIndex = 117;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(25, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(233, 38);
            this.label4.TabIndex = 114;
            this.label4.Text = "Patient Summary Form";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(74, 287);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(47, 30);
            this.label22.TabIndex = 113;
            this.label22.Text = "Type";
            // 
            // cboEType
            // 
            this.cboEType.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEType.FormattingEnabled = true;
            this.cboEType.Location = new System.Drawing.Point(160, 284);
            this.cboEType.Name = "cboEType";
            this.cboEType.Size = new System.Drawing.Size(256, 38);
            this.cboEType.TabIndex = 112;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(473, 287);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(86, 30);
            this.label11.TabIndex = 111;
            this.label11.Text = "Procedure";
            // 
            // cboEProcedure
            // 
            this.cboEProcedure.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEProcedure.FormattingEnabled = true;
            this.cboEProcedure.Location = new System.Drawing.Point(574, 284);
            this.cboEProcedure.Name = "cboEProcedure";
            this.cboEProcedure.Size = new System.Drawing.Size(256, 38);
            this.cboEProcedure.TabIndex = 110;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(472, 225);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(61, 30);
            this.label12.TabIndex = 109;
            this.label12.Text = "Doctor";
            // 
            // cboEDoctor
            // 
            this.cboEDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEDoctor.FormattingEnabled = true;
            this.cboEDoctor.Location = new System.Drawing.Point(573, 222);
            this.cboEDoctor.Name = "cboEDoctor";
            this.cboEDoctor.Size = new System.Drawing.Size(256, 38);
            this.cboEDoctor.TabIndex = 108;
            // 
            // txtEAgeM
            // 
            this.txtEAgeM.Enabled = false;
            this.txtEAgeM.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEAgeM.Location = new System.Drawing.Point(299, 341);
            this.txtEAgeM.Name = "txtEAgeM";
            this.txtEAgeM.Size = new System.Drawing.Size(118, 37);
            this.txtEAgeM.TabIndex = 107;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(74, 409);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(86, 30);
            this.label13.TabIndex = 106;
            this.label13.Text = "Birth Date";
            // 
            // dtpEDOB
            // 
            this.dtpEDOB.Enabled = false;
            this.dtpEDOB.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEDOB.Location = new System.Drawing.Point(12, 404);
            this.dtpEDOB.Name = "dtpEDOB";
            this.dtpEDOB.Size = new System.Drawing.Size(50, 37);
            this.dtpEDOB.TabIndex = 105;
            this.dtpEDOB.Visible = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(74, 343);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(39, 30);
            this.label14.TabIndex = 104;
            this.label14.Text = "Age";
            // 
            // txtEAgeY
            // 
            this.txtEAgeY.Enabled = false;
            this.txtEAgeY.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEAgeY.Location = new System.Drawing.Point(160, 343);
            this.txtEAgeY.Name = "txtEAgeY";
            this.txtEAgeY.Size = new System.Drawing.Size(119, 37);
            this.txtEAgeY.TabIndex = 103;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(472, 412);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(81, 30);
            this.label15.TabIndex = 102;
            this.label15.Text = "Exp: Date";
            // 
            // dtpEExpDate
            // 
            this.dtpEExpDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEExpDate.Location = new System.Drawing.Point(573, 407);
            this.dtpEExpDate.Name = "dtpEExpDate";
            this.dtpEExpDate.Size = new System.Drawing.Size(257, 37);
            this.dtpEExpDate.TabIndex = 101;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(472, 351);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(76, 30);
            this.label16.TabIndex = 100;
            this.label16.Text = "Dis: Date";
            // 
            // dtpEDisDate
            // 
            this.dtpEDisDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEDisDate.Location = new System.Drawing.Point(573, 346);
            this.dtpEDisDate.Name = "dtpEDisDate";
            this.dtpEDisDate.Size = new System.Drawing.Size(257, 37);
            this.dtpEDisDate.TabIndex = 99;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(472, 163);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(88, 30);
            this.label17.TabIndex = 98;
            this.label17.Text = "Tran: Date";
            // 
            // dtpETranDate
            // 
            this.dtpETranDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpETranDate.Location = new System.Drawing.Point(573, 158);
            this.dtpETranDate.Name = "dtpETranDate";
            this.dtpETranDate.Size = new System.Drawing.Size(257, 37);
            this.dtpETranDate.TabIndex = 97;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(472, 97);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(82, 30);
            this.label18.TabIndex = 96;
            this.label18.Text = "Reg: Date";
            // 
            // dtpERegDate
            // 
            this.dtpERegDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpERegDate.Location = new System.Drawing.Point(573, 92);
            this.dtpERegDate.Name = "dtpERegDate";
            this.dtpERegDate.Size = new System.Drawing.Size(257, 37);
            this.dtpERegDate.TabIndex = 95;
            // 
            // gBoxEGender
            // 
            this.gBoxEGender.Controls.Add(this.rdoEFemale);
            this.gBoxEGender.Controls.Add(this.rdoEMale);
            this.gBoxEGender.Enabled = false;
            this.gBoxEGender.Location = new System.Drawing.Point(79, 198);
            this.gBoxEGender.Name = "gBoxEGender";
            this.gBoxEGender.Size = new System.Drawing.Size(338, 62);
            this.gBoxEGender.TabIndex = 94;
            this.gBoxEGender.TabStop = false;
            this.gBoxEGender.Text = "Gender";
            // 
            // rdoEFemale
            // 
            this.rdoEFemale.AutoSize = true;
            this.rdoEFemale.Location = new System.Drawing.Point(175, 25);
            this.rdoEFemale.Name = "rdoEFemale";
            this.rdoEFemale.Size = new System.Drawing.Size(85, 34);
            this.rdoEFemale.TabIndex = 1;
            this.rdoEFemale.TabStop = true;
            this.rdoEFemale.Text = "Female";
            this.rdoEFemale.UseVisualStyleBackColor = true;
            // 
            // rdoEMale
            // 
            this.rdoEMale.AutoSize = true;
            this.rdoEMale.Location = new System.Drawing.Point(81, 25);
            this.rdoEMale.Name = "rdoEMale";
            this.rdoEMale.Size = new System.Drawing.Size(67, 34);
            this.rdoEMale.TabIndex = 0;
            this.rdoEMale.TabStop = true;
            this.rdoEMale.Text = "Male";
            this.rdoEMale.UseVisualStyleBackColor = true;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(74, 158);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(55, 30);
            this.label19.TabIndex = 93;
            this.label19.Text = "Name";
            // 
            // txtEName
            // 
            this.txtEName.Enabled = false;
            this.txtEName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEName.Location = new System.Drawing.Point(160, 155);
            this.txtEName.Name = "txtEName";
            this.txtEName.Size = new System.Drawing.Size(257, 37);
            this.txtEName.TabIndex = 92;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(74, 92);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(73, 30);
            this.label20.TabIndex = 91;
            this.label20.Text = "Reg: No.";
            // 
            // txtERegNo
            // 
            this.txtERegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtERegNo.Location = new System.Drawing.Point(160, 89);
            this.txtERegNo.Name = "txtERegNo";
            this.txtERegNo.Size = new System.Drawing.Size(257, 37);
            this.txtERegNo.TabIndex = 90;
            // 
            // picPatientImg
            // 
            this.picPatientImg.BackgroundImage = global::EMR_Win.Properties.Resources.Patient_Female;
            this.picPatientImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picPatientImg.Location = new System.Drawing.Point(79, 64);
            this.picPatientImg.Name = "picPatientImg";
            this.picPatientImg.Size = new System.Drawing.Size(92, 83);
            this.picPatientImg.TabIndex = 82;
            this.picPatientImg.TabStop = false;
            // 
            // frmPatientSummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1123, 1055);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.splitContainerBody);
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "frmPatientSummaryForm";
            this.Text = "DBE";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPatientSummaryForm_FormClosing);
            this.Load += new System.EventHandler(this.frmPatientSummaryForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitContainerBody.Panel1.ResumeLayout(false);
            this.splitContainerBody.Panel1.PerformLayout();
            this.splitContainerBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerBody)).EndInit();
            this.splitContainerBody.ResumeLayout(false);
            this.gPanelRightSummary.ResumeLayout(false);
            this.gPanelRightSummary.PerformLayout();
            this.gBoxEGender.ResumeLayout(false);
            this.gBoxEGender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Controls.GradientPanel panelTop;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.SplitContainer splitContainerBody;
        private System.Windows.Forms.Label label4;
        private Controls.GradientPanel gPanelRightSummary;
        private System.Windows.Forms.TextBox txtEDOB;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.ComboBox cboEType;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboEProcedure;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cboEDoctor;
        private System.Windows.Forms.TextBox txtEAgeM;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dtpEDOB;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtEAgeY;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DateTimePicker dtpEExpDate;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DateTimePicker dtpEDisDate;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DateTimePicker dtpETranDate;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.DateTimePicker dtpERegDate;
        private System.Windows.Forms.GroupBox gBoxEGender;
        private System.Windows.Forms.RadioButton rdoEFemale;
        private System.Windows.Forms.RadioButton rdoEMale;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtEName;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtERegNo;
        private System.Windows.Forms.PictureBox picPatientImg;
    }
}