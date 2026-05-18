
namespace EMR_Win
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.sidebarTimer = new System.Windows.Forms.Timer(this.components);
            this.HomeTimer = new System.Windows.Forms.Timer(this.components);
            this.SettingsTimer = new System.Windows.Forms.Timer(this.components);
            this.sidebar = new System.Windows.Forms.FlowLayoutPanel();
            this.MenuContainer = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.menuButton = new System.Windows.Forms.PictureBox();
            this.HomeContainer = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.btnReport = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.btnEnquiry = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTEntry = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnHome = new System.Windows.Forms.Button();
            this.EntryContainer = new System.Windows.Forms.Panel();
            this.btnEntry = new System.Windows.Forms.Button();
            this.SettingsContainer = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.panel13 = new System.Windows.Forms.Panel();
            this.btnSettingGolfClub = new System.Windows.Forms.Button();
            this.panel10 = new System.Windows.Forms.Panel();
            this.btnSettingTournament = new System.Windows.Forms.Button();
            this.AboutContainer = new System.Windows.Forms.Panel();
            this.btnAbout = new System.Windows.Forms.Button();
            this.ExitContainer = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panel11 = new System.Windows.Forms.Panel();
            this.btnIExit = new System.Windows.Forms.Button();
            this.HelpContainer = new System.Windows.Forms.Panel();
            this.btnHelp = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.panelSvrAct = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.ExitTimer = new System.Windows.Forms.Timer(this.components);
            this.sidebar.SuspendLayout();
            this.MenuContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuButton)).BeginInit();
            this.HomeContainer.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.EntryContainer.SuspendLayout();
            this.SettingsContainer.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel13.SuspendLayout();
            this.panel10.SuspendLayout();
            this.AboutContainer.SuspendLayout();
            this.ExitContainer.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel11.SuspendLayout();
            this.HelpContainer.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.panelSvrAct.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarTimer
            // 
            this.sidebarTimer.Interval = 1;
            this.sidebarTimer.Tick += new System.EventHandler(this.sidebarTimer_Tick);
            // 
            // HomeTimer
            // 
            this.HomeTimer.Interval = 1;
            this.HomeTimer.Tick += new System.EventHandler(this.HomeTimer_Tick);
            // 
            // SettingsTimer
            // 
            this.SettingsTimer.Interval = 1;
            this.SettingsTimer.Tick += new System.EventHandler(this.SettingsTimer_Tick);
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.sidebar.Controls.Add(this.MenuContainer);
            this.sidebar.Controls.Add(this.HomeContainer);
            this.sidebar.Controls.Add(this.EntryContainer);
            this.sidebar.Controls.Add(this.SettingsContainer);
            this.sidebar.Controls.Add(this.AboutContainer);
            this.sidebar.Controls.Add(this.ExitContainer);
            this.sidebar.Controls.Add(this.HelpContainer);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.MaximumSize = new System.Drawing.Size(234, 920);
            this.sidebar.MinimumSize = new System.Drawing.Size(66, 634);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(234, 727);
            this.sidebar.TabIndex = 4;
            this.sidebar.Click += new System.EventHandler(this.sidebar_Click);
            // 
            // MenuContainer
            // 
            this.MenuContainer.Controls.Add(this.label1);
            this.MenuContainer.Controls.Add(this.menuButton);
            this.MenuContainer.Location = new System.Drawing.Point(3, 3);
            this.MenuContainer.Name = "MenuContainer";
            this.MenuContainer.Size = new System.Drawing.Size(234, 85);
            this.MenuContainer.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(75, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Menu";
            // 
            // menuButton
            // 
            this.menuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.menuButton.Image = global::v1GolfScoring.Properties.Resources.Menu_white;
            this.menuButton.Location = new System.Drawing.Point(17, 29);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(30, 27);
            this.menuButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.menuButton.TabIndex = 0;
            this.menuButton.TabStop = false;
            this.menuButton.Click += new System.EventHandler(this.menuButton_Click);
            // 
            // HomeContainer
            // 
            this.HomeContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.HomeContainer.Controls.Add(this.panel9);
            this.HomeContainer.Controls.Add(this.panel8);
            this.HomeContainer.Controls.Add(this.panel1);
            this.HomeContainer.Controls.Add(this.panel3);
            this.HomeContainer.Location = new System.Drawing.Point(3, 94);
            this.HomeContainer.MaximumSize = new System.Drawing.Size(234, 145);
            this.HomeContainer.MinimumSize = new System.Drawing.Size(234, 39);
            this.HomeContainer.Name = "HomeContainer";
            this.HomeContainer.Size = new System.Drawing.Size(234, 39);
            this.HomeContainer.TabIndex = 2;
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.btnReport);
            this.panel9.Location = new System.Drawing.Point(0, 105);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(234, 33);
            this.panel9.TabIndex = 4;
            this.panel9.Visible = false;
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReport.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReport.ForeColor = System.Drawing.Color.White;
            this.btnReport.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnReport.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReport.Location = new System.Drawing.Point(-18, -17);
            this.btnReport.Name = "btnReport";
            this.btnReport.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnReport.Size = new System.Drawing.Size(270, 63);
            this.btnReport.TabIndex = 1;
            this.btnReport.Text = "              Report";
            this.btnReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.btnEnquiry);
            this.panel8.Location = new System.Drawing.Point(0, 75);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(234, 33);
            this.panel8.TabIndex = 3;
            this.panel8.Visible = false;
            // 
            // btnEnquiry
            // 
            this.btnEnquiry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnEnquiry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnquiry.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnquiry.ForeColor = System.Drawing.Color.White;
            this.btnEnquiry.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnEnquiry.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnquiry.Location = new System.Drawing.Point(-18, -17);
            this.btnEnquiry.Name = "btnEnquiry";
            this.btnEnquiry.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnEnquiry.Size = new System.Drawing.Size(270, 63);
            this.btnEnquiry.TabIndex = 1;
            this.btnEnquiry.Text = "              Enquiry";
            this.btnEnquiry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnquiry.UseVisualStyleBackColor = false;
            this.btnEnquiry.Click += new System.EventHandler(this.btnEnquiry_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnTEntry);
            this.panel1.Location = new System.Drawing.Point(0, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(234, 33);
            this.panel1.TabIndex = 2;
            this.panel1.Visible = false;
            // 
            // btnTEntry
            // 
            this.btnTEntry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnTEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTEntry.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTEntry.ForeColor = System.Drawing.Color.White;
            this.btnTEntry.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnTEntry.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTEntry.Location = new System.Drawing.Point(-18, -17);
            this.btnTEntry.Name = "btnTEntry";
            this.btnTEntry.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnTEntry.Size = new System.Drawing.Size(270, 63);
            this.btnTEntry.TabIndex = 1;
            this.btnTEntry.Text = "              Tournament Entry";
            this.btnTEntry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTEntry.UseVisualStyleBackColor = false;
            this.btnTEntry.Click += new System.EventHandler(this.btnTEntry_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnHome);
            this.panel3.Location = new System.Drawing.Point(-3, -2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(237, 41);
            this.panel3.TabIndex = 1;
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Image = global::v1GolfScoring.Properties.Resources.Home_white;
            this.btnHome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Location = new System.Drawing.Point(-16, -3);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnHome.Size = new System.Drawing.Size(270, 49);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "              Home";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // EntryContainer
            // 
            this.EntryContainer.Controls.Add(this.btnEntry);
            this.EntryContainer.Location = new System.Drawing.Point(3, 139);
            this.EntryContainer.Name = "EntryContainer";
            this.EntryContainer.Size = new System.Drawing.Size(234, 41);
            this.EntryContainer.TabIndex = 4;
            // 
            // btnEntry
            // 
            this.btnEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntry.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntry.ForeColor = System.Drawing.Color.White;
            this.btnEntry.Image = ((System.Drawing.Image)(resources.GetObject("btnEntry.Image")));
            this.btnEntry.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEntry.Location = new System.Drawing.Point(-18, -11);
            this.btnEntry.Name = "btnEntry";
            this.btnEntry.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnEntry.Size = new System.Drawing.Size(270, 63);
            this.btnEntry.TabIndex = 1;
            this.btnEntry.Text = "              Entry";
            this.btnEntry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEntry.UseVisualStyleBackColor = true;
            this.btnEntry.Click += new System.EventHandler(this.btnEntry_Click);
            // 
            // SettingsContainer
            // 
            this.SettingsContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.SettingsContainer.Controls.Add(this.panel4);
            this.SettingsContainer.Controls.Add(this.panel13);
            this.SettingsContainer.Controls.Add(this.panel10);
            this.SettingsContainer.Location = new System.Drawing.Point(3, 186);
            this.SettingsContainer.MaximumSize = new System.Drawing.Size(234, 120);
            this.SettingsContainer.MinimumSize = new System.Drawing.Size(234, 39);
            this.SettingsContainer.Name = "SettingsContainer";
            this.SettingsContainer.Size = new System.Drawing.Size(234, 39);
            this.SettingsContainer.TabIndex = 7;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btnSettings);
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(234, 41);
            this.panel4.TabIndex = 6;
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = global::v1GolfScoring.Properties.Resources.Settings_white;
            this.btnSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.Location = new System.Drawing.Point(-18, -12);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(270, 63);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "              Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // panel13
            // 
            this.panel13.Controls.Add(this.btnSettingGolfClub);
            this.panel13.Location = new System.Drawing.Point(0, 46);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(234, 33);
            this.panel13.TabIndex = 9;
            // 
            // btnSettingGolfClub
            // 
            this.btnSettingGolfClub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnSettingGolfClub.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettingGolfClub.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettingGolfClub.ForeColor = System.Drawing.Color.White;
            this.btnSettingGolfClub.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnSettingGolfClub.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettingGolfClub.Location = new System.Drawing.Point(-18, -16);
            this.btnSettingGolfClub.Name = "btnSettingGolfClub";
            this.btnSettingGolfClub.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnSettingGolfClub.Size = new System.Drawing.Size(270, 63);
            this.btnSettingGolfClub.TabIndex = 1;
            this.btnSettingGolfClub.Text = "              Golf Club Setup";
            this.btnSettingGolfClub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettingGolfClub.UseVisualStyleBackColor = false;
            this.btnSettingGolfClub.Click += new System.EventHandler(this.btnSettingGolfClub_Click);
            // 
            // panel10
            // 
            this.panel10.Controls.Add(this.btnSettingTournament);
            this.panel10.Location = new System.Drawing.Point(0, 80);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(234, 33);
            this.panel10.TabIndex = 7;
            // 
            // btnSettingTournament
            // 
            this.btnSettingTournament.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnSettingTournament.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettingTournament.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettingTournament.ForeColor = System.Drawing.Color.White;
            this.btnSettingTournament.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnSettingTournament.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettingTournament.Location = new System.Drawing.Point(-18, -16);
            this.btnSettingTournament.Name = "btnSettingTournament";
            this.btnSettingTournament.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnSettingTournament.Size = new System.Drawing.Size(270, 63);
            this.btnSettingTournament.TabIndex = 1;
            this.btnSettingTournament.Text = "              Tournament Setup";
            this.btnSettingTournament.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettingTournament.UseVisualStyleBackColor = false;
            this.btnSettingTournament.Click += new System.EventHandler(this.btnSettingTournament_Click);
            // 
            // AboutContainer
            // 
            this.AboutContainer.Controls.Add(this.btnAbout);
            this.AboutContainer.Location = new System.Drawing.Point(3, 231);
            this.AboutContainer.Name = "AboutContainer";
            this.AboutContainer.Size = new System.Drawing.Size(234, 41);
            this.AboutContainer.TabIndex = 4;
            // 
            // btnAbout
            // 
            this.btnAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAbout.ForeColor = System.Drawing.Color.White;
            this.btnAbout.Image = ((System.Drawing.Image)(resources.GetObject("btnAbout.Image")));
            this.btnAbout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAbout.Location = new System.Drawing.Point(-18, -11);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnAbout.Size = new System.Drawing.Size(270, 63);
            this.btnAbout.TabIndex = 1;
            this.btnAbout.Text = "              About";
            this.btnAbout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // ExitContainer
            // 
            this.ExitContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.ExitContainer.Controls.Add(this.panel5);
            this.ExitContainer.Controls.Add(this.panel6);
            this.ExitContainer.Controls.Add(this.panel11);
            this.ExitContainer.Location = new System.Drawing.Point(3, 278);
            this.ExitContainer.MaximumSize = new System.Drawing.Size(234, 120);
            this.ExitContainer.MinimumSize = new System.Drawing.Size(234, 39);
            this.ExitContainer.Name = "ExitContainer";
            this.ExitContainer.Size = new System.Drawing.Size(234, 39);
            this.ExitContainer.TabIndex = 10;
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnExit);
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(234, 41);
            this.panel5.TabIndex = 6;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Image = global::v1GolfScoring.Properties.Resources.Logout_white;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(-18, -12);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnExit.Size = new System.Drawing.Size(270, 63);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "              Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.btnLogout);
            this.panel6.Location = new System.Drawing.Point(0, 46);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(234, 33);
            this.panel6.TabIndex = 9;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Location = new System.Drawing.Point(-18, -16);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(270, 63);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "              Log Out";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panel11
            // 
            this.panel11.Controls.Add(this.btnIExit);
            this.panel11.Location = new System.Drawing.Point(0, 80);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(234, 33);
            this.panel11.TabIndex = 7;
            // 
            // btnIExit
            // 
            this.btnIExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(60)))));
            this.btnIExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIExit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIExit.ForeColor = System.Drawing.Color.White;
            this.btnIExit.Image = global::v1GolfScoring.Properties.Resources.Bullets_circle_white;
            this.btnIExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIExit.Location = new System.Drawing.Point(-18, -16);
            this.btnIExit.Name = "btnIExit";
            this.btnIExit.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnIExit.Size = new System.Drawing.Size(270, 63);
            this.btnIExit.TabIndex = 1;
            this.btnIExit.Text = "              Exit";
            this.btnIExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIExit.UseVisualStyleBackColor = false;
            this.btnIExit.Click += new System.EventHandler(this.btnIExit_Click);
            // 
            // HelpContainer
            // 
            this.HelpContainer.Controls.Add(this.btnHelp);
            this.HelpContainer.Location = new System.Drawing.Point(3, 323);
            this.HelpContainer.Name = "HelpContainer";
            this.HelpContainer.Size = new System.Drawing.Size(234, 41);
            this.HelpContainer.TabIndex = 3;
            this.HelpContainer.Visible = false;
            // 
            // btnHelp
            // 
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHelp.ForeColor = System.Drawing.Color.White;
            this.btnHelp.Image = global::v1GolfScoring.Properties.Resources.Help_white;
            this.btnHelp.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHelp.Location = new System.Drawing.Point(-18, -11);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.btnHelp.Size = new System.Drawing.Size(270, 63);
            this.btnHelp.TabIndex = 1;
            this.btnHelp.Text = "              Help";
            this.btnHelp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHelp.UseVisualStyleBackColor = true;
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 727);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1140, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // panelSvrAct
            // 
            this.panelSvrAct.BackColor = System.Drawing.Color.RosyBrown;
            this.panelSvrAct.Controls.Add(this.label2);
            this.panelSvrAct.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSvrAct.Location = new System.Drawing.Point(234, 0);
            this.panelSvrAct.Name = "panelSvrAct";
            this.panelSvrAct.Size = new System.Drawing.Size(906, 28);
            this.panelSvrAct.TabIndex = 6;
            this.panelSvrAct.Visible = false;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(250, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(525, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Server Activation Not Found!      Please, contact your administrator to hide this" +
    " message!";
            // 
            // ExitTimer
            // 
            this.ExitTimer.Interval = 1;
            this.ExitTimer.Tick += new System.EventHandler(this.ExitTimer_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 749);
            this.Controls.Add(this.panelSvrAct);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.statusStrip);
            this.IsMdiContainer = true;
            this.Name = "frmMain";
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Click += new System.EventHandler(this.frmMain_Click);
            this.sidebar.ResumeLayout(false);
            this.MenuContainer.ResumeLayout(false);
            this.MenuContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuButton)).EndInit();
            this.HomeContainer.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.EntryContainer.ResumeLayout(false);
            this.SettingsContainer.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel13.ResumeLayout(false);
            this.panel10.ResumeLayout(false);
            this.AboutContainer.ResumeLayout(false);
            this.ExitContainer.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel11.ResumeLayout(false);
            this.HelpContainer.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.panelSvrAct.ResumeLayout(false);
            this.panelSvrAct.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Timer sidebarTimer;
        private System.Windows.Forms.Timer HomeTimer;
        private System.Windows.Forms.Timer SettingsTimer;
        private System.Windows.Forms.FlowLayoutPanel sidebar;
        private System.Windows.Forms.Panel MenuContainer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox menuButton;
        private System.Windows.Forms.Panel HomeContainer;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button btnEnquiry;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnTEntry;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Panel SettingsContainer;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Button btnSettingGolfClub;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Button btnSettingTournament;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Panel HelpContainer;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Panel AboutContainer;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Panel panelSvrAct;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel EntryContainer;
        private System.Windows.Forms.Button btnEntry;
        private System.Windows.Forms.Panel ExitContainer;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Button btnIExit;
        private System.Windows.Forms.Timer ExitTimer;
    }
}



