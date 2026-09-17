
namespace EMR_Win.UI.Setting
{
    partial class Setting_Category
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
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.dgvSetUp = new System.Windows.Forms.DataGridView();
            this.dgvzTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCategoryDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtShortCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvChkUserDefine = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvChkActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.ChkAll = new System.Windows.Forms.CheckBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lbRows = new System.Windows.Forms.Label();
            this.gPanelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).BeginInit();
            this.gPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.dgvSetUp);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(0, 93);
            this.gPanelFill.Margin = new System.Windows.Forms.Padding(4);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(789, 399);
            this.gPanelFill.TabIndex = 1;
            // 
            // dgvSetUp
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSetUp.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSetUp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSetUp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetUp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvzTxtID,
            this.dgvTxtCategoryDesp,
            this.dgvTxtShortCode,
            this.dgvChkUserDefine,
            this.dgvChkActive,
            this.dgvTxtUserID});
            this.dgvSetUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetUp.Location = new System.Drawing.Point(0, 0);
            this.dgvSetUp.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSetUp.Name = "dgvSetUp";
            this.dgvSetUp.RowHeadersVisible = false;
            this.dgvSetUp.RowHeadersWidth = 51;
            this.dgvSetUp.Size = new System.Drawing.Size(789, 399);
            this.dgvSetUp.TabIndex = 0;
            this.dgvSetUp.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dataGridView1_CellBeginEdit);
            this.dgvSetUp.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dgvSetUp.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetUp_CellEndEdit);
            this.dgvSetUp.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dataGridView1_DataError);
            this.dgvSetUp.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.dgvSetUp_UserDeletingRow);
            // 
            // dgvzTxtID
            // 
            this.dgvzTxtID.DataPropertyName = "Category_ID";
            this.dgvzTxtID.HeaderText = "ID";
            this.dgvzTxtID.MinimumWidth = 6;
            this.dgvzTxtID.Name = "dgvzTxtID";
            this.dgvzTxtID.Visible = false;
            // 
            // dgvTxtCategoryDesp
            // 
            this.dgvTxtCategoryDesp.DataPropertyName = "CategoryDesp";
            this.dgvTxtCategoryDesp.HeaderText = "Category Desp";
            this.dgvTxtCategoryDesp.MinimumWidth = 6;
            this.dgvTxtCategoryDesp.Name = "dgvTxtCategoryDesp";
            // 
            // dgvTxtShortCode
            // 
            this.dgvTxtShortCode.DataPropertyName = "ShortCode";
            this.dgvTxtShortCode.HeaderText = "Short Code";
            this.dgvTxtShortCode.MinimumWidth = 6;
            this.dgvTxtShortCode.Name = "dgvTxtShortCode";
            // 
            // dgvChkUserDefine
            // 
            this.dgvChkUserDefine.DataPropertyName = "UserDefine";
            this.dgvChkUserDefine.HeaderText = "User Define";
            this.dgvChkUserDefine.MinimumWidth = 6;
            this.dgvChkUserDefine.Name = "dgvChkUserDefine";
            // 
            // dgvChkActive
            // 
            this.dgvChkActive.DataPropertyName = "Active";
            this.dgvChkActive.HeaderText = "Active";
            this.dgvChkActive.MinimumWidth = 6;
            this.dgvChkActive.Name = "dgvChkActive";
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "User_ID";
            this.dgvTxtUserID.HeaderText = "UserID";
            this.dgvTxtUserID.MinimumWidth = 6;
            this.dgvTxtUserID.Name = "dgvTxtUserID";
            this.dgvTxtUserID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTxtUserID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvTxtUserID.Visible = false;
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.ChkAll);
            this.gPanelTop.Controls.Add(this.btnClose);
            this.gPanelTop.Controls.Add(this.btnSave);
            this.gPanelTop.Controls.Add(this.btnDelete);
            this.gPanelTop.Controls.Add(this.label1);
            this.gPanelTop.Controls.Add(this.pictureBox1);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Margin = new System.Windows.Forms.Padding(4);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(789, 93);
            this.gPanelTop.TabIndex = 0;
            // 
            // ChkAll
            // 
            this.ChkAll.AutoSize = true;
            this.ChkAll.Location = new System.Drawing.Point(665, 65);
            this.ChkAll.Name = "ChkAll";
            this.ChkAll.Size = new System.Drawing.Size(45, 21);
            this.ChkAll.TabIndex = 38;
            this.ChkAll.Text = "All";
            this.ChkAll.UseVisualStyleBackColor = true;
            this.ChkAll.CheckedChanged += new System.EventHandler(this.ChkAll_CheckedChanged);
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(695, 11);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(56, 41);
            this.btnClose.TabIndex = 37;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(591, 11);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(56, 41);
            this.btnSave.TabIndex = 36;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(491, 11);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 41);
            this.btnDelete.TabIndex = 35;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(91, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 41);
            this.label1.TabIndex = 32;
            this.label1.Text = " Category";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Category;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(27, 11);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 41);
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Controls.Add(this.lbRows);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 492);
            this.panelBottom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(789, 38);
            this.panelBottom.TabIndex = 37;
            // 
            // lbRows
            // 
            this.lbRows.AutoSize = true;
            this.lbRows.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRows.Location = new System.Drawing.Point(23, 11);
            this.lbRows.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbRows.Name = "lbRows";
            this.lbRows.Size = new System.Drawing.Size(78, 20);
            this.lbRows.TabIndex = 2;
            this.lbRows.Text = "- Row(s).";
            // 
            // Setting_Category
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(789, 530);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Controls.Add(this.panelBottom);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Setting_Category";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Document Category Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Category_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Category_Load);
            this.gPanelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).EndInit();
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.DataGridView dgvSetUp;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private Controls.GradientPanel gPanelTop;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvzTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCategoryDesp;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtShortCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkUserDefine;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbRows;
        private System.Windows.Forms.CheckBox ChkAll;
    }
}