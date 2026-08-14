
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting_Nation));
            this.panelBottom = new System.Windows.Forms.Panel();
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
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbRows = new System.Windows.Forms.Label();
            this.panelBottom.SuspendLayout();
            this.gPanelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).BeginInit();
            this.gPanelTop.SuspendLayout();
            this.gradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Controls.Add(this.lbRows);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 419);
            this.panelBottom.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(368, 31);
            this.panelBottom.TabIndex = 37;
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.dgvSetUp);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(0, 71);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Size = new System.Drawing.Size(368, 379);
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
            this.dgvTxtId,
            this.dgvTxtNationality,
            this.dgvTxtNationCode,
            this.dgvchkActive,
            this.dgvTxtUserID,
            this.dgvTxtUpdated});
            this.dgvSetUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetUp.Location = new System.Drawing.Point(0, 0);
            this.dgvSetUp.Name = "dgvSetUp";
            this.dgvSetUp.RowHeadersVisible = false;
            this.dgvSetUp.RowHeadersWidth = 51;
            this.dgvSetUp.Size = new System.Drawing.Size(368, 379);
            this.dgvSetUp.TabIndex = 0;
            this.dgvSetUp.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetUp_CellBeginEdit);
            this.dgvSetUp.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetUp_CellEndEdit);
            // 
            // dgvTxtId
            // 
            this.dgvTxtId.DataPropertyName = "NATION_ID";
            this.dgvTxtId.HeaderText = "NATION_ID";
            this.dgvTxtId.MinimumWidth = 6;
            this.dgvTxtId.Name = "dgvTxtId";
            this.dgvTxtId.Visible = false;
            // 
            // dgvTxtNationality
            // 
            this.dgvTxtNationality.DataPropertyName = "NATIONALITY";
            this.dgvTxtNationality.HeaderText = "Nation Name";
            this.dgvTxtNationality.MinimumWidth = 6;
            this.dgvTxtNationality.Name = "dgvTxtNationality";
            // 
            // dgvTxtNationCode
            // 
            this.dgvTxtNationCode.DataPropertyName = "NATION_CODE";
            this.dgvTxtNationCode.HeaderText = "Nation Code";
            this.dgvTxtNationCode.MinimumWidth = 6;
            this.dgvTxtNationCode.Name = "dgvTxtNationCode";
            // 
            // dgvchkActive
            // 
            this.dgvchkActive.DataPropertyName = "ACTIVE";
            this.dgvchkActive.HeaderText = "Active";
            this.dgvchkActive.MinimumWidth = 6;
            this.dgvchkActive.Name = "dgvchkActive";
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "UserID";
            this.dgvTxtUserID.HeaderText = "UserID";
            this.dgvTxtUserID.MinimumWidth = 6;
            this.dgvTxtUserID.Name = "dgvTxtUserID";
            this.dgvTxtUserID.Visible = false;
            // 
            // dgvTxtUpdated
            // 
            this.dgvTxtUpdated.DataPropertyName = "Updated";
            this.dgvTxtUpdated.HeaderText = "Updated";
            this.dgvTxtUpdated.MinimumWidth = 6;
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
            this.gPanelTop.Size = new System.Drawing.Size(368, 71);
            this.gPanelTop.TabIndex = 0;
            // 
            // gradientPanel1
            // 
            this.gradientPanel1.Angle = 90F;
            this.gradientPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gradientPanel1.Color1 = System.Drawing.Color.White;
            this.gradientPanel1.Color2 = System.Drawing.Color.White;
            this.gradientPanel1.Controls.Add(this.btnClose);
            this.gradientPanel1.Controls.Add(this.btnSave);
            this.gradientPanel1.Controls.Add(this.btnDelete);
            this.gradientPanel1.Controls.Add(this.label1);
            this.gradientPanel1.Controls.Add(this.pictureBox1);
            this.gradientPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.gradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.gradientPanel1.Name = "gradientPanel1";
            this.gradientPanel1.Size = new System.Drawing.Size(368, 68);
            this.gradientPanel1.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(297, 22);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(42, 33);
            this.btnClose.TabIndex = 37;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(172, 21);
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
            this.btnDelete.Location = new System.Drawing.Point(238, 22);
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
            this.label1.Location = new System.Drawing.Point(63, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 33);
            this.label1.TabIndex = 33;
            this.label1.Text = "Nation";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Nationality;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(12, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(45, 41);
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // lbRows
            // 
            this.lbRows.AutoSize = true;
            this.lbRows.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRows.Location = new System.Drawing.Point(8, 5);
            this.lbRows.Name = "lbRows";
            this.lbRows.Size = new System.Drawing.Size(62, 22);
            this.lbRows.TabIndex = 7;
            this.lbRows.Text = "- Row(s).";
            // 
            // Setting_Nation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 450);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Name = "Setting_Nation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nation Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Nation_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Nation_Load);
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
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
        private Controls.GradientPanel gradientPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtNationality;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtNationCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvchkActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUpdated;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbRows;
    }
}