
namespace EMR_Win.UI.Setting
{
    partial class Setting_Nation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting_Nation));
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.dgvSetUp = new System.Windows.Forms.DataGridView();
            this.dgvTxtId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtNationality = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtNationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvchkActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.gradientPanel1 = new EMR_Win.Controls.GradientPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gPanelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).BeginInit();
            this.gPanelTop.SuspendLayout();
            this.gradientPanel1.SuspendLayout();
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
            this.gPanelFill.Location = new System.Drawing.Point(0, 100);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(800, 350);
            this.gPanelFill.TabIndex = 1;
            // 
            // dgvSetUp
            // 
            this.dgvSetUp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetUp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtId,
            this.dgvTxtNationality,
            this.dgvTxtNationCode,
            this.dgvchkActive,
            this.dgvTxtUserID,
            this.dgvTxtUpdated});
            this.dgvSetUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetUp.Location = new System.Drawing.Point(0, 0);
            this.dgvSetUp.Name = "dgvSetUp";
            this.dgvSetUp.Size = new System.Drawing.Size(800, 350);
            this.dgvSetUp.TabIndex = 0;
            this.dgvSetUp.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetUp_CellBeginEdit);
            this.dgvSetUp.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetUp_CellEndEdit);
            // 
            // dgvTxtId
            // 
            this.dgvTxtId.DataPropertyName = "NATION_ID";
            this.dgvTxtId.HeaderText = "NATION_ID";
            this.dgvTxtId.Name = "dgvTxtId";
            this.dgvTxtId.Visible = false;
            // 
            // dgvTxtNationality
            // 
            this.dgvTxtNationality.DataPropertyName = "NATIONALITY";
            this.dgvTxtNationality.HeaderText = "NATIONALITY";
            this.dgvTxtNationality.Name = "dgvTxtNationality";
            // 
            // dgvTxtNationCode
            // 
            this.dgvTxtNationCode.DataPropertyName = "NATION_CODE";
            this.dgvTxtNationCode.HeaderText = "NATION_Code";
            this.dgvTxtNationCode.Name = "dgvTxtNationCode";
            // 
            // dgvchkActive
            // 
            this.dgvchkActive.DataPropertyName = "ACTIVE";
            this.dgvchkActive.HeaderText = "Active";
            this.dgvchkActive.Name = "dgvchkActive";
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "UserID";
            this.dgvTxtUserID.HeaderText = "UserID";
            this.dgvTxtUserID.Name = "dgvTxtUserID";
            this.dgvTxtUserID.Visible = false;
            // 
            // dgvTxtUpdated
            // 
            this.dgvTxtUpdated.DataPropertyName = "Updated";
            this.dgvTxtUpdated.HeaderText = "Updated";
            this.dgvTxtUpdated.Name = "dgvTxtUpdated";
            this.dgvTxtUpdated.Visible = false;
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.gradientPanel1);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(800, 100);
            this.gPanelTop.TabIndex = 0;
            // 
            // gradientPanel1
            // 
            this.gradientPanel1.Angle = 90F;
            this.gradientPanel1.Color1 = System.Drawing.Color.White;
            this.gradientPanel1.Color2 = System.Drawing.Color.White;
            this.gradientPanel1.Controls.Add(this.btnSave);
            this.gradientPanel1.Controls.Add(this.btnDelete);
            this.gradientPanel1.Controls.Add(this.label1);
            this.gradientPanel1.Controls.Add(this.pictureBox1);
            this.gradientPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.gradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.gradientPanel1.Name = "gradientPanel1";
            this.gradientPanel1.Size = new System.Drawing.Size(800, 100);
            this.gradientPanel1.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(499, 39);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(42, 33);
            this.btnSave.TabIndex = 36;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDelete.BackgroundImage")));
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(394, 39);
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
            this.label1.Location = new System.Drawing.Point(86, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 33);
            this.label1.TabIndex = 33;
            this.label1.Text = "Nation";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Nationality;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(12, 31);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(45, 41);
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // Setting_Nation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Name = "Setting_Nation";
            this.Text = "Setting_Nation";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Nation_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Nation_Load);
            this.gPanelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).EndInit();
            this.gPanelTop.ResumeLayout(false);
            this.gradientPanel1.ResumeLayout(false);
            this.gradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.DataGridView dgvSetUp;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtNationality;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtNationCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvchkActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUpdated;
        private Controls.GradientPanel gradientPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
    }
}