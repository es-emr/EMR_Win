namespace EMR_Win.UI
{
    partial class frmScannerPreview
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmScannerPreview));
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnCapture = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.label55 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label54 = new System.Windows.Forms.Label();
            this.cboDocType = new System.Windows.Forms.ComboBox();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.cboQuality = new System.Windows.Forms.ComboBox();
            this.lblQuality = new System.Windows.Forms.Label();
            this.chkAutoCrop = new System.Windows.Forms.CheckBox();
            this.panelFill = new System.Windows.Forms.Panel();
            this.btnPaddingSetting = new System.Windows.Forms.Button();
            this.txtTop = new System.Windows.Forms.TextBox();
            this.txtBottom = new System.Windows.Forms.TextBox();
            this.txtRight = new System.Windows.Forms.TextBox();
            this.txtLeft = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.panelFill.SuspendLayout();
            this.SuspendLayout();
            // 
            // picPreview
            // 
            this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreview.Location = new System.Drawing.Point(0, 0);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(927, 686);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 0;
            this.picPreview.TabStop = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(26, 22);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(64, 26);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Status ..";
            // 
            // btnCapture
            // 
            this.btnCapture.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnCapture.BackgroundImage = global::EMR_Win.Properties.Resources.camera;
            this.btnCapture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCapture.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.btnCapture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnCapture.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCapture.Location = new System.Drawing.Point(660, 5);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(96, 56);
            this.btnCapture.TabIndex = 2;
            this.btnCapture.Text = "&Capture";
            this.btnCapture.UseVisualStyleBackColor = false;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.Location = new System.Drawing.Point(791, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 56);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Clos&e";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.label55);
            this.panelTop.Controls.Add(this.txtDescription);
            this.panelTop.Controls.Add(this.label54);
            this.panelTop.Controls.Add(this.cboDocType);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(927, 59);
            this.panelTop.TabIndex = 4;
            // 
            // label55
            // 
            this.label55.AutoSize = true;
            this.label55.BackColor = System.Drawing.Color.Transparent;
            this.label55.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label55.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label55.Location = new System.Drawing.Point(379, 15);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(93, 30);
            this.label55.TabIndex = 101;
            this.label55.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.Location = new System.Drawing.Point(478, 12);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(409, 37);
            this.txtDescription.TabIndex = 102;
            // 
            // label54
            // 
            this.label54.AutoSize = true;
            this.label54.BackColor = System.Drawing.Color.Transparent;
            this.label54.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label54.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label54.Location = new System.Drawing.Point(26, 15);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(125, 30);
            this.label54.TabIndex = 100;
            this.label54.Text = "Document Type";
            // 
            // cboDocType
            // 
            this.cboDocType.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDocType.FormattingEnabled = true;
            this.cboDocType.Location = new System.Drawing.Point(174, 11);
            this.cboDocType.Name = "cboDocType";
            this.cboDocType.Size = new System.Drawing.Size(189, 38);
            this.cboDocType.TabIndex = 99;
            // 
            // panelBottom
            // 
            this.panelBottom.Controls.Add(this.btnPaddingSetting);
            this.panelBottom.Controls.Add(this.cboQuality);
            this.panelBottom.Controls.Add(this.lblQuality);
            this.panelBottom.Controls.Add(this.chkAutoCrop);
            this.panelBottom.Controls.Add(this.btnCapture);
            this.panelBottom.Controls.Add(this.lblStatus);
            this.panelBottom.Controls.Add(this.btnClose);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 745);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(927, 69);
            this.panelBottom.TabIndex = 5;
            // 
            // cboQuality
            // 
            this.cboQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboQuality.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboQuality.FormattingEnabled = true;
            this.cboQuality.Location = new System.Drawing.Point(335, 19);
            this.cboQuality.Name = "cboQuality";
            this.cboQuality.Size = new System.Drawing.Size(140, 34);
            this.cboQuality.TabIndex = 7;
            // 
            // lblQuality
            // 
            this.lblQuality.AutoSize = true;
            this.lblQuality.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuality.Location = new System.Drawing.Point(270, 22);
            this.lblQuality.Name = "lblQuality";
            this.lblQuality.Size = new System.Drawing.Size(62, 26);
            this.lblQuality.TabIndex = 6;
            this.lblQuality.Text = "Quality:";
            // 
            // chkAutoCrop
            // 
            this.chkAutoCrop.AutoSize = true;
            this.chkAutoCrop.Checked = true;
            this.chkAutoCrop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoCrop.Location = new System.Drawing.Point(500, 24);
            this.chkAutoCrop.Name = "chkAutoCrop";
            this.chkAutoCrop.Size = new System.Drawing.Size(93, 21);
            this.chkAutoCrop.TabIndex = 4;
            this.chkAutoCrop.Text = "Auto Crop";
            this.chkAutoCrop.UseVisualStyleBackColor = true;
            // 
            // panelFill
            // 
            this.panelFill.Controls.Add(this.picPreview);
            this.panelFill.Controls.Add(this.txtRight);
            this.panelFill.Controls.Add(this.txtLeft);
            this.panelFill.Controls.Add(this.txtBottom);
            this.panelFill.Controls.Add(this.txtTop);
            this.panelFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFill.Location = new System.Drawing.Point(0, 59);
            this.panelFill.Name = "panelFill";
            this.panelFill.Size = new System.Drawing.Size(927, 686);
            this.panelFill.TabIndex = 6;
            // 
            // btnPaddingSetting
            // 
            this.btnPaddingSetting.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPaddingSetting.BackgroundImage")));
            this.btnPaddingSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPaddingSetting.Location = new System.Drawing.Point(599, 19);
            this.btnPaddingSetting.Name = "btnPaddingSetting";
            this.btnPaddingSetting.Size = new System.Drawing.Size(32, 29);
            this.btnPaddingSetting.TabIndex = 8;
            this.btnPaddingSetting.UseVisualStyleBackColor = true;
            this.btnPaddingSetting.Click += new System.EventHandler(this.btnPaddingSetting_Click);
            // 
            // txtTop
            // 
            this.txtTop.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTop.Location = new System.Drawing.Point(202, 151);
            this.txtTop.Name = "txtTop";
            this.txtTop.Size = new System.Drawing.Size(43, 37);
            this.txtTop.TabIndex = 103;
            // 
            // txtBottom
            // 
            this.txtBottom.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBottom.Location = new System.Drawing.Point(202, 206);
            this.txtBottom.Name = "txtBottom";
            this.txtBottom.Size = new System.Drawing.Size(43, 37);
            this.txtBottom.TabIndex = 104;
            // 
            // txtRight
            // 
            this.txtRight.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRight.Location = new System.Drawing.Point(265, 206);
            this.txtRight.Name = "txtRight";
            this.txtRight.Size = new System.Drawing.Size(43, 37);
            this.txtRight.TabIndex = 106;
            // 
            // txtLeft
            // 
            this.txtLeft.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLeft.Location = new System.Drawing.Point(265, 151);
            this.txtLeft.Name = "txtLeft";
            this.txtLeft.Size = new System.Drawing.Size(43, 37);
            this.txtLeft.TabIndex = 105;
            // 
            // frmScannerPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(927, 814);
            this.Controls.Add(this.panelFill);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Name = "frmScannerPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Preview";
            this.Load += new System.EventHandler(this.FrmScannerPreview_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.panelFill.ResumeLayout(false);
            this.panelFill.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Panel panelFill;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.ComboBox cboDocType;
        private System.Windows.Forms.CheckBox chkAutoCrop;
        private System.Windows.Forms.Label lblQuality;
        private System.Windows.Forms.ComboBox cboQuality;
        private System.Windows.Forms.Button btnPaddingSetting;
        private System.Windows.Forms.TextBox txtRight;
        private System.Windows.Forms.TextBox txtLeft;
        private System.Windows.Forms.TextBox txtBottom;
        private System.Windows.Forms.TextBox txtTop;
    }
}