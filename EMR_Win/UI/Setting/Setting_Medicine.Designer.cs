
namespace EMR_Win.UI.Setting
{
    partial class Setting_Medicine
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
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.txtID = new System.Windows.Forms.TextBox();
            this.cboCountry = new System.Windows.Forms.ComboBox();
            this.cboBrand = new System.Windows.Forms.ComboBox();
            this.cboGeneric = new System.Windows.Forms.ComboBox();
            this.cboChemical = new System.Windows.Forms.ComboBox();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtSpecification = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cboFUnit = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtFrequency = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtOD = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBD = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDose = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.gPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gPanelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft)).BeginInit();
            this.gPanelFill.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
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
            this.gPanelTop.Size = new System.Drawing.Size(1101, 76);
            this.gPanelTop.TabIndex = 0;
            this.gPanelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.gPanelTop_Paint);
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
            this.btnClose.Location = new System.Drawing.Point(1017, 20);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 9, 4, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnClose.Size = new System.Drawing.Size(42, 37);
            this.btnClose.TabIndex = 35;
            this.btnClose.Tag = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Medicine;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(40, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(59, 51);
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(872, 20);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(42, 37);
            this.btnSave.TabIndex = 29;
            this.btnSave.Tag = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(946, 21);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(42, 36);
            this.btnDelete.TabIndex = 28;
            this.btnDelete.Tag = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::EMR_Win.Properties.Resources.Plus;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(792, 20);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(42, 37);
            this.btnAdd.TabIndex = 27;
            this.btnAdd.Tag = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.BackColor = System.Drawing.Color.Transparent;
            this.chkActive.Location = new System.Drawing.Point(569, 30);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(72, 30);
            this.chkActive.TabIndex = 26;
            this.chkActive.Text = "Active";
            this.chkActive.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(115, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Medicine";
            // 
            // gPanelLeft
            // 
            this.gPanelLeft.Angle = 90F;
            this.gPanelLeft.Color1 = System.Drawing.Color.White;
            this.gPanelLeft.Color2 = System.Drawing.Color.White;
            this.gPanelLeft.Controls.Add(this.dgvLeft);
            this.gPanelLeft.Controls.Add(this.chkUpdated);
            this.gPanelLeft.Controls.Add(this.txtUserID);
            this.gPanelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.gPanelLeft.Location = new System.Drawing.Point(0, 76);
            this.gPanelLeft.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelLeft.Name = "gPanelLeft";
            this.gPanelLeft.Size = new System.Drawing.Size(430, 673);
            this.gPanelLeft.TabIndex = 1;
            // 
            // dgvLeft
            // 
            this.dgvLeft.AllowUserToAddRows = false;
            this.dgvLeft.AllowUserToDeleteRows = false;
            this.dgvLeft.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvLeft.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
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
            this.dgvLeft.RowHeadersWidth = 51;
            this.dgvLeft.Size = new System.Drawing.Size(430, 673);
            this.dgvLeft.TabIndex = 0;
            this.dgvLeft.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeft_CellContentClick);
            this.dgvLeft.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeft_CellDoubleClick);
            // 
            // dgvTxtID
            // 
            this.dgvTxtID.DataPropertyName = "Medicine_ID";
            this.dgvTxtID.HeaderText = "ID";
            this.dgvTxtID.MinimumWidth = 6;
            this.dgvTxtID.Name = "dgvTxtID";
            this.dgvTxtID.ReadOnly = true;
            this.dgvTxtID.Visible = false;
            this.dgvTxtID.Width = 125;
            // 
            // dgvTxtCode
            // 
            this.dgvTxtCode.DataPropertyName = "Code";
            this.dgvTxtCode.HeaderText = "Code";
            this.dgvTxtCode.MinimumWidth = 6;
            this.dgvTxtCode.Name = "dgvTxtCode";
            this.dgvTxtCode.ReadOnly = true;
            this.dgvTxtCode.Width = 70;
            // 
            // dgvTxtName
            // 
            this.dgvTxtName.DataPropertyName = "Medicine_Name";
            this.dgvTxtName.HeaderText = "Name";
            this.dgvTxtName.MinimumWidth = 6;
            this.dgvTxtName.Name = "dgvTxtName";
            this.dgvTxtName.ReadOnly = true;
            this.dgvTxtName.Width = 150;
            // 
            // dgvCboType
            // 
            this.dgvCboType.DataPropertyName = "Type";
            this.dgvCboType.HeaderText = "Type";
            this.dgvCboType.MinimumWidth = 6;
            this.dgvCboType.Name = "dgvCboType";
            this.dgvCboType.ReadOnly = true;
            this.dgvCboType.Width = 125;
            // 
            // dgvChkActive
            // 
            this.dgvChkActive.DataPropertyName = "Active";
            this.dgvChkActive.HeaderText = "Active";
            this.dgvChkActive.MinimumWidth = 6;
            this.dgvChkActive.Name = "dgvChkActive";
            this.dgvChkActive.ReadOnly = true;
            this.dgvChkActive.Width = 50;
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.BackColor = System.Drawing.Color.Transparent;
            this.chkUpdated.Location = new System.Drawing.Point(212, 239);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(88, 30);
            this.chkUpdated.TabIndex = 30;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = false;
            // 
            // txtUserID
            // 
            this.txtUserID.Location = new System.Drawing.Point(212, 237);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(37, 33);
            this.txtUserID.TabIndex = 30;
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.txtID);
            this.gPanelFill.Controls.Add(this.cboCountry);
            this.gPanelFill.Controls.Add(this.cboBrand);
            this.gPanelFill.Controls.Add(this.cboGeneric);
            this.gPanelFill.Controls.Add(this.cboChemical);
            this.gPanelFill.Controls.Add(this.cboType);
            this.gPanelFill.Controls.Add(this.label12);
            this.gPanelFill.Controls.Add(this.txtSpecification);
            this.gPanelFill.Controls.Add(this.label13);
            this.gPanelFill.Controls.Add(this.cboFUnit);
            this.gPanelFill.Controls.Add(this.label11);
            this.gPanelFill.Controls.Add(this.txtFrequency);
            this.gPanelFill.Controls.Add(this.label10);
            this.gPanelFill.Controls.Add(this.txtOD);
            this.gPanelFill.Controls.Add(this.label9);
            this.gPanelFill.Controls.Add(this.txtBD);
            this.gPanelFill.Controls.Add(this.label8);
            this.gPanelFill.Controls.Add(this.txtDose);
            this.gPanelFill.Controls.Add(this.label7);
            this.gPanelFill.Controls.Add(this.label6);
            this.gPanelFill.Controls.Add(this.label4);
            this.gPanelFill.Controls.Add(this.label5);
            this.gPanelFill.Controls.Add(this.label3);
            this.gPanelFill.Controls.Add(this.txtName);
            this.gPanelFill.Controls.Add(this.label2);
            this.gPanelFill.Controls.Add(this.txtCode);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(430, 76);
            this.gPanelFill.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(671, 673);
            this.gPanelFill.TabIndex = 2;
            this.gPanelFill.Paint += new System.Windows.Forms.PaintEventHandler(this.gPanelFill_Paint);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(54, 337);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(37, 33);
            this.txtID.TabIndex = 30;
            // 
            // cboCountry
            // 
            this.cboCountry.FormattingEnabled = true;
            this.cboCountry.Location = new System.Drawing.Point(457, 158);
            this.cboCountry.Name = "cboCountry";
            this.cboCountry.Size = new System.Drawing.Size(172, 34);
            this.cboCountry.TabIndex = 29;
            // 
            // cboBrand
            // 
            this.cboBrand.FormattingEnabled = true;
            this.cboBrand.Location = new System.Drawing.Point(457, 109);
            this.cboBrand.Name = "cboBrand";
            this.cboBrand.Size = new System.Drawing.Size(172, 34);
            this.cboBrand.TabIndex = 28;
            // 
            // cboGeneric
            // 
            this.cboGeneric.FormattingEnabled = true;
            this.cboGeneric.Location = new System.Drawing.Point(139, 158);
            this.cboGeneric.Name = "cboGeneric";
            this.cboGeneric.Size = new System.Drawing.Size(209, 34);
            this.cboGeneric.TabIndex = 27;
            // 
            // cboChemical
            // 
            this.cboChemical.FormattingEnabled = true;
            this.cboChemical.Location = new System.Drawing.Point(139, 109);
            this.cboChemical.Name = "cboChemical";
            this.cboChemical.Size = new System.Drawing.Size(209, 34);
            this.cboChemical.TabIndex = 26;
            // 
            // cboType
            // 
            this.cboType.FormattingEnabled = true;
            this.cboType.Location = new System.Drawing.Point(457, 212);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(172, 34);
            this.cboType.TabIndex = 25;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Location = new System.Drawing.Point(49, 212);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(94, 26);
            this.label12.TabIndex = 24;
            this.label12.Text = "Specification";
            // 
            // txtSpecification
            // 
            this.txtSpecification.Location = new System.Drawing.Point(139, 209);
            this.txtSpecification.Name = "txtSpecification";
            this.txtSpecification.Size = new System.Drawing.Size(209, 33);
            this.txtSpecification.TabIndex = 23;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Location = new System.Drawing.Point(405, 209);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 26);
            this.label13.TabIndex = 22;
            this.label13.Text = "Type";
            // 
            // cboFUnit
            // 
            this.cboFUnit.FormattingEnabled = true;
            this.cboFUnit.Location = new System.Drawing.Point(546, 257);
            this.cboFUnit.Name = "cboFUnit";
            this.cboFUnit.Size = new System.Drawing.Size(83, 34);
            this.cboFUnit.TabIndex = 20;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Location = new System.Drawing.Point(388, 261);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(76, 26);
            this.label11.TabIndex = 19;
            this.label11.Text = "Frequency";
            // 
            // txtFrequency
            // 
            this.txtFrequency.Location = new System.Drawing.Point(457, 258);
            this.txtFrequency.Name = "txtFrequency";
            this.txtFrequency.Size = new System.Drawing.Size(83, 33);
            this.txtFrequency.TabIndex = 18;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Location = new System.Drawing.Point(280, 261);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(31, 26);
            this.label10.TabIndex = 17;
            this.label10.Text = "OD";
            // 
            // txtOD
            // 
            this.txtOD.Location = new System.Drawing.Point(311, 258);
            this.txtOD.Name = "txtOD";
            this.txtOD.Size = new System.Drawing.Size(37, 33);
            this.txtOD.TabIndex = 16;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Location = new System.Drawing.Point(192, 260);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(30, 26);
            this.label9.TabIndex = 15;
            this.label9.Text = "BD";
            // 
            // txtBD
            // 
            this.txtBD.Location = new System.Drawing.Point(222, 258);
            this.txtBD.Name = "txtBD";
            this.txtBD.Size = new System.Drawing.Size(37, 33);
            this.txtBD.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Location = new System.Drawing.Point(50, 261);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 26);
            this.label8.TabIndex = 13;
            this.label8.Text = "Default Dose";
            // 
            // txtDose
            // 
            this.txtDose.Location = new System.Drawing.Point(139, 258);
            this.txtDose.Name = "txtDose";
            this.txtDose.Size = new System.Drawing.Size(37, 33);
            this.txtDose.TabIndex = 12;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(44, 161);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 26);
            this.label7.TabIndex = 11;
            this.label7.Text = "Generic Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(388, 161);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(62, 26);
            this.label6.TabIndex = 9;
            this.label6.Text = "Country";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(35, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "Chemical Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(366, 112);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 26);
            this.label5.TabIndex = 5;
            this.label5.Text = "Brand Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(85, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 26);
            this.label3.TabIndex = 3;
            this.label3.Text = "Name";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(139, 64);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(209, 33);
            this.txtName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(403, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 26);
            this.label2.TabIndex = 1;
            this.label2.Text = "Code";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(457, 64);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(172, 33);
            this.txtCode.TabIndex = 0;
            // 
            // Setting_Medicine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 749);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelLeft);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Medicine";
            this.Text = "Medicine";
            this.Load += new System.EventHandler(this.Setting_Medicine_Load);
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gPanelLeft.ResumeLayout(false);
            this.gPanelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft)).EndInit();
            this.gPanelFill.ResumeLayout(false);
            this.gPanelFill.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private System.Windows.Forms.Label label1;
        private Controls.GradientPanel gPanelLeft;
        private System.Windows.Forms.DataGridView dgvLeft;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvCboType;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkActive;
        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtOD;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtBD;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDose;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSpecification;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cboFUnit;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtFrequency;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cboCountry;
        private System.Windows.Forms.ComboBox cboBrand;
        private System.Windows.Forms.ComboBox cboGeneric;
        private System.Windows.Forms.ComboBox cboChemical;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Button btnClose;
    }
}