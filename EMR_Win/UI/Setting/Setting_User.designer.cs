
namespace EMR_Win.UI.Setting
{
    partial class Setting_User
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.panelFill = new System.Windows.Forms.Panel();
            this.dgvUser = new System.Windows.Forms.DataGridView();
            this.dgvUserTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUserCboUserLevelID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgvUserTxtUserCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUserTxtUserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUserTxtUserPwd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvUserChkUpdated = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvUserTxtEditUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkUpdated = new System.Windows.Forms.CheckBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnFill = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lbRows = new System.Windows.Forms.Label();
            this.panelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUser)).BeginInit();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(82, 24);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "User";
            // 
            // panelFill
            // 
            this.panelFill.Controls.Add(this.dgvUser);
            this.panelFill.Controls.Add(this.chkUpdated);
            this.panelFill.Controls.Add(this.label15);
            this.panelFill.Controls.Add(this.txtID);
            this.panelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFill.Location = new System.Drawing.Point(3, 79);
            this.panelFill.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.panelFill.Name = "panelFill";
            this.panelFill.Padding = new System.Windows.Forms.Padding(6, 10, 6, 10);
            this.panelFill.Size = new System.Drawing.Size(1226, 529);
            this.panelFill.TabIndex = 20;
            // 
            // dgvUser
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvUser.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUser.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvUser.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUser.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUser.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvUserTxtUserID,
            this.dgvUserCboUserLevelID,
            this.dgvUserTxtUserCode,
            this.dgvUserTxtUserName,
            this.dgvUserTxtUserPwd,
            this.dgvUserChkUpdated,
            this.dgvUserTxtEditUserID});
            this.dgvUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUser.Location = new System.Drawing.Point(6, 10);
            this.dgvUser.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvUser.Name = "dgvUser";
            this.dgvUser.RowHeadersVisible = false;
            this.dgvUser.RowHeadersWidth = 25;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold);
            this.dgvUser.RowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvUser.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvUser.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.dgvUser.RowTemplate.Height = 30;
            this.dgvUser.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvUser.Size = new System.Drawing.Size(1214, 509);
            this.dgvUser.TabIndex = 14;
            this.dgvUser.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvUser_CellBeginEdit);
            this.dgvUser.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUser_CellClick);
            this.dgvUser.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUser_CellFormatting);
            this.dgvUser.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvUser_DataError);
            this.dgvUser.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgvUser_EditingControlShowing);
            // 
            // dgvUserTxtUserID
            // 
            this.dgvUserTxtUserID.DataPropertyName = "UserID";
            this.dgvUserTxtUserID.HeaderText = "UserID";
            this.dgvUserTxtUserID.MinimumWidth = 6;
            this.dgvUserTxtUserID.Name = "dgvUserTxtUserID";
            this.dgvUserTxtUserID.ReadOnly = true;
            this.dgvUserTxtUserID.Visible = false;
            // 
            // dgvUserCboUserLevelID
            // 
            this.dgvUserCboUserLevelID.DataPropertyName = "UserGroupID";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.dgvUserCboUserLevelID.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUserCboUserLevelID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dgvUserCboUserLevelID.DisplayStyleForCurrentCellOnly = true;
            this.dgvUserCboUserLevelID.HeaderText = "User Level";
            this.dgvUserCboUserLevelID.MinimumWidth = 6;
            this.dgvUserCboUserLevelID.Name = "dgvUserCboUserLevelID";
            // 
            // dgvUserTxtUserCode
            // 
            this.dgvUserTxtUserCode.DataPropertyName = "Usershort";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.dgvUserTxtUserCode.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvUserTxtUserCode.HeaderText = "User Code";
            this.dgvUserTxtUserCode.MinimumWidth = 6;
            this.dgvUserTxtUserCode.Name = "dgvUserTxtUserCode";
            // 
            // dgvUserTxtUserName
            // 
            this.dgvUserTxtUserName.DataPropertyName = "Username";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.dgvUserTxtUserName.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvUserTxtUserName.HeaderText = "User Name";
            this.dgvUserTxtUserName.MinimumWidth = 6;
            this.dgvUserTxtUserName.Name = "dgvUserTxtUserName";
            // 
            // dgvUserTxtUserPwd
            // 
            this.dgvUserTxtUserPwd.DataPropertyName = "Password";
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.Format = "********";
            dataGridViewCellStyle6.NullValue = null;
            this.dgvUserTxtUserPwd.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvUserTxtUserPwd.HeaderText = "User Password";
            this.dgvUserTxtUserPwd.MinimumWidth = 6;
            this.dgvUserTxtUserPwd.Name = "dgvUserTxtUserPwd";
            // 
            // dgvUserChkUpdated
            // 
            this.dgvUserChkUpdated.DataPropertyName = "Updated";
            this.dgvUserChkUpdated.HeaderText = "Updated";
            this.dgvUserChkUpdated.MinimumWidth = 6;
            this.dgvUserChkUpdated.Name = "dgvUserChkUpdated";
            this.dgvUserChkUpdated.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUserChkUpdated.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgvUserChkUpdated.Visible = false;
            // 
            // dgvUserTxtEditUserID
            // 
            this.dgvUserTxtEditUserID.DataPropertyName = "EditUserID";
            this.dgvUserTxtEditUserID.HeaderText = "EditUserID";
            this.dgvUserTxtEditUserID.MinimumWidth = 6;
            this.dgvUserTxtEditUserID.Name = "dgvUserTxtEditUserID";
            this.dgvUserTxtEditUserID.ReadOnly = true;
            this.dgvUserTxtEditUserID.Visible = false;
            // 
            // chkUpdated
            // 
            this.chkUpdated.AutoSize = true;
            this.chkUpdated.Location = new System.Drawing.Point(729, 159);
            this.chkUpdated.Margin = new System.Windows.Forms.Padding(0);
            this.chkUpdated.Name = "chkUpdated";
            this.chkUpdated.Size = new System.Drawing.Size(89, 31);
            this.chkUpdated.TabIndex = 32;
            this.chkUpdated.Text = "Updated";
            this.chkUpdated.UseVisualStyleBackColor = true;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.Gray;
            this.label15.Location = new System.Drawing.Point(857, 162);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(20, 27);
            this.label15.TabIndex = 29;
            this.label15.Text = "#";
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.SystemColors.Control;
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtID.Enabled = false;
            this.txtID.ForeColor = System.Drawing.Color.Gray;
            this.txtID.Location = new System.Drawing.Point(639, 137);
            this.txtID.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(41, 28);
            this.txtID.TabIndex = 28;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelTop.Controls.Add(this.btnFill);
            this.panelTop.Controls.Add(this.pictureBox1);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.btnDelete);
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(3, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1226, 79);
            this.panelTop.TabIndex = 19;
            // 
            // btnFill
            // 
            this.btnFill.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnFill.BackgroundImage = global::EMR_Win.Properties.Resources.AddForm;
            this.btnFill.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFill.FlatAppearance.BorderSize = 0;
            this.btnFill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFill.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFill.ForeColor = System.Drawing.Color.Black;
            this.btnFill.Location = new System.Drawing.Point(871, 20);
            this.btnFill.Margin = new System.Windows.Forms.Padding(4, 9, 4, 9);
            this.btnFill.Name = "btnFill";
            this.btnFill.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnFill.Size = new System.Drawing.Size(41, 37);
            this.btnFill.TabIndex = 35;
            this.btnFill.Tag = "Fill User";
            this.btnFill.UseVisualStyleBackColor = false;
            this.btnFill.Click += new System.EventHandler(this.btnFill_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.User;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(33, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(42, 37);
            this.pictureBox1.TabIndex = 34;
            this.pictureBox1.TabStop = false;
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
            this.btnClose.Location = new System.Drawing.Point(1148, 20);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 9, 4, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnClose.Size = new System.Drawing.Size(41, 37);
            this.btnClose.TabIndex = 33;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.Black;
            this.btnDelete.Location = new System.Drawing.Point(1055, 20);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 9, 4, 9);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnDelete.Size = new System.Drawing.Size(41, 37);
            this.btnDelete.TabIndex = 32;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(962, 20);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 9, 4, 9);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnSave.Size = new System.Drawing.Size(41, 37);
            this.btnSave.TabIndex = 31;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Controls.Add(this.lbRows);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(3, 608);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1226, 38);
            this.panelBottom.TabIndex = 40;
            // 
            // lbRows
            // 
            this.lbRows.AutoSize = true;
            this.lbRows.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRows.Location = new System.Drawing.Point(29, 6);
            this.lbRows.Name = "lbRows";
            this.lbRows.Size = new System.Drawing.Size(62, 22);
            this.lbRows.TabIndex = 12;
            this.lbRows.Text = "- Row(s).";
            // 
            // Setting_User
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1232, 650);
            this.Controls.Add(this.panelFill);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Setting_User";
            this.Padding = new System.Windows.Forms.Padding(3, 0, 3, 4);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_User_FormClosing);
            this.Load += new System.EventHandler(this.Setting_User_Load);
            this.panelFill.ResumeLayout(false);
            this.panelFill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUser)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Panel panelFill;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.DataGridView dgvUser;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox chkUpdated;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnFill;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUserTxtUserID;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvUserCboUserLevelID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUserTxtUserCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUserTxtUserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUserTxtUserPwd;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvUserChkUpdated;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvUserTxtEditUserID;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lbRows;
    }
}