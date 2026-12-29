
namespace EMR_Win.UI.PD
{
    partial class Colposocopy_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Colposocopy_Form));
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gradientPanelBody = new EMR_Win.Controls.GradientPanel();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpDocDT = new System.Windows.Forms.DateTimePicker();
            this.txtAssistant = new System.Windows.Forms.TextBox();
            this.lbAssistant = new System.Windows.Forms.Label();
            this.lbEndoscopist = new System.Windows.Forms.Label();
            this.txtEndoscopist = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtWard = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDocNo = new System.Windows.Forms.TextBox();
            this.cboEndoscopist = new System.Windows.Forms.ComboBox();
            this.cboAssistant = new System.Windows.Forms.ComboBox();
            this.splitContainerBody = new System.Windows.Forms.SplitContainer();
            this.btnUpDown = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.richTextBoxColpConsent = new System.Windows.Forms.RichTextBox();
            this.richTextBoxColpPreparation = new System.Windows.Forms.RichTextBox();
            this.richTextBoxColpProcedure = new System.Windows.Forms.RichTextBox();
            this.optColpCervix_Sat = new System.Windows.Forms.RadioButton();
            this.optColpCervix_Nonsat = new System.Windows.Forms.RadioButton();
            this.label22 = new System.Windows.Forms.Label();
            this.optColpBiopsy_YES = new System.Windows.Forms.RadioButton();
            this.optColpBiopsy_NO = new System.Windows.Forms.RadioButton();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.optColpLLETZ_YES = new System.Windows.Forms.RadioButton();
            this.optColpLLETX_NO = new System.Windows.Forms.RadioButton();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.txtColpOthers = new System.Windows.Forms.TextBox();
            this.txtColpCervix_Desp = new System.Windows.Forms.TextBox();
            this.txtColpVaginal_Wall = new System.Windows.Forms.TextBox();
            this.txtColpDiagnosis = new System.Windows.Forms.TextBox();
            this.txtColpComments = new System.Windows.Forms.TextBox();
            this.txtColpInstrument = new System.Windows.Forms.TextBox();
            this.txtColpIndication = new System.Windows.Forms.TextBox();
            this.optColpTissue_HPE_YES = new System.Windows.Forms.RadioButton();
            this.optColpTissue_HPE_NO = new System.Windows.Forms.RadioButton();
            this.txtColpAdditional_Procedure = new System.Windows.Forms.TextBox();
            this.txtColpFollow_Up = new System.Windows.Forms.TextBox();
            this.chkColpNA = new System.Windows.Forms.CheckBox();
            this.chkColpLocal = new System.Windows.Forms.CheckBox();
            this.chkColpSpinal = new System.Windows.Forms.CheckBox();
            this.chkColpSedation = new System.Windows.Forms.CheckBox();
            this.chkColpOthers = new System.Windows.Forms.CheckBox();
            this.chkColpGA = new System.Windows.Forms.CheckBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.lstPhoto = new System.Windows.Forms.ListView();
            this.panelTop.SuspendLayout();
            this.gradientPanelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerBody)).BeginInit();
            this.splitContainerBody.Panel1.SuspendLayout();
            this.splitContainerBody.Panel2.SuspendLayout();
            this.splitContainerBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.btnPrint);
            this.panelTop.Controls.Add(this.btnAdd);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1672, 53);
            this.panelTop.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Location = new System.Drawing.Point(1600, 6);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(59, 44);
            this.btnSave.TabIndex = 32;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintYellow;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPrint.Location = new System.Drawing.Point(1519, 6);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(59, 44);
            this.btnPrint.TabIndex = 31;
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::EMR_Win.Properties.Resources.AddDoc;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAdd.Location = new System.Drawing.Point(1440, 7);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(59, 44);
            this.btnAdd.TabIndex = 30;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(11, 9);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(175, 35);
            this.lblTitle.TabIndex = 29;
            this.lblTitle.Text = "Colposcopy Report";
            // 
            // gradientPanelBody
            // 
            this.gradientPanelBody.Angle = 90F;
            this.gradientPanelBody.Color1 = System.Drawing.Color.White;
            this.gradientPanelBody.Color2 = System.Drawing.Color.White;
            this.gradientPanelBody.Controls.Add(this.txtColpOthers);
            this.gradientPanelBody.Controls.Add(this.txtColpDiagnosis);
            this.gradientPanelBody.Controls.Add(this.txtColpComments);
            this.gradientPanelBody.Controls.Add(this.txtColpInstrument);
            this.gradientPanelBody.Controls.Add(this.txtColpAdditional_Procedure);
            this.gradientPanelBody.Controls.Add(this.txtColpFollow_Up);
            this.gradientPanelBody.Controls.Add(this.txtColpIndication);
            this.gradientPanelBody.Controls.Add(this.txtColpVaginal_Wall);
            this.gradientPanelBody.Controls.Add(this.txtColpCervix_Desp);
            this.gradientPanelBody.Controls.Add(this.btnUpDown);
            this.gradientPanelBody.Controls.Add(this.label9);
            this.gradientPanelBody.Controls.Add(this.label10);
            this.gradientPanelBody.Controls.Add(this.label11);
            this.gradientPanelBody.Controls.Add(this.label12);
            this.gradientPanelBody.Controls.Add(this.label17);
            this.gradientPanelBody.Controls.Add(this.label18);
            this.gradientPanelBody.Controls.Add(this.label19);
            this.gradientPanelBody.Controls.Add(this.label20);
            this.gradientPanelBody.Controls.Add(this.label21);
            this.gradientPanelBody.Controls.Add(this.label14);
            this.gradientPanelBody.Controls.Add(this.label22);
            this.gradientPanelBody.Controls.Add(this.label23);
            this.gradientPanelBody.Controls.Add(this.label24);
            this.gradientPanelBody.Controls.Add(this.label25);
            this.gradientPanelBody.Controls.Add(this.label26);
            this.gradientPanelBody.Controls.Add(this.label15);
            this.gradientPanelBody.Controls.Add(this.label16);
            this.gradientPanelBody.Controls.Add(this.label13);
            this.gradientPanelBody.Controls.Add(this.richTextBoxColpConsent);
            this.gradientPanelBody.Controls.Add(this.richTextBoxColpPreparation);
            this.gradientPanelBody.Controls.Add(this.richTextBoxColpProcedure);
            this.gradientPanelBody.Controls.Add(this.optColpCervix_Sat);
            this.gradientPanelBody.Controls.Add(this.optColpCervix_Nonsat);
            this.gradientPanelBody.Controls.Add(this.optColpBiopsy_YES);
            this.gradientPanelBody.Controls.Add(this.optColpBiopsy_NO);
            this.gradientPanelBody.Controls.Add(this.optColpLLETZ_YES);
            this.gradientPanelBody.Controls.Add(this.optColpLLETX_NO);
            this.gradientPanelBody.Controls.Add(this.optColpTissue_HPE_YES);
            this.gradientPanelBody.Controls.Add(this.optColpTissue_HPE_NO);
            this.gradientPanelBody.Controls.Add(this.chkColpNA);
            this.gradientPanelBody.Controls.Add(this.chkColpSedation);
            this.gradientPanelBody.Controls.Add(this.chkColpLocal);
            this.gradientPanelBody.Controls.Add(this.chkColpGA);
            this.gradientPanelBody.Controls.Add(this.chkColpSpinal);
            this.gradientPanelBody.Controls.Add(this.chkColpOthers);
            this.gradientPanelBody.Controls.Add(this.txtAssistant);
            this.gradientPanelBody.Controls.Add(this.cboAssistant);
            this.gradientPanelBody.Controls.Add(this.txtEndoscopist);
            this.gradientPanelBody.Controls.Add(this.cboEndoscopist);
            this.gradientPanelBody.Controls.Add(this.btnReload);
            this.gradientPanelBody.Controls.Add(this.btnBrowse);
            this.gradientPanelBody.Controls.Add(this.label5);
            this.gradientPanelBody.Controls.Add(this.dtpDocDT);
            this.gradientPanelBody.Controls.Add(this.lbAssistant);
            this.gradientPanelBody.Controls.Add(this.lbEndoscopist);
            this.gradientPanelBody.Controls.Add(this.label2);
            this.gradientPanelBody.Controls.Add(this.txtWard);
            this.gradientPanelBody.Controls.Add(this.label1);
            this.gradientPanelBody.Controls.Add(this.txtDocNo);
            this.gradientPanelBody.Location = new System.Drawing.Point(0, 55);
            this.gradientPanelBody.Name = "gradientPanelBody";
            this.gradientPanelBody.Size = new System.Drawing.Size(1672, 866);
            this.gradientPanelBody.TabIndex = 2;
            // 
            // btnReload
            // 
            this.btnReload.BackgroundImage = global::EMR_Win.Properties.Resources.Refresh;
            this.btnReload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnReload.Location = new System.Drawing.Point(1561, 12);
            this.btnReload.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(37, 35);
            this.btnReload.TabIndex = 44;
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackgroundImage = global::EMR_Win.Properties.Resources.JobStatus2;
            this.btnBrowse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnBrowse.Location = new System.Drawing.Point(1481, 9);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(59, 44);
            this.btnBrowse.TabIndex = 43;
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(897, 18);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 26);
            this.label5.TabIndex = 42;
            this.label5.Text = "Date / Time";
            // 
            // dtpDocDT
            // 
            this.dtpDocDT.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDocDT.Location = new System.Drawing.Point(1016, 15);
            this.dtpDocDT.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dtpDocDT.Name = "dtpDocDT";
            this.dtpDocDT.Size = new System.Drawing.Size(402, 33);
            this.dtpDocDT.TabIndex = 41;
            // 
            // txtAssistant
            // 
            this.txtAssistant.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAssistant.Location = new System.Drawing.Point(505, 65);
            this.txtAssistant.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtAssistant.Name = "txtAssistant";
            this.txtAssistant.Size = new System.Drawing.Size(246, 33);
            this.txtAssistant.TabIndex = 40;
            this.txtAssistant.DoubleClick += new System.EventHandler(this.txtAssistant_DoubleClick);
            // 
            // lbAssistant
            // 
            this.lbAssistant.AutoSize = true;
            this.lbAssistant.BackColor = System.Drawing.Color.Transparent;
            this.lbAssistant.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAssistant.Location = new System.Drawing.Point(433, 65);
            this.lbAssistant.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbAssistant.Name = "lbAssistant";
            this.lbAssistant.Size = new System.Drawing.Size(68, 26);
            this.lbAssistant.TabIndex = 39;
            this.lbAssistant.Text = "Assistant";
            // 
            // lbEndoscopist
            // 
            this.lbEndoscopist.AutoSize = true;
            this.lbEndoscopist.BackColor = System.Drawing.Color.Transparent;
            this.lbEndoscopist.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEndoscopist.Location = new System.Drawing.Point(59, 66);
            this.lbEndoscopist.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbEndoscopist.Name = "lbEndoscopist";
            this.lbEndoscopist.Size = new System.Drawing.Size(88, 26);
            this.lbEndoscopist.TabIndex = 38;
            this.lbEndoscopist.Text = "Endoscopist";
            this.lbEndoscopist.Click += new System.EventHandler(this.lbEndoscopist_Click);
            // 
            // txtEndoscopist
            // 
            this.txtEndoscopist.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEndoscopist.Location = new System.Drawing.Point(158, 70);
            this.txtEndoscopist.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtEndoscopist.Name = "txtEndoscopist";
            this.txtEndoscopist.Size = new System.Drawing.Size(260, 33);
            this.txtEndoscopist.TabIndex = 37;
            this.txtEndoscopist.DoubleClick += new System.EventHandler(this.txtEndoscopist_DoubleClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(439, 11);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 26);
            this.label2.TabIndex = 36;
            this.label2.Text = "Ward";
            // 
            // txtWard
            // 
            this.txtWard.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWard.Location = new System.Drawing.Point(505, 8);
            this.txtWard.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtWard.Name = "txtWard";
            this.txtWard.Size = new System.Drawing.Size(246, 33);
            this.txtWard.TabIndex = 35;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(59, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 26);
            this.label1.TabIndex = 34;
            this.label1.Text = "Doc No.";
            // 
            // txtDocNo
            // 
            this.txtDocNo.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocNo.Location = new System.Drawing.Point(158, 9);
            this.txtDocNo.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtDocNo.Name = "txtDocNo";
            this.txtDocNo.Size = new System.Drawing.Size(260, 33);
            this.txtDocNo.TabIndex = 33;
            // 
            // cboEndoscopist
            // 
            this.cboEndoscopist.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEndoscopist.FormattingEnabled = true;
            this.cboEndoscopist.Location = new System.Drawing.Point(158, 65);
            this.cboEndoscopist.Name = "cboEndoscopist";
            this.cboEndoscopist.Size = new System.Drawing.Size(260, 38);
            this.cboEndoscopist.TabIndex = 45;
            this.cboEndoscopist.SelectedValueChanged += new System.EventHandler(this.cboEndoscopist_SelectedValueChanged);
            // 
            // cboAssistant
            // 
            this.cboAssistant.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboAssistant.FormattingEnabled = true;
            this.cboAssistant.Location = new System.Drawing.Point(506, 60);
            this.cboAssistant.Name = "cboAssistant";
            this.cboAssistant.Size = new System.Drawing.Size(245, 38);
            this.cboAssistant.TabIndex = 45;
            this.cboAssistant.SelectedValueChanged += new System.EventHandler(this.cboAssistant_SelectedValueChanged);
            // 
            // splitContainerBody
            // 
            this.splitContainerBody.BackColor = System.Drawing.SystemColors.Window;
            this.splitContainerBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerBody.Location = new System.Drawing.Point(0, 0);
            this.splitContainerBody.Name = "splitContainerBody";
            this.splitContainerBody.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerBody.Panel1
            // 
            this.splitContainerBody.Panel1.Controls.Add(this.lstPhoto);
            this.splitContainerBody.Panel1.Controls.Add(this.chkUpdated);
            this.splitContainerBody.Panel1.Controls.Add(this.txtDocID);
            this.splitContainerBody.Panel1.Controls.Add(this.txtPatientID);
            // 
            // splitContainerBody.Panel2
            // 
            this.splitContainerBody.Panel2.Controls.Add(this.gradientPanelBody);
            this.splitContainerBody.Size = new System.Drawing.Size(1672, 922);
            this.splitContainerBody.SplitterDistance = 38;
            this.splitContainerBody.TabIndex = 46;
            // 
            // btnUpDown
            // 
            this.btnUpDown.BackgroundImage = global::EMR_Win.Properties.Resources.down_arrow_2;
            this.btnUpDown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnUpDown.Location = new System.Drawing.Point(0, 0);
            this.btnUpDown.Name = "btnUpDown";
            this.btnUpDown.Size = new System.Drawing.Size(39, 24);
            this.btnUpDown.TabIndex = 107;
            this.btnUpDown.Tag = "2";
            this.btnUpDown.UseVisualStyleBackColor = true;
            this.btnUpDown.Click += new System.EventHandler(this.btnUpDown_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(61, 163);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 30);
            this.label9.TabIndex = 108;
            this.label9.Text = "CONSENT :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(60, 221);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(124, 30);
            this.label10.TabIndex = 108;
            this.label10.Text = "PREPARATION :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(60, 279);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 30);
            this.label11.TabIndex = 108;
            this.label11.Text = "PROCEDURE :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(60, 367);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 30);
            this.label12.TabIndex = 108;
            this.label12.Text = "FINDINGS :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(778, 367);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(129, 30);
            this.label13.TabIndex = 108;
            this.label13.Text = "INTERVENTION :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(83, 409);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(57, 30);
            this.label14.TabIndex = 108;
            this.label14.Text = "Cervix";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(83, 487);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(202, 60);
            this.label15.TabIndex = 108;
            this.label15.Text = "Vaginal Wall/Vaginal Vault\r\n(if applicable)";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(83, 559);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(60, 30);
            this.label16.TabIndex = 108;
            this.label16.Text = "Others";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(61, 615);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(99, 30);
            this.label17.TabIndex = 108;
            this.label17.Text = "DIAGNOSIS :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(61, 667);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(100, 30);
            this.label18.TabIndex = 108;
            this.label18.Text = "COMMENTS:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(61, 710);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(100, 30);
            this.label19.TabIndex = 108;
            this.label19.Text = "Instrument :";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(61, 754);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(105, 30);
            this.label20.TabIndex = 108;
            this.label20.Text = "INDICATION :";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(60, 794);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(111, 30);
            this.label21.TabIndex = 108;
            this.label21.Text = "ANAESTHESIA";
            // 
            // richTextBoxColpConsent
            // 
            this.richTextBoxColpConsent.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxColpConsent.Location = new System.Drawing.Point(233, 151);
            this.richTextBoxColpConsent.Name = "richTextBoxColpConsent";
            this.richTextBoxColpConsent.Size = new System.Drawing.Size(1392, 65);
            this.richTextBoxColpConsent.TabIndex = 109;
            this.richTextBoxColpConsent.Text = "Informed consent was obtained from the patient. The patient understood, read and " +
    "signed the consent form after being explained by \nthe medical officer about the " +
    "benefits and risks of the procedure.";
            // 
            // richTextBoxColpPreparation
            // 
            this.richTextBoxColpPreparation.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxColpPreparation.Location = new System.Drawing.Point(233, 217);
            this.richTextBoxColpPreparation.Name = "richTextBoxColpPreparation";
            this.richTextBoxColpPreparation.Size = new System.Drawing.Size(1392, 54);
            this.richTextBoxColpPreparation.TabIndex = 109;
            this.richTextBoxColpPreparation.Text = "Vital signs are monitored (Temp, BP, PR, SPO2) and the necessary preparations wer" +
    "e done.";
            // 
            // richTextBoxColpProcedure
            // 
            this.richTextBoxColpProcedure.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxColpProcedure.Location = new System.Drawing.Point(233, 274);
            this.richTextBoxColpProcedure.Name = "richTextBoxColpProcedure";
            this.richTextBoxColpProcedure.Size = new System.Drawing.Size(1392, 90);
            this.richTextBoxColpProcedure.TabIndex = 109;
            this.richTextBoxColpProcedure.Text = resources.GetString("richTextBoxColpProcedure.Text");
            // 
            // optColpCervix_Sat
            // 
            this.optColpCervix_Sat.AutoSize = true;
            this.optColpCervix_Sat.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpCervix_Sat.Location = new System.Drawing.Point(341, 405);
            this.optColpCervix_Sat.Name = "optColpCervix_Sat";
            this.optColpCervix_Sat.Size = new System.Drawing.Size(120, 34);
            this.optColpCervix_Sat.TabIndex = 110;
            this.optColpCervix_Sat.TabStop = true;
            this.optColpCervix_Sat.Text = "Satisfactory";
            this.optColpCervix_Sat.UseVisualStyleBackColor = true;
            // 
            // optColpCervix_Nonsat
            // 
            this.optColpCervix_Nonsat.AutoSize = true;
            this.optColpCervix_Nonsat.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpCervix_Nonsat.Location = new System.Drawing.Point(505, 405);
            this.optColpCervix_Nonsat.Name = "optColpCervix_Nonsat";
            this.optColpCervix_Nonsat.Size = new System.Drawing.Size(152, 34);
            this.optColpCervix_Nonsat.TabIndex = 110;
            this.optColpCervix_Nonsat.TabStop = true;
            this.optColpCervix_Nonsat.Text = "Non-satisfactory";
            this.optColpCervix_Nonsat.UseVisualStyleBackColor = true;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(778, 409);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(110, 30);
            this.label22.TabIndex = 108;
            this.label22.Text = "Punch Biopsy";
            // 
            // optColpBiopsy_YES
            // 
            this.optColpBiopsy_YES.AutoSize = true;
            this.optColpBiopsy_YES.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpBiopsy_YES.Location = new System.Drawing.Point(984, 407);
            this.optColpBiopsy_YES.Name = "optColpBiopsy_YES";
            this.optColpBiopsy_YES.Size = new System.Drawing.Size(57, 34);
            this.optColpBiopsy_YES.TabIndex = 110;
            this.optColpBiopsy_YES.TabStop = true;
            this.optColpBiopsy_YES.Text = "Yes";
            this.optColpBiopsy_YES.UseVisualStyleBackColor = true;
            // 
            // optColpBiopsy_NO
            // 
            this.optColpBiopsy_NO.AutoSize = true;
            this.optColpBiopsy_NO.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpBiopsy_NO.Location = new System.Drawing.Point(1148, 407);
            this.optColpBiopsy_NO.Name = "optColpBiopsy_NO";
            this.optColpBiopsy_NO.Size = new System.Drawing.Size(54, 34);
            this.optColpBiopsy_NO.TabIndex = 110;
            this.optColpBiopsy_NO.TabStop = true;
            this.optColpBiopsy_NO.Text = "No";
            this.optColpBiopsy_NO.UseVisualStyleBackColor = true;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(778, 487);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(56, 30);
            this.label23.TabIndex = 108;
            this.label23.Text = "LLETZ";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(778, 559);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(154, 30);
            this.label24.TabIndex = 108;
            this.label24.Text = "Tissue Sent for HPE";
            // 
            // optColpLLETZ_YES
            // 
            this.optColpLLETZ_YES.AutoSize = true;
            this.optColpLLETZ_YES.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpLLETZ_YES.Location = new System.Drawing.Point(984, 481);
            this.optColpLLETZ_YES.Name = "optColpLLETZ_YES";
            this.optColpLLETZ_YES.Size = new System.Drawing.Size(57, 34);
            this.optColpLLETZ_YES.TabIndex = 110;
            this.optColpLLETZ_YES.TabStop = true;
            this.optColpLLETZ_YES.Text = "Yes";
            this.optColpLLETZ_YES.UseVisualStyleBackColor = true;
            // 
            // optColpLLETX_NO
            // 
            this.optColpLLETX_NO.AutoSize = true;
            this.optColpLLETX_NO.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpLLETX_NO.Location = new System.Drawing.Point(1148, 481);
            this.optColpLLETX_NO.Name = "optColpLLETX_NO";
            this.optColpLLETX_NO.Size = new System.Drawing.Size(54, 34);
            this.optColpLLETX_NO.TabIndex = 110;
            this.optColpLLETX_NO.TabStop = true;
            this.optColpLLETX_NO.Text = "No";
            this.optColpLLETX_NO.UseVisualStyleBackColor = true;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(778, 615);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(172, 30);
            this.label25.TabIndex = 108;
            this.label25.Text = "Additional Procedure :";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(778, 667);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(107, 30);
            this.label26.TabIndex = 108;
            this.label26.Text = "FOLLOW UP :";
            // 
            // txtColpOthers
            // 
            this.txtColpOthers.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpOthers.Location = new System.Drawing.Point(341, 556);
            this.txtColpOthers.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpOthers.Name = "txtColpOthers";
            this.txtColpOthers.Size = new System.Drawing.Size(303, 33);
            this.txtColpOthers.TabIndex = 95;
            // 
            // txtColpCervix_Desp
            // 
            this.txtColpCervix_Desp.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpCervix_Desp.Location = new System.Drawing.Point(341, 445);
            this.txtColpCervix_Desp.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpCervix_Desp.Name = "txtColpCervix_Desp";
            this.txtColpCervix_Desp.Size = new System.Drawing.Size(303, 33);
            this.txtColpCervix_Desp.TabIndex = 95;
            // 
            // txtColpVaginal_Wall
            // 
            this.txtColpVaginal_Wall.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpVaginal_Wall.Location = new System.Drawing.Point(341, 487);
            this.txtColpVaginal_Wall.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpVaginal_Wall.Name = "txtColpVaginal_Wall";
            this.txtColpVaginal_Wall.Size = new System.Drawing.Size(303, 33);
            this.txtColpVaginal_Wall.TabIndex = 95;
            // 
            // txtColpDiagnosis
            // 
            this.txtColpDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpDiagnosis.Location = new System.Drawing.Point(341, 605);
            this.txtColpDiagnosis.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpDiagnosis.Name = "txtColpDiagnosis";
            this.txtColpDiagnosis.Size = new System.Drawing.Size(303, 33);
            this.txtColpDiagnosis.TabIndex = 95;
            // 
            // txtColpComments
            // 
            this.txtColpComments.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpComments.Location = new System.Drawing.Point(341, 655);
            this.txtColpComments.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpComments.Name = "txtColpComments";
            this.txtColpComments.Size = new System.Drawing.Size(303, 33);
            this.txtColpComments.TabIndex = 95;
            // 
            // txtColpInstrument
            // 
            this.txtColpInstrument.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpInstrument.Location = new System.Drawing.Point(341, 702);
            this.txtColpInstrument.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpInstrument.Name = "txtColpInstrument";
            this.txtColpInstrument.Size = new System.Drawing.Size(303, 33);
            this.txtColpInstrument.TabIndex = 95;
            // 
            // txtColpIndication
            // 
            this.txtColpIndication.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpIndication.Location = new System.Drawing.Point(341, 748);
            this.txtColpIndication.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpIndication.Name = "txtColpIndication";
            this.txtColpIndication.Size = new System.Drawing.Size(303, 33);
            this.txtColpIndication.TabIndex = 95;
            // 
            // optColpTissue_HPE_YES
            // 
            this.optColpTissue_HPE_YES.AutoSize = true;
            this.optColpTissue_HPE_YES.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpTissue_HPE_YES.Location = new System.Drawing.Point(984, 554);
            this.optColpTissue_HPE_YES.Name = "optColpTissue_HPE_YES";
            this.optColpTissue_HPE_YES.Size = new System.Drawing.Size(57, 34);
            this.optColpTissue_HPE_YES.TabIndex = 110;
            this.optColpTissue_HPE_YES.TabStop = true;
            this.optColpTissue_HPE_YES.Text = "Yes";
            this.optColpTissue_HPE_YES.UseVisualStyleBackColor = true;
            // 
            // optColpTissue_HPE_NO
            // 
            this.optColpTissue_HPE_NO.AutoSize = true;
            this.optColpTissue_HPE_NO.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optColpTissue_HPE_NO.Location = new System.Drawing.Point(1148, 554);
            this.optColpTissue_HPE_NO.Name = "optColpTissue_HPE_NO";
            this.optColpTissue_HPE_NO.Size = new System.Drawing.Size(54, 34);
            this.optColpTissue_HPE_NO.TabIndex = 110;
            this.optColpTissue_HPE_NO.TabStop = true;
            this.optColpTissue_HPE_NO.Text = "No";
            this.optColpTissue_HPE_NO.UseVisualStyleBackColor = true;
            // 
            // txtColpAdditional_Procedure
            // 
            this.txtColpAdditional_Procedure.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpAdditional_Procedure.Location = new System.Drawing.Point(984, 615);
            this.txtColpAdditional_Procedure.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpAdditional_Procedure.Name = "txtColpAdditional_Procedure";
            this.txtColpAdditional_Procedure.Size = new System.Drawing.Size(303, 33);
            this.txtColpAdditional_Procedure.TabIndex = 95;
            // 
            // txtColpFollow_Up
            // 
            this.txtColpFollow_Up.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColpFollow_Up.Location = new System.Drawing.Point(984, 664);
            this.txtColpFollow_Up.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtColpFollow_Up.Name = "txtColpFollow_Up";
            this.txtColpFollow_Up.Size = new System.Drawing.Size(303, 33);
            this.txtColpFollow_Up.TabIndex = 95;
            // 
            // chkColpNA
            // 
            this.chkColpNA.AutoSize = true;
            this.chkColpNA.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkColpNA.Location = new System.Drawing.Point(341, 786);
            this.chkColpNA.Name = "chkColpNA";
            this.chkColpNA.Size = new System.Drawing.Size(55, 34);
            this.chkColpNA.TabIndex = 111;
            this.chkColpNA.Text = "NA";
            this.chkColpNA.UseVisualStyleBackColor = true;
            // 
            // chkColpLocal
            // 
            this.chkColpLocal.AutoSize = true;
            this.chkColpLocal.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkColpLocal.Location = new System.Drawing.Point(458, 786);
            this.chkColpLocal.Name = "chkColpLocal";
            this.chkColpLocal.Size = new System.Drawing.Size(73, 34);
            this.chkColpLocal.TabIndex = 111;
            this.chkColpLocal.Text = "Local";
            this.chkColpLocal.UseVisualStyleBackColor = true;
            // 
            // chkColpSpinal
            // 
            this.chkColpSpinal.AutoSize = true;
            this.chkColpSpinal.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkColpSpinal.Location = new System.Drawing.Point(586, 786);
            this.chkColpSpinal.Name = "chkColpSpinal";
            this.chkColpSpinal.Size = new System.Drawing.Size(79, 34);
            this.chkColpSpinal.TabIndex = 111;
            this.chkColpSpinal.Text = "Spinal";
            this.chkColpSpinal.UseVisualStyleBackColor = true;
            // 
            // chkColpSedation
            // 
            this.chkColpSedation.AutoSize = true;
            this.chkColpSedation.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkColpSedation.Location = new System.Drawing.Point(341, 826);
            this.chkColpSedation.Name = "chkColpSedation";
            this.chkColpSedation.Size = new System.Drawing.Size(98, 34);
            this.chkColpSedation.TabIndex = 111;
            this.chkColpSedation.Text = "Sedation";
            this.chkColpSedation.UseVisualStyleBackColor = true;
            // 
            // chkColpOthers
            // 
            this.chkColpOthers.AutoSize = true;
            this.chkColpOthers.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkColpOthers.Location = new System.Drawing.Point(586, 826);
            this.chkColpOthers.Name = "chkColpOthers";
            this.chkColpOthers.Size = new System.Drawing.Size(82, 34);
            this.chkColpOthers.TabIndex = 111;
            this.chkColpOthers.Text = "Others";
            this.chkColpOthers.UseVisualStyleBackColor = true;
            // 
            // chkColpGA
            // 
            this.chkColpGA.AutoSize = true;
            this.chkColpGA.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkColpGA.Location = new System.Drawing.Point(458, 826);
            this.chkColpGA.Name = "chkColpGA";
            this.chkColpGA.Size = new System.Drawing.Size(54, 34);
            this.chkColpGA.TabIndex = 111;
            this.chkColpGA.Text = "GA";
            this.chkColpGA.UseVisualStyleBackColor = true;
            // 
            // txtDocID
            // 
            this.txtDocID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDocID.Location = new System.Drawing.Point(487, 12);
            this.txtDocID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(139, 33);
            this.txtDocID.TabIndex = 97;
            this.txtDocID.Visible = false;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(652, 12);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(139, 33);
            this.txtPatientID.TabIndex = 97;
            this.txtPatientID.Visible = false;
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.BackColor = System.Drawing.SystemColors.Window;
            this.chkUpdated.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUpdated.Location = new System.Drawing.Point(833, 14);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(84, 28);
            this.chkUpdated.TabIndex = 98;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = false;
            this.chkUpdated.Visible = false;
            // 
            // lstPhoto
            // 
            this.lstPhoto.HideSelection = false;
            this.lstPhoto.Location = new System.Drawing.Point(3, 9);
            this.lstPhoto.Name = "lstPhoto";
            this.lstPhoto.Size = new System.Drawing.Size(1791, 120);
            this.lstPhoto.TabIndex = 112;
            this.lstPhoto.UseCompatibleStateImageBehavior = false;
            this.lstPhoto.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstPhoto_MouseClick);
            // 
            // Colposocopy_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1672, 922);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.splitContainerBody);
            this.Name = "Colposocopy_Form";
            this.Text = "Colposocopy_Form";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Colposocopy_Form_FormClosing);
            this.Load += new System.EventHandler(this.Colposocopy_Form_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.gradientPanelBody.ResumeLayout(false);
            this.gradientPanelBody.PerformLayout();
            this.splitContainerBody.Panel1.ResumeLayout(false);
            this.splitContainerBody.Panel1.PerformLayout();
            this.splitContainerBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerBody)).EndInit();
            this.splitContainerBody.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel panelTop;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblTitle;
        private Controls.GradientPanel gradientPanelBody;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpDocDT;
        private System.Windows.Forms.TextBox txtAssistant;
        private System.Windows.Forms.Label lbAssistant;
        private System.Windows.Forms.Label lbEndoscopist;
        private System.Windows.Forms.TextBox txtEndoscopist;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtWard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDocNo;
        private System.Windows.Forms.ComboBox cboEndoscopist;
        private System.Windows.Forms.ComboBox cboAssistant;
        private System.Windows.Forms.SplitContainer splitContainerBody;
        private System.Windows.Forms.Button btnUpDown;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.RichTextBox richTextBoxColpConsent;
        private System.Windows.Forms.RichTextBox richTextBoxColpPreparation;
        private System.Windows.Forms.RichTextBox richTextBoxColpProcedure;
        private System.Windows.Forms.RadioButton optColpCervix_Nonsat;
        private System.Windows.Forms.RadioButton optColpCervix_Sat;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.RadioButton optColpBiopsy_NO;
        private System.Windows.Forms.RadioButton optColpBiopsy_YES;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.RadioButton optColpLLETX_NO;
        private System.Windows.Forms.RadioButton optColpLLETZ_YES;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtColpCervix_Desp;
        private System.Windows.Forms.TextBox txtColpVaginal_Wall;
        private System.Windows.Forms.TextBox txtColpComments;
        private System.Windows.Forms.TextBox txtColpDiagnosis;
        private System.Windows.Forms.TextBox txtColpOthers;
        private System.Windows.Forms.TextBox txtColpIndication;
        private System.Windows.Forms.TextBox txtColpInstrument;
        private System.Windows.Forms.RadioButton optColpTissue_HPE_NO;
        private System.Windows.Forms.RadioButton optColpTissue_HPE_YES;
        private System.Windows.Forms.TextBox txtColpFollow_Up;
        private System.Windows.Forms.TextBox txtColpAdditional_Procedure;
        private System.Windows.Forms.CheckBox chkColpNA;
        private System.Windows.Forms.CheckBox chkColpOthers;
        private System.Windows.Forms.CheckBox chkColpSpinal;
        private System.Windows.Forms.CheckBox chkColpGA;
        private System.Windows.Forms.CheckBox chkColpLocal;
        private System.Windows.Forms.CheckBox chkColpSedation;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.ListView lstPhoto;
    }
}