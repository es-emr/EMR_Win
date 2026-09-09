
namespace EMR_Win.UI
{
    partial class frmICDCodeFilter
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.gBoxFilter = new System.Windows.Forms.GroupBox();
            this.rdoDesp = new System.Windows.Forms.RadioButton();
            this.rdoCode = new System.Windows.Forms.RadioButton();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.panelFill = new System.Windows.Forms.Panel();
            this.dgvCode = new System.Windows.Forms.DataGridView();
            this.dgvTxtAutoID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtGCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvTxtGDesp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCodeNo = new System.Windows.Forms.TextBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.linkMore = new System.Windows.Forms.LinkLabel();
            this.panelTop.SuspendLayout();
            this.gBoxFilter.SuspendLayout();
            this.panelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCode)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.linkMore);
            this.panelTop.Controls.Add(this.btnCancel);
            this.panelTop.Controls.Add(this.btnSearch);
            this.panelTop.Controls.Add(this.btnSelect);
            this.panelTop.Controls.Add(this.gBoxFilter);
            this.panelTop.Controls.Add(this.txtFilter);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1066, 74);
            this.panelTop.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(930, 19);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 43);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlueRoundCorner;
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(603, 19);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(44, 37);
            this.btnSearch.TabIndex = 2;
            this.toolTip1.SetToolTip(this.btnSearch, "Search");
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnSelect.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelect.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnSelect.Location = new System.Drawing.Point(808, 19);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(75, 43);
            this.btnSelect.TabIndex = 0;
            this.btnSelect.Text = "&Select";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // gBoxFilter
            // 
            this.gBoxFilter.Controls.Add(this.rdoDesp);
            this.gBoxFilter.Controls.Add(this.rdoCode);
            this.gBoxFilter.Location = new System.Drawing.Point(12, 0);
            this.gBoxFilter.Name = "gBoxFilter";
            this.gBoxFilter.Size = new System.Drawing.Size(276, 60);
            this.gBoxFilter.TabIndex = 3;
            this.gBoxFilter.TabStop = false;
            // 
            // rdoDesp
            // 
            this.rdoDesp.AutoSize = true;
            this.rdoDesp.Location = new System.Drawing.Point(130, 19);
            this.rdoDesp.Name = "rdoDesp";
            this.rdoDesp.Size = new System.Drawing.Size(114, 34);
            this.rdoDesp.TabIndex = 1;
            this.rdoDesp.Text = "Description";
            this.rdoDesp.UseVisualStyleBackColor = true;
            // 
            // rdoCode
            // 
            this.rdoCode.AutoSize = true;
            this.rdoCode.Checked = true;
            this.rdoCode.Location = new System.Drawing.Point(29, 20);
            this.rdoCode.Name = "rdoCode";
            this.rdoCode.Size = new System.Drawing.Size(70, 34);
            this.rdoCode.TabIndex = 0;
            this.rdoCode.TabStop = true;
            this.rdoCode.Text = "Code";
            this.rdoCode.UseVisualStyleBackColor = true;
            // 
            // txtFilter
            // 
            this.txtFilter.Location = new System.Drawing.Point(306, 19);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(273, 37);
            this.txtFilter.TabIndex = 1;
            // 
            // panelFill
            // 
            this.panelFill.Controls.Add(this.dgvCode);
            this.panelFill.Controls.Add(this.txtCodeNo);
            this.panelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFill.Location = new System.Drawing.Point(0, 74);
            this.panelFill.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.panelFill.Name = "panelFill";
            this.panelFill.Size = new System.Drawing.Size(1066, 659);
            this.panelFill.TabIndex = 1;
            // 
            // dgvCode
            // 
            this.dgvCode.AllowUserToAddRows = false;
            this.dgvCode.AllowUserToDeleteRows = false;
            this.dgvCode.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvCode.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCode.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCode.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvTxtAutoID,
            this.dgvTxtCode,
            this.dgvTxtDesp,
            this.dgvTxtGCode,
            this.dgvTxtGDesp});
            this.dgvCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCode.Location = new System.Drawing.Point(0, 0);
            this.dgvCode.Name = "dgvCode";
            this.dgvCode.ReadOnly = true;
            this.dgvCode.RowHeadersWidth = 51;
            this.dgvCode.RowTemplate.Height = 24;
            this.dgvCode.Size = new System.Drawing.Size(1066, 659);
            this.dgvCode.TabIndex = 0;
            this.dgvCode.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCode_CellClick);
            this.dgvCode.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCode_CellDoubleClick);
            // 
            // dgvTxtAutoID
            // 
            this.dgvTxtAutoID.DataPropertyName = "AutoID";
            this.dgvTxtAutoID.HeaderText = "AutoID";
            this.dgvTxtAutoID.MinimumWidth = 6;
            this.dgvTxtAutoID.Name = "dgvTxtAutoID";
            this.dgvTxtAutoID.ReadOnly = true;
            this.dgvTxtAutoID.Visible = false;
            this.dgvTxtAutoID.Width = 125;
            // 
            // dgvTxtCode
            // 
            this.dgvTxtCode.DataPropertyName = "CodeNo";
            this.dgvTxtCode.HeaderText = "ICD Code";
            this.dgvTxtCode.MinimumWidth = 6;
            this.dgvTxtCode.Name = "dgvTxtCode";
            this.dgvTxtCode.ReadOnly = true;
            this.dgvTxtCode.Width = 150;
            // 
            // dgvTxtDesp
            // 
            this.dgvTxtDesp.DataPropertyName = "Description";
            this.dgvTxtDesp.HeaderText = "Description";
            this.dgvTxtDesp.MinimumWidth = 6;
            this.dgvTxtDesp.Name = "dgvTxtDesp";
            this.dgvTxtDesp.ReadOnly = true;
            this.dgvTxtDesp.Width = 550;
            // 
            // dgvTxtGCode
            // 
            this.dgvTxtGCode.DataPropertyName = "GroupCode";
            this.dgvTxtGCode.HeaderText = "Group Code";
            this.dgvTxtGCode.MinimumWidth = 6;
            this.dgvTxtGCode.Name = "dgvTxtGCode";
            this.dgvTxtGCode.ReadOnly = true;
            this.dgvTxtGCode.Visible = false;
            this.dgvTxtGCode.Width = 125;
            // 
            // dgvTxtGDesp
            // 
            this.dgvTxtGDesp.DataPropertyName = "GroupDescription";
            this.dgvTxtGDesp.HeaderText = "Group";
            this.dgvTxtGDesp.MinimumWidth = 6;
            this.dgvTxtGDesp.Name = "dgvTxtGDesp";
            this.dgvTxtGDesp.ReadOnly = true;
            this.dgvTxtGDesp.Width = 300;
            // 
            // txtCodeNo
            // 
            this.txtCodeNo.Location = new System.Drawing.Point(509, 171);
            this.txtCodeNo.Name = "txtCodeNo";
            this.txtCodeNo.Size = new System.Drawing.Size(60, 37);
            this.txtCodeNo.TabIndex = 3;
            // 
            // panelBottom
            // 
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 733);
            this.panelBottom.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1066, 25);
            this.panelBottom.TabIndex = 2;
            // 
            // linkMore
            // 
            this.linkMore.AutoSize = true;
            this.linkMore.Location = new System.Drawing.Point(673, 26);
            this.linkMore.Name = "linkMore";
            this.linkMore.Size = new System.Drawing.Size(69, 30);
            this.linkMore.TabIndex = 4;
            this.linkMore.TabStop = true;
            this.linkMore.Text = ">> More";
            this.linkMore.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkMore_LinkClicked);
            // 
            // frmICDCodeFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1066, 758);
            this.Controls.Add(this.panelFill);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.Name = "frmICDCodeFilter";
            this.Text = "ICD Code Filter";
            this.Load += new System.EventHandler(this.frmICDCodeFilter_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.gBoxFilter.ResumeLayout(false);
            this.gBoxFilter.PerformLayout();
            this.panelFill.ResumeLayout(false);
            this.panelFill.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCode)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Panel panelFill;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.DataGridView dgvCode;
        private System.Windows.Forms.TextBox txtCodeNo;
        private System.Windows.Forms.GroupBox gBoxFilter;
        private System.Windows.Forms.RadioButton rdoDesp;
        private System.Windows.Forms.RadioButton rdoCode;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtAutoID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtDesp;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtGCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvTxtGDesp;
        private System.Windows.Forms.LinkLabel linkMore;
    }
}