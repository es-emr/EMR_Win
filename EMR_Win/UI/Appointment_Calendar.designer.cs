
namespace EMR_Win.UI
{
    partial class Appointment_Calendar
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.lbSunday = new System.Windows.Forms.Label();
            this.lbMonday = new System.Windows.Forms.Label();
            this.lbTuesday = new System.Windows.Forms.Label();
            this.lbFriday = new System.Windows.Forms.Label();
            this.lbThursday = new System.Windows.Forms.Label();
            this.lbWednesday = new System.Windows.Forms.Label();
            this.lbSaturday = new System.Windows.Forms.Label();
            this.lbMonth = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.rdoByList = new System.Windows.Forms.RadioButton();
            this.rdoByCalendar = new System.Windows.Forms.RadioButton();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelByCalendar = new System.Windows.Forms.Panel();
            this.panelBodyFill = new System.Windows.Forms.Panel();
            this.panelBodyTop = new System.Windows.Forms.Panel();
            this.panelByList = new System.Windows.Forms.Panel();
            this.lblAdd = new System.Windows.Forms.Label();
            this.lblFilterClear = new System.Windows.Forms.Label();
            this.lblFilterSearch = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAddAppointment = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.AppID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PatientID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AppDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AppTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RegNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PatientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DoctorID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.DentalDiagID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.DentalProcID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContactEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.pnlTopFilter = new System.Windows.Forms.Panel();
            this.lbGolfClub = new System.Windows.Forms.Label();
            this.cboDoctor = new System.Windows.Forms.ComboBox();
            this.panelTop.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelByCalendar.SuspendLayout();
            this.panelBodyFill.SuspendLayout();
            this.panelBodyTop.SuspendLayout();
            this.panelByList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlTopFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(20, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1094, 786);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // lbSunday
            // 
            this.lbSunday.AutoSize = true;
            this.lbSunday.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.lbSunday.ForeColor = System.Drawing.Color.Crimson;
            this.lbSunday.Location = new System.Drawing.Point(67, 0);
            this.lbSunday.Name = "lbSunday";
            this.lbSunday.Size = new System.Drawing.Size(63, 27);
            this.lbSunday.TabIndex = 1;
            this.lbSunday.Text = "Sunday";
            // 
            // lbMonday
            // 
            this.lbMonday.AutoSize = true;
            this.lbMonday.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.lbMonday.Location = new System.Drawing.Point(218, 0);
            this.lbMonday.Name = "lbMonday";
            this.lbMonday.Size = new System.Drawing.Size(66, 27);
            this.lbMonday.TabIndex = 2;
            this.lbMonday.Text = "Monday";
            // 
            // lbTuesday
            // 
            this.lbTuesday.AutoSize = true;
            this.lbTuesday.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.lbTuesday.Location = new System.Drawing.Point(379, 0);
            this.lbTuesday.Name = "lbTuesday";
            this.lbTuesday.Size = new System.Drawing.Size(69, 27);
            this.lbTuesday.TabIndex = 3;
            this.lbTuesday.Text = "Tuesday";
            // 
            // lbFriday
            // 
            this.lbFriday.AutoSize = true;
            this.lbFriday.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.lbFriday.Location = new System.Drawing.Point(851, 0);
            this.lbFriday.Name = "lbFriday";
            this.lbFriday.Size = new System.Drawing.Size(54, 27);
            this.lbFriday.TabIndex = 6;
            this.lbFriday.Text = "Friday";
            // 
            // lbThursday
            // 
            this.lbThursday.AutoSize = true;
            this.lbThursday.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.lbThursday.Location = new System.Drawing.Point(684, 0);
            this.lbThursday.Name = "lbThursday";
            this.lbThursday.Size = new System.Drawing.Size(76, 27);
            this.lbThursday.TabIndex = 5;
            this.lbThursday.Text = "Thursday";
            // 
            // lbWednesday
            // 
            this.lbWednesday.AutoSize = true;
            this.lbWednesday.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.lbWednesday.Location = new System.Drawing.Point(529, 0);
            this.lbWednesday.Name = "lbWednesday";
            this.lbWednesday.Size = new System.Drawing.Size(90, 27);
            this.lbWednesday.TabIndex = 4;
            this.lbWednesday.Text = "Wednesday";
            // 
            // lbSaturday
            // 
            this.lbSaturday.AutoSize = true;
            this.lbSaturday.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold);
            this.lbSaturday.ForeColor = System.Drawing.Color.Crimson;
            this.lbSaturday.Location = new System.Drawing.Point(993, 0);
            this.lbSaturday.Name = "lbSaturday";
            this.lbSaturday.Size = new System.Drawing.Size(73, 27);
            this.lbSaturday.TabIndex = 7;
            this.lbSaturday.Text = "Saturday";
            // 
            // lbMonth
            // 
            this.lbMonth.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMonth.Location = new System.Drawing.Point(14, 4);
            this.lbMonth.Name = "lbMonth";
            this.lbMonth.Size = new System.Drawing.Size(163, 38);
            this.lbMonth.TabIndex = 8;
            this.lbMonth.Text = "MONTH";
            this.lbMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.toolTip1.SetToolTip(this.lbMonth, "Dbl Click To Current Month");
            this.lbMonth.DoubleClick += new System.EventHandler(this.lbMonth_DoubleClick);
            // 
            // btnPrev
            // 
            this.btnPrev.BackgroundImage = global::EMR_Win.Properties.Resources.left_arrow_2;
            this.btnPrev.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrev.Location = new System.Drawing.Point(183, 4);
            this.btnPrev.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(40, 38);
            this.btnPrev.TabIndex = 13;
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackgroundImage = global::EMR_Win.Properties.Resources.right_arrow_2;
            this.btnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNext.Location = new System.Drawing.Point(249, 5);
            this.btnNext.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(40, 37);
            this.btnNext.TabIndex = 14;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.rdoByList);
            this.panelTop.Controls.Add(this.rdoByCalendar);
            this.panelTop.Controls.Add(this.lbMonth);
            this.panelTop.Controls.Add(this.btnNext);
            this.panelTop.Controls.Add(this.btnPrev);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 65);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1350, 47);
            this.panelTop.TabIndex = 15;
            // 
            // rdoByList
            // 
            this.rdoByList.AutoSize = true;
            this.rdoByList.Location = new System.Drawing.Point(1040, 9);
            this.rdoByList.Margin = new System.Windows.Forms.Padding(0);
            this.rdoByList.Name = "rdoByList";
            this.rdoByList.Size = new System.Drawing.Size(74, 31);
            this.rdoByList.TabIndex = 16;
            this.rdoByList.TabStop = true;
            this.rdoByList.Text = "By List";
            this.rdoByList.UseVisualStyleBackColor = true;
            this.rdoByList.CheckedChanged += new System.EventHandler(this.rdoByList_CheckedChanged);
            // 
            // rdoByCalendar
            // 
            this.rdoByCalendar.AutoSize = true;
            this.rdoByCalendar.Checked = true;
            this.rdoByCalendar.Location = new System.Drawing.Point(887, 9);
            this.rdoByCalendar.Margin = new System.Windows.Forms.Padding(0);
            this.rdoByCalendar.Name = "rdoByCalendar";
            this.rdoByCalendar.Size = new System.Drawing.Size(111, 31);
            this.rdoByCalendar.TabIndex = 15;
            this.rdoByCalendar.TabStop = true;
            this.rdoByCalendar.Text = "By Calendar";
            this.rdoByCalendar.UseVisualStyleBackColor = true;
            this.rdoByCalendar.CheckedChanged += new System.EventHandler(this.rdoByCalendar_CheckedChanged);
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelByCalendar);
            this.panelBody.Controls.Add(this.panelByList);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 112);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1350, 823);
            this.panelBody.TabIndex = 16;
            // 
            // panelByCalendar
            // 
            this.panelByCalendar.Controls.Add(this.panelBodyFill);
            this.panelByCalendar.Controls.Add(this.panelBodyTop);
            this.panelByCalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelByCalendar.Location = new System.Drawing.Point(0, 0);
            this.panelByCalendar.Name = "panelByCalendar";
            this.panelByCalendar.Size = new System.Drawing.Size(1350, 823);
            this.panelByCalendar.TabIndex = 128;
            // 
            // panelBodyFill
            // 
            this.panelBodyFill.AutoScroll = true;
            this.panelBodyFill.Controls.Add(this.flowLayoutPanel1);
            this.panelBodyFill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBodyFill.Location = new System.Drawing.Point(0, 22);
            this.panelBodyFill.Name = "panelBodyFill";
            this.panelBodyFill.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panelBodyFill.Size = new System.Drawing.Size(1350, 801);
            this.panelBodyFill.TabIndex = 9;
            // 
            // panelBodyTop
            // 
            this.panelBodyTop.Controls.Add(this.lbSunday);
            this.panelBodyTop.Controls.Add(this.lbTuesday);
            this.panelBodyTop.Controls.Add(this.lbSaturday);
            this.panelBodyTop.Controls.Add(this.lbFriday);
            this.panelBodyTop.Controls.Add(this.lbMonday);
            this.panelBodyTop.Controls.Add(this.lbWednesday);
            this.panelBodyTop.Controls.Add(this.lbThursday);
            this.panelBodyTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBodyTop.Location = new System.Drawing.Point(0, 0);
            this.panelBodyTop.Name = "panelBodyTop";
            this.panelBodyTop.Size = new System.Drawing.Size(1350, 22);
            this.panelBodyTop.TabIndex = 8;
            // 
            // panelByList
            // 
            this.panelByList.Controls.Add(this.lblAdd);
            this.panelByList.Controls.Add(this.lblFilterClear);
            this.panelByList.Controls.Add(this.lblFilterSearch);
            this.panelByList.Controls.Add(this.btnClear);
            this.panelByList.Controls.Add(this.btnSearch);
            this.panelByList.Controls.Add(this.btnAddAppointment);
            this.panelByList.Controls.Add(this.lblSearch);
            this.panelByList.Controls.Add(this.txtSearch);
            this.panelByList.Controls.Add(this.dgvAppointments);
            this.panelByList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelByList.Location = new System.Drawing.Point(0, 0);
            this.panelByList.Name = "panelByList";
            this.panelByList.Size = new System.Drawing.Size(1350, 823);
            this.panelByList.TabIndex = 129;
            this.panelByList.Visible = false;
            // 
            // lblAdd
            // 
            this.lblAdd.AutoSize = true;
            this.lblAdd.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdd.Location = new System.Drawing.Point(1167, 49);
            this.lblAdd.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdd.Name = "lblAdd";
            this.lblAdd.Size = new System.Drawing.Size(36, 26);
            this.lblAdd.TabIndex = 20;
            this.lblAdd.Text = "Add";
            this.lblAdd.Click += new System.EventHandler(this.btnAddAppointment_Click);
            // 
            // lblFilterClear
            // 
            this.lblFilterClear.AutoSize = true;
            this.lblFilterClear.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterClear.Location = new System.Drawing.Point(889, 49);
            this.lblFilterClear.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilterClear.Name = "lblFilterClear";
            this.lblFilterClear.Size = new System.Drawing.Size(45, 26);
            this.lblFilterClear.TabIndex = 19;
            this.lblFilterClear.Text = "Clear";
            this.lblFilterClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblFilterSearch
            // 
            this.lblFilterSearch.AutoSize = true;
            this.lblFilterSearch.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterSearch.Location = new System.Drawing.Point(776, 49);
            this.lblFilterSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFilterSearch.Name = "lblFilterSearch";
            this.lblFilterSearch.Size = new System.Drawing.Size(55, 26);
            this.lblFilterSearch.TabIndex = 18;
            this.lblFilterSearch.Text = "Search";
            this.lblFilterSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackgroundImage = global::EMR_Win.Properties.Resources.Clear_Filter_Icon;
            this.btnClear.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClear.Location = new System.Drawing.Point(842, 43);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(40, 37);
            this.btnClear.TabIndex = 17;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackgroundImage = global::EMR_Win.Properties.Resources.SearchBlueRoundCorner;
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSearch.Location = new System.Drawing.Point(731, 43);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(40, 37);
            this.btnSearch.TabIndex = 16;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnAddAppointment
            // 
            this.btnAddAppointment.BackgroundImage = global::EMR_Win.Properties.Resources.AddForm;
            this.btnAddAppointment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAddAppointment.Location = new System.Drawing.Point(1120, 43);
            this.btnAddAppointment.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnAddAppointment.Name = "btnAddAppointment";
            this.btnAddAppointment.Size = new System.Drawing.Size(40, 37);
            this.btnAddAppointment.TabIndex = 15;
            this.btnAddAppointment.UseVisualStyleBackColor = true;
            this.btnAddAppointment.Click += new System.EventHandler(this.btnAddAppointment_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(368, 50);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(75, 26);
            this.lblSearch.TabIndex = 4;
            this.lblSearch.Text = "Keyword :";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(435, 43);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(276, 33);
            this.txtSearch.TabIndex = 5;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(224)))), ((int)(((byte)(223)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAppointments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.AppID,
            this.PatientID,
            this.AppDate,
            this.AppTime,
            this.RegNo,
            this.PatientName,
            this.colAppAge,
            this.DoctorID,
            this.DentalDiagID,
            this.DentalProcID,
            this.ContactNo,
            this.ContactEmail,
            this.Remark});
            this.dgvAppointments.Location = new System.Drawing.Point(20, 103);
            this.dgvAppointments.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAppointments.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(961, 714);
            this.dgvAppointments.TabIndex = 6;
            this.dgvAppointments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellDoubleClick);
            // 
            // AppID
            // 
            this.AppID.DataPropertyName = "AppID";
            this.AppID.HeaderText = "AppID";
            this.AppID.Name = "AppID";
            this.AppID.ReadOnly = true;
            this.AppID.Visible = false;
            // 
            // PatientID
            // 
            this.PatientID.DataPropertyName = "PatientID";
            this.PatientID.HeaderText = "PatientID";
            this.PatientID.Name = "PatientID";
            this.PatientID.ReadOnly = true;
            this.PatientID.Visible = false;
            // 
            // AppDate
            // 
            this.AppDate.DataPropertyName = "AppDate";
            this.AppDate.HeaderText = "Date";
            this.AppDate.Name = "AppDate";
            this.AppDate.ReadOnly = true;
            // 
            // AppTime
            // 
            this.AppTime.DataPropertyName = "AppTime";
            this.AppTime.HeaderText = "Time";
            this.AppTime.Name = "AppTime";
            this.AppTime.ReadOnly = true;
            // 
            // RegNo
            // 
            this.RegNo.DataPropertyName = "RegNo";
            this.RegNo.HeaderText = "Reg No.";
            this.RegNo.Name = "RegNo";
            this.RegNo.ReadOnly = true;
            // 
            // PatientName
            // 
            this.PatientName.DataPropertyName = "PatientName";
            this.PatientName.HeaderText = "Name";
            this.PatientName.Name = "PatientName";
            this.PatientName.ReadOnly = true;
            // 
            // colAppAge
            // 
            this.colAppAge.DataPropertyName = "Age";
            this.colAppAge.HeaderText = "Age";
            this.colAppAge.Name = "colAppAge";
            this.colAppAge.ReadOnly = true;
            // 
            // DoctorID
            // 
            this.DoctorID.DataPropertyName = "DoctorID";
            this.DoctorID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.DoctorID.HeaderText = "Doctor";
            this.DoctorID.Name = "DoctorID";
            this.DoctorID.ReadOnly = true;
            // 
            // DentalDiagID
            // 
            this.DentalDiagID.DataPropertyName = "DentalDiagID";
            this.DentalDiagID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.DentalDiagID.HeaderText = "Diagnosis";
            this.DentalDiagID.Name = "DentalDiagID";
            this.DentalDiagID.ReadOnly = true;
            // 
            // DentalProcID
            // 
            this.DentalProcID.DataPropertyName = "DentalProcID";
            this.DentalProcID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.DentalProcID.HeaderText = "Procedure";
            this.DentalProcID.Name = "DentalProcID";
            this.DentalProcID.ReadOnly = true;
            // 
            // ContactNo
            // 
            this.ContactNo.DataPropertyName = "ContactNo";
            this.ContactNo.HeaderText = "Phone";
            this.ContactNo.Name = "ContactNo";
            this.ContactNo.ReadOnly = true;
            // 
            // ContactEmail
            // 
            this.ContactEmail.DataPropertyName = "ContactEmail";
            this.ContactEmail.HeaderText = "Email";
            this.ContactEmail.Name = "ContactEmail";
            this.ContactEmail.ReadOnly = true;
            // 
            // Remark
            // 
            this.Remark.DataPropertyName = "Remark";
            this.Remark.HeaderText = "Remark";
            this.Remark.Name = "Remark";
            this.Remark.ReadOnly = true;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(84)))), ((int)(((byte)(124)))));
            this.label1.Location = new System.Drawing.Point(14, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(276, 38);
            this.label1.TabIndex = 127;
            this.label1.Text = "Appointment Calendar";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip1.SetToolTip(this.label1, "Dbl Click To Current Month");
            // 
            // pnlTopFilter
            // 
            this.pnlTopFilter.Controls.Add(this.label1);
            this.pnlTopFilter.Controls.Add(this.lbGolfClub);
            this.pnlTopFilter.Controls.Add(this.cboDoctor);
            this.pnlTopFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlTopFilter.Name = "pnlTopFilter";
            this.pnlTopFilter.Size = new System.Drawing.Size(1350, 65);
            this.pnlTopFilter.TabIndex = 17;
            // 
            // lbGolfClub
            // 
            this.lbGolfClub.AutoSize = true;
            this.lbGolfClub.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGolfClub.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lbGolfClub.Location = new System.Drawing.Point(368, 18);
            this.lbGolfClub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbGolfClub.Name = "lbGolfClub";
            this.lbGolfClub.Size = new System.Drawing.Size(58, 27);
            this.lbGolfClub.TabIndex = 22;
            this.lbGolfClub.Text = "Doctor";
            this.lbGolfClub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cboDoctor
            // 
            this.cboDoctor.BackColor = System.Drawing.Color.White;
            this.cboDoctor.DropDownHeight = 217;
            this.cboDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoctor.DropDownWidth = 121;
            this.cboDoctor.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDoctor.ForeColor = System.Drawing.Color.Black;
            this.cboDoctor.FormattingEnabled = true;
            this.cboDoctor.IntegralHeight = false;
            this.cboDoctor.ItemHeight = 27;
            this.cboDoctor.Location = new System.Drawing.Point(434, 15);
            this.cboDoctor.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboDoctor.MaxDropDownItems = 5;
            this.cboDoctor.Name = "cboDoctor";
            this.cboDoctor.Size = new System.Drawing.Size(277, 35);
            this.cboDoctor.TabIndex = 21;
            this.cboDoctor.SelectedValueChanged += new System.EventHandler(this.cboDoctor_SelectedValueChanged);
            // 
            // Appointment_Calendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1350, 935);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.pnlTopFilter);
            this.Font = new System.Drawing.Font("Pyidaungsu", 12F);
            this.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.Name = "Appointment_Calendar";
            this.Text = "Appointment Calendar";
            this.Load += new System.EventHandler(this.Appointment_Calendar_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelByCalendar.ResumeLayout(false);
            this.panelBodyFill.ResumeLayout(false);
            this.panelBodyTop.ResumeLayout(false);
            this.panelBodyTop.PerformLayout();
            this.panelByList.ResumeLayout(false);
            this.panelByList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.pnlTopFilter.ResumeLayout(false);
            this.pnlTopFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label lbSunday;
        private System.Windows.Forms.Label lbMonday;
        private System.Windows.Forms.Label lbTuesday;
        private System.Windows.Forms.Label lbFriday;
        private System.Windows.Forms.Label lbThursday;
        private System.Windows.Forms.Label lbWednesday;
        private System.Windows.Forms.Label lbSaturday;
        private System.Windows.Forms.Label lbMonth;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelBodyFill;
        private System.Windows.Forms.Panel panelBodyTop;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel pnlTopFilter;
        private System.Windows.Forms.Label lbGolfClub;
        private System.Windows.Forms.ComboBox cboDoctor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdoByList;
        private System.Windows.Forms.RadioButton rdoByCalendar;
        private System.Windows.Forms.Panel panelByCalendar;
        private System.Windows.Forms.Panel panelByList;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Button btnAddAppointment;
        private System.Windows.Forms.Label lblAdd;
        private System.Windows.Forms.Label lblFilterClear;
        private System.Windows.Forms.Label lblFilterSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn AppID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PatientID;
        private System.Windows.Forms.DataGridViewTextBoxColumn AppDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn AppTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn RegNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn PatientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppAge;
        private System.Windows.Forms.DataGridViewComboBoxColumn DoctorID;
        private System.Windows.Forms.DataGridViewComboBoxColumn DentalDiagID;
        private System.Windows.Forms.DataGridViewComboBoxColumn DentalProcID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContactEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remark;
    }
}