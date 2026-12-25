
namespace EMR_Win.UI.Setting
{
    partial class Setting_Person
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting_Person));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gPanelLeft = new EMR_Win.Controls.GradientPanel();
            this.dgvLeft = new System.Windows.Forms.DataGridView();
            this.dgvTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvChkActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtID = new System.Windows.Forms.TextBox();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.chkIsDoctor = new System.Windows.Forms.CheckBox();
            this.chkIsUser = new System.Windows.Forms.CheckBox();
            this.chkIsEndo = new System.Windows.Forms.CheckBox();
            this.chkIsTechnician = new System.Windows.Forms.CheckBox();
            this.chkIsAnesthetist = new System.Windows.Forms.CheckBox();
            this.chkIsAssistant = new System.Windows.Forms.CheckBox();
            this.chkIsMOfficer = new System.Windows.Forms.CheckBox();
            this.lblSama = new System.Windows.Forms.Label();
            this.cboDept = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPh = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPcount = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblInitial = new System.Windows.Forms.Label();
            this.lblSpecial = new System.Windows.Forms.Label();
            this.cboInitial = new System.Windows.Forms.ComboBox();
            this.cboSpecial = new System.Windows.Forms.ComboBox();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.lblDailyPCount = new System.Windows.Forms.Label();
            this.txtSama = new System.Windows.Forms.TextBox();
            this.lblPersonName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lbRows = new System.Windows.Forms.Label();
            this.chkIsNurse = new System.Windows.Forms.CheckBox();
            this.gPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gPanelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft)).BeginInit();
            this.gPanelFill.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.btnClose);
            this.gPanelTop.Controls.Add(this.pictureBox1);
            this.gPanelTop.Controls.Add(this.btnSave);
            this.gPanelTop.Controls.Add(this.btnDelete);
            this.gPanelTop.Controls.Add(this.btnAdd);
            this.gPanelTop.Controls.Add(this.chkActive);
            this.gPanelTop.Controls.Add(this.label1);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(1101, 75);
            this.gPanelTop.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Location = new System.Drawing.Point(1013, 20);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 9, 4, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnClose.Size = new System.Drawing.Size(42, 37);
            this.btnClose.TabIndex = 34;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Doctor;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(40, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(46, 37);
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(944, 24);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(42, 33);
            this.btnSave.TabIndex = 29;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDelete.BackgroundImage")));
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(868, 24);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(42, 33);
            this.btnDelete.TabIndex = 28;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAdd.BackgroundImage")));
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(793, 23);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(42, 33);
            this.btnAdd.TabIndex = 27;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.BackColor = System.Drawing.Color.Transparent;
            this.chkActive.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkActive.Location = new System.Drawing.Point(702, 28);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(61, 26);
            this.chkActive.TabIndex = 26;
            this.chkActive.Text = "Active";
            this.chkActive.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(92, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "Person";
            // 
            // gPanelLeft
            // 
            this.gPanelLeft.Angle = 90F;
            this.gPanelLeft.Color1 = System.Drawing.Color.White;
            this.gPanelLeft.Color2 = System.Drawing.Color.White;
            this.gPanelLeft.Controls.Add(this.dgvLeft);
            this.gPanelLeft.Controls.Add(this.txtID);
            this.gPanelLeft.Controls.Add(this.chkUpdated);
            this.gPanelLeft.Controls.Add(this.txtUserID);
            this.gPanelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.gPanelLeft.Location = new System.Drawing.Point(0, 75);
            this.gPanelLeft.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelLeft.Name = "gPanelLeft";
            this.gPanelLeft.Size = new System.Drawing.Size(430, 636);
            this.gPanelLeft.TabIndex = 1;
            // 
            // dgvLeft
            // 
            this.dgvLeft.AllowUserToAddRows = false;
            this.dgvLeft.AllowUserToDeleteRows = false;
            this.dgvLeft.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvLeft.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLeft.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLeft.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLeft.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtID,
            this.dgvTxtCode,
            this.dgvTxtName,
            this.dgvCboType,
            this.dgvChkActive});
            this.dgvLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLeft.Location = new System.Drawing.Point(0, 0);
            this.dgvLeft.Name = "dgvLeft";
            this.dgvLeft.ReadOnly = true;
            this.dgvLeft.RowHeadersVisible = false;
            this.dgvLeft.RowHeadersWidth = 51;
            this.dgvLeft.Size = new System.Drawing.Size(430, 636);
            this.dgvLeft.TabIndex = 0;
            // 
            // dgvTxtID
            // 
            this.dgvTxtID.DataPropertyName = "Person_ID";
            this.dgvTxtID.HeaderText = "ID";
            this.dgvTxtID.MinimumWidth = 6;
            this.dgvTxtID.Name = "dgvTxtID";
            this.dgvTxtID.ReadOnly = true;
            this.dgvTxtID.Visible = false;
            // 
            // dgvTxtCode
            // 
            this.dgvTxtCode.DataPropertyName = "Code_No";
            this.dgvTxtCode.HeaderText = "Code";
            this.dgvTxtCode.MinimumWidth = 6;
            this.dgvTxtCode.Name = "dgvTxtCode";
            this.dgvTxtCode.ReadOnly = true;
            // 
            // dgvTxtName
            // 
            this.dgvTxtName.DataPropertyName = "Person_Name";
            this.dgvTxtName.HeaderText = "Name";
            this.dgvTxtName.MinimumWidth = 6;
            this.dgvTxtName.Name = "dgvTxtName";
            this.dgvTxtName.ReadOnly = true;
            // 
            // dgvCboType
            // 
            this.dgvCboType.DataPropertyName = "Type";
            this.dgvCboType.HeaderText = "Type";
            this.dgvCboType.MinimumWidth = 6;
            this.dgvCboType.Name = "dgvCboType";
            this.dgvCboType.ReadOnly = true;
            this.dgvCboType.Visible = false;
            // 
            // dgvChkActive
            // 
            this.dgvChkActive.DataPropertyName = "Active";
            this.dgvChkActive.HeaderText = "Active";
            this.dgvChkActive.MinimumWidth = 6;
            this.dgvChkActive.Name = "dgvChkActive";
            this.dgvChkActive.ReadOnly = true;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(233, 116);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(37, 28);
            this.txtID.TabIndex = 26;
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.BackColor = System.Drawing.Color.Transparent;
            this.chkUpdated.Location = new System.Drawing.Point(212, 239);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(74, 25);
            this.chkUpdated.TabIndex = 30;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = false;
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(212, 237);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(37, 28);
            this.txtUserID.TabIndex = 30;
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.panel1);
            this.gPanelFill.Controls.Add(this.lblSama);
            this.gPanelFill.Controls.Add(this.cboDept);
            this.gPanelFill.Controls.Add(this.lblAddress);
            this.gPanelFill.Controls.Add(this.lblPhone);
            this.gPanelFill.Controls.Add(this.txtPh);
            this.gPanelFill.Controls.Add(this.lblEmail);
            this.gPanelFill.Controls.Add(this.txtPcount);
            this.gPanelFill.Controls.Add(this.txtAddress);
            this.gPanelFill.Controls.Add(this.txtEmail);
            this.gPanelFill.Controls.Add(this.lblDept);
            this.gPanelFill.Controls.Add(this.lblGender);
            this.gPanelFill.Controls.Add(this.lblInitial);
            this.gPanelFill.Controls.Add(this.lblSpecial);
            this.gPanelFill.Controls.Add(this.cboInitial);
            this.gPanelFill.Controls.Add(this.cboSpecial);
            this.gPanelFill.Controls.Add(this.cboGender);
            this.gPanelFill.Controls.Add(this.lblDailyPCount);
            this.gPanelFill.Controls.Add(this.txtSama);
            this.gPanelFill.Controls.Add(this.lblPersonName);
            this.gPanelFill.Controls.Add(this.txtName);
            this.gPanelFill.Controls.Add(this.lblCode);
            this.gPanelFill.Controls.Add(this.txtCode);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gPanelFill.Location = new System.Drawing.Point(430, 75);
            this.gPanelFill.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(671, 636);
            this.gPanelFill.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.chkIsNurse);
            this.panel1.Controls.Add(this.chkIsDoctor);
            this.panel1.Controls.Add(this.chkIsUser);
            this.panel1.Controls.Add(this.chkIsEndo);
            this.panel1.Controls.Add(this.chkIsTechnician);
            this.panel1.Controls.Add(this.chkIsAnesthetist);
            this.panel1.Controls.Add(this.chkIsAssistant);
            this.panel1.Controls.Add(this.chkIsMOfficer);
            this.panel1.Location = new System.Drawing.Point(456, 231);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 269);
            this.panel1.TabIndex = 47;
            // 
            // chkIsDoctor
            // 
            this.chkIsDoctor.AutoSize = true;
            this.chkIsDoctor.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDoctor.Location = new System.Drawing.Point(43, 9);
            this.chkIsDoctor.Name = "chkIsDoctor";
            this.chkIsDoctor.Size = new System.Drawing.Size(66, 26);
            this.chkIsDoctor.TabIndex = 0;
            this.chkIsDoctor.Text = "Doctor";
            this.chkIsDoctor.UseVisualStyleBackColor = true;
            // 
            // chkIsUser
            // 
            this.chkIsUser.AutoSize = true;
            this.chkIsUser.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsUser.Location = new System.Drawing.Point(43, 227);
            this.chkIsUser.Name = "chkIsUser";
            this.chkIsUser.Size = new System.Drawing.Size(53, 26);
            this.chkIsUser.TabIndex = 6;
            this.chkIsUser.Text = "User";
            this.chkIsUser.UseVisualStyleBackColor = true;
            // 
            // chkIsEndo
            // 
            this.chkIsEndo.AutoSize = true;
            this.chkIsEndo.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsEndo.Location = new System.Drawing.Point(43, 40);
            this.chkIsEndo.Name = "chkIsEndo";
            this.chkIsEndo.Size = new System.Drawing.Size(94, 26);
            this.chkIsEndo.TabIndex = 1;
            this.chkIsEndo.Text = "Endoscopist";
            this.chkIsEndo.UseVisualStyleBackColor = true;
            // 
            // chkIsTechnician
            // 
            this.chkIsTechnician.AutoSize = true;
            this.chkIsTechnician.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsTechnician.Location = new System.Drawing.Point(43, 164);
            this.chkIsTechnician.Name = "chkIsTechnician";
            this.chkIsTechnician.Size = new System.Drawing.Size(88, 26);
            this.chkIsTechnician.TabIndex = 5;
            this.chkIsTechnician.Text = "Technician";
            this.chkIsTechnician.UseVisualStyleBackColor = true;
            // 
            // chkIsAnesthetist
            // 
            this.chkIsAnesthetist.AutoSize = true;
            this.chkIsAnesthetist.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsAnesthetist.Location = new System.Drawing.Point(43, 71);
            this.chkIsAnesthetist.Name = "chkIsAnesthetist";
            this.chkIsAnesthetist.Size = new System.Drawing.Size(87, 26);
            this.chkIsAnesthetist.TabIndex = 2;
            this.chkIsAnesthetist.Text = "Anesthetist";
            this.chkIsAnesthetist.UseVisualStyleBackColor = true;
            // 
            // chkIsAssistant
            // 
            this.chkIsAssistant.AutoSize = true;
            this.chkIsAssistant.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsAssistant.Location = new System.Drawing.Point(43, 102);
            this.chkIsAssistant.Name = "chkIsAssistant";
            this.chkIsAssistant.Size = new System.Drawing.Size(76, 26);
            this.chkIsAssistant.TabIndex = 3;
            this.chkIsAssistant.Text = "Assistant";
            this.chkIsAssistant.UseVisualStyleBackColor = true;
            // 
            // chkIsMOfficer
            // 
            this.chkIsMOfficer.AutoSize = true;
            this.chkIsMOfficer.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsMOfficer.Location = new System.Drawing.Point(43, 133);
            this.chkIsMOfficer.Name = "chkIsMOfficer";
            this.chkIsMOfficer.Size = new System.Drawing.Size(75, 26);
            this.chkIsMOfficer.TabIndex = 4;
            this.chkIsMOfficer.Text = "MOfficer";
            this.chkIsMOfficer.UseVisualStyleBackColor = true;
            // 
            // lblSama
            // 
            this.lblSama.AutoSize = true;
            this.lblSama.BackColor = System.Drawing.Color.Transparent;
            this.lblSama.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSama.Location = new System.Drawing.Point(38, 359);
            this.lblSama.Name = "lblSama";
            this.lblSama.Size = new System.Drawing.Size(42, 22);
            this.lblSama.TabIndex = 46;
            this.lblSama.Text = "Sama";
            // 
            // cboDept
            // 
            this.cboDept.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDept.FormattingEnabled = true;
            this.cboDept.Location = new System.Drawing.Point(455, 132);
            this.cboDept.Name = "cboDept";
            this.cboDept.Size = new System.Drawing.Size(172, 30);
            this.cboDept.TabIndex = 44;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(38, 249);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(52, 22);
            this.lblAddress.TabIndex = 43;
            this.lblAddress.Text = "Address";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(391, 194);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(44, 22);
            this.lblPhone.TabIndex = 41;
            this.lblPhone.Text = "Phone";
            // 
            // txtPh
            // 
            this.txtPh.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPh.Location = new System.Drawing.Point(453, 184);
            this.txtPh.Name = "txtPh";
            this.txtPh.Size = new System.Drawing.Size(172, 30);
            this.txtPh.TabIndex = 40;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(38, 191);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 22);
            this.lblEmail.TabIndex = 39;
            this.lblEmail.Text = "Email";
            // 
            // txtPcount
            // 
            this.txtPcount.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPcount.Location = new System.Drawing.Point(139, 306);
            this.txtPcount.Name = "txtPcount";
            this.txtPcount.Size = new System.Drawing.Size(209, 30);
            this.txtPcount.TabIndex = 38;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(139, 249);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(209, 30);
            this.txtAddress.TabIndex = 38;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(139, 191);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(209, 30);
            this.txtEmail.TabIndex = 38;
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.BackColor = System.Drawing.Color.Transparent;
            this.lblDept.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDept.Location = new System.Drawing.Point(391, 140);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(35, 22);
            this.lblDept.TabIndex = 37;
            this.lblDept.Text = "Dept";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGender.Location = new System.Drawing.Point(38, 140);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(49, 22);
            this.lblGender.TabIndex = 35;
            this.lblGender.Text = "Gender";
            // 
            // lblInitial
            // 
            this.lblInitial.AutoSize = true;
            this.lblInitial.BackColor = System.Drawing.Color.Transparent;
            this.lblInitial.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInitial.Location = new System.Drawing.Point(391, 89);
            this.lblInitial.Name = "lblInitial";
            this.lblInitial.Size = new System.Drawing.Size(40, 22);
            this.lblInitial.TabIndex = 33;
            this.lblInitial.Text = "Initial";
            // 
            // lblSpecial
            // 
            this.lblSpecial.AutoSize = true;
            this.lblSpecial.BackColor = System.Drawing.Color.Transparent;
            this.lblSpecial.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecial.Location = new System.Drawing.Point(38, 92);
            this.lblSpecial.Name = "lblSpecial";
            this.lblSpecial.Size = new System.Drawing.Size(53, 22);
            this.lblSpecial.TabIndex = 31;
            this.lblSpecial.Text = " Special";
            // 
            // cboInitial
            // 
            this.cboInitial.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboInitial.FormattingEnabled = true;
            this.cboInitial.Location = new System.Drawing.Point(455, 89);
            this.cboInitial.Name = "cboInitial";
            this.cboInitial.Size = new System.Drawing.Size(172, 30);
            this.cboInitial.TabIndex = 26;
            // 
            // cboSpecial
            // 
            this.cboSpecial.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSpecial.FormattingEnabled = true;
            this.cboSpecial.Location = new System.Drawing.Point(139, 89);
            this.cboSpecial.Name = "cboSpecial";
            this.cboSpecial.Size = new System.Drawing.Size(209, 30);
            this.cboSpecial.TabIndex = 26;
            // 
            // cboGender
            // 
            this.cboGender.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGender.FormattingEnabled = true;
            this.cboGender.Location = new System.Drawing.Point(139, 137);
            this.cboGender.Name = "cboGender";
            this.cboGender.Size = new System.Drawing.Size(209, 30);
            this.cboGender.TabIndex = 26;
            // 
            // lblDailyPCount
            // 
            this.lblDailyPCount.AutoSize = true;
            this.lblDailyPCount.BackColor = System.Drawing.Color.Transparent;
            this.lblDailyPCount.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDailyPCount.Location = new System.Drawing.Point(38, 314);
            this.lblDailyPCount.Name = "lblDailyPCount";
            this.lblDailyPCount.Size = new System.Drawing.Size(80, 22);
            this.lblDailyPCount.TabIndex = 24;
            this.lblDailyPCount.Text = "Daily PCount";
            // 
            // txtSama
            // 
            this.txtSama.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSama.Location = new System.Drawing.Point(139, 359);
            this.txtSama.Name = "txtSama";
            this.txtSama.Size = new System.Drawing.Size(209, 30);
            this.txtSama.TabIndex = 2;
            // 
            // lblPersonName
            // 
            this.lblPersonName.AutoSize = true;
            this.lblPersonName.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonName.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonName.Location = new System.Drawing.Point(38, 48);
            this.lblPersonName.Name = "lblPersonName";
            this.lblPersonName.Size = new System.Drawing.Size(83, 22);
            this.lblPersonName.TabIndex = 3;
            this.lblPersonName.Text = "Person Name";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(139, 40);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(209, 30);
            this.txtName.TabIndex = 2;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.BackColor = System.Drawing.Color.Transparent;
            this.lblCode.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.Location = new System.Drawing.Point(391, 43);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(37, 22);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Code";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode.Location = new System.Drawing.Point(455, 40);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(172, 30);
            this.txtCode.TabIndex = 0;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Controls.Add(this.lbRows);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 711);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1101, 38);
            this.panelBottom.TabIndex = 35;
            // 
            // lbRows
            // 
            this.lbRows.AutoSize = true;
            this.lbRows.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRows.Location = new System.Drawing.Point(36, 7);
            this.lbRows.Name = "lbRows";
            this.lbRows.Size = new System.Drawing.Size(62, 22);
            this.lbRows.TabIndex = 8;
            this.lbRows.Text = "- Row(s).";
            // 
            // chkIsNurse
            // 
            this.chkIsNurse.AutoSize = true;
            this.chkIsNurse.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsNurse.Location = new System.Drawing.Point(43, 195);
            this.chkIsNurse.Name = "chkIsNurse";
            this.chkIsNurse.Size = new System.Drawing.Size(60, 26);
            this.chkIsNurse.TabIndex = 7;
            this.chkIsNurse.Text = "Nurse";
            this.chkIsNurse.UseVisualStyleBackColor = true;
            // 
            // Setting_Person
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 749);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelLeft);
            this.Controls.Add(this.gPanelTop);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Person";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Person Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Person_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Person_Load);
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gPanelLeft.ResumeLayout(false);
            this.gPanelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft)).EndInit();
            this.gPanelFill.ResumeLayout(false);
            this.gPanelFill.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private System.Windows.Forms.Label label1;
        private Controls.GradientPanel gPanelLeft;
        private System.Windows.Forms.DataGridView dgvLeft;
        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.Label lblPersonName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblDailyPCount;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.Label lblSpecial;
        private System.Windows.Forms.Label lblInitial;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPh;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.ComboBox cboDept;
        private System.Windows.Forms.TextBox txtSama;
        private System.Windows.Forms.Label lblSama;
        private System.Windows.Forms.CheckBox chkIsTechnician;
        private System.Windows.Forms.CheckBox chkIsMOfficer;
        private System.Windows.Forms.CheckBox chkIsAssistant;
        private System.Windows.Forms.CheckBox chkIsAnesthetist;
        private System.Windows.Forms.CheckBox chkIsEndo;
        private System.Windows.Forms.CheckBox chkIsDoctor;
        private System.Windows.Forms.CheckBox chkIsUser;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.ComboBox cboInitial;
        private System.Windows.Forms.ComboBox cboSpecial;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvCboType;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkActive;
        private System.Windows.Forms.TextBox txtPcount;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lbRows;
        private System.Windows.Forms.CheckBox chkIsNurse;
    }
}