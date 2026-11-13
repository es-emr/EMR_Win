using EMR_Win.Controls;

namespace EMR_Win
{
    partial class frmLogin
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
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.chkKeep = new System.Windows.Forms.CheckBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogIn = new System.Windows.Forms.Button();
            this.lbGolfClub = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.lbPassword = new System.Windows.Forms.Label();
            this.lbUser = new System.Windows.Forms.Label();
            this.cboUser = new System.Windows.Forms.ComboBox();
            this.txtPWD = new System.Windows.Forms.TextBox();
            this.panelBottom = new EMR_Win.Controls.GradientPanel();
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lbVersion = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBody.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelBody
            // 
            this.panelBody.Angle = 90F;
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.panelBody.Color1 = System.Drawing.Color.White;
            this.panelBody.Color2 = System.Drawing.Color.White;
            this.panelBody.Controls.Add(this.chkKeep);
            this.panelBody.Controls.Add(this.btnExit);
            this.panelBody.Controls.Add(this.btnLogIn);
            this.panelBody.Controls.Add(this.lbGolfClub);
            this.panelBody.Controls.Add(this.cboDepartment);
            this.panelBody.Controls.Add(this.lbPassword);
            this.panelBody.Controls.Add(this.lbUser);
            this.panelBody.Controls.Add(this.cboUser);
            this.panelBody.Controls.Add(this.txtPWD);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 151);
            this.panelBody.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(883, 363);
            this.panelBody.TabIndex = 1;
            // 
            // chkKeep
            // 
            this.chkKeep.AutoSize = true;
            this.chkKeep.BackColor = System.Drawing.Color.Transparent;
            this.chkKeep.Checked = true;
            this.chkKeep.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkKeep.Location = new System.Drawing.Point(317, 270);
            this.chkKeep.Name = "chkKeep";
            this.chkKeep.Size = new System.Drawing.Size(100, 31);
            this.chkKeep.TabIndex = 21;
            this.chkKeep.Text = "Keep User";
            this.chkKeep.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            this.btnExit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnExit.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.btnExit.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Black;
            this.btnExit.Location = new System.Drawing.Point(575, 199);
            this.btnExit.Margin = new System.Windows.Forms.Padding(0);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(81, 40);
            this.btnExit.TabIndex = 16;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnLogIn
            // 
            this.btnLogIn.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLogIn.BackColor = System.Drawing.Color.ForestGreen;
            this.btnLogIn.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogIn.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnLogIn.Location = new System.Drawing.Point(575, 133);
            this.btnLogIn.Margin = new System.Windows.Forms.Padding(0);
            this.btnLogIn.Name = "btnLogIn";
            this.btnLogIn.Size = new System.Drawing.Size(81, 40);
            this.btnLogIn.TabIndex = 15;
            this.btnLogIn.Text = "&Log in";
            this.btnLogIn.UseVisualStyleBackColor = false;
            this.btnLogIn.Click += new System.EventHandler(this.btnLogIn_Click);
            // 
            // lbGolfClub
            // 
            this.lbGolfClub.AutoSize = true;
            this.lbGolfClub.BackColor = System.Drawing.Color.Transparent;
            this.lbGolfClub.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGolfClub.ForeColor = System.Drawing.Color.Black;
            this.lbGolfClub.Location = new System.Drawing.Point(175, 206);
            this.lbGolfClub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbGolfClub.Name = "lbGolfClub";
            this.lbGolfClub.Size = new System.Drawing.Size(93, 27);
            this.lbGolfClub.TabIndex = 20;
            this.lbGolfClub.Text = "Department";
            this.lbGolfClub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboDepartment
            // 
            this.cboDepartment.BackColor = System.Drawing.Color.White;
            this.cboDepartment.DropDownHeight = 217;
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.DropDownWidth = 121;
            this.cboDepartment.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDepartment.ForeColor = System.Drawing.Color.Black;
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.IntegralHeight = false;
            this.cboDepartment.ItemHeight = 27;
            this.cboDepartment.Location = new System.Drawing.Point(319, 199);
            this.cboDepartment.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboDepartment.MaxDropDownItems = 5;
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(213, 35);
            this.cboDepartment.TabIndex = 19;
            // 
            // lbPassword
            // 
            this.lbPassword.AutoSize = true;
            this.lbPassword.BackColor = System.Drawing.Color.Transparent;
            this.lbPassword.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPassword.ForeColor = System.Drawing.Color.Black;
            this.lbPassword.Location = new System.Drawing.Point(177, 141);
            this.lbPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPassword.Name = "lbPassword";
            this.lbPassword.Size = new System.Drawing.Size(78, 27);
            this.lbPassword.TabIndex = 18;
            this.lbPassword.Text = "Password";
            this.lbPassword.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbUser
            // 
            this.lbUser.AutoSize = true;
            this.lbUser.BackColor = System.Drawing.Color.Transparent;
            this.lbUser.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUser.ForeColor = System.Drawing.Color.Black;
            this.lbUser.Location = new System.Drawing.Point(175, 66);
            this.lbUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbUser.Name = "lbUser";
            this.lbUser.Size = new System.Drawing.Size(43, 27);
            this.lbUser.TabIndex = 17;
            this.lbUser.Text = "User";
            this.lbUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboUser
            // 
            this.cboUser.BackColor = System.Drawing.Color.White;
            this.cboUser.DropDownHeight = 217;
            this.cboUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUser.DropDownWidth = 121;
            this.cboUser.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboUser.ForeColor = System.Drawing.Color.Black;
            this.cboUser.FormattingEnabled = true;
            this.cboUser.IntegralHeight = false;
            this.cboUser.ItemHeight = 27;
            this.cboUser.Location = new System.Drawing.Point(317, 63);
            this.cboUser.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboUser.MaxDropDownItems = 5;
            this.cboUser.Name = "cboUser";
            this.cboUser.Size = new System.Drawing.Size(213, 35);
            this.cboUser.TabIndex = 16;
            // 
            // txtPWD
            // 
            this.txtPWD.BackColor = System.Drawing.Color.White;
            this.txtPWD.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPWD.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPWD.ForeColor = System.Drawing.Color.Black;
            this.txtPWD.Location = new System.Drawing.Point(317, 133);
            this.txtPWD.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtPWD.MaxLength = 50;
            this.txtPWD.Multiline = true;
            this.txtPWD.Name = "txtPWD";
            this.txtPWD.PasswordChar = '*';
            this.txtPWD.Size = new System.Drawing.Size(215, 35);
            this.txtPWD.TabIndex = 13;
            // 
            // panelBottom
            // 
            this.panelBottom.Angle = 90F;
            this.panelBottom.Color1 = System.Drawing.Color.White;
            this.panelBottom.Color2 = System.Drawing.Color.White;
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 514);
            this.panelBottom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(883, 70);
            this.panelBottom.TabIndex = 18;
            // 
            // panelTop
            // 
            this.panelTop.Angle = 90F;
            this.panelTop.Color1 = System.Drawing.Color.White;
            this.panelTop.Color2 = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.picLogo);
            this.panelTop.Controls.Add(this.lbVersion);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(883, 151);
            this.panelTop.TabIndex = 17;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picLogo.Location = new System.Drawing.Point(180, 70);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(93, 60);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 22;
            this.picLogo.TabStop = false;
            this.picLogo.DoubleClick += new System.EventHandler(this.picLogo_DoubleClick);
            // 
            // lbVersion
            // 
            this.lbVersion.AutoSize = true;
            this.lbVersion.BackColor = System.Drawing.Color.Transparent;
            this.lbVersion.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVersion.ForeColor = System.Drawing.Color.DimGray;
            this.lbVersion.Location = new System.Drawing.Point(672, 93);
            this.lbVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbVersion.Name = "lbVersion";
            this.lbVersion.Size = new System.Drawing.Size(27, 27);
            this.lbVersion.TabIndex = 21;
            this.lbVersion.Text = "v2";
            this.lbVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbVersion.Visible = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Pyidaungsu", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitle.Location = new System.Drawing.Point(308, 74);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(78, 52);
            this.lblTitle.TabIndex = 14;
            this.lblTitle.Text = "EMR";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(883, 584);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User Login";
            this.Load += new System.EventHandler(this.Startup_Load);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GradientPanel panelTop;
        private GradientPanel panelBody;
        private GradientPanel panelBottom;
        private System.Windows.Forms.Label lblTitle;        
        private System.Windows.Forms.ComboBox cboUser;
        private System.Windows.Forms.TextBox txtPWD;
        private System.Windows.Forms.Button btnLogIn;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lbPassword;
        private System.Windows.Forms.Label lbUser;        
        private System.Windows.Forms.Label lbGolfClub;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.Label lbVersion;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.CheckBox chkKeep;
    }
}