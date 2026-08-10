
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSaveGenerics = new System.Windows.Forms.Button();
            this.btnDelGenerics = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lblGenerics = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.dgvTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnSaveGenerics);
            this.panel1.Controls.Add(this.btnDelGenerics);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.lblGenerics);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1084, 88);
            this.panel1.TabIndex = 9;
            // 
            // btnSaveGenerics
            // 
            this.btnSaveGenerics.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSaveGenerics.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveGenerics.FlatAppearance.BorderSize = 0;
            this.btnSaveGenerics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGenerics.Location = new System.Drawing.Point(1006, 29);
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
            this.btnDelGenerics.Location = new System.Drawing.Point(883, 29);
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
            this.lblGenerics.Size = new System.Drawing.Size(97, 38);
            this.lblGenerics.TabIndex = 0;
            this.lblGenerics.Text = "Generics";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvSetup);
            this.panel2.Location = new System.Drawing.Point(0, 90);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1084, 463);
            this.panel2.TabIndex = 10;
            // 
            // dgvSetup
            // 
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
            this.dgvSetup.RowHeadersWidth = 51;
            this.dgvSetup.Size = new System.Drawing.Size(1084, 463);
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
            // Setting_Generics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 552);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Generics";
            this.Text = "Setting_Generics";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Generics_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Generics_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSaveGenerics;
        private System.Windows.Forms.Button btnDelGenerics;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lblGenerics;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvSetup;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUpdated;
    }
}