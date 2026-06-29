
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
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.cboChemical = new System.Windows.Forms.ComboBox();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.gPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gPanelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeft)).BeginInit();
            this.gPanelFill.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.gPanelTop.Size = new System.Drawing.Size(1101, 75);
            this.gPanelTop.TabIndex = 0;
            this.gPanelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.gPanelTop_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Doctor;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(40, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(59, 51);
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
            this.chkActive.Location = new System.Drawing.Point(702, 28);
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
            this.label1.Size = new System.Drawing.Size(88, 41);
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
            this.gPanelLeft.Size = new System.Drawing.Size(430, 674);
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
            this.dgvLeft.Size = new System.Drawing.Size(430, 674);
            this.dgvLeft.TabIndex = 0;
            this.dgvLeft.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLeft_CellContentClick);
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
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(233, 116);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(37, 33);
            this.txtID.TabIndex = 26;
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
            this.gPanelFill.Controls.Add(this.panel1);
            this.gPanelFill.Controls.Add(this.label4);
            this.gPanelFill.Controls.Add(this.comboBox2);
            this.gPanelFill.Controls.Add(this.comboBox1);
            this.gPanelFill.Controls.Add(this.label20);
            this.gPanelFill.Controls.Add(this.textBox7);
            this.gPanelFill.Controls.Add(this.label19);
            this.gPanelFill.Controls.Add(this.textBox6);
            this.gPanelFill.Controls.Add(this.label18);
            this.gPanelFill.Controls.Add(this.textBox5);
            this.gPanelFill.Controls.Add(this.label17);
            this.gPanelFill.Controls.Add(this.label16);
            this.gPanelFill.Controls.Add(this.label15);
            this.gPanelFill.Controls.Add(this.textBox2);
            this.gPanelFill.Controls.Add(this.label14);
            this.gPanelFill.Controls.Add(this.textBox1);
            this.gPanelFill.Controls.Add(this.cboChemical);
            this.gPanelFill.Controls.Add(this.cboType);
            this.gPanelFill.Controls.Add(this.label12);
            this.gPanelFill.Controls.Add(this.label13);
            this.gPanelFill.Controls.Add(this.textBox3);
            this.gPanelFill.Controls.Add(this.label3);
            this.gPanelFill.Controls.Add(this.txtName);
            this.gPanelFill.Controls.Add(this.label2);
            this.gPanelFill.Controls.Add(this.txtCode);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(430, 75);
            this.gPanelFill.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(671, 674);
            this.gPanelFill.TabIndex = 2;
            this.gPanelFill.Paint += new System.Windows.Forms.PaintEventHandler(this.gPanelFill_Paint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.checkBox7);
            this.panel1.Controls.Add(this.checkBox2);
            this.panel1.Controls.Add(this.checkBox6);
            this.panel1.Controls.Add(this.checkBox3);
            this.panel1.Controls.Add(this.checkBox4);
            this.panel1.Controls.Add(this.checkBox5);
            this.panel1.Location = new System.Drawing.Point(456, 231);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 229);
            this.panel1.TabIndex = 47;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(43, 9);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(94, 30);
            this.checkBox1.TabIndex = 0;
            this.checkBox1.Text = "Is_Doctor";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(43, 195);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(80, 30);
            this.checkBox7.TabIndex = 6;
            this.checkBox7.Text = "Is_User";
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(43, 40);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(128, 30);
            this.checkBox2.TabIndex = 1;
            this.checkBox2.Text = "Is_Endoscopist";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(43, 164);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(121, 30);
            this.checkBox6.TabIndex = 5;
            this.checkBox6.Text = "Is_Technician";
            this.checkBox6.UseVisualStyleBackColor = true;
            this.checkBox6.CheckedChanged += new System.EventHandler(this.checkBox6_CheckedChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(43, 71);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(121, 30);
            this.checkBox3.TabIndex = 2;
            this.checkBox3.Text = "Is_Anesthetist";
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(43, 102);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(108, 30);
            this.checkBox4.TabIndex = 3;
            this.checkBox4.Text = "Is_Assistant";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(43, 133);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(104, 30);
            this.checkBox5.TabIndex = 4;
            this.checkBox5.Text = "Is_MOfficer";
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(80, 359);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 26);
            this.label4.TabIndex = 46;
            this.label4.Text = "Sama";
            this.label4.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(139, 305);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(209, 34);
            this.comboBox2.TabIndex = 45;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(455, 132);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(172, 34);
            this.comboBox1.TabIndex = 44;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Location = new System.Drawing.Point(69, 256);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(60, 26);
            this.label20.TabIndex = 43;
            this.label20.Text = "Address";
            this.label20.Click += new System.EventHandler(this.label20_Click);
            // 
            // textBox7
            // 
            this.textBox7.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.textBox7.Location = new System.Drawing.Point(139, 249);
            this.textBox7.Multiline = true;
            this.textBox7.Name = "textBox7";
            this.textBox7.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox7.Size = new System.Drawing.Size(209, 28);
            this.textBox7.TabIndex = 42;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Location = new System.Drawing.Point(384, 191);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(52, 26);
            this.label19.TabIndex = 41;
            this.label19.Text = "Phone";
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(453, 184);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(172, 33);
            this.textBox6.TabIndex = 40;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Location = new System.Drawing.Point(82, 198);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(48, 26);
            this.label18.TabIndex = 39;
            this.label18.Text = "Email";
            this.label18.Click += new System.EventHandler(this.label18_Click);
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(139, 191);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(209, 33);
            this.textBox5.TabIndex = 38;
            this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Location = new System.Drawing.Point(384, 140);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(58, 26);
            this.label17.TabIndex = 37;
            this.label17.Text = "Dept ID";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Location = new System.Drawing.Point(58, 145);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(73, 26);
            this.label16.TabIndex = 35;
            this.label16.Text = "Gender ID";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Location = new System.Drawing.Point(379, 88);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(62, 26);
            this.label15.TabIndex = 33;
            this.label15.Text = "Intial ID";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(455, 85);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(170, 33);
            this.textBox2.TabIndex = 32;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Location = new System.Drawing.Point(58, 92);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(79, 26);
            this.label14.TabIndex = 31;
            this.label14.Text = " Special ID";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(139, 85);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(209, 33);
            this.textBox1.TabIndex = 30;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // cboChemical
            // 
            this.cboChemical.FormattingEnabled = true;
            this.cboChemical.Location = new System.Drawing.Point(139, 137);
            this.cboChemical.Name = "cboChemical";
            this.cboChemical.Size = new System.Drawing.Size(209, 34);
            this.cboChemical.TabIndex = 26;
            this.cboChemical.SelectedIndexChanged += new System.EventHandler(this.cboChemical_SelectedIndexChanged);
            // 
            // cboType
            // 
            this.cboType.FormattingEnabled = true;
            this.cboType.Location = new System.Drawing.Point(139, 407);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(209, 34);
            this.cboType.TabIndex = 25;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Location = new System.Drawing.Point(43, 313);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(95, 26);
            this.label12.TabIndex = 24;
            this.label12.Text = "Daily PCount";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Location = new System.Drawing.Point(83, 407);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 26);
            this.label13.TabIndex = 22;
            this.label13.Text = "Type";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(139, 359);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(209, 33);
            this.textBox3.TabIndex = 2;
            this.textBox3.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(41, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 26);
            this.label3.TabIndex = 3;
            this.label3.Text = "Person Name";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(139, 40);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(209, 33);
            this.txtName.TabIndex = 2;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(391, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 26);
            this.label2.TabIndex = 1;
            this.label2.Text = "Code";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(455, 40);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(172, 33);
            this.txtCode.TabIndex = 0;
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
            // Setting_Person
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 749);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelLeft);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Person";
            this.Text = "Person";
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
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cboChemical;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnClose;
    }
}