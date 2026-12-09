using System;
using System.Drawing;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    partial class frmAppointmentEntry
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
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnPrintSlip = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblAppID = new System.Windows.Forms.Label();
            this.txtAppID = new System.Windows.Forms.TextBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.grpPatient = new System.Windows.Forms.GroupBox();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.txtRegNo = new System.Windows.Forms.TextBox();
            this.btnFindPatient = new System.Windows.Forms.Button();
            this.lblPatientID = new System.Windows.Forms.Label();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.lblRequiredName = new System.Windows.Forms.Label();
            this.lblContactNo = new System.Windows.Forms.Label();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.lblContactEmail = new System.Windows.Forms.Label();
            this.txtContactEmail = new System.Windows.Forms.TextBox();
            this.chkWalkIn = new System.Windows.Forms.CheckBox();
            this.grpClinical = new System.Windows.Forms.GroupBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.cboDept = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cboDoctor = new System.Windows.Forms.ComboBox();
            this.lblAppDate = new System.Windows.Forms.Label();
            this.dtpAppDate = new System.Windows.Forms.DateTimePicker();
            this.lblAppTime = new System.Windows.Forms.Label();
            this.dtpAppTime = new System.Windows.Forms.DateTimePicker();
            this.lblDiagCode = new System.Windows.Forms.Label();
            this.txtDiagCode = new System.Windows.Forms.TextBox();
            this.btnLookupDiag = new System.Windows.Forms.Button();
            this.lblProcCode = new System.Windows.Forms.Label();
            this.txtProcCode = new System.Windows.Forms.TextBox();
            this.btnLookupProc = new System.Windows.Forms.Button();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.grpSchedule = new System.Windows.Forms.GroupBox();
            this.lblFilterDoctor = new System.Windows.Forms.Label();
            this.cboFilterDoctor = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.gPanelTop.SuspendLayout();
            this.grpPatient.SuspendLayout();
            this.grpClinical.SuspendLayout();
            this.grpSchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.gPanelFill.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelTop
            // 
            this.gPanelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.gPanelTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gPanelTop.Controls.Add(this.lblDept);
            this.gPanelTop.Controls.Add(this.btnNew);
            this.gPanelTop.Controls.Add(this.cboDept);
            this.gPanelTop.Controls.Add(this.btnSave);
            this.gPanelTop.Controls.Add(this.btnUpdate);
            this.gPanelTop.Controls.Add(this.btnDelete);
            this.gPanelTop.Controls.Add(this.btnClear);
            this.gPanelTop.Controls.Add(this.btnPrintSlip);
            this.gPanelTop.Controls.Add(this.btnClose);
            this.gPanelTop.Controls.Add(this.lblBranch);
            this.gPanelTop.Controls.Add(this.cboBranch);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(1212, 96);
            this.gPanelTop.TabIndex = 0;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(12, 18);
            this.btnNew.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(87, 62);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "New (F2)";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(105, 18);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(89, 62);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save (F3)";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(201, 18);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 62);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update (F4)";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(308, 18);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(96, 62);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete (F5)";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(412, 18);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(89, 62);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear (F6)";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnPrintSlip
            // 
            this.btnPrintSlip.Location = new System.Drawing.Point(508, 18);
            this.btnPrintSlip.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnPrintSlip.Name = "btnPrintSlip";
            this.btnPrintSlip.Size = new System.Drawing.Size(89, 62);
            this.btnPrintSlip.TabIndex = 5;
            this.btnPrintSlip.Text = "Print Slip";
            this.btnPrintSlip.UseVisualStyleBackColor = true;
            this.btnPrintSlip.Click += new System.EventHandler(this.btnPrintSlip_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(604, 18);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(77, 62);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblAppID
            // 
            this.lblAppID.AutoSize = true;
            this.lblAppID.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppID.Location = new System.Drawing.Point(17, 48);
            this.lblAppID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppID.Name = "lblAppID";
            this.lblAppID.Size = new System.Drawing.Size(57, 26);
            this.lblAppID.TabIndex = 7;
            this.lblAppID.Text = "App ID:";
            // 
            // txtAppID
            // 
            this.txtAppID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtAppID.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAppID.Location = new System.Drawing.Point(121, 38);
            this.txtAppID.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtAppID.Name = "txtAppID";
            this.txtAppID.ReadOnly = true;
            this.txtAppID.Size = new System.Drawing.Size(164, 33);
            this.txtAppID.TabIndex = 8;
            this.txtAppID.TabStop = false;
            this.txtAppID.Text = "NEW / Auto";
            this.txtAppID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.Location = new System.Drawing.Point(940, 34);
            this.lblBranch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(61, 26);
            this.lblBranch.TabIndex = 9;
            this.lblBranch.Text = "Branch:";
            this.lblBranch.Visible = false;
            // 
            // cboBranch
            // 
            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.FormattingEnabled = true;
            this.cboBranch.Location = new System.Drawing.Point(1000, 28);
            this.cboBranch.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboBranch.Name = "cboBranch";
            this.cboBranch.Size = new System.Drawing.Size(193, 34);
            this.cboBranch.TabIndex = 7;
            this.cboBranch.Visible = false;
            // 
            // grpPatient
            // 
            this.grpPatient.Controls.Add(this.lblRegNo);
            this.grpPatient.Controls.Add(this.txtRegNo);
            this.grpPatient.Controls.Add(this.btnFindPatient);
            this.grpPatient.Controls.Add(this.lblPatientID);
            this.grpPatient.Controls.Add(this.txtPatientID);
            this.grpPatient.Controls.Add(this.lblPatientName);
            this.grpPatient.Controls.Add(this.txtPatientName);
            this.grpPatient.Controls.Add(this.lblRequiredName);
            this.grpPatient.Controls.Add(this.lblContactNo);
            this.grpPatient.Controls.Add(this.txtContactNo);
            this.grpPatient.Controls.Add(this.lblContactEmail);
            this.grpPatient.Controls.Add(this.txtContactEmail);
            this.grpPatient.Controls.Add(this.chkWalkIn);
            this.grpPatient.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.grpPatient.Location = new System.Drawing.Point(14, 23);
            this.grpPatient.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grpPatient.Name = "grpPatient";
            this.grpPatient.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grpPatient.Size = new System.Drawing.Size(520, 396);
            this.grpPatient.TabIndex = 1;
            this.grpPatient.TabStop = false;
            this.grpPatient.Text = "Patient Details";
            // 
            // lblRegNo
            // 
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegNo.Location = new System.Drawing.Point(17, 46);
            this.lblRegNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(62, 26);
            this.lblRegNo.TabIndex = 0;
            this.lblRegNo.Text = "Reg No:";
            // 
            // txtRegNo
            // 
            this.txtRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegNo.Location = new System.Drawing.Point(132, 40);
            this.txtRegNo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtRegNo.MaxLength = 50;
            this.txtRegNo.Name = "txtRegNo";
            this.txtRegNo.Size = new System.Drawing.Size(233, 33);
            this.txtRegNo.TabIndex = 0;
            this.txtRegNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRegNo_KeyDown);
            // 
            // btnFindPatient
            // 
            this.btnFindPatient.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFindPatient.Location = new System.Drawing.Point(372, 38);
            this.btnFindPatient.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnFindPatient.Name = "btnFindPatient";
            this.btnFindPatient.Size = new System.Drawing.Size(128, 44);
            this.btnFindPatient.TabIndex = 1;
            this.btnFindPatient.Text = "Find Patient";
            this.btnFindPatient.UseVisualStyleBackColor = true;
            this.btnFindPatient.Click += new System.EventHandler(this.btnFindPatient_Click);
            // 
            // lblPatientID
            // 
            this.lblPatientID.AutoSize = true;
            this.lblPatientID.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientID.Location = new System.Drawing.Point(17, 96);
            this.lblPatientID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPatientID.Name = "lblPatientID";
            this.lblPatientID.Size = new System.Drawing.Size(79, 26);
            this.lblPatientID.TabIndex = 2;
            this.lblPatientID.Text = "Patient ID:";
            // 
            // txtPatientID
            // 
            this.txtPatientID.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(132, 90);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.ReadOnly = true;
            this.txtPatientID.Size = new System.Drawing.Size(233, 33);
            this.txtPatientID.TabIndex = 3;
            this.txtPatientID.TabStop = false;
            // 
            // lblPatientName
            // 
            this.lblPatientName.AutoSize = true;
            this.lblPatientName.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientName.Location = new System.Drawing.Point(17, 146);
            this.lblPatientName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPatientName.Name = "lblPatientName";
            this.lblPatientName.Size = new System.Drawing.Size(103, 26);
            this.lblPatientName.TabIndex = 4;
            this.lblPatientName.Text = "Patient Name:";
            // 
            // txtPatientName
            // 
            this.txtPatientName.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientName.Location = new System.Drawing.Point(132, 142);
            this.txtPatientName.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtPatientName.MaxLength = 100;
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(353, 33);
            this.txtPatientName.TabIndex = 2;
            // 
            // lblRequiredName
            // 
            this.lblRequiredName.AutoSize = true;
            this.lblRequiredName.ForeColor = System.Drawing.Color.Crimson;
            this.lblRequiredName.Location = new System.Drawing.Point(491, 146);
            this.lblRequiredName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRequiredName.Name = "lblRequiredName";
            this.lblRequiredName.Size = new System.Drawing.Size(19, 27);
            this.lblRequiredName.TabIndex = 5;
            this.lblRequiredName.Text = "*";
            // 
            // lblContactNo
            // 
            this.lblContactNo.AutoSize = true;
            this.lblContactNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactNo.Location = new System.Drawing.Point(17, 198);
            this.lblContactNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactNo.Name = "lblContactNo";
            this.lblContactNo.Size = new System.Drawing.Size(88, 26);
            this.lblContactNo.TabIndex = 6;
            this.lblContactNo.Text = "Contact No:";
            // 
            // txtContactNo
            // 
            this.txtContactNo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactNo.Location = new System.Drawing.Point(132, 192);
            this.txtContactNo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtContactNo.MaxLength = 100;
            this.txtContactNo.Name = "txtContactNo";
            this.txtContactNo.Size = new System.Drawing.Size(353, 33);
            this.txtContactNo.TabIndex = 3;
            // 
            // lblContactEmail
            // 
            this.lblContactEmail.AutoSize = true;
            this.lblContactEmail.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactEmail.Location = new System.Drawing.Point(17, 248);
            this.lblContactEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContactEmail.Name = "lblContactEmail";
            this.lblContactEmail.Size = new System.Drawing.Size(106, 26);
            this.lblContactEmail.TabIndex = 7;
            this.lblContactEmail.Text = "Contact Email:";
            // 
            // txtContactEmail
            // 
            this.txtContactEmail.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactEmail.Location = new System.Drawing.Point(132, 242);
            this.txtContactEmail.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtContactEmail.MaxLength = 100;
            this.txtContactEmail.Name = "txtContactEmail";
            this.txtContactEmail.Size = new System.Drawing.Size(353, 33);
            this.txtContactEmail.TabIndex = 4;
            // 
            // chkWalkIn
            // 
            this.chkWalkIn.AutoSize = true;
            this.chkWalkIn.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkWalkIn.Location = new System.Drawing.Point(20, 308);
            this.chkWalkIn.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.chkWalkIn.Name = "chkWalkIn";
            this.chkWalkIn.Size = new System.Drawing.Size(224, 30);
            this.chkWalkIn.TabIndex = 5;
            this.chkWalkIn.Text = "Walk-in / Unregistered Patient";
            this.chkWalkIn.UseVisualStyleBackColor = true;
            this.chkWalkIn.CheckedChanged += new System.EventHandler(this.chkWalkIn_CheckedChanged);
            // 
            // grpClinical
            // 
            this.grpClinical.Controls.Add(this.lblDoctor);
            this.grpClinical.Controls.Add(this.cboDoctor);
            this.grpClinical.Controls.Add(this.lblAppDate);
            this.grpClinical.Controls.Add(this.dtpAppDate);
            this.grpClinical.Controls.Add(this.lblAppTime);
            this.grpClinical.Controls.Add(this.dtpAppTime);
            this.grpClinical.Controls.Add(this.lblDiagCode);
            this.grpClinical.Controls.Add(this.txtDiagCode);
            this.grpClinical.Controls.Add(this.btnLookupDiag);
            this.grpClinical.Controls.Add(this.txtAppID);
            this.grpClinical.Controls.Add(this.lblAppID);
            this.grpClinical.Controls.Add(this.lblProcCode);
            this.grpClinical.Controls.Add(this.txtProcCode);
            this.grpClinical.Controls.Add(this.btnLookupProc);
            this.grpClinical.Controls.Add(this.lblRemark);
            this.grpClinical.Controls.Add(this.txtRemark);
            this.grpClinical.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpClinical.Location = new System.Drawing.Point(548, 23);
            this.grpClinical.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grpClinical.Name = "grpClinical";
            this.grpClinical.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grpClinical.Size = new System.Drawing.Size(652, 396);
            this.grpClinical.TabIndex = 2;
            this.grpClinical.TabStop = false;
            this.grpClinical.Text = "Appointment && Clinical Details";
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Location = new System.Drawing.Point(779, 36);
            this.lblDept.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(90, 26);
            this.lblDept.TabIndex = 0;
            this.lblDept.Text = "Department:";
            this.lblDept.Visible = false;
            // 
            // cboDept
            // 
            this.cboDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDept.FormattingEnabled = true;
            this.cboDept.Location = new System.Drawing.Point(873, 28);
            this.cboDept.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboDept.Name = "cboDept";
            this.cboDept.Size = new System.Drawing.Size(59, 34);
            this.cboDept.TabIndex = 0;
            this.cboDept.Visible = false;
            this.cboDept.SelectedIndexChanged += new System.EventHandler(this.cboDept_SelectedIndexChanged);
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctor.Location = new System.Drawing.Point(17, 96);
            this.lblDoctor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(58, 26);
            this.lblDoctor.TabIndex = 1;
            this.lblDoctor.Text = "Doctor:";
            // 
            // cboDoctor
            // 
            this.cboDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoctor.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDoctor.FormattingEnabled = true;
            this.cboDoctor.Location = new System.Drawing.Point(120, 90);
            this.cboDoctor.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboDoctor.Name = "cboDoctor";
            this.cboDoctor.Size = new System.Drawing.Size(512, 34);
            this.cboDoctor.TabIndex = 1;
            // 
            // lblAppDate
            // 
            this.lblAppDate.AutoSize = true;
            this.lblAppDate.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppDate.Location = new System.Drawing.Point(17, 146);
            this.lblAppDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppDate.Name = "lblAppDate";
            this.lblAppDate.Size = new System.Drawing.Size(73, 26);
            this.lblAppDate.TabIndex = 2;
            this.lblAppDate.Text = "App Date:";
            // 
            // dtpAppDate
            // 
            this.dtpAppDate.CustomFormat = "yyyy-MM-dd";
            this.dtpAppDate.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAppDate.Location = new System.Drawing.Point(120, 142);
            this.dtpAppDate.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpAppDate.Name = "dtpAppDate";
            this.dtpAppDate.Size = new System.Drawing.Size(165, 33);
            this.dtpAppDate.TabIndex = 2;
            this.dtpAppDate.ValueChanged += new System.EventHandler(this.dtpAppDate_ValueChanged);
            // 
            // lblAppTime
            // 
            this.lblAppTime.AutoSize = true;
            this.lblAppTime.Location = new System.Drawing.Point(359, 148);
            this.lblAppTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAppTime.Name = "lblAppTime";
            this.lblAppTime.Size = new System.Drawing.Size(81, 27);
            this.lblAppTime.TabIndex = 3;
            this.lblAppTime.Text = "App Time:";
            // 
            // dtpAppTime
            // 
            this.dtpAppTime.CustomFormat = "hh:mm tt";
            this.dtpAppTime.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAppTime.Location = new System.Drawing.Point(448, 147);
            this.dtpAppTime.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpAppTime.Name = "dtpAppTime";
            this.dtpAppTime.ShowUpDown = true;
            this.dtpAppTime.Size = new System.Drawing.Size(143, 33);
            this.dtpAppTime.TabIndex = 3;
            // 
            // lblDiagCode
            // 
            this.lblDiagCode.AutoSize = true;
            this.lblDiagCode.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiagCode.Location = new System.Drawing.Point(17, 198);
            this.lblDiagCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDiagCode.Name = "lblDiagCode";
            this.lblDiagCode.Size = new System.Drawing.Size(81, 26);
            this.lblDiagCode.TabIndex = 4;
            this.lblDiagCode.Text = "Diag Code:";
            // 
            // txtDiagCode
            // 
            this.txtDiagCode.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiagCode.Location = new System.Drawing.Point(120, 192);
            this.txtDiagCode.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtDiagCode.MaxLength = 50;
            this.txtDiagCode.Name = "txtDiagCode";
            this.txtDiagCode.Size = new System.Drawing.Size(471, 33);
            this.txtDiagCode.TabIndex = 4;
            // 
            // btnLookupDiag
            // 
            this.btnLookupDiag.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLookupDiag.Location = new System.Drawing.Point(596, 190);
            this.btnLookupDiag.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLookupDiag.Name = "btnLookupDiag";
            this.btnLookupDiag.Size = new System.Drawing.Size(36, 42);
            this.btnLookupDiag.TabIndex = 5;
            this.btnLookupDiag.Text = "...";
            this.btnLookupDiag.UseVisualStyleBackColor = true;
            this.btnLookupDiag.Click += new System.EventHandler(this.btnLookupDiag_Click);
            // 
            // lblProcCode
            // 
            this.lblProcCode.AutoSize = true;
            this.lblProcCode.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProcCode.Location = new System.Drawing.Point(17, 248);
            this.lblProcCode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProcCode.Name = "lblProcCode";
            this.lblProcCode.Size = new System.Drawing.Size(81, 26);
            this.lblProcCode.TabIndex = 6;
            this.lblProcCode.Text = "Proc Code:";
            // 
            // txtProcCode
            // 
            this.txtProcCode.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProcCode.Location = new System.Drawing.Point(120, 242);
            this.txtProcCode.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtProcCode.MaxLength = 50;
            this.txtProcCode.Name = "txtProcCode";
            this.txtProcCode.Size = new System.Drawing.Size(471, 33);
            this.txtProcCode.TabIndex = 6;
            // 
            // btnLookupProc
            // 
            this.btnLookupProc.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLookupProc.Location = new System.Drawing.Point(596, 242);
            this.btnLookupProc.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLookupProc.Name = "btnLookupProc";
            this.btnLookupProc.Size = new System.Drawing.Size(36, 42);
            this.btnLookupProc.TabIndex = 7;
            this.btnLookupProc.Text = "...";
            this.btnLookupProc.UseVisualStyleBackColor = true;
            this.btnLookupProc.Click += new System.EventHandler(this.btnLookupProc_Click);
            // 
            // lblRemark
            // 
            this.lblRemark.AutoSize = true;
            this.lblRemark.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemark.Location = new System.Drawing.Point(17, 298);
            this.lblRemark.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(64, 26);
            this.lblRemark.TabIndex = 8;
            this.lblRemark.Text = "Remark:";
            // 
            // txtRemark
            // 
            this.txtRemark.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemark.Location = new System.Drawing.Point(120, 294);
            this.txtRemark.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtRemark.MaxLength = 150;
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(512, 66);
            this.txtRemark.TabIndex = 8;
            // 
            // grpSchedule
            // 
            this.grpSchedule.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSchedule.Controls.Add(this.lblFilterDoctor);
            this.grpSchedule.Controls.Add(this.cboFilterDoctor);
            this.grpSchedule.Controls.Add(this.lblSearch);
            this.grpSchedule.Controls.Add(this.txtSearch);
            this.grpSchedule.Controls.Add(this.btnRefresh);
            this.grpSchedule.Controls.Add(this.dgvAppointments);
            this.grpSchedule.Location = new System.Drawing.Point(14, 432);
            this.grpSchedule.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grpSchedule.Name = "grpSchedule";
            this.grpSchedule.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.grpSchedule.Size = new System.Drawing.Size(1186, 449);
            this.grpSchedule.TabIndex = 3;
            this.grpSchedule.TabStop = false;
            this.grpSchedule.Text = "Scheduled Appointments";
            // 
            // lblFilterDoctor
            // 
            this.lblFilterDoctor.AutoSize = true;
            this.lblFilterDoctor.Location = new System.Drawing.Point(17, 48);
            this.lblFilterDoctor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilterDoctor.Name = "lblFilterDoctor";
            this.lblFilterDoctor.Size = new System.Drawing.Size(94, 26);
            this.lblFilterDoctor.TabIndex = 0;
            this.lblFilterDoctor.Text = "Filter Doctor:";
            // 
            // cboFilterDoctor
            // 
            this.cboFilterDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterDoctor.FormattingEnabled = true;
            this.cboFilterDoctor.Location = new System.Drawing.Point(109, 44);
            this.cboFilterDoctor.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboFilterDoctor.Name = "cboFilterDoctor";
            this.cboFilterDoctor.Size = new System.Drawing.Size(211, 34);
            this.cboFilterDoctor.TabIndex = 0;
            this.cboFilterDoctor.SelectedIndexChanged += new System.EventHandler(this.cboFilterDoctor_SelectedIndexChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(339, 48);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(59, 26);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(396, 44);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 33);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(645, 42);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(92, 44);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Location = new System.Drawing.Point(17, 100);
            this.dgvAppointments.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(1151, 277);
            this.dgvAppointments.TabIndex = 3;
            this.dgvAppointments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellDoubleClick);
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.grpPatient);
            this.gPanelFill.Controls.Add(this.grpSchedule);
            this.gPanelFill.Controls.Add(this.grpClinical);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(0, 96);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(1212, 943);
            this.gPanelFill.TabIndex = 4;
            // 
            // frmAppointmentEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1212, 1039);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.MinimumSize = new System.Drawing.Size(1164, 1078);
            this.Name = "frmAppointmentEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Appointment Entry";
            this.Load += new System.EventHandler(this.frmAppointmentEntry_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmAppointmentEntry_KeyDown);
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            this.grpPatient.ResumeLayout(false);
            this.grpPatient.PerformLayout();
            this.grpClinical.ResumeLayout(false);
            this.grpClinical.PerformLayout();
            this.grpSchedule.ResumeLayout(false);
            this.grpSchedule.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.gPanelFill.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private Button btnNew;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnPrintSlip;
        private Button btnClose;
        private Label lblAppID;
        private TextBox txtAppID;
        private Label lblBranch;
        private ComboBox cboBranch;

        private GroupBox grpPatient;
        private Label lblRegNo;
        private TextBox txtRegNo;
        private Button btnFindPatient;
        private Label lblPatientID;
        private TextBox txtPatientID;
        private Label lblPatientName;
        private TextBox txtPatientName;
        private Label lblRequiredName;
        private Label lblContactNo;
        private TextBox txtContactNo;
        private Label lblContactEmail;
        private TextBox txtContactEmail;
        private CheckBox chkWalkIn;

        private GroupBox grpClinical;
        private Label lblDept;
        private ComboBox cboDept;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private Label lblAppDate;
        private DateTimePicker dtpAppDate;
        private Label lblAppTime;
        private DateTimePicker dtpAppTime;
        private Label lblDiagCode;
        private TextBox txtDiagCode;
        private Button btnLookupDiag;
        private Label lblProcCode;
        private TextBox txtProcCode;
        private Button btnLookupProc;
        private Label lblRemark;
        private TextBox txtRemark;

        private GroupBox grpSchedule;
        private Label lblFilterDoctor;
        private ComboBox cboFilterDoctor;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private DataGridView dgvAppointments;

        private DataGridViewTextBoxColumn colAppID;
        private DataGridViewTextBoxColumn colRegNo;
        private DataGridViewTextBoxColumn colPatientName;
        private DataGridViewTextBoxColumn colDoctor;
        private DataGridViewTextBoxColumn colAppDate;
        private DataGridViewTextBoxColumn colAppTime;
        private DataGridViewTextBoxColumn colDiagCode;
        private DataGridViewTextBoxColumn colProcCode;
        private DataGridViewTextBoxColumn colContactNo;
        private DataGridViewTextBoxColumn colRemark;
        private DataGridViewTextBoxColumn colPatientID;
        private DataGridViewTextBoxColumn colContactEmail;
        private DataGridViewTextBoxColumn colDoctorID;
        private DataGridViewTextBoxColumn colDeptID;
        private DataGridViewTextBoxColumn colBranchID;
        private Controls.GradientPanel gPanelFill;
    }
}