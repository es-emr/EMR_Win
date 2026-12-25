
namespace EMR_Win.UI
{
    partial class Patient_Browser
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
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.txtFilRegNo = new System.Windows.Forms.TextBox();
            this.cboFilDepartment = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboFilProcedure = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboFilDoctor = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chkAll = new System.Windows.Forms.CheckBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.txtFilPhone = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboFilAge = new System.Windows.Forms.ComboBox();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.txtFilAdmNo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFilPatientName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.panelBottom = new EMR_Win.Controls.GradientPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.dgvPatient = new System.Windows.Forms.DataGridView();
            this.dgvTxtPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtRegDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUAdmNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtSex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatient)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.label7);
            this.panelTop.Controls.Add(this.txtFilRegNo);
            this.panelTop.Controls.Add(this.cboFilDepartment);
            this.panelTop.Controls.Add(this.label6);
            this.panelTop.Controls.Add(this.cboFilProcedure);
            this.panelTop.Controls.Add(this.label4);
            this.panelTop.Controls.Add(this.cboFilDoctor);
            this.panelTop.Controls.Add(this.label3);
            this.panelTop.Controls.Add(this.chkAll);
            this.panelTop.Controls.Add(this.btnClear);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.label9);
            this.panelTop.Controls.Add(this.txtFilPhone);
            this.panelTop.Controls.Add(this.label8);
            this.panelTop.Controls.Add(this.cboFilAge);
            this.panelTop.Controls.Add(this.lblRegNo);
            this.panelTop.Controls.Add(this.txtFilAdmNo);
            this.panelTop.Controls.Add(this.label5);
            this.panelTop.Controls.Add(this.txtFilPatientName);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Controls.Add(this.dtpEndDate);
            this.panelTop.Controls.Add(this.dtpStartDate);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1115, 187);
            this.panelTop.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label7.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(581, 12);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 26);
            this.label7.TabIndex = 50;
            this.label7.Text = "Adm No.";
            // 
            // txtFilRegNo
            // 
            this.txtFilRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilRegNo.Location = new System.Drawing.Point(527, 42);
            this.txtFilRegNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFilRegNo.Name = "txtFilRegNo";
            this.txtFilRegNo.Size = new System.Drawing.Size(56, 33);
            this.txtFilRegNo.TabIndex = 49;
            // 
            // cboFilDepartment
            // 
            this.cboFilDepartment.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilDepartment.FormattingEnabled = true;
            this.cboFilDepartment.Location = new System.Drawing.Point(10, 122);
            this.cboFilDepartment.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboFilDepartment.Name = "cboFilDepartment";
            this.cboFilDepartment.Size = new System.Drawing.Size(245, 34);
            this.cboFilDepartment.TabIndex = 48;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label6.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(4, 92);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 26);
            this.label6.TabIndex = 47;
            this.label6.Text = "Department";
            // 
            // cboFilProcedure
            // 
            this.cboFilProcedure.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilProcedure.FormattingEnabled = true;
            this.cboFilProcedure.Location = new System.Drawing.Point(262, 122);
            this.cboFilProcedure.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboFilProcedure.Name = "cboFilProcedure";
            this.cboFilProcedure.Size = new System.Drawing.Size(245, 34);
            this.cboFilProcedure.TabIndex = 46;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label4.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(258, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 26);
            this.label4.TabIndex = 45;
            this.label4.Text = "Procedure";
            // 
            // cboFilDoctor
            // 
            this.cboFilDoctor.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilDoctor.FormattingEnabled = true;
            this.cboFilDoctor.Location = new System.Drawing.Point(668, 122);
            this.cboFilDoctor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboFilDoctor.Name = "cboFilDoctor";
            this.cboFilDoctor.Size = new System.Drawing.Size(207, 34);
            this.cboFilDoctor.TabIndex = 44;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(664, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 26);
            this.label3.TabIndex = 43;
            this.label3.Text = "Doctor Name";
            // 
            // chkAll
            // 
            this.chkAll.AutoSize = true;
            this.chkAll.BackColor = System.Drawing.Color.Transparent;
            this.chkAll.Checked = true;
            this.chkAll.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAll.Location = new System.Drawing.Point(460, 11);
            this.chkAll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chkAll.Name = "chkAll";
            this.chkAll.Size = new System.Drawing.Size(47, 30);
            this.chkAll.TabIndex = 41;
            this.chkAll.Text = "All";
            this.chkAll.UseVisualStyleBackColor = false;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(983, 120);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 38);
            this.btnClear.TabIndex = 40;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSearch.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(884, 118);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(95, 38);
            this.btnSearch.TabIndex = 39;
            this.btnSearch.Text = "&Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label9.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(881, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 26);
            this.label9.TabIndex = 38;
            this.label9.Text = "Phone";
            // 
            // txtFilPhone
            // 
            this.txtFilPhone.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPhone.Location = new System.Drawing.Point(885, 42);
            this.txtFilPhone.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFilPhone.Name = "txtFilPhone";
            this.txtFilPhone.Size = new System.Drawing.Size(193, 33);
            this.txtFilPhone.TabIndex = 37;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(522, 94);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 26);
            this.label8.TabIndex = 36;
            this.label8.Text = "Age";
            // 
            // cboFilAge
            // 
            this.cboFilAge.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFilAge.FormattingEnabled = true;
            this.cboFilAge.Location = new System.Drawing.Point(526, 122);
            this.cboFilAge.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboFilAge.Name = "cboFilAge";
            this.cboFilAge.Size = new System.Drawing.Size(128, 34);
            this.cboFilAge.TabIndex = 35;
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblRegNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(523, 12);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(62, 26);
            this.lblRegNo.TabIndex = 34;
            this.lblRegNo.Text = "Reg No.";
            // 
            // txtFilAdmNo
            // 
            this.txtFilAdmNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilAdmNo.Location = new System.Drawing.Point(587, 42);
            this.txtFilAdmNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFilAdmNo.Name = "txtFilAdmNo";
            this.txtFilAdmNo.Size = new System.Drawing.Size(68, 33);
            this.txtFilAdmNo.TabIndex = 33;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(667, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(99, 26);
            this.label5.TabIndex = 32;
            this.label5.Text = "Patient Name";
            // 
            // txtFilPatientName
            // 
            this.txtFilPatientName.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilPatientName.Location = new System.Drawing.Point(669, 42);
            this.txtFilPatientName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtFilPatientName.Name = "txtFilPatientName";
            this.txtFilPatientName.Size = new System.Drawing.Size(207, 33);
            this.txtFilPatientName.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(259, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 26);
            this.label2.TabIndex = 30;
            this.label2.Text = "To";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 26);
            this.label1.TabIndex = 29;
            this.label1.Text = "From";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.Location = new System.Drawing.Point(261, 42);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(245, 33);
            this.dtpEndDate.TabIndex = 28;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.CalendarFont = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStartDate.Location = new System.Drawing.Point(11, 42);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(245, 33);
            this.dtpStartDate.TabIndex = 27;
            // 
            // panelBottom
            // 
            this.panelBottom.Angle = 90F;
            this.panelBottom.Color1 = System.Drawing.Color.White;
            this.panelBottom.Color2 = System.Drawing.Color.White;
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Controls.Add(this.btnSelect);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 764);
            this.panelBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1115, 91);
            this.panelBottom.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(985, 26);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 38);
            this.btnClose.TabIndex = 42;
            this.btnClose.Text = "Clos&e";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSelect.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.Location = new System.Drawing.Point(886, 26);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(93, 38);
            this.btnSelect.TabIndex = 40;
            this.btnSelect.Text = "Selec&t";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // panelBody
            // 
            this.panelBody.Angle = 90F;
            this.panelBody.Color1 = System.Drawing.Color.White;
            this.panelBody.Color2 = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.dgvPatient);
            this.panelBody.Controls.Add(this.txtPatientID);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 187);
            this.panelBody.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1115, 577);
            this.panelBody.TabIndex = 2;
            // 
            // dgvPatient
            // 
            this.dgvPatient.AllowUserToAddRows = false;
            this.dgvPatient.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPatient.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPatient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtPatientID,
            this.dgvTxtRegDate,
            this.dgvTxtRegNo,
            this.dgvTxtUAdmNo,
            this.dgvTxtName,
            this.dgvTxtSex,
            this.dgvTxtAge,
            this.dgvTxtPhone,
            this.dgvTxtEmail,
            this.dgvTxtAddress,
            this.dgvTxtDoctor});
            this.dgvPatient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatient.Location = new System.Drawing.Point(0, 0);
            this.dgvPatient.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvPatient.Name = "dgvPatient";
            this.dgvPatient.ReadOnly = true;
            this.dgvPatient.RowHeadersWidth = 51;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvPatient.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPatient.RowTemplate.Height = 24;
            this.dgvPatient.Size = new System.Drawing.Size(1115, 577);
            this.dgvPatient.TabIndex = 0;
            this.dgvPatient.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatient_CellClick);
            this.dgvPatient.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatient_CellDoubleClick);
            // 
            // dgvTxtPatientID
            // 
            this.dgvTxtPatientID.DataPropertyName = "PATIENTID";
            this.dgvTxtPatientID.HeaderText = "PatientID";
            this.dgvTxtPatientID.MinimumWidth = 6;
            this.dgvTxtPatientID.Name = "dgvTxtPatientID";
            this.dgvTxtPatientID.ReadOnly = true;
            this.dgvTxtPatientID.Visible = false;
            this.dgvTxtPatientID.Width = 125;
            // 
            // dgvTxtRegDate
            // 
            this.dgvTxtRegDate.DataPropertyName = "REG_DATE";
            this.dgvTxtRegDate.HeaderText = "Reg Date";
            this.dgvTxtRegDate.MinimumWidth = 6;
            this.dgvTxtRegDate.Name = "dgvTxtRegDate";
            this.dgvTxtRegDate.ReadOnly = true;
            this.dgvTxtRegDate.Width = 125;
            // 
            // dgvTxtRegNo
            // 
            this.dgvTxtRegNo.DataPropertyName = "REGNO";
            this.dgvTxtRegNo.HeaderText = "Reg No.";
            this.dgvTxtRegNo.MinimumWidth = 6;
            this.dgvTxtRegNo.Name = "dgvTxtRegNo";
            this.dgvTxtRegNo.ReadOnly = true;
            this.dgvTxtRegNo.Width = 125;
            // 
            // dgvTxtUAdmNo
            // 
            this.dgvTxtUAdmNo.DataPropertyName = "U_ADMISSION_ID";
            this.dgvTxtUAdmNo.HeaderText = "Adm No.";
            this.dgvTxtUAdmNo.MinimumWidth = 6;
            this.dgvTxtUAdmNo.Name = "dgvTxtUAdmNo";
            this.dgvTxtUAdmNo.ReadOnly = true;
            this.dgvTxtUAdmNo.Width = 125;
            // 
            // dgvTxtName
            // 
            this.dgvTxtName.DataPropertyName = "PATIENT_NAME";
            this.dgvTxtName.HeaderText = "Name";
            this.dgvTxtName.MinimumWidth = 6;
            this.dgvTxtName.Name = "dgvTxtName";
            this.dgvTxtName.ReadOnly = true;
            this.dgvTxtName.Width = 125;
            // 
            // dgvTxtSex
            // 
            this.dgvTxtSex.DataPropertyName = "SEX";
            this.dgvTxtSex.HeaderText = "Sex";
            this.dgvTxtSex.MinimumWidth = 6;
            this.dgvTxtSex.Name = "dgvTxtSex";
            this.dgvTxtSex.ReadOnly = true;
            this.dgvTxtSex.Width = 125;
            // 
            // dgvTxtAge
            // 
            this.dgvTxtAge.DataPropertyName = "AGE";
            this.dgvTxtAge.HeaderText = "Age";
            this.dgvTxtAge.MinimumWidth = 6;
            this.dgvTxtAge.Name = "dgvTxtAge";
            this.dgvTxtAge.ReadOnly = true;
            this.dgvTxtAge.Width = 125;
            // 
            // dgvTxtPhone
            // 
            this.dgvTxtPhone.DataPropertyName = "PHONE";
            this.dgvTxtPhone.HeaderText = "Phone";
            this.dgvTxtPhone.MinimumWidth = 6;
            this.dgvTxtPhone.Name = "dgvTxtPhone";
            this.dgvTxtPhone.ReadOnly = true;
            this.dgvTxtPhone.Width = 125;
            // 
            // dgvTxtEmail
            // 
            this.dgvTxtEmail.DataPropertyName = "EMAIL";
            this.dgvTxtEmail.HeaderText = "Email";
            this.dgvTxtEmail.MinimumWidth = 6;
            this.dgvTxtEmail.Name = "dgvTxtEmail";
            this.dgvTxtEmail.ReadOnly = true;
            this.dgvTxtEmail.Width = 125;
            // 
            // dgvTxtAddress
            // 
            this.dgvTxtAddress.DataPropertyName = "ADDRESS";
            this.dgvTxtAddress.HeaderText = "Address";
            this.dgvTxtAddress.MinimumWidth = 6;
            this.dgvTxtAddress.Name = "dgvTxtAddress";
            this.dgvTxtAddress.ReadOnly = true;
            this.dgvTxtAddress.Width = 125;
            // 
            // dgvTxtDoctor
            // 
            this.dgvTxtDoctor.DataPropertyName = "DOCTOR_NAME";
            this.dgvTxtDoctor.HeaderText = "Doctor";
            this.dgvTxtDoctor.MinimumWidth = 6;
            this.dgvTxtDoctor.Name = "dgvTxtDoctor";
            this.dgvTxtDoctor.ReadOnly = true;
            this.dgvTxtDoctor.Width = 125;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(63, 490);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(29, 28);
            this.txtPatientID.TabIndex = 49;
            // 
            // Patient_Browser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 855);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Patient_Browser";
            this.Text = "Patient Browser";
            this.Load += new System.EventHandler(this.Patient_Browser_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatient)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel panelTop;
        private Controls.GradientPanel panelBottom;
        private Controls.GradientPanel panelBody;
        private System.Windows.Forms.CheckBox chkAll;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtFilPhone;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboFilAge;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.TextBox txtFilAdmNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFilPatientName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.DataGridView dgvPatient;
        private System.Windows.Forms.ComboBox cboFilDoctor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboFilProcedure;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboFilDepartment;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtFilRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtRegDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUAdmNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtSex;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtDoctor;
    }
}