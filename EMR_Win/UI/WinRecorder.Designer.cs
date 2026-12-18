
namespace EMR_Win.UI
{
    partial class WinRecorder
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gPanelTop = new EMR_Win.Controls.GradientPanel();
            this.txtAdmissionID = new System.Windows.Forms.TextBox();
            this.txtCurFileName = new System.Windows.Forms.TextBox();
            this.txtCurFilePath = new System.Windows.Forms.TextBox();
            this.txtConsultNo = new System.Windows.Forms.TextBox();
            this.txtConsultID = new System.Windows.Forms.TextBox();
            this.txtRegNo = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStopPlay = new System.Windows.Forms.Button();
            this.btnRecordStop = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnRecord = new System.Windows.Forms.Button();
            this.gPanelFill = new EMR_Win.Controls.GradientPanel();
            this.dgvRecording = new System.Windows.Forms.DataGridView();
            this.colPatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.gPanelTop.SuspendLayout();
            this.gPanelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecording)).BeginInit();
            this.SuspendLayout();
            // 
            // gPanelTop
            // 
            this.gPanelTop.Angle = 90F;
            this.gPanelTop.Color1 = System.Drawing.Color.White;
            this.gPanelTop.Color2 = System.Drawing.Color.White;
            this.gPanelTop.Controls.Add(this.txtAdmissionID);
            this.gPanelTop.Controls.Add(this.txtCurFileName);
            this.gPanelTop.Controls.Add(this.txtCurFilePath);
            this.gPanelTop.Controls.Add(this.txtConsultNo);
            this.gPanelTop.Controls.Add(this.txtConsultID);
            this.gPanelTop.Controls.Add(this.txtRegNo);
            this.gPanelTop.Controls.Add(this.txtPatientID);
            this.gPanelTop.Controls.Add(this.btnClose);
            this.gPanelTop.Controls.Add(this.btnDelete);
            this.gPanelTop.Controls.Add(this.btnPause);
            this.gPanelTop.Controls.Add(this.btnStopPlay);
            this.gPanelTop.Controls.Add(this.btnRecordStop);
            this.gPanelTop.Controls.Add(this.btnPlay);
            this.gPanelTop.Controls.Add(this.btnRecord);
            this.gPanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.gPanelTop.Location = new System.Drawing.Point(0, 0);
            this.gPanelTop.Name = "gPanelTop";
            this.gPanelTop.Size = new System.Drawing.Size(800, 100);
            this.gPanelTop.TabIndex = 0;
            // 
            // txtAdmissionID
            // 
            this.txtAdmissionID.Location = new System.Drawing.Point(640, 23);
            this.txtAdmissionID.Name = "txtAdmissionID";
            this.txtAdmissionID.Size = new System.Drawing.Size(21, 33);
            this.txtAdmissionID.TabIndex = 26;
            this.txtAdmissionID.Visible = false;
            // 
            // txtCurFileName
            // 
            this.txtCurFileName.Location = new System.Drawing.Point(748, 22);
            this.txtCurFileName.Name = "txtCurFileName";
            this.txtCurFileName.Size = new System.Drawing.Size(21, 33);
            this.txtCurFileName.TabIndex = 25;
            this.txtCurFileName.Visible = false;
            // 
            // txtCurFilePath
            // 
            this.txtCurFilePath.Location = new System.Drawing.Point(721, 22);
            this.txtCurFilePath.Name = "txtCurFilePath";
            this.txtCurFilePath.Size = new System.Drawing.Size(21, 33);
            this.txtCurFilePath.TabIndex = 24;
            this.txtCurFilePath.Visible = false;
            // 
            // txtConsultNo
            // 
            this.txtConsultNo.Location = new System.Drawing.Point(694, 22);
            this.txtConsultNo.Name = "txtConsultNo";
            this.txtConsultNo.Size = new System.Drawing.Size(21, 33);
            this.txtConsultNo.TabIndex = 23;
            this.txtConsultNo.Visible = false;
            // 
            // txtConsultID
            // 
            this.txtConsultID.Location = new System.Drawing.Point(667, 23);
            this.txtConsultID.Name = "txtConsultID";
            this.txtConsultID.Size = new System.Drawing.Size(21, 33);
            this.txtConsultID.TabIndex = 22;
            this.txtConsultID.Visible = false;
            // 
            // txtRegNo
            // 
            this.txtRegNo.Location = new System.Drawing.Point(612, 22);
            this.txtRegNo.Name = "txtRegNo";
            this.txtRegNo.Size = new System.Drawing.Size(21, 33);
            this.txtRegNo.TabIndex = 21;
            this.txtRegNo.Visible = false;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(585, 22);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(21, 33);
            this.txtPatientID.TabIndex = 20;
            this.txtPatientID.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(512, 23);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(46, 45);
            this.btnClose.TabIndex = 19;
            this.toolTip1.SetToolTip(this.btnClose, "Close");
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = global::EMR_Win.Properties.Resources.delete_bin_red;
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(428, 23);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(46, 45);
            this.btnDelete.TabIndex = 18;
            this.toolTip1.SetToolTip(this.btnDelete, "Delete");
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnPause
            // 
            this.btnPause.BackgroundImage = global::EMR_Win.Properties.Resources.Pause;
            this.btnPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Location = new System.Drawing.Point(260, 23);
            this.btnPause.Margin = new System.Windows.Forms.Padding(4);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(46, 45);
            this.btnPause.TabIndex = 17;
            this.toolTip1.SetToolTip(this.btnPause, "Pause");
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // btnStopPlay
            // 
            this.btnStopPlay.BackgroundImage = global::EMR_Win.Properties.Resources.StopPlay;
            this.btnStopPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStopPlay.FlatAppearance.BorderSize = 0;
            this.btnStopPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopPlay.Location = new System.Drawing.Point(345, 23);
            this.btnStopPlay.Margin = new System.Windows.Forms.Padding(4);
            this.btnStopPlay.Name = "btnStopPlay";
            this.btnStopPlay.Size = new System.Drawing.Size(46, 45);
            this.btnStopPlay.TabIndex = 16;
            this.toolTip1.SetToolTip(this.btnStopPlay, "Stop");
            this.btnStopPlay.UseVisualStyleBackColor = true;
            this.btnStopPlay.Click += new System.EventHandler(this.btnStopPlay_Click);
            // 
            // btnRecordStop
            // 
            this.btnRecordStop.BackgroundImage = global::EMR_Win.Properties.Resources.RecordStop;
            this.btnRecordStop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRecordStop.FlatAppearance.BorderSize = 0;
            this.btnRecordStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordStop.Location = new System.Drawing.Point(106, 23);
            this.btnRecordStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnRecordStop.Name = "btnRecordStop";
            this.btnRecordStop.Size = new System.Drawing.Size(46, 45);
            this.btnRecordStop.TabIndex = 14;
            this.toolTip1.SetToolTip(this.btnRecordStop, "Stop Recording");
            this.btnRecordStop.UseVisualStyleBackColor = true;
            this.btnRecordStop.Click += new System.EventHandler(this.btnRecordStop_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.BackgroundImage = global::EMR_Win.Properties.Resources.Play;
            this.btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPlay.FlatAppearance.BorderSize = 0;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.Location = new System.Drawing.Point(179, 23);
            this.btnPlay.Margin = new System.Windows.Forms.Padding(4);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(46, 45);
            this.btnPlay.TabIndex = 15;
            this.toolTip1.SetToolTip(this.btnPlay, "Play");
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnRecord
            // 
            this.btnRecord.BackgroundImage = global::EMR_Win.Properties.Resources.Record;
            this.btnRecord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRecord.FlatAppearance.BorderSize = 0;
            this.btnRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecord.Location = new System.Drawing.Point(29, 23);
            this.btnRecord.Margin = new System.Windows.Forms.Padding(4);
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.Size = new System.Drawing.Size(46, 45);
            this.btnRecord.TabIndex = 13;
            this.toolTip1.SetToolTip(this.btnRecord, "Start Recording");
            this.btnRecord.UseVisualStyleBackColor = true;
            this.btnRecord.Click += new System.EventHandler(this.btnRecord_Click);
            // 
            // gPanelFill
            // 
            this.gPanelFill.Angle = 90F;
            this.gPanelFill.Color1 = System.Drawing.Color.White;
            this.gPanelFill.Color2 = System.Drawing.Color.White;
            this.gPanelFill.Controls.Add(this.dgvRecording);
            this.gPanelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gPanelFill.Location = new System.Drawing.Point(0, 100);
            this.gPanelFill.Name = "gPanelFill";
            this.gPanelFill.Padding = new System.Windows.Forms.Padding(10);
            this.gPanelFill.Size = new System.Drawing.Size(800, 350);
            this.gPanelFill.TabIndex = 1;
            // 
            // dgvRecording
            // 
            this.dgvRecording.AllowUserToAddRows = false;
            this.dgvRecording.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRecording.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecording.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecording.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPatientID,
            this.colConsultID,
            this.colFileName,
            this.colFilePath});
            this.dgvRecording.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecording.Location = new System.Drawing.Point(10, 10);
            this.dgvRecording.Name = "dgvRecording";
            this.dgvRecording.ReadOnly = true;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRecording.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecording.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvRecording.Size = new System.Drawing.Size(780, 330);
            this.dgvRecording.TabIndex = 0;
            this.dgvRecording.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRecording_CellClick);
            // 
            // colPatientID
            // 
            this.colPatientID.DataPropertyName = "PatientID";
            this.colPatientID.HeaderText = "PatientID";
            this.colPatientID.Name = "colPatientID";
            this.colPatientID.ReadOnly = true;
            this.colPatientID.Visible = false;
            // 
            // colConsultID
            // 
            this.colConsultID.DataPropertyName = "ConsultID";
            this.colConsultID.HeaderText = "ConsultID";
            this.colConsultID.Name = "colConsultID";
            this.colConsultID.ReadOnly = true;
            this.colConsultID.Visible = false;
            // 
            // colFileName
            // 
            this.colFileName.DataPropertyName = "FileName";
            this.colFileName.HeaderText = "File Name";
            this.colFileName.Name = "colFileName";
            this.colFileName.ReadOnly = true;
            this.colFileName.Width = 200;
            // 
            // colFilePath
            // 
            this.colFilePath.DataPropertyName = "FilePath";
            this.colFilePath.HeaderText = "File Path";
            this.colFilePath.Name = "colFilePath";
            this.colFilePath.ReadOnly = true;
            this.colFilePath.Width = 500;
            // 
            // WinRecorder
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gPanelFill);
            this.Controls.Add(this.gPanelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "WinRecorder";
            this.Text = "Win Recorder";
            this.Load += new System.EventHandler(this.WinRecorder_Load);
            this.gPanelTop.ResumeLayout(false);
            this.gPanelTop.PerformLayout();
            this.gPanelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecording)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.GradientPanel gPanelTop;
        private Controls.GradientPanel gPanelFill;
        private System.Windows.Forms.Button btnRecordStop;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStopPlay;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.DataGridView dgvRecording;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFileName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFilePath;
        private System.Windows.Forms.TextBox txtConsultNo;
        private System.Windows.Forms.TextBox txtConsultID;
        private System.Windows.Forms.TextBox txtRegNo;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.TextBox txtCurFilePath;
        private System.Windows.Forms.TextBox txtCurFileName;
        private System.Windows.Forms.TextBox txtAdmissionID;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}