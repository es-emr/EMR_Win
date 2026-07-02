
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting_Category));
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.dgvSetUp = new System.Windows.Forms.DataGridView();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dgvzTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCategoryDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtShortCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvChkUserDefine = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvChkActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gPanelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).BeginInit();
            this.gPanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.dgvSetUp);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(0, 82);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(592, 349);
            this.gPanelFill.TabIndex = 1;
            // 
            // dgvSetUp
            // 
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
            this.dgvSetUp.Name = "dgvSetUp";
            this.dgvSetUp.Size = new System.Drawing.Size(592, 349);
            this.dgvSetUp.TabIndex = 0;
            this.dgvSetUp.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dataGridView1_CellBeginEdit);
            this.dgvSetUp.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dgvSetUp.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetUp_CellEndEdit);
            this.dgvSetUp.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dataGridView1_DataError);
            this.dgvSetUp.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.dgvSetUp_UserDeletingRow);
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.btnSave);
            this.gPanelTop.Controls.Add(this.btnDelete);
            this.gPanelTop.Controls.Add(this.label1);
            this.gPanelTop.Controls.Add(this.pictureBox1);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(592, 82);
            this.gPanelTop.TabIndex = 0;
            // 
            // btnSave
            // 
            //this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(496, 30);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(42, 33);
            this.btnSave.TabIndex = 36;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            //this.btnDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDelete.BackgroundImage")));
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(438, 30);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(42, 33);
            this.btnDelete.TabIndex = 35;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(96, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 33);
            this.label1.TabIndex = 32;
            this.label1.Text = " Category";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Category;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(31, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(59, 51);
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // dgvzTxtID
            // 
            this.dgvzTxtID.DataPropertyName = "Category_ID";
            this.dgvzTxtID.HeaderText = "ID";
            this.dgvzTxtID.Name = "dgvzTxtID";
            this.dgvzTxtID.Visible = false;
            // 
            // dgvTxtCategoryDesp
            // 
            this.dgvTxtCategoryDesp.DataPropertyName = "CategoryDesp";
            this.dgvTxtCategoryDesp.HeaderText = "Category Desp";
            this.dgvTxtCategoryDesp.Name = "dgvTxtCategoryDesp";
            this.dgvTxtCategoryDesp.Width = 200;
            // 
            // dgvTxtShortCode
            // 
            this.dgvTxtShortCode.DataPropertyName = "ShortCode";
            this.dgvTxtShortCode.HeaderText = "Short Code";
            this.dgvTxtShortCode.Name = "dgvTxtShortCode";
            this.dgvTxtShortCode.Width = 150;
            // 
            // dgvChkUserDefine
            // 
            this.dgvChkUserDefine.DataPropertyName = "UserDefine";
            this.dgvChkUserDefine.HeaderText = "User Define";
            this.dgvChkUserDefine.Name = "dgvChkUserDefine";
            // 
            // dgvChkActive
            // 
            this.dgvChkActive.DataPropertyName = "Active";
            this.dgvChkActive.HeaderText = "Active";
            this.dgvChkActive.Name = "dgvChkActive";
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "User_ID";
            this.dgvTxtUserID.HeaderText = "UserID";
            this.dgvTxtUserID.Name = "dgvTxtUserID";
            this.dgvTxtUserID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTxtUserID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dgvTxtUserID.Visible = false;
            // 
            // Setting_Category
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 431);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Name = "Setting_Category";
            this.Text = "DocumentCategory";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Category_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Category_Load);
            this.gPanelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).EndInit();
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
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
    }
}