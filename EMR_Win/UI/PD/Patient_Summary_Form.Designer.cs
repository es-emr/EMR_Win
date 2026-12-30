
namespace EMR_Win.UI.PD
{
    partial class Patient_Summary_Form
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
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.splitContainerBody = new System.Windows.Forms.SplitContainer();
            this.gPanelRightSummary = new EMR_Win.Controls.GradientPanel();
            this.chkEExpire = new System.Windows.Forms.CheckBox();
            this.txtEDOB = new System.Windows.Forms.TextBox();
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
            this.lblEExpDate = new System.Windows.Forms.Label();
            this.dtpEExpDate = new System.Windows.Forms.DateTimePicker();
            this.lblEDisDate = new System.Windows.Forms.Label();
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
            this.chkEDischarge = new System.Windows.Forms.CheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerBody)).BeginInit();
            this.splitContainerBody.Panel2.SuspendLayout();
            this.splitContainerBody.SuspendLayout();
            this.gPanelRightSummary.SuspendLayout();
            this.gBoxEGender.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.btnPrint);
            this.panelTop.Controls.Add(this.chkUpdated);
            this.panelTop.Controls.Add(this.txtPatientID);
            this.panelTop.Controls.Add(this.txtDocID);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(962, 46);
            this.panelTop.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Location = new System.Drawing.Point(828, 2);
            this.btnSave.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(44, 36);
            this.btnSave.TabIndex = 32;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Green;
            this.lblTitle.Location = new System.Drawing.Point(22, 8);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(169, 31);
            this.lblTitle.TabIndex = 114;
            this.lblTitle.Tag = "1";
            this.lblTitle.Text = "<< Patient Summary";
            this.toolTip1.SetToolTip(this.lblTitle, "Dbl Click To Show/Hide Patient Info");
            this.lblTitle.DoubleClick += new System.EventHandler(this.lblTitle_DoubleClick);
            this.lblTitle.MouseLeave += new System.EventHandler(this.lblTitle_MouseLeave);
            this.lblTitle.MouseHover += new System.EventHandler(this.lblTitle_MouseHover);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintYellow;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrint.Location = new System.Drawing.Point(768, 2);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(44, 36);
            this.btnPrint.TabIndex = 31;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.Location = new System.Drawing.Point(842, 12);
            this.chkUpdated.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(15, 14);
            this.chkUpdated.TabIndex = 81;
            this.chkUpdated.UseVisualStyleBackColor = true;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(779, 10);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(8, 28);
            this.txtPatientID.TabIndex = 80;
            // 
            // txtDocID
            // 
            this.txtDocID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocID.Location = new System.Drawing.Point(779, 6);
            this.txtDocID.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(11, 28);
            this.txtDocID.TabIndex = 79;
            // 
            // splitContainerBody
            // 
            this.splitContainerBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerBody.Location = new System.Drawing.Point(0, 0);
            this.splitContainerBody.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainerBody.Name = "splitContainerBody";
            this.splitContainerBody.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerBody.Panel2
            // 
            this.splitContainerBody.Panel2.Controls.Add(this.gPanelRightSummary);
            this.splitContainerBody.Size = new System.Drawing.Size(962, 609);
            this.splitContainerBody.SplitterDistance = 34;
            this.splitContainerBody.SplitterWidth = 3;
            this.splitContainerBody.TabIndex = 79;
            // 
            // gPanelRightSummary
            // 
            this.gPanelRightSummary.Angle = 90F;
            this.gPanelRightSummary.Color1 = System.Drawing.Color.White;
            this.gPanelRightSummary.Color2 = System.Drawing.Color.White;
            this.gPanelRightSummary.Controls.Add(this.chkEExpire);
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
            this.gPanelRightSummary.Controls.Add(this.lblEExpDate);
            this.gPanelRightSummary.Controls.Add(this.dtpEExpDate);
            this.gPanelRightSummary.Controls.Add(this.lblEDisDate);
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
            this.gPanelRightSummary.Controls.Add(this.chkEDischarge);
            this.gPanelRightSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelRightSummary.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gPanelRightSummary.Location = new System.Drawing.Point(0, 0);
            this.gPanelRightSummary.Margin = new System.Windows.Forms.Padding(2);
            this.gPanelRightSummary.Name = "gPanelRightSummary";
            this.gPanelRightSummary.Size = new System.Drawing.Size(962, 572);
            this.gPanelRightSummary.TabIndex = 2;
            // 
            // chkEExpire
            // 
            this.chkEExpire.AutoSize = true;
            this.chkEExpire.BackColor = System.Drawing.Color.Transparent;
            this.chkEExpire.Location = new System.Drawing.Point(408, 328);
            this.chkEExpire.Margin = new System.Windows.Forms.Padding(2);
            this.chkEExpire.Name = "chkEExpire";
            this.chkEExpire.Size = new System.Drawing.Size(73, 28);
            this.chkEExpire.TabIndex = 119;
            this.chkEExpire.Text = "Expired";
            this.chkEExpire.UseVisualStyleBackColor = false;
            this.chkEExpire.CheckedChanged += new System.EventHandler(this.chkEExpire_CheckedChanged);
            // 
            // txtEDOB
            // 
            this.txtEDOB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.txtEDOB.Enabled = false;
            this.txtEDOB.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEDOB.Location = new System.Drawing.Point(137, 327);
            this.txtEDOB.Margin = new System.Windows.Forms.Padding(2);
            this.txtEDOB.Name = "txtEDOB";
            this.txtEDOB.Size = new System.Drawing.Size(220, 31);
            this.txtEDOB.TabIndex = 117;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.BackColor = System.Drawing.Color.Transparent;
            this.label22.Location = new System.Drawing.Point(64, 233);
            this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(40, 24);
            this.label22.TabIndex = 113;
            this.label22.Text = "Type";
            // 
            // cboEType
            // 
            this.cboEType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.cboEType.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEType.FormattingEnabled = true;
            this.cboEType.Location = new System.Drawing.Point(137, 231);
            this.cboEType.Margin = new System.Windows.Forms.Padding(2);
            this.cboEType.Name = "cboEType";
            this.cboEType.Size = new System.Drawing.Size(220, 32);
            this.cboEType.TabIndex = 112;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Location = new System.Drawing.Point(406, 233);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(72, 24);
            this.label11.TabIndex = 111;
            this.label11.Text = "Procedure";
            // 
            // cboEProcedure
            // 
            this.cboEProcedure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.cboEProcedure.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEProcedure.FormattingEnabled = true;
            this.cboEProcedure.Location = new System.Drawing.Point(503, 231);
            this.cboEProcedure.Margin = new System.Windows.Forms.Padding(2);
            this.cboEProcedure.Name = "cboEProcedure";
            this.cboEProcedure.Size = new System.Drawing.Size(220, 32);
            this.cboEProcedure.TabIndex = 110;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Location = new System.Drawing.Point(404, 183);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 24);
            this.label12.TabIndex = 109;
            this.label12.Text = "Doctor";
            // 
            // cboEDoctor
            // 
            this.cboEDoctor.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEDoctor.FormattingEnabled = true;
            this.cboEDoctor.Location = new System.Drawing.Point(502, 180);
            this.cboEDoctor.Margin = new System.Windows.Forms.Padding(2);
            this.cboEDoctor.Name = "cboEDoctor";
            this.cboEDoctor.Size = new System.Drawing.Size(220, 32);
            this.cboEDoctor.TabIndex = 108;
            // 
            // txtEAgeM
            // 
            this.txtEAgeM.Enabled = false;
            this.txtEAgeM.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEAgeM.Location = new System.Drawing.Point(256, 277);
            this.txtEAgeM.Margin = new System.Windows.Forms.Padding(2);
            this.txtEAgeM.Name = "txtEAgeM";
            this.txtEAgeM.Size = new System.Drawing.Size(101, 31);
            this.txtEAgeM.TabIndex = 107;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Location = new System.Drawing.Point(64, 332);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(71, 24);
            this.label13.TabIndex = 106;
            this.label13.Text = "Birth Date";
            // 
            // dtpEDOB
            // 
            this.dtpEDOB.Enabled = false;
            this.dtpEDOB.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEDOB.Location = new System.Drawing.Point(10, 328);
            this.dtpEDOB.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEDOB.Name = "dtpEDOB";
            this.dtpEDOB.Size = new System.Drawing.Size(44, 31);
            this.dtpEDOB.TabIndex = 105;
            this.dtpEDOB.Visible = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Location = new System.Drawing.Point(64, 279);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(32, 24);
            this.label14.TabIndex = 104;
            this.label14.Text = "Age";
            // 
            // txtEAgeY
            // 
            this.txtEAgeY.Enabled = false;
            this.txtEAgeY.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEAgeY.Location = new System.Drawing.Point(137, 279);
            this.txtEAgeY.Margin = new System.Windows.Forms.Padding(2);
            this.txtEAgeY.Name = "txtEAgeY";
            this.txtEAgeY.Size = new System.Drawing.Size(102, 31);
            this.txtEAgeY.TabIndex = 103;
            // 
            // lblEExpDate
            // 
            this.lblEExpDate.AutoSize = true;
            this.lblEExpDate.BackColor = System.Drawing.Color.Transparent;
            this.lblEExpDate.Location = new System.Drawing.Point(733, 330);
            this.lblEExpDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEExpDate.Name = "lblEExpDate";
            this.lblEExpDate.Size = new System.Drawing.Size(66, 24);
            this.lblEExpDate.TabIndex = 102;
            this.lblEExpDate.Text = "Exp: Date";
            this.lblEExpDate.Visible = false;
            // 
            // dtpEExpDate
            // 
            this.dtpEExpDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEExpDate.Location = new System.Drawing.Point(502, 330);
            this.dtpEExpDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEExpDate.Name = "dtpEExpDate";
            this.dtpEExpDate.Size = new System.Drawing.Size(220, 31);
            this.dtpEExpDate.TabIndex = 101;
            this.dtpEExpDate.Visible = false;
            // 
            // lblEDisDate
            // 
            this.lblEDisDate.AutoSize = true;
            this.lblEDisDate.BackColor = System.Drawing.Color.Transparent;
            this.lblEDisDate.Location = new System.Drawing.Point(733, 283);
            this.lblEDisDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEDisDate.Name = "lblEDisDate";
            this.lblEDisDate.Size = new System.Drawing.Size(63, 24);
            this.lblEDisDate.TabIndex = 100;
            this.lblEDisDate.Text = "Dis: Date";
            this.lblEDisDate.Visible = false;
            // 
            // dtpEDisDate
            // 
            this.dtpEDisDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEDisDate.Location = new System.Drawing.Point(502, 279);
            this.dtpEDisDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpEDisDate.Name = "dtpEDisDate";
            this.dtpEDisDate.Size = new System.Drawing.Size(220, 31);
            this.dtpEDisDate.TabIndex = 99;
            this.dtpEDisDate.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Location = new System.Drawing.Point(404, 132);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(73, 24);
            this.label17.TabIndex = 98;
            this.label17.Text = "Tran: Date";
            // 
            // dtpETranDate
            // 
            this.dtpETranDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpETranDate.Location = new System.Drawing.Point(502, 128);
            this.dtpETranDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpETranDate.Name = "dtpETranDate";
            this.dtpETranDate.Size = new System.Drawing.Size(220, 31);
            this.dtpETranDate.TabIndex = 97;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Location = new System.Drawing.Point(404, 79);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(67, 24);
            this.label18.TabIndex = 96;
            this.label18.Text = "Reg: Date";
            // 
            // dtpERegDate
            // 
            this.dtpERegDate.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpERegDate.Location = new System.Drawing.Point(502, 75);
            this.dtpERegDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpERegDate.Name = "dtpERegDate";
            this.dtpERegDate.Size = new System.Drawing.Size(220, 31);
            this.dtpERegDate.TabIndex = 95;
            // 
            // gBoxEGender
            // 
            this.gBoxEGender.BackColor = System.Drawing.Color.Transparent;
            this.gBoxEGender.Controls.Add(this.rdoEFemale);
            this.gBoxEGender.Controls.Add(this.rdoEMale);
            this.gBoxEGender.Enabled = false;
            this.gBoxEGender.Location = new System.Drawing.Point(67, 161);
            this.gBoxEGender.Margin = new System.Windows.Forms.Padding(2);
            this.gBoxEGender.Name = "gBoxEGender";
            this.gBoxEGender.Padding = new System.Windows.Forms.Padding(2);
            this.gBoxEGender.Size = new System.Drawing.Size(289, 50);
            this.gBoxEGender.TabIndex = 94;
            this.gBoxEGender.TabStop = false;
            this.gBoxEGender.Text = "Gender";
            // 
            // rdoEFemale
            // 
            this.rdoEFemale.AutoSize = true;
            this.rdoEFemale.Location = new System.Drawing.Point(150, 20);
            this.rdoEFemale.Margin = new System.Windows.Forms.Padding(2);
            this.rdoEFemale.Name = "rdoEFemale";
            this.rdoEFemale.Size = new System.Drawing.Size(72, 28);
            this.rdoEFemale.TabIndex = 1;
            this.rdoEFemale.TabStop = true;
            this.rdoEFemale.Text = "Female";
            this.rdoEFemale.UseVisualStyleBackColor = true;
            // 
            // rdoEMale
            // 
            this.rdoEMale.AutoSize = true;
            this.rdoEMale.Location = new System.Drawing.Point(70, 20);
            this.rdoEMale.Margin = new System.Windows.Forms.Padding(2);
            this.rdoEMale.Name = "rdoEMale";
            this.rdoEMale.Size = new System.Drawing.Size(56, 28);
            this.rdoEMale.TabIndex = 0;
            this.rdoEMale.TabStop = true;
            this.rdoEMale.Text = "Male";
            this.rdoEMale.UseVisualStyleBackColor = true;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Location = new System.Drawing.Point(64, 128);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(45, 24);
            this.label19.TabIndex = 93;
            this.label19.Text = "Name";
            // 
            // txtEName
            // 
            this.txtEName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.txtEName.Enabled = false;
            this.txtEName.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEName.Location = new System.Drawing.Point(137, 126);
            this.txtEName.Margin = new System.Windows.Forms.Padding(2);
            this.txtEName.Name = "txtEName";
            this.txtEName.Size = new System.Drawing.Size(220, 31);
            this.txtEName.TabIndex = 92;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Location = new System.Drawing.Point(64, 75);
            this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(59, 24);
            this.label20.TabIndex = 91;
            this.label20.Text = "Reg: No.";
            // 
            // txtERegNo
            // 
            this.txtERegNo.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtERegNo.Location = new System.Drawing.Point(137, 72);
            this.txtERegNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtERegNo.Name = "txtERegNo";
            this.txtERegNo.Size = new System.Drawing.Size(220, 31);
            this.txtERegNo.TabIndex = 90;
            // 
            // chkEDischarge
            // 
            this.chkEDischarge.AutoSize = true;
            this.chkEDischarge.BackColor = System.Drawing.Color.Transparent;
            this.chkEDischarge.Location = new System.Drawing.Point(408, 280);
            this.chkEDischarge.Margin = new System.Windows.Forms.Padding(2);
            this.chkEDischarge.Name = "chkEDischarge";
            this.chkEDischarge.Size = new System.Drawing.Size(95, 28);
            this.chkEDischarge.TabIndex = 118;
            this.chkEDischarge.Text = "Discharged";
            this.chkEDischarge.UseVisualStyleBackColor = false;
            this.chkEDischarge.CheckedChanged += new System.EventHandler(this.chkEDischarge_CheckedChanged);
            // 
            // Patient_Summary_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 609);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.splitContainerBody);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "Patient_Summary_Form";
            this.Text = "Patient Summary";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPatientSummaryForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Patient_Summary_Form_FormClosed);
            this.Load += new System.EventHandler(this.frmPatientSummaryForm_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitContainerBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerBody)).EndInit();
            this.splitContainerBody.ResumeLayout(false);
            this.gPanelRightSummary.ResumeLayout(false);
            this.gPanelRightSummary.PerformLayout();
            this.gBoxEGender.ResumeLayout(false);
            this.gBoxEGender.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Controls.GradientPanel panelTop;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.SplitContainer splitContainerBody;
        private System.Windows.Forms.Label lblTitle;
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
        private System.Windows.Forms.Label lblEExpDate;
        private System.Windows.Forms.DateTimePicker dtpEExpDate;
        private System.Windows.Forms.Label lblEDisDate;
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
        private System.Windows.Forms.CheckBox chkEExpire;
        private System.Windows.Forms.CheckBox chkEDischarge;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}