
namespace EMR_Win.UI.Setting
{
    partial class Setting_Generics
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
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSaveGenerics = new System.Windows.Forms.Button();
            this.btnDelGenerics = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblGenerics = new System.Windows.Forms.Label();
            this.panelFill = new System.Windows.Forms.Panel();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.dgvTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lbRows = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.btnSaveGenerics);
            this.panelTop.Controls.Add(this.btnDelGenerics);
            this.panelTop.Controls.Add(this.pictureBox2);
            this.panelTop.Controls.Add(this.lblGenerics);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(522, 88);
            this.panelTop.TabIndex = 9;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(424, 27);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(56, 41);
            this.btnClose.TabIndex = 8;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSaveGenerics
            // 
            this.btnSaveGenerics.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSaveGenerics.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveGenerics.FlatAppearance.BorderSize = 0;
            this.btnSaveGenerics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGenerics.Location = new System.Drawing.Point(263, 27);
            this.btnSaveGenerics.Name = "btnSaveGenerics";
            this.btnSaveGenerics.Size = new System.Drawing.Size(56, 41);
            this.btnSaveGenerics.TabIndex = 4;
            this.btnSaveGenerics.UseVisualStyleBackColor = true;
            this.btnSaveGenerics.Click += new System.EventHandler(this.btnSaveGenerics_Click);
            // 
            // btnDelGenerics
            // 
            this.btnDelGenerics.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelGenerics.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelGenerics.FlatAppearance.BorderSize = 0;
            this.btnDelGenerics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelGenerics.Location = new System.Drawing.Point(345, 27);
            this.btnDelGenerics.Name = "btnDelGenerics";
            this.btnDelGenerics.Size = new System.Drawing.Size(56, 41);
            this.btnDelGenerics.TabIndex = 4;
            this.btnDelGenerics.UseVisualStyleBackColor = true;
            this.btnDelGenerics.Click += new System.EventHandler(this.btnDelGenerics_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Image = global::EMR_Win.Properties.Resources.Generic;
            this.pictureBox2.Location = new System.Drawing.Point(22, 13);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(55, 57);
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // lblGenerics
            // 
            this.lblGenerics.AutoSize = true;
            this.lblGenerics.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenerics.Location = new System.Drawing.Point(98, 26);
            this.lblGenerics.Name = "lblGenerics";
            this.lblGenerics.Size = new System.Drawing.Size(79, 31);
            this.lblGenerics.TabIndex = 0;
            this.lblGenerics.Text = "Generics";
            // 
            // panelFill
            // 
            this.panelFill.Controls.Add(this.dgvSetup);
            this.panelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFill.Location = new System.Drawing.Point(0, 88);
            this.panelFill.Name = "panelFill";
            this.panelFill.Size = new System.Drawing.Size(522, 426);
            this.panelFill.TabIndex = 10;
            // 
            // dgvSetup
            // 
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvSetup.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSetup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSetup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtID,
            this.dgvTxtName,
            this.dgvTxtUserID,
            this.dgvTxtUpdated});
            this.dgvSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetup.Location = new System.Drawing.Point(0, 0);
            this.dgvSetup.Name = "dgvSetup";
            this.dgvSetup.RowHeadersVisible = false;
            this.dgvSetup.RowHeadersWidth = 51;
            this.dgvSetup.Size = new System.Drawing.Size(522, 426);
            this.dgvSetup.TabIndex = 1;
            this.dgvSetup.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetup_CellBeginEdit);
            this.dgvSetup.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetup_CellContentClick);
            this.dgvSetup.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetup_CellEndEdit);
            this.dgvSetup.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.dgvSetup_UserDeletingRow);
            // 
            // dgvTxtID
            // 
            this.dgvTxtID.DataPropertyName = "Generic_id";
            this.dgvTxtID.HeaderText = "ID";
            this.dgvTxtID.MinimumWidth = 6;
            this.dgvTxtID.Name = "dgvTxtID";
            this.dgvTxtID.Visible = false;
            // 
            // dgvTxtName
            // 
            this.dgvTxtName.DataPropertyName = "Generic_name";
            this.dgvTxtName.HeaderText = "Generic Name";
            this.dgvTxtName.MinimumWidth = 6;
            this.dgvTxtName.Name = "dgvTxtName";
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "User_ID";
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
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelBottom.Controls.Add(this.lbRows);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 514);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(522, 38);
            this.panelBottom.TabIndex = 8;
            // 
            // lbRows
            // 
            this.lbRows.AutoSize = true;
            this.lbRows.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRows.Location = new System.Drawing.Point(18, 7);
            this.lbRows.Name = "lbRows";
            this.lbRows.Size = new System.Drawing.Size(62, 22);
            this.lbRows.TabIndex = 3;
            this.lbRows.Text = "- Row(s).";
            // 
            // Setting_Generics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 552);
            this.Controls.Add(this.panelFill);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Generics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generic Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Generics_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Generics_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnSaveGenerics;
        private System.Windows.Forms.Button btnDelGenerics;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblGenerics;
        private System.Windows.Forms.Panel panelFill;
        private System.Windows.Forms.DataGridView dgvSetup;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUpdated;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbRows;
    }
}