
namespace EMR_Win.UI.Setting
{
    partial class Setting_City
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting_City));
            this.panelBottom = new System.Windows.Forms.Panel();
            this.gPannelFill = new EMR_Win.Controls.GradientPanel();
            this.dgvSetUp = new System.Windows.Forms.DataGridView();
            this.dgvTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCityName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvChkUpdated = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.gPannelTop = new EMR_Win.Controls.GradientPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gPannelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).BeginInit();
            this.gPannelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 516);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1084, 38);
            this.panelBottom.TabIndex = 36;
            // 
            // gPannelFill
            // 
            this.gPannelFill.Angle = 90F;
            this.gPannelFill.Color1 = System.Drawing.Color.White;
            this.gPannelFill.Color2 = System.Drawing.Color.White;
            this.gPannelFill.Controls.Add(this.dgvSetUp);
            this.gPannelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPannelFill.Location = new System.Drawing.Point(0, 81);
            this.gPannelFill.Margin = new System.Windows.Forms.Padding(4);
            this.gPannelFill.Name = "gPannelFill";
            this.gPannelFill.Size = new System.Drawing.Size(1084, 435);
            this.gPannelFill.TabIndex = 1;
            // 
            // dgvSetUp
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSetUp.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSetUp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSetUp.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetUp.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtID,
            this.dgvCityName,
            this.dgvTxtUserID,
            this.dgvChkUpdated});
            this.dgvSetUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetUp.Location = new System.Drawing.Point(0, 0);
            this.dgvSetUp.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSetUp.Name = "dgvSetUp";
            this.dgvSetUp.RowHeadersVisible = false;
            this.dgvSetUp.RowHeadersWidth = 51;
            this.dgvSetUp.Size = new System.Drawing.Size(1084, 435);
            this.dgvSetUp.TabIndex = 0;
            this.dgvSetUp.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetUp_CellBeginEdit);
            this.dgvSetUp.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetUp_CellEndEdit);
            // 
            // dgvTxtID
            // 
            this.dgvTxtID.DataPropertyName = "CityId";
            this.dgvTxtID.HeaderText = "ID";
            this.dgvTxtID.MinimumWidth = 6;
            this.dgvTxtID.Name = "dgvTxtID";
            this.dgvTxtID.Visible = false;
            // 
            // dgvCityName
            // 
            this.dgvCityName.DataPropertyName = "CityName";
            this.dgvCityName.HeaderText = "City Name";
            this.dgvCityName.MinimumWidth = 6;
            this.dgvCityName.Name = "dgvCityName";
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
            this.dgvChkUpdated.Visible = false;
            // 
            // gPannelTop
            // 
            this.gPannelTop.Angle = 90F;
            this.gPannelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gPannelTop.Color1 = System.Drawing.Color.White;
            this.gPannelTop.Color2 = System.Drawing.Color.White;
            this.gPannelTop.Controls.Add(this.btnClose);
            this.gPannelTop.Controls.Add(this.btnSave);
            this.gPannelTop.Controls.Add(this.btnDelete);
            this.gPannelTop.Controls.Add(this.label1);
            this.gPannelTop.Controls.Add(this.pictureBox1);
            this.gPannelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPannelTop.Location = new System.Drawing.Point(0, 0);
            this.gPannelTop.Margin = new System.Windows.Forms.Padding(4);
            this.gPannelTop.Name = "gPannelTop";
            this.gPannelTop.Size = new System.Drawing.Size(1084, 81);
            this.gPannelTop.TabIndex = 0;
            this.gPannelTop.Paint += new System.Windows.Forms.PaintEventHandler(this.gPannelTop_Paint);
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(987, 24);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(56, 41);
            this.btnClose.TabIndex = 35;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSave.BackgroundImage")));
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(788, 24);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(56, 41);
            this.btnSave.TabIndex = 34;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.SystemColors.Control;
            this.btnDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDelete.BackgroundImage")));
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(890, 24);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 41);
            this.btnDelete.TabIndex = 33;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(84, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 41);
            this.label1.TabIndex = 32;
            this.label1.Text = "City";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.City;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(16, 15);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(60, 50);
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // Setting_City
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 554);
            this.Controls.Add(this.gPannelFill);
            this.Controls.Add(this.gPannelTop);
            this.Controls.Add(this.panelBottom);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Setting_City";
            this.Text = "City Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.setting_City_FormClosing);
            this.Load += new System.EventHandler(this.setting_City_Load);
            this.gPannelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetUp)).EndInit();
            this.gPannelTop.ResumeLayout(false);
            this.gPannelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPannelTop;
        private Controls.GradientPanel gPannelFill;
        private System.Windows.Forms.DataGridView dgvSetUp;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCityName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dgvChkUpdated;
    }
}