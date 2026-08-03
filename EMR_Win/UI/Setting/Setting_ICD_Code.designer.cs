
namespace EMR_Win.UI.Setting
{
    partial class Setting_ICD_Code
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
            this.gPanel1 = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.dgvTxtAutoID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtGCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtGDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtUpdated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).BeginInit();
            this.SuspendLayout();
            // 
            // gPanel1
            // 
            this.gPanel1.Controls.Add(this.btnSave);
            this.gPanel1.Controls.Add(this.btnDelete);
            this.gPanel1.Controls.Add(this.pictureBox1);
            this.gPanel1.Controls.Add(this.label1);
            this.gPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanel1.Location = new System.Drawing.Point(0, 0);
            this.gPanel1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gPanel1.Name = "gPanel1";
            this.gPanel1.Size = new System.Drawing.Size(1084, 73);
            this.gPanel1.TabIndex = 0;
            this.gPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.gPanel1_Paint);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(1004, 17);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(56, 41);
            this.btnSave.TabIndex = 6;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(880, 17);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 41);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Brand;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.Location = new System.Drawing.Point(29, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(77, 64);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(103, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "ICD Code";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvSetup);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 73);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1084, 483);
            this.panel2.TabIndex = 1;
            // 
            // dgvSetup
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvSetup.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSetup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtAutoID,
            this.dgvTxtCode,
            this.dgvTxtDesp,
            this.dgvTxtGCode,
            this.dgvTxtGDesp,
            this.dgvTxtUserID,
            this.dgvTxtUpdated});
            this.dgvSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetup.Location = new System.Drawing.Point(0, 0);
            this.dgvSetup.Name = "dgvSetup";
            this.dgvSetup.RowHeadersWidth = 51;
            this.dgvSetup.RowTemplate.Height = 24;
            this.dgvSetup.Size = new System.Drawing.Size(1084, 483);
            this.dgvSetup.TabIndex = 1;
            // 
            // dgvTxtAutoID
            // 
            this.dgvTxtAutoID.DataPropertyName = "AutoID";
            this.dgvTxtAutoID.HeaderText = "AutoID";
            this.dgvTxtAutoID.MinimumWidth = 6;
            this.dgvTxtAutoID.Name = "dgvTxtAutoID";
            this.dgvTxtAutoID.Visible = false;
            this.dgvTxtAutoID.Width = 125;
            // 
            // dgvTxtCode
            // 
            this.dgvTxtCode.DataPropertyName = "CodeNo";
            this.dgvTxtCode.HeaderText = "ICD Code";
            this.dgvTxtCode.MinimumWidth = 6;
            this.dgvTxtCode.Name = "dgvTxtCode";
            this.dgvTxtCode.Width = 150;
            // 
            // dgvTxtDesp
            // 
            this.dgvTxtDesp.DataPropertyName = "Description";
            this.dgvTxtDesp.HeaderText = "Description";
            this.dgvTxtDesp.MinimumWidth = 6;
            this.dgvTxtDesp.Name = "dgvTxtDesp";
            this.dgvTxtDesp.Width = 550;
            // 
            // dgvTxtGCode
            // 
            this.dgvTxtGCode.DataPropertyName = "GroupCode";
            this.dgvTxtGCode.HeaderText = "Group Code";
            this.dgvTxtGCode.MinimumWidth = 6;
            this.dgvTxtGCode.Name = "dgvTxtGCode";
            this.dgvTxtGCode.Visible = false;
            this.dgvTxtGCode.Width = 125;
            // 
            // dgvTxtGDesp
            // 
            this.dgvTxtGDesp.DataPropertyName = "GroupDescription";
            this.dgvTxtGDesp.HeaderText = "Group";
            this.dgvTxtGDesp.MinimumWidth = 6;
            this.dgvTxtGDesp.Name = "dgvTxtGDesp";
            this.dgvTxtGDesp.Width = 300;
            // 
            // dgvTxtUserID
            // 
            this.dgvTxtUserID.DataPropertyName = "UserID";
            this.dgvTxtUserID.HeaderText = "UserID";
            this.dgvTxtUserID.MinimumWidth = 6;
            this.dgvTxtUserID.Name = "dgvTxtUserID";
            this.dgvTxtUserID.Visible = false;
            this.dgvTxtUserID.Width = 125;
            // 
            // dgvTxtUpdated
            // 
            this.dgvTxtUpdated.DataPropertyName = "Updated";
            this.dgvTxtUpdated.HeaderText = "Updated";
            this.dgvTxtUpdated.MinimumWidth = 6;
            this.dgvTxtUpdated.Name = "dgvTxtUpdated";
            this.dgvTxtUpdated.Visible = false;
            this.dgvTxtUpdated.Width = 125;
            // 
            // Setting_ICD_Code
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 556);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.gPanel1);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_ICD_Code";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ICD Code Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_ICD_Code_FormClosing);
            this.Load += new System.EventHandler(this.Setting_ICD_Code_Load);
            this.gPanel1.ResumeLayout(false);
            this.gPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).EndInit();
            this.ResumeLayout(false);

            }

            #endregion
            private System.Windows.Forms.Panel gPanel1;
            private System.Windows.Forms.Label label1;
            private System.Windows.Forms.Panel panel2;
            private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView dgvSetup;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtAutoID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtDesp;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtGCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtGDesp;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUpdated;
    }
    }
