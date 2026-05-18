
namespace EMR_Win
{
    partial class frmReport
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
            this.btnExcel = new System.Windows.Forms.Button();
            this.txtPlayerName = new System.Windows.Forms.TextBox();
            this.cboRound = new System.Windows.Forms.ComboBox();
            this.cboTournament = new System.Windows.Forms.ComboBox();
            this.materialLabel3 = new System.Windows.Forms.Label();
            this.materialLabel2 = new System.Windows.Forms.Label();
            this.materialLabel1 = new System.Windows.Forms.Label();
            this.lbDateTo = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.Label();
            this.cboDate = new System.Windows.Forms.ComboBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.panelBody = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.ReportID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReportName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.materialLabel5 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.materialLabel4 = new System.Windows.Forms.Label();
            this.cboGolfClub = new System.Windows.Forms.ComboBox();
            this.lbDateFrom = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnExcel
            // 
            this.btnExcel.AutoSize = false;
            this.btnExcel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExcel.Location = new System.Drawing.Point(344, 483);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(90, 48);
            this.btnExcel.TabIndex = 24;
            this.btnExcel.Text = "&Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // txtPlayerName
            // 
            this.txtPlayerName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPlayerName.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtPlayerName.Location = new System.Drawing.Point(184, 379);
            this.txtPlayerName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPlayerName.MaxLength = 50;
            this.txtPlayerName.Multiline = false;
            this.txtPlayerName.Name = "txtPlayerName";
            this.txtPlayerName.Size = new System.Drawing.Size(250, 50);
            this.txtPlayerName.TabIndex = 22;
            this.txtPlayerName.Text = "";
            // 
            // cboRound
            // 
            this.cboRound.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboRound.DrawMode = System.Windows.Forms.DrawMode.Normal;
            this.cboRound.DropDownHeight = 174;
            this.cboRound.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRound.DropDownWidth = 121;
            this.cboRound.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboRound.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboRound.FormattingEnabled = true;
            this.cboRound.IntegralHeight = false;
            this.cboRound.ItemHeight = 43;
            this.cboRound.Location = new System.Drawing.Point(184, 299);
            this.cboRound.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboRound.MaxDropDownItems = 4;
            this.cboRound.Name = "cboRound";
            this.cboRound.Size = new System.Drawing.Size(250, 49);
            this.cboRound.TabIndex = 21;
            // 
            // cboTournament
            // 
            this.cboTournament.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboTournament.DrawMode = System.Windows.Forms.DrawMode.Normal;
            this.cboTournament.DropDownHeight = 174;
            this.cboTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTournament.DropDownWidth = 121;
            this.cboTournament.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboTournament.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboTournament.FormattingEnabled = true;
            this.cboTournament.IntegralHeight = false;
            this.cboTournament.ItemHeight = 43;
            this.cboTournament.Location = new System.Drawing.Point(184, 219);
            this.cboTournament.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboTournament.MaxDropDownItems = 4;
            this.cboTournament.Name = "cboTournament";
            this.cboTournament.Size = new System.Drawing.Size(250, 49);
            this.cboTournament.TabIndex = 20;
            this.cboTournament.SelectedValueChanged += new System.EventHandler(this.cboTournament_SelectedValueChanged);
            // 
            // materialLabel3
            // 
            this.materialLabel3.AutoSize = true;
            this.materialLabel3.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel3.Location = new System.Drawing.Point(80, 394);
            this.materialLabel3.Name = "materialLabel3";
            this.materialLabel3.Size = new System.Drawing.Size(91, 19);
            this.materialLabel3.TabIndex = 19;
            this.materialLabel3.Text = "Player Name";
            // 
            // materialLabel2
            // 
            this.materialLabel2.AutoSize = true;
            this.materialLabel2.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel2.Location = new System.Drawing.Point(79, 310);
            this.materialLabel2.Name = "materialLabel2";
            this.materialLabel2.Size = new System.Drawing.Size(47, 19);
            this.materialLabel2.TabIndex = 18;
            this.materialLabel2.Text = "Round";
            // 
            // materialLabel1
            // 
            this.materialLabel1.AutoSize = true;
            this.materialLabel1.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel1.Location = new System.Drawing.Point(79, 233);
            this.materialLabel1.Name = "materialLabel1";
            this.materialLabel1.Size = new System.Drawing.Size(88, 19);
            this.materialLabel1.TabIndex = 17;
            this.materialLabel1.Text = "Tournament";
            // 
            // lbDateTo
            // 
            this.lbDateTo.AutoSize = true;
            this.lbDateTo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lbDateTo.Location = new System.Drawing.Point(310, 23);
            this.lbDateTo.Name = "lbDateTo";
            this.lbDateTo.Size = new System.Drawing.Size(20, 19);
            this.lbDateTo.TabIndex = 16;
            this.lbDateTo.Text = "To";
            this.lbDateTo.Visible = false;
            this.lbDateTo.DoubleClick += new System.EventHandler(this.lbDate_DoubleClick);
            // 
            // lbDate
            // 
            this.lbDate.AutoSize = true;
            this.lbDate.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lbDate.Location = new System.Drawing.Point(79, 77);
            this.lbDate.Name = "lbDate";
            this.lbDate.Size = new System.Drawing.Size(34, 19);
            this.lbDate.TabIndex = 15;
            this.lbDate.Text = "Date";
            this.lbDate.Click += new System.EventHandler(this.lbDate_DoubleClick);
            // 
            // cboDate
            // 
            this.cboDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboDate.DrawMode = System.Windows.Forms.DrawMode.Normal;
            this.cboDate.DropDownHeight = 862;
            this.cboDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDate.DropDownWidth = 121;
            this.cboDate.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboDate.FormattingEnabled = true;
            this.cboDate.IntegralHeight = false;
            this.cboDate.ItemHeight = 43;
            this.cboDate.Location = new System.Drawing.Point(184, 61);
            this.cboDate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboDate.MaxDropDownItems = 20;
            this.cboDate.Name = "cboDate";
            this.cboDate.Size = new System.Drawing.Size(250, 49);
            this.cboDate.TabIndex = 14;
            this.cboDate.SelectedIndexChanged += new System.EventHandler(this.cboDate_SelectedIndexChanged);
            // 
            // dtpTo
            // 
            this.dtpTo.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(312, 60);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpTo.MinimumSize = new System.Drawing.Size(4, 49);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(119, 49);
            this.dtpTo.TabIndex = 4;
            this.dtpTo.Visible = false;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(184, 60);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpFrom.MinimumSize = new System.Drawing.Size(4, 49);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(119, 49);
            this.dtpFrom.TabIndex = 3;
            this.dtpFrom.Visible = false;
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.splitContainer1);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(3, 70);
            this.panelBody.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(8, 12, 8, 12);
            this.panelBody.Size = new System.Drawing.Size(1202, 570);
            this.panelBody.TabIndex = 1;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(8, 12);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel2);
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(10);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btnClear);
            this.splitContainer1.Panel2.Controls.Add(this.lbDateFrom);
            this.splitContainer1.Panel2.Controls.Add(this.lbDate);
            this.splitContainer1.Panel2.Controls.Add(this.materialLabel4);
            this.splitContainer1.Panel2.Controls.Add(this.cboTournament);
            this.splitContainer1.Panel2.Controls.Add(this.cboGolfClub);
            this.splitContainer1.Panel2.Controls.Add(this.materialLabel1);
            this.splitContainer1.Panel2.Controls.Add(this.cboDate);
            this.splitContainer1.Panel2.Controls.Add(this.materialLabel2);
            this.splitContainer1.Panel2.Controls.Add(this.dtpFrom);
            this.splitContainer1.Panel2.Controls.Add(this.cboRound);
            this.splitContainer1.Panel2.Controls.Add(this.dtpTo);
            this.splitContainer1.Panel2.Controls.Add(this.txtPlayerName);
            this.splitContainer1.Panel2.Controls.Add(this.btnExcel);
            this.splitContainer1.Panel2.Controls.Add(this.materialLabel3);
            this.splitContainer1.Panel2.Controls.Add(this.lbDateTo);
            this.splitContainer1.Size = new System.Drawing.Size(1186, 546);
            this.splitContainer1.SplitterDistance = 450;
            this.splitContainer1.TabIndex = 120;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dgvReport);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(10, 60);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(5);
            this.panel2.Size = new System.Drawing.Size(430, 476);
            this.panel2.TabIndex = 121;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ReportID,
            this.ReportName});
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(5, 5);
            this.dgvReport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.dgvReport.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.dgvReport.RowTemplate.Height = 49;
            this.dgvReport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvReport.Size = new System.Drawing.Size(420, 466);
            this.dgvReport.TabIndex = 0;
            this.dgvReport.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReport_CellClick);
            this.dgvReport.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReport_CellDoubleClick);
            this.dgvReport.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvReport_DataError);
            // 
            // ReportID
            // 
            this.ReportID.DataPropertyName = "ReportID";
            this.ReportID.HeaderText = "ReportID";
            this.ReportID.Name = "ReportID";
            this.ReportID.ReadOnly = true;
            this.ReportID.Visible = false;
            // 
            // ReportName
            // 
            this.ReportName.DataPropertyName = "ReportName";
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReportName.DefaultCellStyle = dataGridViewCellStyle1;
            this.ReportName.HeaderText = "Name";
            this.ReportName.Name = "ReportName";
            this.ReportName.ReadOnly = true;
            this.ReportName.Width = 350;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.materialLabel5);
            this.panel1.Controls.Add(this.txtID);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(430, 50);
            this.panel1.TabIndex = 120;
            // 
            // materialLabel5
            // 
            this.materialLabel5.AutoSize = true;
            this.materialLabel5.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel5.Location = new System.Drawing.Point(23, 17);
            this.materialLabel5.Name = "materialLabel5";
            this.materialLabel5.Size = new System.Drawing.Size(98, 19);
            this.materialLabel5.TabIndex = 119;
            this.materialLabel5.Text = "Select Report!";
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.SystemColors.Control;
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtID.Enabled = false;
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.ForeColor = System.Drawing.Color.Gray;
            this.txtID.Location = new System.Drawing.Point(380, 23);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(42, 13);
            this.txtID.TabIndex = 117;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Gray;
            this.label15.Location = new System.Drawing.Point(360, 23);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(14, 13);
            this.label15.TabIndex = 118;
            this.label15.Text = "#";
            // 
            // materialLabel4
            // 
            this.materialLabel4.AutoSize = true;
            this.materialLabel4.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialLabel4.Location = new System.Drawing.Point(79, 152);
            this.materialLabel4.Name = "materialLabel4";
            this.materialLabel4.Size = new System.Drawing.Size(67, 19);
            this.materialLabel4.TabIndex = 22;
            this.materialLabel4.Text = "Golf Club";
            // 
            // cboGolfClub
            // 
            this.cboGolfClub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cboGolfClub.DrawMode = System.Windows.Forms.DrawMode.Normal;
            this.cboGolfClub.DropDownHeight = 174;
            this.cboGolfClub.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGolfClub.DropDownWidth = 121;
            this.cboGolfClub.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.cboGolfClub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cboGolfClub.FormattingEnabled = true;
            this.cboGolfClub.IntegralHeight = false;
            this.cboGolfClub.ItemHeight = 43;
            this.cboGolfClub.Location = new System.Drawing.Point(184, 138);
            this.cboGolfClub.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboGolfClub.MaxDropDownItems = 4;
            this.cboGolfClub.Name = "cboGolfClub";
            this.cboGolfClub.Size = new System.Drawing.Size(250, 49);
            this.cboGolfClub.TabIndex = 23;
            this.cboGolfClub.SelectedValueChanged += new System.EventHandler(this.cboGolfClub_SelectedValueChanged);
            // 
            // lbDateFrom
            // 
            this.lbDateFrom.AutoSize = true;
            this.lbDateFrom.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lbDateFrom.Location = new System.Drawing.Point(181, 23);
            this.lbDateFrom.Name = "lbDateFrom";
            this.lbDateFrom.Size = new System.Drawing.Size(38, 19);
            this.lbDateFrom.TabIndex = 25;
            this.lbDateFrom.Text = "From";
            this.lbDateFrom.Visible = false;
            this.lbDateFrom.DoubleClick += new System.EventHandler(this.lbDate_DoubleClick);
            // 
            // btnClear
            // 
            this.btnClear.AutoSize = false;
            this.btnClear.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnClear.Location = new System.Drawing.Point(184, 483);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 48);
            this.btnClear.TabIndex = 26;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // frmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1208, 644);
            this.Controls.Add(this.panelBody);
            this.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmReport";
            this.Padding = new System.Windows.Forms.Padding(3, 70, 3, 4);
            this.Text = "Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmReport_Load);
            this.panelBody.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lbDateTo;
        private System.Windows.Forms.Label lbDate;
        private System.Windows.Forms.ComboBox cboDate;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.ComboBox cboRound;
        private System.Windows.Forms.ComboBox cboTournament;
        private System.Windows.Forms.Label materialLabel3;
        private System.Windows.Forms.Label materialLabel2;
        private System.Windows.Forms.Label materialLabel1;
        private System.Windows.Forms.Label materialLabel4;
        private System.Windows.Forms.ComboBox cboGolfClub;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReportID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReportName;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label materialLabel5;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbDateFrom;
        private System.Windows.Forms.Button btnClear;
    }
}