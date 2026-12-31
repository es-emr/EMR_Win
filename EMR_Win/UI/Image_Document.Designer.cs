using EMR_Win.Controls;

namespace EMR_Win.UI
{
    partial class Image_Document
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lblVistConsult = new System.Windows.Forms.Label();
            this.btnVisitSearch = new System.Windows.Forms.Button();
            this.trvDoc = new System.Windows.Forms.TreeView();
            this.dgvVisitConsult = new System.Windows.Forms.DataGridView();
            this.dgVisitTxtConsultID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtConsultType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtCDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtCTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitTxtConsultNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgVisitCboDoctor = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dgVisitCboPatientType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.lblDoc = new System.Windows.Forms.Label();
            this.btnTrashBin = new System.Windows.Forms.Button();
            this.cboDocType = new System.Windows.Forms.ComboBox();
            this.label54 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDocDT = new System.Windows.Forms.DateTimePicker();
            this.lblFileCount = new System.Windows.Forms.Label();
            this.lbFileCountDesp = new System.Windows.Forms.Label();
            this.btnSaveImage = new System.Windows.Forms.Button();
            this.label55 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblPage = new System.Windows.Forms.Label();
            this.lblPhotoTitle = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSaveToFile = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnAddScan = new System.Windows.Forms.Button();
            this.imageSliderPhoto = new EMR_Win.ImageSlider();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBrowse = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.gBoxByType = new System.Windows.Forms.GroupBox();
            this.rdoChoose = new System.Windows.Forms.RadioButton();
            this.rdoScan = new System.Windows.Forms.RadioButton();
            this.lblBrowse = new System.Windows.Forms.Label();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.picPatientImg = new System.Windows.Forms.PictureBox();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblYrs = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblM = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.lblUCode = new System.Windows.Forms.Label();
            this.lblMedium = new System.Windows.Forms.Label();
            this.lblPatientRegNo = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtCategoryID = new System.Windows.Forms.TextBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtConsultID = new System.Windows.Forms.TextBox();
            this.txtAdmissionID = new System.Windows.Forms.TextBox();
            this.txtUPregNo = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.txtRegNo = new System.Windows.Forms.TextBox();
            this.txtDocNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitConsult)).BeginInit();
            this.gBoxByType.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 126);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lblVistConsult);
            this.splitContainer1.Panel1.Controls.Add(this.btnVisitSearch);
            this.splitContainer1.Panel1.Controls.Add(this.trvDoc);
            this.splitContainer1.Panel1.Controls.Add(this.dgvVisitConsult);
            this.splitContainer1.Panel1.Controls.Add(this.lblDoc);
            this.splitContainer1.Panel1.Controls.Add(this.btnTrashBin);
            this.splitContainer1.Panel1.Controls.Add(this.label54);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dtpDocDT);
            this.splitContainer1.Panel2.Controls.Add(this.lblFileCount);
            this.splitContainer1.Panel2.Controls.Add(this.lbFileCountDesp);
            this.splitContainer1.Panel2.Controls.Add(this.btnSaveImage);
            this.splitContainer1.Panel2.Controls.Add(this.label55);
            this.splitContainer1.Panel2.Controls.Add(this.cboDocType);
            this.splitContainer1.Panel2.Controls.Add(this.txtDescription);
            this.splitContainer1.Panel2.Controls.Add(this.lblPage);
            this.splitContainer1.Panel2.Controls.Add(this.lblPhotoTitle);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.btnSaveToFile);
            this.splitContainer1.Panel2.Controls.Add(this.btnPrint);
            this.splitContainer1.Panel2.Controls.Add(this.btnAddScan);
            this.splitContainer1.Panel2.Controls.Add(this.imageSliderPhoto);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.txtBrowse);
            this.splitContainer1.Panel2.Controls.Add(this.btnBrowse);
            this.splitContainer1.Panel2.Controls.Add(this.gBoxByType);
            this.splitContainer1.Panel2.Controls.Add(this.lblBrowse);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.label1);
            this.splitContainer1.Size = new System.Drawing.Size(1292, 623);
            this.splitContainer1.SplitterDistance = 472;
            this.splitContainer1.TabIndex = 46;
            // 
            // lblVistConsult
            // 
            this.lblVistConsult.BackColor = System.Drawing.Color.Transparent;
            this.lblVistConsult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblVistConsult.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVistConsult.ForeColor = System.Drawing.Color.Green;
            this.lblVistConsult.Location = new System.Drawing.Point(32, 22);
            this.lblVistConsult.Name = "lblVistConsult";
            this.lblVistConsult.Size = new System.Drawing.Size(142, 33);
            this.lblVistConsult.TabIndex = 51;
            this.lblVistConsult.Text = "Visits / Consults";
            // 
            // btnVisitSearch
            // 
            this.btnVisitSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlueRoundCorner;
            this.btnVisitSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnVisitSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVisitSearch.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisitSearch.Location = new System.Drawing.Point(190, 22);
            this.btnVisitSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnVisitSearch.Name = "btnVisitSearch";
            this.btnVisitSearch.Size = new System.Drawing.Size(34, 35);
            this.btnVisitSearch.TabIndex = 52;
            this.btnVisitSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnVisitSearch.UseVisualStyleBackColor = true;
            // 
            // trvDoc
            // 
            this.trvDoc.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trvDoc.Location = new System.Drawing.Point(38, 312);
            this.trvDoc.Name = "trvDoc";
            this.trvDoc.Size = new System.Drawing.Size(421, 320);
            this.trvDoc.TabIndex = 56;
            this.trvDoc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trvDoc_AfterSelect);
            // 
            // dgvVisitConsult
            // 
            this.dgvVisitConsult.AllowUserToAddRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvVisitConsult.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvVisitConsult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVisitConsult.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgVisitTxtConsultID,
            this.dgVisitTxtConsultType,
            this.dgVisitTxtCDate,
            this.dgVisitTxtCTime,
            this.dgVisitTxtConsultNo,
            this.dgVisitCboDoctor,
            this.dgVisitCboPatientType});
            this.dgvVisitConsult.Location = new System.Drawing.Point(35, 64);
            this.dgvVisitConsult.Name = "dgvVisitConsult";
            this.dgvVisitConsult.RowHeadersWidth = 51;
            this.dgvVisitConsult.RowTemplate.Height = 24;
            this.dgvVisitConsult.Size = new System.Drawing.Size(424, 178);
            this.dgvVisitConsult.TabIndex = 53;
            // 
            // dgVisitTxtConsultID
            // 
            this.dgVisitTxtConsultID.DataPropertyName = "ConsultID";
            this.dgVisitTxtConsultID.HeaderText = "ConsultID";
            this.dgVisitTxtConsultID.MinimumWidth = 6;
            this.dgVisitTxtConsultID.Name = "dgVisitTxtConsultID";
            this.dgVisitTxtConsultID.Visible = false;
            this.dgVisitTxtConsultID.Width = 125;
            // 
            // dgVisitTxtConsultType
            // 
            this.dgVisitTxtConsultType.DataPropertyName = "ConsultType";
            this.dgVisitTxtConsultType.HeaderText = "ConsultType";
            this.dgVisitTxtConsultType.MinimumWidth = 6;
            this.dgVisitTxtConsultType.Name = "dgVisitTxtConsultType";
            this.dgVisitTxtConsultType.Visible = false;
            this.dgVisitTxtConsultType.Width = 125;
            // 
            // dgVisitTxtCDate
            // 
            this.dgVisitTxtCDate.DataPropertyName = "CDate";
            this.dgVisitTxtCDate.HeaderText = "CDate";
            this.dgVisitTxtCDate.MinimumWidth = 6;
            this.dgVisitTxtCDate.Name = "dgVisitTxtCDate";
            this.dgVisitTxtCDate.Visible = false;
            this.dgVisitTxtCDate.Width = 125;
            // 
            // dgVisitTxtCTime
            // 
            this.dgVisitTxtCTime.DataPropertyName = "CTime";
            this.dgVisitTxtCTime.HeaderText = "Date / Time";
            this.dgVisitTxtCTime.MinimumWidth = 6;
            this.dgVisitTxtCTime.Name = "dgVisitTxtCTime";
            this.dgVisitTxtCTime.Width = 125;
            // 
            // dgVisitTxtConsultNo
            // 
            this.dgVisitTxtConsultNo.DataPropertyName = "ConsultNo";
            this.dgVisitTxtConsultNo.HeaderText = "ConsultNo";
            this.dgVisitTxtConsultNo.MinimumWidth = 6;
            this.dgVisitTxtConsultNo.Name = "dgVisitTxtConsultNo";
            this.dgVisitTxtConsultNo.Visible = false;
            this.dgVisitTxtConsultNo.Width = 125;
            // 
            // dgVisitCboDoctor
            // 
            this.dgVisitCboDoctor.DataPropertyName = "DoctorID";
            this.dgVisitCboDoctor.HeaderText = "Doctor";
            this.dgVisitCboDoctor.MinimumWidth = 6;
            this.dgVisitCboDoctor.Name = "dgVisitCboDoctor";
            this.dgVisitCboDoctor.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitCboDoctor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgVisitCboDoctor.Width = 150;
            // 
            // dgVisitCboPatientType
            // 
            this.dgVisitCboPatientType.DataPropertyName = "PatientType";
            this.dgVisitCboPatientType.HeaderText = "Patient Type";
            this.dgVisitCboPatientType.MinimumWidth = 6;
            this.dgVisitCboPatientType.Name = "dgVisitCboPatientType";
            this.dgVisitCboPatientType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitCboPatientType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dgVisitCboPatientType.Width = 125;
            // 
            // lblDoc
            // 
            this.lblDoc.BackColor = System.Drawing.Color.Transparent;
            this.lblDoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoc.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoc.ForeColor = System.Drawing.Color.Green;
            this.lblDoc.Location = new System.Drawing.Point(33, 261);
            this.lblDoc.Name = "lblDoc";
            this.lblDoc.Size = new System.Drawing.Size(142, 33);
            this.lblDoc.TabIndex = 54;
            this.lblDoc.Text = "Documents :";
            // 
            // btnTrashBin
            // 
            this.btnTrashBin.BackgroundImage = global::EMR_Win.Properties.Resources.TrashBinRed;
            this.btnTrashBin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTrashBin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrashBin.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrashBin.Location = new System.Drawing.Point(392, 259);
            this.btnTrashBin.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTrashBin.Name = "btnTrashBin";
            this.btnTrashBin.Size = new System.Drawing.Size(34, 35);
            this.btnTrashBin.TabIndex = 55;
            this.btnTrashBin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTrashBin.UseVisualStyleBackColor = true;
            // 
            // cboDocType
            // 
            this.cboDocType.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDocType.FormattingEnabled = true;
            this.cboDocType.Location = new System.Drawing.Point(551, 123);
            this.cboDocType.Name = "cboDocType";
            this.cboDocType.Size = new System.Drawing.Size(220, 32);
            this.cboDocType.TabIndex = 128;
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.BackColor = System.Drawing.Color.Transparent;
            this.label54.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label54.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label54.Location = new System.Drawing.Point(186, 113);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(107, 24);
            this.label54.TabIndex = 129;
            this.label54.Text = "Document Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(546, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 26);
            this.label1.TabIndex = 136;
            this.label1.Text = "Document Date";
            // 
            // dtpDocDT
            // 
            this.dtpDocDT.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDocDT.Location = new System.Drawing.Point(551, 64);
            this.dtpDocDT.Name = "dtpDocDT";
            this.dtpDocDT.Size = new System.Drawing.Size(221, 33);
            this.dtpDocDT.TabIndex = 67;
            // 
            // lblFileCount
            // 
            this.lblFileCount.AutoSize = true;
            this.lblFileCount.BackColor = System.Drawing.Color.Transparent;
            this.lblFileCount.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFileCount.Location = new System.Drawing.Point(57, 218);
            this.lblFileCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFileCount.Name = "lblFileCount";
            this.lblFileCount.Size = new System.Drawing.Size(17, 24);
            this.lblFileCount.TabIndex = 135;
            this.lblFileCount.Text = "0";
            // 
            // lbFileCountDesp
            // 
            this.lbFileCountDesp.AutoSize = true;
            this.lbFileCountDesp.BackColor = System.Drawing.Color.Transparent;
            this.lbFileCountDesp.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFileCountDesp.Location = new System.Drawing.Point(72, 218);
            this.lbFileCountDesp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbFileCountDesp.Name = "lbFileCountDesp";
            this.lbFileCountDesp.Size = new System.Drawing.Size(50, 24);
            this.lbFileCountDesp.TabIndex = 134;
            this.lbFileCountDesp.Text = "File(s).";
            // 
            // btnSaveImage
            // 
            this.btnSaveImage.BackgroundImage = global::EMR_Win.Properties.Resources.Save_as;
            this.btnSaveImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSaveImage.Location = new System.Drawing.Point(551, 256);
            this.btnSaveImage.Name = "btnSaveImage";
            this.btnSaveImage.Size = new System.Drawing.Size(52, 36);
            this.btnSaveImage.TabIndex = 133;
            this.btnSaveImage.UseVisualStyleBackColor = true;
            this.btnSaveImage.Visible = false;
            this.btnSaveImage.Click += new System.EventHandler(this.btnSaveImage_Click);
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.BackColor = System.Drawing.Color.Transparent;
            this.label55.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label55.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label55.Location = new System.Drawing.Point(548, 158);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(78, 24);
            this.label55.TabIndex = 130;
            this.label55.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.Location = new System.Drawing.Point(551, 176);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(220, 33);
            this.txtDescription.TabIndex = 131;
            // 
            // lblPage
            // 
            this.lblPage.AutoSize = true;
            this.lblPage.BackColor = System.Drawing.Color.Transparent;
            this.lblPage.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPage.Location = new System.Drawing.Point(57, 179);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(44, 26);
            this.lblPage.TabIndex = 132;
            this.lblPage.Text = "Page";
            this.lblPage.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblPhotoTitle
            // 
            this.lblPhotoTitle.AutoSize = true;
            this.lblPhotoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPhotoTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPhotoTitle.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.lblPhotoTitle.Location = new System.Drawing.Point(258, 15);
            this.lblPhotoTitle.Name = "lblPhotoTitle";
            this.lblPhotoTitle.Size = new System.Drawing.Size(112, 36);
            this.lblPhotoTitle.TabIndex = 127;
            this.lblPhotoTitle.Text = "Default Image";
            this.lblPhotoTitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblPhotoTitle.UseCompatibleTextRendering = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label5.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Green;
            this.label5.Location = new System.Drawing.Point(55, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 31);
            this.label5.TabIndex = 126;
            this.label5.Text = "Document Scan";
            // 
            // btnSaveToFile
            // 
            this.btnSaveToFile.BackgroundImage = global::EMR_Win.Properties.Resources.SaveGray;
            this.btnSaveToFile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveToFile.Location = new System.Drawing.Point(61, 401);
            this.btnSaveToFile.Name = "btnSaveToFile";
            this.btnSaveToFile.Size = new System.Drawing.Size(57, 48);
            this.btnSaveToFile.TabIndex = 125;
            this.btnSaveToFile.UseVisualStyleBackColor = true;
            this.btnSaveToFile.Click += new System.EventHandler(this.btnSaveToFile_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = global::EMR_Win.Properties.Resources.PrintWhite;
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrint.Location = new System.Drawing.Point(61, 330);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(57, 48);
            this.btnPrint.TabIndex = 124;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnAddScan
            // 
            this.btnAddScan.BackgroundImage = global::EMR_Win.Properties.Resources.Scanner;
            this.btnAddScan.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddScan.Location = new System.Drawing.Point(61, 261);
            this.btnAddScan.Name = "btnAddScan";
            this.btnAddScan.Size = new System.Drawing.Size(57, 48);
            this.btnAddScan.TabIndex = 123;
            this.btnAddScan.UseVisualStyleBackColor = true;
            this.btnAddScan.Click += new System.EventHandler(this.btnAddScan_Click);
            // 
            // imageSliderPhoto
            // 
            this.imageSliderPhoto.Animation = true;
            this.imageSliderPhoto.CaptionAnimationSpeed = 1;
            this.imageSliderPhoto.CaptionBackgrounColor = System.Drawing.Color.Black;
            this.imageSliderPhoto.CaptionHeight = 50;
            this.imageSliderPhoto.CaptionOpacity = 100;
            this.imageSliderPhoto.CaptionTextLeft = 20;
            this.imageSliderPhoto.CurrentCaption = null;
            this.imageSliderPhoto.CurrentImage = null;
            this.imageSliderPhoto.Location = new System.Drawing.Point(171, 179);
            this.imageSliderPhoto.Name = "imageSliderPhoto";
            this.imageSliderPhoto.PhotoIndex = 0;
            this.imageSliderPhoto.Size = new System.Drawing.Size(347, 453);
            this.imageSliderPhoto.TabIndex = 122;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(57, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 26);
            this.label3.TabIndex = 121;
            this.label3.Text = "Image Source";
            // 
            // txtBrowse
            // 
            this.txtBrowse.Location = new System.Drawing.Point(171, 127);
            this.txtBrowse.Name = "txtBrowse";
            this.txtBrowse.Size = new System.Drawing.Size(284, 25);
            this.txtBrowse.TabIndex = 119;
            this.txtBrowse.Visible = false;
            // 
            // btnBrowse
            // 
            this.btnBrowse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBrowse.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(461, 121);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(57, 33);
            this.btnBrowse.TabIndex = 118;
            this.btnBrowse.Text = ". . .";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Visible = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // gBoxByType
            // 
            this.gBoxByType.Controls.Add(this.rdoChoose);
            this.gBoxByType.Controls.Add(this.rdoScan);
            this.gBoxByType.Location = new System.Drawing.Point(171, 54);
            this.gBoxByType.Name = "gBoxByType";
            this.gBoxByType.Size = new System.Drawing.Size(347, 57);
            this.gBoxByType.TabIndex = 117;
            this.gBoxByType.TabStop = false;
            // 
            // rdoChoose
            // 
            this.rdoChoose.AutoSize = true;
            this.rdoChoose.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoChoose.Location = new System.Drawing.Point(170, 21);
            this.rdoChoose.Name = "rdoChoose";
            this.rdoChoose.Size = new System.Drawing.Size(119, 30);
            this.rdoChoose.TabIndex = 1;
            this.rdoChoose.Text = "Choose Image";
            this.rdoChoose.UseVisualStyleBackColor = true;
            this.rdoChoose.CheckedChanged += new System.EventHandler(this.rdoChoose_CheckedChanged);
            // 
            // rdoScan
            // 
            this.rdoScan.AutoSize = true;
            this.rdoScan.Checked = true;
            this.rdoScan.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoScan.Location = new System.Drawing.Point(87, 20);
            this.rdoScan.Name = "rdoScan";
            this.rdoScan.Size = new System.Drawing.Size(61, 30);
            this.rdoScan.TabIndex = 0;
            this.rdoScan.TabStop = true;
            this.rdoScan.Text = "Scan";
            this.rdoScan.UseVisualStyleBackColor = true;
            this.rdoScan.CheckedChanged += new System.EventHandler(this.rdoScan_CheckedChanged);
            // 
            // lblBrowse
            // 
            this.lblBrowse.AutoSize = true;
            this.lblBrowse.BackColor = System.Drawing.Color.Transparent;
            this.lblBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblBrowse.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrowse.Location = new System.Drawing.Point(57, 127);
            this.lblBrowse.Name = "lblBrowse";
            this.lblBrowse.Size = new System.Drawing.Size(108, 26);
            this.lblBrowse.TabIndex = 120;
            this.lblBrowse.Text = "Selected Image";
            this.lblBrowse.Visible = false;
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.BackColor = System.Drawing.Color.Transparent;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.picPatientImg);
            this.panelTop.Controls.Add(this.lblDoctorName);
            this.panelTop.Controls.Add(this.lblDoctor);
            this.panelTop.Controls.Add(this.lblAddress);
            this.panelTop.Controls.Add(this.lblYrs);
            this.panelTop.Controls.Add(this.lblAge);
            this.panelTop.Controls.Add(this.lblM);
            this.panelTop.Controls.Add(this.lblGender);
            this.panelTop.Controls.Add(this.lblEnd);
            this.panelTop.Controls.Add(this.lblUCode);
            this.panelTop.Controls.Add(this.lblMedium);
            this.panelTop.Controls.Add(this.lblPatientRegNo);
            this.panelTop.Controls.Add(this.lblStart);
            this.panelTop.Controls.Add(this.lblPatientName);
            this.panelTop.Controls.Add(this.txtCategoryID);
            this.panelTop.Controls.Add(this.txtDocID);
            this.panelTop.Controls.Add(this.txtConsultID);
            this.panelTop.Controls.Add(this.txtAdmissionID);
            this.panelTop.Controls.Add(this.txtUPregNo);
            this.panelTop.Controls.Add(this.txtPatientID);
            this.panelTop.Controls.Add(this.txtRegNo);
            this.panelTop.Controls.Add(this.txtDocNo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1292, 126);
            this.panelTop.TabIndex = 43;
            // 
            // btnClose
            // 
            this.btnClose.BackgroundImage = global::EMR_Win.Properties.Resources.FolderClosed;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.Location = new System.Drawing.Point(1081, 22);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(57, 48);
            this.btnClose.TabIndex = 64;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // picPatientImg
            // 
            this.picPatientImg.BackgroundImage = global::EMR_Win.Properties.Resources.Patient_Female;
            this.picPatientImg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picPatientImg.Location = new System.Drawing.Point(35, 7);
            this.picPatientImg.Name = "picPatientImg";
            this.picPatientImg.Size = new System.Drawing.Size(118, 115);
            this.picPatientImg.TabIndex = 62;
            this.picPatientImg.TabStop = false;
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctorName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoctorName.Font = new System.Drawing.Font("Pyidaungsu", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoctorName.Location = new System.Drawing.Point(881, 29);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(86, 24);
            this.lblDoctorName.TabIndex = 56;
            this.lblDoctorName.Text = "DoctorName";
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.BackColor = System.Drawing.Color.Transparent;
            this.lblDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDoctor.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.lblDoctor.Location = new System.Drawing.Point(778, 25);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(74, 31);
            this.lblDoctor.TabIndex = 55;
            this.lblDoctor.Text = "Doctor :";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAddress.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddress.Location = new System.Drawing.Point(160, 89);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(60, 26);
            this.lblAddress.TabIndex = 54;
            this.lblAddress.Text = "Address";
            // 
            // lblYrs
            // 
            this.lblYrs.AutoSize = true;
            this.lblYrs.BackColor = System.Drawing.Color.Transparent;
            this.lblYrs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblYrs.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblYrs.Location = new System.Drawing.Point(308, 53);
            this.lblYrs.Name = "lblYrs";
            this.lblYrs.Size = new System.Drawing.Size(30, 26);
            this.lblYrs.TabIndex = 53;
            this.lblYrs.Text = "Yrs";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.BackColor = System.Drawing.Color.Transparent;
            this.lblAge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblAge.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblAge.Location = new System.Drawing.Point(258, 53);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(35, 26);
            this.lblAge.TabIndex = 52;
            this.lblAge.Text = "Age";
            // 
            // lblM
            // 
            this.lblM.AutoSize = true;
            this.lblM.BackColor = System.Drawing.Color.Transparent;
            this.lblM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblM.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblM.Location = new System.Drawing.Point(230, 53);
            this.lblM.Name = "lblM";
            this.lblM.Size = new System.Drawing.Size(17, 26);
            this.lblM.TabIndex = 51;
            this.lblM.Text = "/";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblGender.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblGender.Location = new System.Drawing.Point(159, 53);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(56, 26);
            this.lblGender.TabIndex = 50;
            this.lblGender.Text = "Gender";
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.BackColor = System.Drawing.Color.Transparent;
            this.lblEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblEnd.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblEnd.Location = new System.Drawing.Point(623, 20);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(17, 26);
            this.lblEnd.TabIndex = 49;
            this.lblEnd.Text = ")";
            // 
            // lblUCode
            // 
            this.lblUCode.AutoSize = true;
            this.lblUCode.BackColor = System.Drawing.Color.Transparent;
            this.lblUCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUCode.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblUCode.Location = new System.Drawing.Point(557, 20);
            this.lblUCode.Name = "lblUCode";
            this.lblUCode.Size = new System.Drawing.Size(54, 26);
            this.lblUCode.TabIndex = 48;
            this.lblUCode.Text = "UCode";
            // 
            // lblMedium
            // 
            this.lblMedium.AutoSize = true;
            this.lblMedium.BackColor = System.Drawing.Color.Transparent;
            this.lblMedium.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMedium.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblMedium.Location = new System.Drawing.Point(539, 19);
            this.lblMedium.Name = "lblMedium";
            this.lblMedium.Size = new System.Drawing.Size(17, 26);
            this.lblMedium.TabIndex = 47;
            this.lblMedium.Text = "/";
            // 
            // lblPatientRegNo
            // 
            this.lblPatientRegNo.AutoSize = true;
            this.lblPatientRegNo.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientRegNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPatientRegNo.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblPatientRegNo.Location = new System.Drawing.Point(481, 19);
            this.lblPatientRegNo.Name = "lblPatientRegNo";
            this.lblPatientRegNo.Size = new System.Drawing.Size(54, 26);
            this.lblPatientRegNo.TabIndex = 46;
            this.lblPatientRegNo.Text = "RegNo";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.BackColor = System.Drawing.Color.Transparent;
            this.lblStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblStart.Font = new System.Drawing.Font("Pyidaungsu", 11F);
            this.lblStart.Location = new System.Drawing.Point(469, 19);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(17, 26);
            this.lblStart.TabIndex = 45;
            this.lblStart.Text = "(";
            // 
            // lblPatientName
            // 
            this.lblPatientName.AutoSize = true;
            this.lblPatientName.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPatientName.Font = new System.Drawing.Font("Pyidaungsu", 13F, System.Drawing.FontStyle.Bold);
            this.lblPatientName.Location = new System.Drawing.Point(159, 15);
            this.lblPatientName.Name = "lblPatientName";
            this.lblPatientName.Size = new System.Drawing.Size(59, 31);
            this.lblPatientName.TabIndex = 44;
            this.lblPatientName.Text = "Name";
            // 
            // txtCategoryID
            // 
            this.txtCategoryID.Location = new System.Drawing.Point(71, 72);
            this.txtCategoryID.Name = "txtCategoryID";
            this.txtCategoryID.Size = new System.Drawing.Size(23, 25);
            this.txtCategoryID.TabIndex = 61;
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(103, 58);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(23, 25);
            this.txtDocID.TabIndex = 60;
            // 
            // txtConsultID
            // 
            this.txtConsultID.Location = new System.Drawing.Point(71, 58);
            this.txtConsultID.Name = "txtConsultID";
            this.txtConsultID.Size = new System.Drawing.Size(26, 25);
            this.txtConsultID.TabIndex = 59;
            // 
            // txtAdmissionID
            // 
            this.txtAdmissionID.Location = new System.Drawing.Point(103, 22);
            this.txtAdmissionID.Name = "txtAdmissionID";
            this.txtAdmissionID.Size = new System.Drawing.Size(23, 25);
            this.txtAdmissionID.TabIndex = 58;
            // 
            // txtUPregNo
            // 
            this.txtUPregNo.Location = new System.Drawing.Point(71, 22);
            this.txtUPregNo.Name = "txtUPregNo";
            this.txtUPregNo.Size = new System.Drawing.Size(26, 25);
            this.txtUPregNo.TabIndex = 57;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Location = new System.Drawing.Point(103, 72);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(23, 25);
            this.txtPatientID.TabIndex = 63;
            // 
            // txtRegNo
            // 
            this.txtRegNo.Location = new System.Drawing.Point(71, 33);
            this.txtRegNo.Name = "txtRegNo";
            this.txtRegNo.Size = new System.Drawing.Size(26, 25);
            this.txtRegNo.TabIndex = 65;
            // 
            // txtDocNo
            // 
            this.txtDocNo.Location = new System.Drawing.Point(103, 72);
            this.txtDocNo.Name = "txtDocNo";
            this.txtDocNo.Size = new System.Drawing.Size(23, 25);
            this.txtDocNo.TabIndex = 66;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label2.Location = new System.Drawing.Point(547, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 26);
            this.label2.TabIndex = 137;
            this.label2.Text = "Document Type";
            // 
            // Image_Document
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(5F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1292, 749);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Image_Document";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Images";
            this.Load += new System.EventHandler(this.Image_Document_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVisitConsult)).EndInit();
            this.gBoxByType.ResumeLayout(false);
            this.gBoxByType.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPatientImg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private GradientPanel panelTop;
        private System.Windows.Forms.TextBox txtConsultID;
        private System.Windows.Forms.TextBox txtAdmissionID;
        private System.Windows.Forms.TextBox txtUPregNo;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblYrs;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblM;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Label lblUCode;
        private System.Windows.Forms.Label lblMedium;
        private System.Windows.Forms.Label lblPatientRegNo;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.TextBox txtCategoryID;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.TextBox txtPatientID;
        private System.Windows.Forms.PictureBox picPatientImg;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtRegNo;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lblVistConsult;
        private System.Windows.Forms.Button btnVisitSearch;
        private System.Windows.Forms.TreeView trvDoc;
        private System.Windows.Forms.DataGridView dgvVisitConsult;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultType;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtCDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtCTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgVisitTxtConsultNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgVisitCboDoctor;
        private System.Windows.Forms.DataGridViewComboBoxColumn dgVisitCboPatientType;
        private System.Windows.Forms.Label lblDoc;
        private System.Windows.Forms.Button btnTrashBin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSaveToFile;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnAddScan;
        private ImageSlider imageSliderPhoto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBrowse;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.GroupBox gBoxByType;
        private System.Windows.Forms.RadioButton rdoChoose;
        private System.Windows.Forms.RadioButton rdoScan;
        private System.Windows.Forms.Label lblBrowse;
        private System.Windows.Forms.Label lblPhotoTitle;
        private System.Windows.Forms.Button btnSaveImage;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.ComboBox cboDocType;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Label lblFileCount;
        private System.Windows.Forms.Label lbFileCountDesp;
        private System.Windows.Forms.TextBox txtDocNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDocDT;
        private System.Windows.Forms.Label label2;
    }
}