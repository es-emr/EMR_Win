
namespace EMR_Win.UI.Setting
{
    partial class Setting_Department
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.Department = new System.Windows.Forms.Label();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.dgvTxtDeptID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCreateDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCreateUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtDefConsultType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtEditDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtEditUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtShort = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboBranchID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Main = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvChkActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvTxtParentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvChkUpdated = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.panelFill = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelFill.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.pictureBox1);
            this.panelTop.Controls.Add(this.button2);
            this.panelTop.Controls.Add(this.button1);
            this.panelTop.Controls.Add(this.Department);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1084, 78);
            this.panelTop.TabIndex = 0;
            // 
            // button2
            // 
            this.button2.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(904, 19);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(56, 41);
            this.button2.TabIndex = 2;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // button1
            // 
            this.button1.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(819, 19);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(56, 41);
            this.button1.TabIndex = 1;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // Department
            // 
            this.Department.AutoSize = true;
            this.Department.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Department.Location = new System.Drawing.Point(97, 18);
            this.Department.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Department.Name = "Department";
            this.Department.Size = new System.Drawing.Size(139, 41);
            this.Department.TabIndex = 0;
            this.Department.Text = "Department";
            // 
            // dgvSetup
            // 
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSetup.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSetup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSetup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtDeptID,
            this.dgvTxtCreateDT,
            this.dgvTxtCreateUser,
            this.dgvTxtDefConsultType,
            this.dgvTxtEditDT,
            this.dgvTxtEditUser,
            this.dgvTxtName,
            this.dgvTxtShort,
            this.dgvCboBranchID,
            this.Main,
            this.dgvChkActive,
            this.dgvTxtParentID,
            this.dgvTxtUserID,
            this.dgvChkUpdated});
            this.dgvSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetup.Location = new System.Drawing.Point(0, 0);
            this.dgvSetup.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSetup.Name = "dgvSetup";
            this.dgvSetup.RowHeadersVisible = false;
            this.dgvSetup.RowHeadersWidth = 51;
            this.dgvSetup.Size = new System.Drawing.Size(1084, 527);
            this.dgvSetup.TabIndex = 1;
            this.dgvSetup.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetup_CellBeginEdit);
            // 
            // dgvTxtDeptID
            // 
            this.dgvTxtDeptID.DataPropertyName = "DeptID";
            this.dgvTxtDeptID.HeaderText = "ID";
            this.dgvTxtDeptID.MinimumWidth = 6;
            this.dgvTxtDeptID.Name = "dgvTxtDeptID";
            this.dgvTxtDeptID.Visible = false;
            // 
            // dgvTxtCreateDT
            // 
            this.dgvTxtCreateDT.DataPropertyName = "CreateDT";
            this.dgvTxtCreateDT.HeaderText = "CreateDT";
            this.dgvTxtCreateDT.MinimumWidth = 6;
            this.dgvTxtCreateDT.Name = "dgvTxtCreateDT";
            this.dgvTxtCreateDT.Visible = false;
            // 
            // dgvTxtCreateUser
            // 
            this.dgvTxtCreateUser.DataPropertyName = "CreateUser";
            this.dgvTxtCreateUser.HeaderText = "CreateUser";
            this.dgvTxtCreateUser.MinimumWidth = 6;
            this.dgvTxtCreateUser.Name = "dgvTxtCreateUser";
            this.dgvTxtCreateUser.Visible = false;
            // 
            // dgvTxtDefConsultType
            // 
            this.dgvTxtDefConsultType.DataPropertyName = "DefConsultType";
            this.dgvTxtDefConsultType.HeaderText = "Consult Type";
            this.dgvTxtDefConsultType.MinimumWidth = 6;
            this.dgvTxtDefConsultType.Name = "dgvTxtDefConsultType";
            this.dgvTxtDefConsultType.Visible = false;
            // 
            // dgvTxtEditDT
            // 
            this.dgvTxtEditDT.DataPropertyName = "EditDT";
            this.dgvTxtEditDT.HeaderText = "Edit DT";
            this.dgvTxtEditDT.MinimumWidth = 6;
            this.dgvTxtEditDT.Name = "dgvTxtEditDT";
            this.dgvTxtEditDT.Visible = false;
            // 
            // dgvTxtEditUser
            // 
            this.dgvTxtEditUser.DataPropertyName = "EditUser";
            this.dgvTxtEditUser.HeaderText = "Edit User";
            this.dgvTxtEditUser.MinimumWidth = 6;
            this.dgvTxtEditUser.Name = "dgvTxtEditUser";
            this.dgvTxtEditUser.Visible = false;
            // 
            // dgvTxtName
            // 
            this.dgvTxtName.DataPropertyName = "Name";
            this.dgvTxtName.HeaderText = "Name";
            this.dgvTxtName.MinimumWidth = 6;
            this.dgvTxtName.Name = "dgvTxtName";
            // 
            // dgvTxtShort
            // 
            this.dgvTxtShort.DataPropertyName = "Short";
            this.dgvTxtShort.HeaderText = "Short Name";
            this.dgvTxtShort.MinimumWidth = 6;
            this.dgvTxtShort.Name = "dgvTxtShort";
            // 
            // dgvCboBranchID
            // 
            this.dgvCboBranchID.DataPropertyName = "BranchID";
            this.dgvCboBranchID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dgvCboBranchID.HeaderText = "Hospital (Branch)";
            this.dgvCboBranchID.MinimumWidth = 6;
            this.dgvCboBranchID.Name = "dgvCboBranchID";
            this.dgvCboBranchID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCboBranchID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Main
            // 
            this.Main.HeaderText = "Main";
            this.Main.MinimumWidth = 6;
            this.Main.Name = "Main";
            this.Main.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Main.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dgvChkActive
            // 
            this.dgvChkActive.DataPropertyName = "Active";
            this.dgvChkActive.HeaderText = "Active";
            this.dgvChkActive.MinimumWidth = 6;
            this.dgvChkActive.Name = "dgvChkActive";
            this.dgvChkActive.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChkActive.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dgvTxtParentID
            // 
            this.dgvTxtParentID.DataPropertyName = "ParentID";
            this.dgvTxtParentID.HeaderText = "Parent ";
            this.dgvTxtParentID.MinimumWidth = 6;
            this.dgvTxtParentID.Name = "dgvTxtParentID";
            this.dgvTxtParentID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTxtParentID.Visible = false;
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "UserID";
            this.dgvTxtUserID.HeaderText = "UserID";
            this.dgvTxtUserID.MinimumWidth = 6;
            this.dgvTxtUserID.Name = "dgvTxtUserID";
            this.dgvTxtUserID.Visible = false;
            // 
            // dgvChkUpdated
            // 
            this.dgvChkUpdated.DataPropertyName = "Updated";
            this.dgvChkUpdated.HeaderText = "Updated";
            this.dgvChkUpdated.MinimumWidth = 6;
            this.dgvChkUpdated.Name = "dgvChkUpdated";
            this.dgvChkUpdated.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChkUpdated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvChkUpdated.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Department;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(27, 18);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(46, 41);
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 605);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1084, 38);
            this.panelBottom.TabIndex = 10;
            // 
            // panelFill
            // 
            this.panelFill.Controls.Add(this.dgvSetup);
            this.panelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFill.Location = new System.Drawing.Point(0, 78);
            this.panelFill.Name = "panelFill";
            this.panelFill.Size = new System.Drawing.Size(1084, 527);
            this.panelFill.TabIndex = 11;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(986, 18);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(56, 41);
            this.btnClose.TabIndex = 36;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Setting_Department
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 643);
            this.Controls.Add(this.panelFill);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Setting_Department";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Department Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Branch_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Department_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelFill.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.DataGridView dgvSetup;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label Department;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtDeptID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCreateDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCreateUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtDefConsultType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtEditDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtEditUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtShort;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvCboBranchID;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Main;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtParentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkUpdated;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelFill;
        private System.Windows.Forms.Button btnClose;
    }
}