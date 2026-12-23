
namespace EMR_Win.UI.PD
{
    partial class RBS_Chart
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelHeader = new EMR_Win.Controls.GradientPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFilterDoctor = new System.Windows.Forms.Label();
            this.lblReload = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.txtCreateUser = new System.Windows.Forms.TextBox();
            this.txtCreateDT = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.btnSaveClose = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblPrint = new System.Windows.Forms.Label();
            this.lblDelete = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.gPanelBody = new EMR_Win.Controls.GradientPanel();
            this.tabCtrlBody = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvEntry = new System.Windows.Forms.DataGridView();
            this.colPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocTypeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMorning1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMorning2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAfternoon1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAfternoon2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvening1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvening2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNight1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNight2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoctor = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.ctxMenuOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripSave = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSaveClose = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripClose = new System.Windows.Forms.ToolStripMenuItem();
            this.gPanelHeader.SuspendLayout();
            this.gPanelBody.SuspendLayout();
            this.tabCtrlBody.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntry)).BeginInit();
            this.ctxMenuOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelHeader
            // 
            this.gPanelHeader.Angle = 90F;
            this.gPanelHeader.Color1 = System.Drawing.Color.White;
            this.gPanelHeader.Color2 = System.Drawing.Color.White;
            this.gPanelHeader.Controls.Add(this.label3);
            this.gPanelHeader.Controls.Add(this.label2);
            this.gPanelHeader.Controls.Add(this.dtpTo);
            this.gPanelHeader.Controls.Add(this.dtpFrom);
            this.gPanelHeader.Controls.Add(this.lblFilterDoctor);
            this.gPanelHeader.Controls.Add(this.lblReload);
            this.gPanelHeader.Controls.Add(this.btnReload);
            this.gPanelHeader.Controls.Add(this.chkUpdated);
            this.gPanelHeader.Controls.Add(this.txtUserID);
            this.gPanelHeader.Controls.Add(this.txtCreateUser);
            this.gPanelHeader.Controls.Add(this.txtCreateDT);
            this.gPanelHeader.Controls.Add(this.txtPatientID);
            this.gPanelHeader.Controls.Add(this.txtDocID);
            this.gPanelHeader.Controls.Add(this.btnSaveClose);
            this.gPanelHeader.Controls.Add(this.btnSave);
            this.gPanelHeader.Controls.Add(this.lblPrint);
            this.gPanelHeader.Controls.Add(this.lblDelete);
            this.gPanelHeader.Controls.Add(this.btnPrint);
            this.gPanelHeader.Controls.Add(this.btnDelete);
            this.gPanelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelHeader.Location = new System.Drawing.Point(5, 5);
            this.gPanelHeader.Name = "gPanelHeader";
            this.gPanelHeader.Size = new System.Drawing.Size(1286, 86);
            this.gPanelHeader.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(189, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 26);
            this.label3.TabIndex = 37;
            this.label3.Text = "To";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(80, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 26);
            this.label2.TabIndex = 36;
            this.label2.Text = "From";
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(194, 27);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(110, 33);
            this.dtpTo.TabIndex = 35;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(82, 27);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(110, 33);
            this.dtpFrom.TabIndex = 34;
            // 
            // lblFilterDoctor
            // 
            this.lblFilterDoctor.AutoSize = true;
            this.lblFilterDoctor.BackColor = System.Drawing.Color.Transparent;
            this.lblFilterDoctor.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterDoctor.Location = new System.Drawing.Point(20, 28);
            this.lblFilterDoctor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilterDoctor.Name = "lblFilterDoctor";
            this.lblFilterDoctor.Size = new System.Drawing.Size(52, 26);
            this.lblFilterDoctor.TabIndex = 33;
            this.lblFilterDoctor.Text = "Filter :";
            // 
            // lblReload
            // 
            this.lblReload.AutoSize = true;
            this.lblReload.BackColor = System.Drawing.Color.Transparent;
            this.lblReload.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReload.Location = new System.Drawing.Point(831, 26);
            this.lblReload.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReload.Name = "lblReload";
            this.lblReload.Size = new System.Drawing.Size(56, 26);
            this.lblReload.TabIndex = 26;
            this.lblReload.Text = "Reload";
            this.lblReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnReload
            // 
            this.btnReload.BackgroundImage = global::EMR_Win.Properties.Resources.Refresh;
            this.btnReload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReload.FlatAppearance.BorderSize = 0;
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.Location = new System.Drawing.Point(795, 23);
            this.btnReload.Margin = new System.Windows.Forms.Padding(4);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(35, 34);
            this.btnReload.TabIndex = 25;
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.BackColor = System.Drawing.Color.Transparent;
            this.chkUpdated.Location = new System.Drawing.Point(699, 6);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(81, 28);
            this.chkUpdated.TabIndex = 24;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = false;
            this.chkUpdated.Visible = false;
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(546, 3);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(22, 31);
            this.txtUserID.TabIndex = 23;
            this.txtUserID.Visible = false;
            // 
            // txtCreateUser
            // 
            this.txtCreateUser.Location = new System.Drawing.Point(643, 3);
            this.txtCreateUser.Name = "txtCreateUser";
            this.txtCreateUser.Size = new System.Drawing.Size(22, 31);
            this.txtCreateUser.TabIndex = 22;
            this.txtCreateUser.Visible = false;
            // 
            // txtCreateDT
            // 
            this.txtCreateDT.Location = new System.Drawing.Point(671, 3);
            this.txtCreateDT.Name = "txtCreateDT";
            this.txtCreateDT.Size = new System.Drawing.Size(22, 31);
            this.txtCreateDT.TabIndex = 21;
            this.txtCreateDT.Visible = false;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(574, 3);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(22, 31);
            this.txtPatientID.TabIndex = 20;
            this.txtPatientID.Visible = false;
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(602, 3);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(22, 31);
            this.txtDocID.TabIndex = 19;
            this.txtDocID.Visible = false;
            // 
            // btnSaveClose
            // 
            this.btnSaveClose.AutoSize = true;
            this.btnSaveClose.BackColor = System.Drawing.Color.Transparent;
            this.btnSaveClose.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveClose.Location = new System.Drawing.Point(1150, 27);
            this.btnSaveClose.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnSaveClose.Name = "btnSaveClose";
            this.btnSaveClose.Size = new System.Drawing.Size(89, 26);
            this.btnSaveClose.TabIndex = 15;
            this.btnSaveClose.Text = "Save / Close";
            this.btnSaveClose.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(1101, 21);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(41, 34);
            this.btnSave.TabIndex = 11;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblPrint
            // 
            this.lblPrint.AutoSize = true;
            this.lblPrint.BackColor = System.Drawing.Color.Transparent;
            this.lblPrint.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrint.Location = new System.Drawing.Point(1050, 25);
            this.lblPrint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPrint.Name = "lblPrint";
            this.lblPrint.Size = new System.Drawing.Size(43, 26);
            this.lblPrint.TabIndex = 16;
            this.lblPrint.Text = "Print";
            this.lblPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lblDelete
            // 
            this.lblDelete.AutoSize = true;
            this.lblDelete.BackColor = System.Drawing.Color.Transparent;
            this.lblDelete.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDelete.Location = new System.Drawing.Point(943, 25);
            this.lblDelete.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDelete.Name = "lblDelete";
            this.lblDelete.Size = new System.Drawing.Size(51, 26);
            this.lblDelete.TabIndex = 17;
            this.lblDelete.Text = "Delete";
            this.lblDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintWhite;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Location = new System.Drawing.Point(1001, 21);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(47, 34);
            this.btnPrint.TabIndex = 12;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.CrossRed;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(907, 22);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(35, 34);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // gPanelBody
            // 
            this.gPanelBody.Angle = 90F;
            this.gPanelBody.Color1 = System.Drawing.Color.White;
            this.gPanelBody.Color2 = System.Drawing.Color.White;
            this.gPanelBody.Controls.Add(this.tabCtrlBody);
            this.gPanelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelBody.Location = new System.Drawing.Point(5, 91);
            this.gPanelBody.Name = "gPanelBody";
            this.gPanelBody.Size = new System.Drawing.Size(1286, 771);
            this.gPanelBody.TabIndex = 1;
            // 
            // tabCtrlBody
            // 
            this.tabCtrlBody.Controls.Add(this.tabPage1);
            this.tabCtrlBody.Controls.Add(this.tabPage2);
            this.tabCtrlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCtrlBody.Location = new System.Drawing.Point(0, 0);
            this.tabCtrlBody.Name = "tabCtrlBody";
            this.tabCtrlBody.SelectedIndex = 0;
            this.tabCtrlBody.Size = new System.Drawing.Size(1286, 771);
            this.tabCtrlBody.TabIndex = 6;
            this.tabCtrlBody.TabIndexChanged += new System.EventHandler(this.tabCtrlBody_TabIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvEntry);
            this.tabPage1.Location = new System.Drawing.Point(4, 33);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(10);
            this.tabPage1.Size = new System.Drawing.Size(1278, 734);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Page 1 - Entry";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvEntry
            // 
            this.dgvEntry.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEntry.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEntry.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntry.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPatientID,
            this.colRegNo,
            this.colUserID,
            this.colUpdated,
            this.colDocID,
            this.colDocNo,
            this.colDocTypeID,
            this.colDocDate,
            this.colDocTime,
            this.colMorning1,
            this.colMorning2,
            this.colAfternoon1,
            this.colAfternoon2,
            this.colEvening1,
            this.colEvening2,
            this.colNight1,
            this.colNight2,
            this.colDoctor});
            this.dgvEntry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEntry.Location = new System.Drawing.Point(10, 10);
            this.dgvEntry.Name = "dgvEntry";
            this.dgvEntry.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvEntry.Size = new System.Drawing.Size(1258, 714);
            this.dgvEntry.TabIndex = 0;
            this.dgvEntry.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvEntry_CellBeginEdit);
            this.dgvEntry.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEntry_CellEndEdit);
            this.dgvEntry.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvEntry_DataError);
            // 
            // colPatientID
            // 
            this.colPatientID.DataPropertyName = "PatientID";
            this.colPatientID.HeaderText = "PatientID";
            this.colPatientID.Name = "colPatientID";
            this.colPatientID.Visible = false;
            // 
            // colRegNo
            // 
            this.colRegNo.DataPropertyName = "RegNo";
            this.colRegNo.HeaderText = "RegNo";
            this.colRegNo.Name = "colRegNo";
            this.colRegNo.Visible = false;
            // 
            // colUserID
            // 
            this.colUserID.DataPropertyName = "UserID";
            this.colUserID.HeaderText = "UserID";
            this.colUserID.Name = "colUserID";
            this.colUserID.Visible = false;
            // 
            // colUpdated
            // 
            this.colUpdated.DataPropertyName = "Updated";
            this.colUpdated.HeaderText = "Updated";
            this.colUpdated.Name = "colUpdated";
            this.colUpdated.Visible = false;
            // 
            // colDocID
            // 
            this.colDocID.DataPropertyName = "DocID";
            this.colDocID.HeaderText = "DocID";
            this.colDocID.Name = "colDocID";
            this.colDocID.Visible = false;
            // 
            // colDocNo
            // 
            this.colDocNo.DataPropertyName = "DocNo";
            this.colDocNo.HeaderText = "Doc No.";
            this.colDocNo.Name = "colDocNo";
            // 
            // colDocTypeID
            // 
            this.colDocTypeID.DataPropertyName = "DocTypeID";
            this.colDocTypeID.HeaderText = "DocTypeID";
            this.colDocTypeID.Name = "colDocTypeID";
            this.colDocTypeID.Visible = false;
            // 
            // colDocDate
            // 
            this.colDocDate.DataPropertyName = "DocDate";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            this.colDocDate.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDocDate.HeaderText = "Doc Date";
            this.colDocDate.Name = "colDocDate";
            // 
            // colDocTime
            // 
            this.colDocTime.DataPropertyName = "DocTime";
            dataGridViewCellStyle3.Format = "t";
            dataGridViewCellStyle3.NullValue = null;
            this.colDocTime.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDocTime.HeaderText = "Doc Time";
            this.colDocTime.Name = "colDocTime";
            this.colDocTime.Visible = false;
            // 
            // colMorning1
            // 
            this.colMorning1.DataPropertyName = "Morning1";
            this.colMorning1.HeaderText = "Morning AC";
            this.colMorning1.Name = "colMorning1";
            // 
            // colMorning2
            // 
            this.colMorning2.DataPropertyName = "Morning2";
            this.colMorning2.HeaderText = "Morning PC";
            this.colMorning2.Name = "colMorning2";
            // 
            // colAfternoon1
            // 
            this.colAfternoon1.DataPropertyName = "Afternoon1";
            this.colAfternoon1.HeaderText = "Afternoon AC";
            this.colAfternoon1.Name = "colAfternoon1";
            // 
            // colAfternoon2
            // 
            this.colAfternoon2.DataPropertyName = "Afternoon2";
            this.colAfternoon2.HeaderText = "Afternoon PC";
            this.colAfternoon2.Name = "colAfternoon2";
            // 
            // colEvening1
            // 
            this.colEvening1.DataPropertyName = "Evening1";
            this.colEvening1.HeaderText = "Evening AC";
            this.colEvening1.Name = "colEvening1";
            // 
            // colEvening2
            // 
            this.colEvening2.DataPropertyName = "Evening2";
            this.colEvening2.HeaderText = "Evening PC";
            this.colEvening2.Name = "colEvening2";
            // 
            // colNight1
            // 
            this.colNight1.DataPropertyName = "Night1";
            this.colNight1.HeaderText = "Night AC";
            this.colNight1.Name = "colNight1";
            // 
            // colNight2
            // 
            this.colNight2.DataPropertyName = "Night2";
            this.colNight2.HeaderText = "Night PC";
            this.colNight2.Name = "colNight2";
            // 
            // colDoctor
            // 
            this.colDoctor.DataPropertyName = "DoctorID";
            this.colDoctor.HeaderText = "Doctor";
            this.colDoctor.Name = "colDoctor";
            this.colDoctor.Width = 200;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 33);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1278, 734);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Page 2 - Chart";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // ctxMenuOptions
            // 
            this.ctxMenuOptions.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctxMenuOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSave,
            this.toolStripSaveClose,
            this.toolStripClose});
            this.ctxMenuOptions.Name = "ctxMenuOptions";
            this.ctxMenuOptions.Size = new System.Drawing.Size(139, 70);
            this.ctxMenuOptions.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.ctxMenuOptions_ItemClicked);
            // 
            // toolStripSave
            // 
            this.toolStripSave.Name = "toolStripSave";
            this.toolStripSave.Size = new System.Drawing.Size(138, 22);
            this.toolStripSave.Text = "Save";
            // 
            // toolStripSaveClose
            // 
            this.toolStripSaveClose.Name = "toolStripSaveClose";
            this.toolStripSaveClose.Size = new System.Drawing.Size(138, 22);
            this.toolStripSaveClose.Text = "Save / Close";
            // 
            // toolStripClose
            // 
            this.toolStripClose.Name = "toolStripClose";
            this.toolStripClose.Size = new System.Drawing.Size(138, 22);
            this.toolStripClose.Text = "Close";
            // 
            // RBS_Chart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1296, 867);
            this.Controls.Add(this.gPanelBody);
            this.Controls.Add(this.gPanelHeader);
            this.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.Name = "RBS_Chart";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "RBS Chart";
            this.Load += new System.EventHandler(this.RBS_Chart_Load);
            this.gPanelHeader.ResumeLayout(false);
            this.gPanelHeader.PerformLayout();
            this.gPanelBody.ResumeLayout(false);
            this.tabCtrlBody.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntry)).EndInit();
            this.ctxMenuOptions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelHeader;
        private Controls.GradientPanel gPanelBody;
        private System.Windows.Forms.Label btnSaveClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblPrint;
        private System.Windows.Forms.Label lblDelete;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TabControl tabCtrlBody;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ContextMenuStrip ctxMenuOptions;
        private System.Windows.Forms.ToolStripMenuItem toolStripSave;
        private System.Windows.Forms.ToolStripMenuItem toolStripSaveClose;
        private System.Windows.Forms.ToolStripMenuItem toolStripClose;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.TextBox txtCreateUser;
        private System.Windows.Forms.TextBox txtCreateDT;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.DataGridView dgvEntry;
        private System.Windows.Forms.Label lblReload;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocTypeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMorning1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMorning2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAfternoon1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAfternoon2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvening1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvening2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNight1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNight2;
        private System.Windows.Forms.DataGridViewComboBoxColumn colDoctor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFilterDoctor;
    }
}