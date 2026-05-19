using EMR_Win.Controls;

namespace EMR_Win.UI
{
    partial class frmHomeGI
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.gboxByType = new System.Windows.Forms.GroupBox();
            this.rdoByDocumentDate = new System.Windows.Forms.RadioButton();
            this.rdoByBookingDate = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.cboFilDoctor = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cboFilProcedure = new System.Windows.Forms.ComboBox();
            this.txtFilPatientName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFilRegNo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtFilDiagnosis = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboFilAge = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtFilPhone = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.dgvDocument = new System.Windows.Forms.DataGridView();
            this.dgvBooking = new System.Windows.Forms.DataGridView();
            this.dgvBTxtBookID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtBranchID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtDeptID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtGenderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtProcedureID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtPersonID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtAppDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtSex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtEndoscopist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtProcedure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBTxtDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvBBtnAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dgvDTxtDocID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtEndoscopist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtProcedure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvDTxtDiagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gboxStatus = new System.Windows.Forms.GroupBox();
            this.rdoNew = new System.Windows.Forms.RadioButton();
            this.rdoRegistered = new System.Windows.Forms.RadioButton();
            this.rdoAll = new System.Windows.Forms.RadioButton();
            this.panelTop.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.gboxByType.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocument)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooking)).BeginInit();
            this.gboxStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.gboxByType);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1775, 77);
            this.panelTop.TabIndex = 0;
            // 
            // panelBody
            // 
            this.panelBody.Angle = 90F;
            this.panelBody.Color1 = System.Drawing.Color.White;
            this.panelBody.Color2 = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.dgvDocument);
            this.panelBody.Controls.Add(this.dgvBooking);
            this.panelBody.Controls.Add(this.panel1);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 77);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1775, 729);
            this.panelBody.TabIndex = 1;
            // 
            // gboxByType
            // 
            this.gboxByType.Controls.Add(this.rdoByBookingDate);
            this.gboxByType.Controls.Add(this.rdoByDocumentDate);
            this.gboxByType.Location = new System.Drawing.Point(12, 12);
            this.gboxByType.Name = "gboxByType";
            this.gboxByType.Size = new System.Drawing.Size(1162, 59);
            this.gboxByType.TabIndex = 0;
            this.gboxByType.TabStop = false;
            this.gboxByType.Validated += new System.EventHandler(this.gboxByType_Validated);
            // 
            // rdoByDocumentDate
            // 
            this.rdoByDocumentDate.AutoSize = true;
            this.rdoByDocumentDate.Checked = true;
            this.rdoByDocumentDate.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByDocumentDate.Location = new System.Drawing.Point(25, 16);
            this.rdoByDocumentDate.Name = "rdoByDocumentDate";
            this.rdoByDocumentDate.Size = new System.Drawing.Size(185, 37);
            this.rdoByDocumentDate.TabIndex = 0;
            this.rdoByDocumentDate.TabStop = true;
            this.rdoByDocumentDate.Text = "By Document Date";
            this.rdoByDocumentDate.UseVisualStyleBackColor = true;
            // 
            // rdoByBookingDate
            // 
            this.rdoByBookingDate.AutoSize = true;
            this.rdoByBookingDate.Font = new System.Drawing.Font("Pyidaungsu", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoByBookingDate.Location = new System.Drawing.Point(265, 16);
            this.rdoByBookingDate.Name = "rdoByBookingDate";
            this.rdoByBookingDate.Size = new System.Drawing.Size(225, 37);
            this.rdoByBookingDate.TabIndex = 1;
            this.rdoByBookingDate.Text = "By Booking Target Date";
            this.rdoByBookingDate.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.gboxStatus);
            this.panel1.Controls.Add(this.btnNew);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txtFilPhone);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cboFilAge);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtFilDiagnosis);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtFilRegNo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtFilPatientName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cboFilProcedure);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cboFilDoctor);
            this.panel1.Controls.Add(this.dtpEndDate);
            this.panel1.Controls.Add(this.dtpStartDate);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1775, 153);
            this.panel1.TabIndex = 0;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Location = new System.Drawing.Point(37, 37);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(246, 33);
            this.dtpStartDate.TabIndex = 0;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(289, 37);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(246, 33);
            this.dtpEndDate.TabIndex = 1;
            // 
            // cboFilDoctor
            // 
            this.cboFilDoctor.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilDoctor.FormattingEnabled = true;
            this.cboFilDoctor.Location = new System.Drawing.Point(37, 107);
            this.cboFilDoctor.Name = "cboFilDoctor";
            this.cboFilDoctor.Size = new System.Drawing.Size(246, 34);
            this.cboFilDoctor.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(32, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 26);
            this.label1.TabIndex = 3;
            this.label1.Text = "From";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(284, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 26);
            this.label2.TabIndex = 4;
            this.label2.Text = "To";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 26);
            this.label3.TabIndex = 5;
            this.label3.Text = "Doctor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(284, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "Procedure";
            // 
            // cboFilProcedure
            // 
            this.cboFilProcedure.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilProcedure.FormattingEnabled = true;
            this.cboFilProcedure.Location = new System.Drawing.Point(289, 107);
            this.cboFilProcedure.Name = "cboFilProcedure";
            this.cboFilProcedure.Size = new System.Drawing.Size(246, 34);
            this.cboFilProcedure.TabIndex = 6;
            // 
            // txtFilPatientName
            // 
            this.txtFilPatientName.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPatientName.Location = new System.Drawing.Point(554, 37);
            this.txtFilPatientName.Name = "txtFilPatientName";
            this.txtFilPatientName.Size = new System.Drawing.Size(208, 33);
            this.txtFilPatientName.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(549, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 26);
            this.label5.TabIndex = 9;
            this.label5.Text = "Patient Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(763, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 26);
            this.label6.TabIndex = 11;
            this.label6.Text = "Reg No.";
            // 
            // txtFilRegNo
            // 
            this.txtFilRegNo.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilRegNo.Location = new System.Drawing.Point(768, 37);
            this.txtFilRegNo.Name = "txtFilRegNo";
            this.txtFilRegNo.Size = new System.Drawing.Size(95, 33);
            this.txtFilRegNo.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(549, 78);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 26);
            this.label7.TabIndex = 13;
            this.label7.Text = "Diagnosis";
            // 
            // txtFilDiagnosis
            // 
            this.txtFilDiagnosis.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilDiagnosis.Location = new System.Drawing.Point(554, 107);
            this.txtFilDiagnosis.Name = "txtFilDiagnosis";
            this.txtFilDiagnosis.Size = new System.Drawing.Size(309, 33);
            this.txtFilDiagnosis.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(875, 8);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 26);
            this.label8.TabIndex = 15;
            this.label8.Text = "Age";
            // 
            // cboFilAge
            // 
            this.cboFilAge.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilAge.FormattingEnabled = true;
            this.cboFilAge.Location = new System.Drawing.Point(880, 37);
            this.cboFilAge.Name = "cboFilAge";
            this.cboFilAge.Size = new System.Drawing.Size(116, 34);
            this.cboFilAge.TabIndex = 14;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(997, 8);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 26);
            this.label9.TabIndex = 17;
            this.label9.Text = "Phone";
            // 
            // txtFilPhone
            // 
            this.txtFilPhone.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPhone.Location = new System.Drawing.Point(1002, 37);
            this.txtFilPhone.Name = "txtFilPhone";
            this.txtFilPhone.Size = new System.Drawing.Size(195, 33);
            this.txtFilPhone.TabIndex = 16;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSearch.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(880, 107);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(95, 34);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(992, 107);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 34);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnNew.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(1215, 107);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(95, 34);
            this.btnNew.TabIndex = 21;
            this.btnNew.Text = "&New";
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.LightBlue;
            this.btnPrint.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(1102, 107);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(95, 34);
            this.btnPrint.TabIndex = 20;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // dgvDocument
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDocument.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDocument.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDocument.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvDTxtDocID,
            this.dgvDTxtPatientID,
            this.dgvDTxtDate,
            this.dgvDTxtDocNo,
            this.dgvDTxtRegNo,
            this.dgvDTxtName,
            this.dgvDTxtEndoscopist,
            this.dgvDTxtProcedure,
            this.dgvDTxtDiagnosis});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDocument.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDocument.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDocument.Location = new System.Drawing.Point(0, 153);
            this.dgvDocument.Name = "dgvDocument";
            this.dgvDocument.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDocument.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDocument.RowTemplate.Height = 24;
            this.dgvDocument.Size = new System.Drawing.Size(1775, 576);
            this.dgvDocument.TabIndex = 1;
            // 
            // dgvBooking
            // 
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooking.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBooking.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvBooking.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooking.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvBTxtBookID,
            this.dgvBTxtBranchID,
            this.dgvBTxtDeptID,
            this.dgvBTxtGenderID,
            this.dgvBTxtProcedureID,
            this.dgvBTxtPersonID,
            this.dgvBTxtAppDate,
            this.dgvBTxtName,
            this.dgvBTxtSex,
            this.dgvBTxtAge,
            this.dgvBTxtPhone,
            this.dgvBTxtEndoscopist,
            this.dgvBTxtProcedure,
            this.dgvBTxtDiagnosis,
            this.dgvBBtnAction});
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBooking.DefaultCellStyle = dataGridViewCellStyle7;
            this.dgvBooking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBooking.Location = new System.Drawing.Point(0, 153);
            this.dgvBooking.Name = "dgvBooking";
            this.dgvBooking.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooking.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvBooking.RowTemplate.Height = 24;
            this.dgvBooking.Size = new System.Drawing.Size(1775, 576);
            this.dgvBooking.TabIndex = 2;
            this.dgvBooking.Visible = false;
            // 
            // dgvBTxtBookID
            // 
            this.dgvBTxtBookID.DataPropertyName = "Book_ID";
            this.dgvBTxtBookID.HeaderText = "Book_ID";
            this.dgvBTxtBookID.MinimumWidth = 6;
            this.dgvBTxtBookID.Name = "dgvBTxtBookID";
            this.dgvBTxtBookID.Visible = false;
            this.dgvBTxtBookID.Width = 125;
            // 
            // dgvBTxtBranchID
            // 
            this.dgvBTxtBranchID.DataPropertyName = "BranchID";
            this.dgvBTxtBranchID.HeaderText = "BranchID";
            this.dgvBTxtBranchID.MinimumWidth = 6;
            this.dgvBTxtBranchID.Name = "dgvBTxtBranchID";
            this.dgvBTxtBranchID.Visible = false;
            this.dgvBTxtBranchID.Width = 125;
            // 
            // dgvBTxtDeptID
            // 
            this.dgvBTxtDeptID.DataPropertyName = "DeptID";
            this.dgvBTxtDeptID.HeaderText = "DeptID";
            this.dgvBTxtDeptID.MinimumWidth = 6;
            this.dgvBTxtDeptID.Name = "dgvBTxtDeptID";
            this.dgvBTxtDeptID.Visible = false;
            this.dgvBTxtDeptID.Width = 125;
            // 
            // dgvBTxtGenderID
            // 
            this.dgvBTxtGenderID.DataPropertyName = "Gender_ID";
            this.dgvBTxtGenderID.HeaderText = "Gender_ID";
            this.dgvBTxtGenderID.MinimumWidth = 6;
            this.dgvBTxtGenderID.Name = "dgvBTxtGenderID";
            this.dgvBTxtGenderID.Visible = false;
            this.dgvBTxtGenderID.Width = 125;
            // 
            // dgvBTxtProcedureID
            // 
            this.dgvBTxtProcedureID.DataPropertyName = "Procedure_ID";
            this.dgvBTxtProcedureID.HeaderText = "Procedure_ID";
            this.dgvBTxtProcedureID.MinimumWidth = 6;
            this.dgvBTxtProcedureID.Name = "dgvBTxtProcedureID";
            this.dgvBTxtProcedureID.Visible = false;
            this.dgvBTxtProcedureID.Width = 125;
            // 
            // dgvBTxtPersonID
            // 
            this.dgvBTxtPersonID.DataPropertyName = "Person_ID";
            this.dgvBTxtPersonID.HeaderText = "Person_ID";
            this.dgvBTxtPersonID.MinimumWidth = 6;
            this.dgvBTxtPersonID.Name = "dgvBTxtPersonID";
            this.dgvBTxtPersonID.Visible = false;
            this.dgvBTxtPersonID.Width = 125;
            // 
            // dgvBTxtAppDate
            // 
            this.dgvBTxtAppDate.DataPropertyName = "Appoint_Date";
            this.dgvBTxtAppDate.HeaderText = "Appoint Date";
            this.dgvBTxtAppDate.MinimumWidth = 6;
            this.dgvBTxtAppDate.Name = "dgvBTxtAppDate";
            this.dgvBTxtAppDate.Width = 125;
            // 
            // dgvBTxtName
            // 
            this.dgvBTxtName.DataPropertyName = "Patient_Name";
            this.dgvBTxtName.HeaderText = "Patient Name";
            this.dgvBTxtName.MinimumWidth = 6;
            this.dgvBTxtName.Name = "dgvBTxtName";
            this.dgvBTxtName.Width = 125;
            // 
            // dgvBTxtSex
            // 
            this.dgvBTxtSex.DataPropertyName = "Gender_Name";
            this.dgvBTxtSex.HeaderText = "Sex";
            this.dgvBTxtSex.MinimumWidth = 6;
            this.dgvBTxtSex.Name = "dgvBTxtSex";
            this.dgvBTxtSex.Width = 125;
            // 
            // dgvBTxtAge
            // 
            this.dgvBTxtAge.DataPropertyName = "Age";
            this.dgvBTxtAge.HeaderText = "Age";
            this.dgvBTxtAge.MinimumWidth = 6;
            this.dgvBTxtAge.Name = "dgvBTxtAge";
            this.dgvBTxtAge.Width = 125;
            // 
            // dgvBTxtPhone
            // 
            this.dgvBTxtPhone.DataPropertyName = "Phone";
            this.dgvBTxtPhone.HeaderText = "Phone";
            this.dgvBTxtPhone.MinimumWidth = 6;
            this.dgvBTxtPhone.Name = "dgvBTxtPhone";
            this.dgvBTxtPhone.Width = 125;
            // 
            // dgvBTxtEndoscopist
            // 
            this.dgvBTxtEndoscopist.DataPropertyName = "Person_Name";
            this.dgvBTxtEndoscopist.HeaderText = "Endoscopist";
            this.dgvBTxtEndoscopist.MinimumWidth = 6;
            this.dgvBTxtEndoscopist.Name = "dgvBTxtEndoscopist";
            this.dgvBTxtEndoscopist.Width = 125;
            // 
            // dgvBTxtProcedure
            // 
            this.dgvBTxtProcedure.DataPropertyName = "Procedure_Name";
            this.dgvBTxtProcedure.HeaderText = "Procedure";
            this.dgvBTxtProcedure.MinimumWidth = 6;
            this.dgvBTxtProcedure.Name = "dgvBTxtProcedure";
            this.dgvBTxtProcedure.Width = 125;
            // 
            // dgvBTxtDiagnosis
            // 
            this.dgvBTxtDiagnosis.DataPropertyName = "Diagnosis";
            this.dgvBTxtDiagnosis.HeaderText = "Diagnosis";
            this.dgvBTxtDiagnosis.MinimumWidth = 6;
            this.dgvBTxtDiagnosis.Name = "dgvBTxtDiagnosis";
            this.dgvBTxtDiagnosis.Width = 125;
            // 
            // dgvBBtnAction
            // 
            this.dgvBBtnAction.HeaderText = "Action";
            this.dgvBBtnAction.MinimumWidth = 6;
            this.dgvBBtnAction.Name = "dgvBBtnAction";
            this.dgvBBtnAction.Width = 125;
            // 
            // dgvDTxtDocID
            // 
            this.dgvDTxtDocID.DataPropertyName = "DocID";
            this.dgvDTxtDocID.HeaderText = "DocID";
            this.dgvDTxtDocID.MinimumWidth = 6;
            this.dgvDTxtDocID.Name = "dgvDTxtDocID";
            this.dgvDTxtDocID.Visible = false;
            this.dgvDTxtDocID.Width = 125;
            // 
            // dgvDTxtPatientID
            // 
            this.dgvDTxtPatientID.DataPropertyName = "PatientID";
            this.dgvDTxtPatientID.HeaderText = "Patient ID";
            this.dgvDTxtPatientID.MinimumWidth = 6;
            this.dgvDTxtPatientID.Name = "dgvDTxtPatientID";
            this.dgvDTxtPatientID.Visible = false;
            this.dgvDTxtPatientID.Width = 125;
            // 
            // dgvDTxtDate
            // 
            this.dgvDTxtDate.DataPropertyName = "DocDate";
            this.dgvDTxtDate.HeaderText = "Date";
            this.dgvDTxtDate.MinimumWidth = 6;
            this.dgvDTxtDate.Name = "dgvDTxtDate";
            this.dgvDTxtDate.Width = 125;
            // 
            // dgvDTxtDocNo
            // 
            this.dgvDTxtDocNo.DataPropertyName = "DocNo";
            this.dgvDTxtDocNo.HeaderText = "Doc No.";
            this.dgvDTxtDocNo.MinimumWidth = 6;
            this.dgvDTxtDocNo.Name = "dgvDTxtDocNo";
            this.dgvDTxtDocNo.Width = 125;
            // 
            // dgvDTxtRegNo
            // 
            this.dgvDTxtRegNo.DataPropertyName = "RegNo";
            this.dgvDTxtRegNo.HeaderText = "Reg No.";
            this.dgvDTxtRegNo.MinimumWidth = 6;
            this.dgvDTxtRegNo.Name = "dgvDTxtRegNo";
            this.dgvDTxtRegNo.Width = 125;
            // 
            // dgvDTxtName
            // 
            this.dgvDTxtName.DataPropertyName = "PatientName";
            this.dgvDTxtName.HeaderText = "Patient Name";
            this.dgvDTxtName.MinimumWidth = 6;
            this.dgvDTxtName.Name = "dgvDTxtName";
            this.dgvDTxtName.Width = 125;
            // 
            // dgvDTxtEndoscopist
            // 
            this.dgvDTxtEndoscopist.DataPropertyName = "Endoscopist";
            this.dgvDTxtEndoscopist.HeaderText = "Endoscopist";
            this.dgvDTxtEndoscopist.MinimumWidth = 6;
            this.dgvDTxtEndoscopist.Name = "dgvDTxtEndoscopist";
            this.dgvDTxtEndoscopist.Width = 125;
            // 
            // dgvDTxtProcedure
            // 
            this.dgvDTxtProcedure.DataPropertyName = "Procedure_Name";
            this.dgvDTxtProcedure.HeaderText = "Procedure";
            this.dgvDTxtProcedure.MinimumWidth = 6;
            this.dgvDTxtProcedure.Name = "dgvDTxtProcedure";
            this.dgvDTxtProcedure.Width = 125;
            // 
            // dgvDTxtDiagnosis
            // 
            this.dgvDTxtDiagnosis.DataPropertyName = "Diagnosis";
            this.dgvDTxtDiagnosis.HeaderText = "Diagnosis";
            this.dgvDTxtDiagnosis.MinimumWidth = 6;
            this.dgvDTxtDiagnosis.Name = "dgvDTxtDiagnosis";
            this.dgvDTxtDiagnosis.Width = 125;
            // 
            // gboxStatus
            // 
            this.gboxStatus.Controls.Add(this.rdoAll);
            this.gboxStatus.Controls.Add(this.rdoRegistered);
            this.gboxStatus.Controls.Add(this.rdoNew);
            this.gboxStatus.Location = new System.Drawing.Point(1215, 20);
            this.gboxStatus.Name = "gboxStatus";
            this.gboxStatus.Size = new System.Drawing.Size(273, 63);
            this.gboxStatus.TabIndex = 22;
            this.gboxStatus.TabStop = false;
            this.gboxStatus.Visible = false;
            // 
            // rdoNew
            // 
            this.rdoNew.AutoSize = true;
            this.rdoNew.Checked = true;
            this.rdoNew.Location = new System.Drawing.Point(24, 26);
            this.rdoNew.Name = "rdoNew";
            this.rdoNew.Size = new System.Drawing.Size(56, 21);
            this.rdoNew.TabIndex = 0;
            this.rdoNew.TabStop = true;
            this.rdoNew.Text = "New";
            this.rdoNew.UseVisualStyleBackColor = true;
            // 
            // rdoRegistered
            // 
            this.rdoRegistered.AutoSize = true;
            this.rdoRegistered.Location = new System.Drawing.Point(98, 25);
            this.rdoRegistered.Name = "rdoRegistered";
            this.rdoRegistered.Size = new System.Drawing.Size(98, 21);
            this.rdoRegistered.TabIndex = 1;
            this.rdoRegistered.Text = "Registered";
            this.rdoRegistered.UseVisualStyleBackColor = true;
            // 
            // rdoAll
            // 
            this.rdoAll.AutoSize = true;
            this.rdoAll.Location = new System.Drawing.Point(202, 27);
            this.rdoAll.Name = "rdoAll";
            this.rdoAll.Size = new System.Drawing.Size(44, 21);
            this.rdoAll.TabIndex = 2;
            this.rdoAll.Text = "All";
            this.rdoAll.UseVisualStyleBackColor = true;
            // 
            // frmHomeGI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1775, 806);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Name = "frmHomeGI";
            this.Text = "Home";
            this.Load += new System.EventHandler(this.frmHomeGI_Load);
            this.panelTop.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.gboxByType.ResumeLayout(false);
            this.gboxByType.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocument)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooking)).EndInit();
            this.gboxStatus.ResumeLayout(false);
            this.gboxStatus.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private GradientPanel panelTop;
        private GradientPanel panelBody;
        private System.Windows.Forms.GroupBox gboxByType;
        private System.Windows.Forms.RadioButton rdoByBookingDate;
        private System.Windows.Forms.RadioButton rdoByDocumentDate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboFilDoctor;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboFilProcedure;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFilPatientName;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtFilPhone;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboFilAge;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtFilDiagnosis;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtFilRegNo;
        private System.Windows.Forms.DataGridView dgvDocument;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDocID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtEndoscopist;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtProcedure;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvDTxtDiagnosis;
        private System.Windows.Forms.DataGridView dgvBooking;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtBookID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtBranchID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtDeptID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtGenderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtProcedureID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtPersonID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtAppDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtSex;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtEndoscopist;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtProcedure;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvBTxtDiagnosis;
        private System.Windows.Forms.DataGridViewButtonColumn dgvBBtnAction;
        private System.Windows.Forms.GroupBox gboxStatus;
        private System.Windows.Forms.RadioButton rdoAll;
        private System.Windows.Forms.RadioButton rdoRegistered;
        private System.Windows.Forms.RadioButton rdoNew;
    }
}