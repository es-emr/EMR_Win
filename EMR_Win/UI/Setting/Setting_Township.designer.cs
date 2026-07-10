
namespace EMR_Win.UI.Setting
{
    partial class Setting_Township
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
            this.gPanel1 = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.dgvTxtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCboDivision = new System.Windows.Forms.DataGridViewComboBoxColumn();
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
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(1016, 17);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(56, 41);
            this.btnSave.TabIndex = 4;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.DeleteCrossRedRoundCorner;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(881, 17);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 41);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::EMR_Win.Properties.Resources.Township;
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
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(112, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Township";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvSetup);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 73);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1084, 482);
            this.panel2.TabIndex = 1;
            // 
            // dgvSetup
            // 
            this.dgvSetup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSetup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtID,
            this.dgvCode,
            this.dgvTxtName,
            this.dgvCboDivision,
            this.dgvTxtUserID,
            this.dgvTxtUpdated});
            this.dgvSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSetup.Location = new System.Drawing.Point(0, 0);
            this.dgvSetup.Name = "dgvSetup";
            this.dgvSetup.RowHeadersWidth = 51;
            this.dgvSetup.Size = new System.Drawing.Size(1084, 482);
            this.dgvSetup.TabIndex = 0;
            this.dgvSetup.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvSetup_CellBeginEdit);
            this.dgvSetup.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSetup_CellEndEdit);
            this.dgvSetup.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.dgvSetup_UserDeletingRow);
            // 
            // dgvTxtID
            // 
            this.dgvTxtID.DataPropertyName = "TownshipID";
            this.dgvTxtID.HeaderText = "ID";
            this.dgvTxtID.MinimumWidth = 6;
            this.dgvTxtID.Name = "dgvTxtID";
            this.dgvTxtID.Visible = false;
            // 
            // dgvCode
            // 
            this.dgvCode.DataPropertyName = "Code";
            this.dgvCode.HeaderText = "Code";
            this.dgvCode.MinimumWidth = 6;
            this.dgvCode.Name = "dgvCode";
            // 
            // dgvTxtName
            // 
            this.dgvTxtName.DataPropertyName = "Name";
            this.dgvTxtName.HeaderText = "Township Name";
            this.dgvTxtName.MinimumWidth = 6;
            this.dgvTxtName.Name = "dgvTxtName";
            // 
            // dgvCboDivision
            // 
            this.dgvCboDivision.DataPropertyName = "StateDivisionID";
            this.dgvCboDivision.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dgvCboDivision.HeaderText = "Division";
            this.dgvCboDivision.MinimumWidth = 6;
            this.dgvCboDivision.Name = "dgvCboDivision";
            this.dgvCboDivision.Resizable = System.Windows.Forms.DataGridViewTriState.True;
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
            // Setting_Township
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 555);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.gPanel1);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_Township";
            this.Text = "Township Setting";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Setting_Township_FormClosing);
            this.Load += new System.EventHandler(this.Setting_Township_Load);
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
            private System.Windows.Forms.DataGridView dgvSetup;
            private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtName;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgvCboDivision;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtUpdated;
    }
    }
