
namespace EMR_Win.UI.Setting
{
    partial class Setting_System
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnUpdateLastID = new System.Windows.Forms.Button();
            this.btnClearSetting = new System.Windows.Forms.Button();
            this.btnClearEntry = new System.Windows.Forms.Button();
            this.btnClearDB = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOrgShort = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOrgName = new System.Windows.Forms.TextBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.label7 = new System.Windows.Forms.Label();
            this.txtScanFolderPath = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtLogoPath = new System.Windows.Forms.TextBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtLogoBannerPath = new System.Windows.Forms.TextBox();
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnBrowseScan = new System.Windows.Forms.Button();
            this.btnBrowseLogo = new System.Windows.Forms.Button();
            this.btnBrowseBanner = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnUpdateLastID);
            this.panelTop.Controls.Add(this.btnClearSetting);
            this.panelTop.Controls.Add(this.btnClearEntry);
            this.panelTop.Controls.Add(this.btnClearDB);
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1153, 76);
            this.panelTop.TabIndex = 0;
            // 
            // btnUpdateLastID
            // 
            this.btnUpdateLastID.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateLastID.Location = new System.Drawing.Point(826, 22);
            this.btnUpdateLastID.Name = "btnUpdateLastID";
            this.btnUpdateLastID.Size = new System.Drawing.Size(118, 44);
            this.btnUpdateLastID.TabIndex = 40;
            this.btnUpdateLastID.Text = "Update &Last ID";
            this.btnUpdateLastID.UseVisualStyleBackColor = true;
            this.btnUpdateLastID.Click += new System.EventHandler(this.btnUpdateLastID_Click);
            // 
            // btnClearSetting
            // 
            this.btnClearSetting.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSetting.Location = new System.Drawing.Point(712, 23);
            this.btnClearSetting.Name = "btnClearSetting";
            this.btnClearSetting.Size = new System.Drawing.Size(108, 44);
            this.btnClearSetting.TabIndex = 39;
            this.btnClearSetting.Text = "Clear &Setting";
            this.btnClearSetting.UseVisualStyleBackColor = true;
            this.btnClearSetting.Click += new System.EventHandler(this.btnClearSetting_Click);
            // 
            // btnClearEntry
            // 
            this.btnClearEntry.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearEntry.Location = new System.Drawing.Point(616, 22);
            this.btnClearEntry.Name = "btnClearEntry";
            this.btnClearEntry.Size = new System.Drawing.Size(90, 44);
            this.btnClearEntry.TabIndex = 38;
            this.btnClearEntry.Text = "Clear &Entry";
            this.btnClearEntry.UseVisualStyleBackColor = true;
            this.btnClearEntry.Click += new System.EventHandler(this.btnClearEntry_Click);
            // 
            // btnClearDB
            // 
            this.btnClearDB.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearDB.Location = new System.Drawing.Point(521, 23);
            this.btnClearDB.Name = "btnClearDB";
            this.btnClearDB.Size = new System.Drawing.Size(90, 44);
            this.btnClearDB.TabIndex = 37;
            this.btnClearDB.Text = "Clear &DB";
            this.btnClearDB.UseVisualStyleBackColor = true;
            this.btnClearDB.Click += new System.EventHandler(this.btnClearDB_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackgroundImage = global::EMR_Win.Properties.Resources.Save;
            this.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnSave.Location = new System.Drawing.Point(970, 22);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(52, 44);
            this.btnSave.TabIndex = 36;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(33, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(77, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "System";
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.btnBrowseBanner);
            this.panelBody.Controls.Add(this.btnBrowseLogo);
            this.panelBody.Controls.Add(this.btnBrowseScan);
            this.panelBody.Controls.Add(this.label11);
            this.panelBody.Controls.Add(this.label10);
            this.panelBody.Controls.Add(this.picBanner);
            this.panelBody.Controls.Add(this.label9);
            this.panelBody.Controls.Add(this.txtLogoBannerPath);
            this.panelBody.Controls.Add(this.picLogo);
            this.panelBody.Controls.Add(this.label8);
            this.panelBody.Controls.Add(this.txtLogoPath);
            this.panelBody.Controls.Add(this.label7);
            this.panelBody.Controls.Add(this.txtScanFolderPath);
            this.panelBody.Controls.Add(this.label6);
            this.panelBody.Controls.Add(this.txtEmail);
            this.panelBody.Controls.Add(this.label5);
            this.panelBody.Controls.Add(this.txtPhone);
            this.panelBody.Controls.Add(this.label4);
            this.panelBody.Controls.Add(this.txtAddress);
            this.panelBody.Controls.Add(this.label3);
            this.panelBody.Controls.Add(this.txtTitle);
            this.panelBody.Controls.Add(this.label2);
            this.panelBody.Controls.Add(this.txtOrgShort);
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.txtOrgName);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 76);
            this.panelBody.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1153, 655);
            this.panelBody.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(49, 311);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 26);
            this.label6.TabIndex = 11;
            this.label6.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(263, 304);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(459, 33);
            this.txtEmail.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(49, 256);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 26);
            this.label5.TabIndex = 9;
            this.label5.Text = "Phone";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.Location = new System.Drawing.Point(263, 249);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(459, 33);
            this.txtPhone.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(49, 195);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 26);
            this.label4.TabIndex = 7;
            this.label4.Text = "Address";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(263, 188);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(459, 33);
            this.txtAddress.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 26);
            this.label3.TabIndex = 5;
            this.label3.Text = "Title";
            // 
            // txtTitle
            // 
            this.txtTitle.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitle.Location = new System.Drawing.Point(263, 56);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(459, 33);
            this.txtTitle.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(602, 124);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 26);
            this.label2.TabIndex = 3;
            this.label2.Text = "/";
            // 
            // txtOrgShort
            // 
            this.txtOrgShort.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrgShort.Location = new System.Drawing.Point(641, 121);
            this.txtOrgShort.Name = "txtOrgShort";
            this.txtOrgShort.Size = new System.Drawing.Size(81, 33);
            this.txtOrgShort.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 26);
            this.label1.TabIndex = 1;
            this.label1.Text = "Organization Name / Short";
            // 
            // txtOrgName
            // 
            this.txtOrgName.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrgName.Location = new System.Drawing.Point(263, 121);
            this.txtOrgName.Name = "txtOrgName";
            this.txtOrgName.Size = new System.Drawing.Size(318, 33);
            this.txtOrgName.TabIndex = 0;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(49, 368);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(120, 26);
            this.label7.TabIndex = 13;
            this.label7.Text = "Scan Folder Path";
            // 
            // txtScanFolderPath
            // 
            this.txtScanFolderPath.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScanFolderPath.Location = new System.Drawing.Point(263, 361);
            this.txtScanFolderPath.Name = "txtScanFolderPath";
            this.txtScanFolderPath.Size = new System.Drawing.Size(459, 33);
            this.txtScanFolderPath.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(49, 436);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(77, 26);
            this.label8.TabIndex = 15;
            this.label8.Text = "Logo Path";
            // 
            // txtLogoPath
            // 
            this.txtLogoPath.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogoPath.Location = new System.Drawing.Point(263, 429);
            this.txtLogoPath.Name = "txtLogoPath";
            this.txtLogoPath.Size = new System.Drawing.Size(459, 33);
            this.txtLogoPath.TabIndex = 14;
            // 
            // picLogo
            // 
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picLogo.Location = new System.Drawing.Point(826, 56);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(196, 165);
            this.picLogo.TabIndex = 16;
            this.picLogo.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(49, 520);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(126, 26);
            this.label9.TabIndex = 18;
            this.label9.Text = "Logo Banner Path";
            // 
            // txtLogoBannerPath
            // 
            this.txtLogoBannerPath.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogoBannerPath.Location = new System.Drawing.Point(263, 513);
            this.txtLogoBannerPath.Name = "txtLogoBannerPath";
            this.txtLogoBannerPath.Size = new System.Drawing.Size(459, 33);
            this.txtLogoBannerPath.TabIndex = 17;
            // 
            // picBanner
            // 
            this.picBanner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picBanner.Location = new System.Drawing.Point(826, 340);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(196, 165);
            this.picBanner.TabIndex = 19;
            this.picBanner.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.ForestGreen;
            this.label10.Location = new System.Drawing.Point(906, 233);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(43, 26);
            this.label10.TabIndex = 20;
            this.label10.Text = "Logo";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label11.Location = new System.Drawing.Point(883, 520);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 26);
            this.label11.TabIndex = 21;
            this.label11.Text = "Logo Banner";
            // 
            // btnBrowseScan
            // 
            this.btnBrowseScan.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseScan.Location = new System.Drawing.Point(728, 361);
            this.btnBrowseScan.Name = "btnBrowseScan";
            this.btnBrowseScan.Size = new System.Drawing.Size(40, 33);
            this.btnBrowseScan.TabIndex = 22;
            this.btnBrowseScan.Text = "...";
            this.btnBrowseScan.UseVisualStyleBackColor = true;
            this.btnBrowseScan.Click += new System.EventHandler(this.btnBrowseScan_Click);
            // 
            // btnBrowseLogo
            // 
            this.btnBrowseLogo.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseLogo.Location = new System.Drawing.Point(728, 433);
            this.btnBrowseLogo.Name = "btnBrowseLogo";
            this.btnBrowseLogo.Size = new System.Drawing.Size(40, 33);
            this.btnBrowseLogo.TabIndex = 23;
            this.btnBrowseLogo.Text = "...";
            this.btnBrowseLogo.UseVisualStyleBackColor = true;
            this.btnBrowseLogo.Click += new System.EventHandler(this.btnBrowseLogo_Click);
            // 
            // btnBrowseBanner
            // 
            this.btnBrowseBanner.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseBanner.Location = new System.Drawing.Point(728, 513);
            this.btnBrowseBanner.Name = "btnBrowseBanner";
            this.btnBrowseBanner.Size = new System.Drawing.Size(40, 33);
            this.btnBrowseBanner.TabIndex = 24;
            this.btnBrowseBanner.Text = "...";
            this.btnBrowseBanner.UseVisualStyleBackColor = true;
            this.btnBrowseBanner.Click += new System.EventHandler(this.btnBrowseBanner_Click);
            // 
            // Setting_System
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1153, 731);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "Setting_System";
            this.Text = "System";
            this.Load += new System.EventHandler(this.Setting_System_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdateLastID;
        private System.Windows.Forms.Button btnClearSetting;
        private System.Windows.Forms.Button btnClearEntry;
        private System.Windows.Forms.Button btnClearDB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOrgShort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOrgName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnBrowseBanner;
        private System.Windows.Forms.Button btnBrowseLogo;
        private System.Windows.Forms.Button btnBrowseScan;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtLogoBannerPath;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtLogoPath;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtScanFolderPath;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}