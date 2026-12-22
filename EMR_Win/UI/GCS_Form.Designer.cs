namespace EMR_Win.UI
{
    partial class GCS_Form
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
            this.grpEye = new System.Windows.Forms.GroupBox();
            this.rdoEye1 = new System.Windows.Forms.RadioButton();
            this.rdoEye2 = new System.Windows.Forms.RadioButton();
            this.rdoEye3 = new System.Windows.Forms.RadioButton();
            this.rdoEye4 = new System.Windows.Forms.RadioButton();

            this.grpVerbal = new System.Windows.Forms.GroupBox();
            this.rdoVerbal1 = new System.Windows.Forms.RadioButton();
            this.rdoVerbal2 = new System.Windows.Forms.RadioButton();
            this.rdoVerbal3 = new System.Windows.Forms.RadioButton();
            this.rdoVerbal4 = new System.Windows.Forms.RadioButton();
            this.rdoVerbal5 = new System.Windows.Forms.RadioButton();

            this.grpMotor = new System.Windows.Forms.GroupBox();
            this.rdoMotor1 = new System.Windows.Forms.RadioButton();
            this.rdoMotor2 = new System.Windows.Forms.RadioButton();
            this.rdoMotor3 = new System.Windows.Forms.RadioButton();
            this.rdoMotor4 = new System.Windows.Forms.RadioButton();
            this.rdoMotor5 = new System.Windows.Forms.RadioButton();
            this.rdoMotor6 = new System.Windows.Forms.RadioButton();

            this.lblTotal = new System.Windows.Forms.Label();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.grpEye.SuspendLayout();
            this.grpVerbal.SuspendLayout();
            this.grpMotor.SuspendLayout();
            this.SuspendLayout();

            // 
            // grpEye
            // 
            this.grpEye.Controls.Add(this.rdoEye4);
            this.grpEye.Controls.Add(this.rdoEye3);
            this.grpEye.Controls.Add(this.rdoEye2);
            this.grpEye.Controls.Add(this.rdoEye1);
            this.grpEye.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpEye.ForeColor = System.Drawing.Color.Green;
            this.grpEye.Location = new System.Drawing.Point(15, 15);
            this.grpEye.Name = "grpEye";
            this.grpEye.Size = new System.Drawing.Size(235, 250);
            this.grpEye.TabIndex = 0;
            this.grpEye.TabStop = false;
            this.grpEye.Text = "Eye Opening (E)";

            // rdoEye4
            this.rdoEye4.AutoSize = true;
            this.rdoEye4.Checked = true;
            this.rdoEye4.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoEye4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoEye4.Location = new System.Drawing.Point(14, 34);
            this.rdoEye4.Name = "rdoEye4";
            this.rdoEye4.Tag = "4";
            this.rdoEye4.Text = "4 - Spontaneous";
            this.rdoEye4.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoEye3
            this.rdoEye3.AutoSize = true;
            this.rdoEye3.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoEye3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoEye3.Location = new System.Drawing.Point(14, 68);
            this.rdoEye3.Name = "rdoEye3";
            this.rdoEye3.Tag = "3";
            this.rdoEye3.Text = "3 - To Speech";
            this.rdoEye3.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoEye2
            this.rdoEye2.AutoSize = true;
            this.rdoEye2.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoEye2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoEye2.Location = new System.Drawing.Point(14, 102);
            this.rdoEye2.Name = "rdoEye2";
            this.rdoEye2.Tag = "2";
            this.rdoEye2.Text = "2 - To Pain";
            this.rdoEye2.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoEye1
            this.rdoEye1.AutoSize = true;
            this.rdoEye1.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoEye1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoEye1.Location = new System.Drawing.Point(14, 136);
            this.rdoEye1.Name = "rdoEye1";
            this.rdoEye1.Tag = "1";
            this.rdoEye1.Text = "1 - None";
            this.rdoEye1.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // 
            // grpVerbal
            // 
            this.grpVerbal.Controls.Add(this.rdoVerbal5);
            this.grpVerbal.Controls.Add(this.rdoVerbal4);
            this.grpVerbal.Controls.Add(this.rdoVerbal3);
            this.grpVerbal.Controls.Add(this.rdoVerbal2);
            this.grpVerbal.Controls.Add(this.rdoVerbal1);
            this.grpVerbal.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpVerbal.ForeColor = System.Drawing.Color.Green;
            this.grpVerbal.Location = new System.Drawing.Point(262, 15);
            this.grpVerbal.Name = "grpVerbal";
            this.grpVerbal.Size = new System.Drawing.Size(250, 250);
            this.grpVerbal.TabIndex = 1;
            this.grpVerbal.TabStop = false;
            this.grpVerbal.Text = "Verbal Response (V)";

            // rdoVerbal5
            this.rdoVerbal5.AutoSize = true;
            this.rdoVerbal5.Checked = true;
            this.rdoVerbal5.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoVerbal5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoVerbal5.Location = new System.Drawing.Point(14, 34);
            this.rdoVerbal5.Name = "rdoVerbal5";
            this.rdoVerbal5.Tag = "5";
            this.rdoVerbal5.Text = "5 - Oriented";
            this.rdoVerbal5.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoVerbal4
            this.rdoVerbal4.AutoSize = true;
            this.rdoVerbal4.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoVerbal4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoVerbal4.Location = new System.Drawing.Point(14, 68);
            this.rdoVerbal4.Name = "rdoVerbal4";
            this.rdoVerbal4.Tag = "4";
            this.rdoVerbal4.Text = "4 - Confused";
            this.rdoVerbal4.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoVerbal3
            this.rdoVerbal3.AutoSize = true;
            this.rdoVerbal3.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoVerbal3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoVerbal3.Location = new System.Drawing.Point(14, 102);
            this.rdoVerbal3.Name = "rdoVerbal3";
            this.rdoVerbal3.Tag = "3";
            this.rdoVerbal3.Text = "3 - Inappropriate Words";
            this.rdoVerbal3.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoVerbal2
            this.rdoVerbal2.AutoSize = true;
            this.rdoVerbal2.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoVerbal2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoVerbal2.Location = new System.Drawing.Point(14, 136);
            this.rdoVerbal2.Name = "rdoVerbal2";
            this.rdoVerbal2.Tag = "2";
            this.rdoVerbal2.Text = "2 - Incomprehensible Sounds";
            this.rdoVerbal2.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoVerbal1
            this.rdoVerbal1.AutoSize = true;
            this.rdoVerbal1.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoVerbal1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoVerbal1.Location = new System.Drawing.Point(14, 170);
            this.rdoVerbal1.Name = "rdoVerbal1";
            this.rdoVerbal1.Tag = "1";
            this.rdoVerbal1.Text = "1 - None";
            this.rdoVerbal1.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // 
            // grpMotor
            // 
            this.grpMotor.Controls.Add(this.rdoMotor6);
            this.grpMotor.Controls.Add(this.rdoMotor5);
            this.grpMotor.Controls.Add(this.rdoMotor4);
            this.grpMotor.Controls.Add(this.rdoMotor3);
            this.grpMotor.Controls.Add(this.rdoMotor2);
            this.grpMotor.Controls.Add(this.rdoMotor1);
            this.grpMotor.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpMotor.ForeColor = System.Drawing.Color.Green;
            this.grpMotor.Location = new System.Drawing.Point(524, 15);
            this.grpMotor.Name = "grpMotor";
            this.grpMotor.Size = new System.Drawing.Size(255, 250);
            this.grpMotor.TabIndex = 2;
            this.grpMotor.TabStop = false;
            this.grpMotor.Text = "Motor Response (M)";

            // rdoMotor6
            this.rdoMotor6.AutoSize = true;
            this.rdoMotor6.Checked = true;
            this.rdoMotor6.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoMotor6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoMotor6.Location = new System.Drawing.Point(14, 34);
            this.rdoMotor6.Name = "rdoMotor6";
            this.rdoMotor6.Tag = "6";
            this.rdoMotor6.Text = "6 - Obeys Commands";
            this.rdoMotor6.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoMotor5
            this.rdoMotor5.AutoSize = true;
            this.rdoMotor5.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoMotor5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoMotor5.Location = new System.Drawing.Point(14, 68);
            this.rdoMotor5.Name = "rdoMotor5";
            this.rdoMotor5.Tag = "5";
            this.rdoMotor5.Text = "5 - Localizes Pain";
            this.rdoMotor5.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoMotor4
            this.rdoMotor4.AutoSize = true;
            this.rdoMotor4.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoMotor4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoMotor4.Location = new System.Drawing.Point(14, 102);
            this.rdoMotor4.Name = "rdoMotor4";
            this.rdoMotor4.Tag = "4";
            this.rdoMotor4.Text = "4 - Withdraws from Pain";
            this.rdoMotor4.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoMotor3
            this.rdoMotor3.AutoSize = true;
            this.rdoMotor3.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoMotor3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoMotor3.Location = new System.Drawing.Point(14, 136);
            this.rdoMotor3.Name = "rdoMotor3";
            this.rdoMotor3.Tag = "3";
            this.rdoMotor3.Text = "3 - Abnormal Flexion";
            this.rdoMotor3.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoMotor2
            this.rdoMotor2.AutoSize = true;
            this.rdoMotor2.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoMotor2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoMotor2.Location = new System.Drawing.Point(14, 170);
            this.rdoMotor2.Name = "rdoMotor2";
            this.rdoMotor2.Tag = "2";
            this.rdoMotor2.Text = "2 - Abnormal Extension";
            this.rdoMotor2.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // rdoMotor1
            this.rdoMotor1.AutoSize = true;
            this.rdoMotor1.Font = new System.Drawing.Font("Pyidaungsu", 9.5F);
            this.rdoMotor1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rdoMotor1.Location = new System.Drawing.Point(14, 204);
            this.rdoMotor1.Name = "rdoMotor1";
            this.rdoMotor1.Tag = "1";
            this.rdoMotor1.Text = "1 - None";
            this.rdoMotor1.CheckedChanged += new System.EventHandler(this.Score_CheckedChanged);

            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Pyidaungsu", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotal.Location = new System.Drawing.Point(18, 286);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total GCS : 15 / 15  (E4 V5 M6) - Normal";

            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.SteelBlue;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(585, 280);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(92, 36);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);

            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(687, 280);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(92, 36);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // frmGCS
            // 
            this.AcceptButton = this.btnOK;
            this.BackColor = System.Drawing.Color.Azure;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(794, 332);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.grpMotor);
            this.Controls.Add(this.grpVerbal);
            this.Controls.Add(this.grpEye);
            this.Font = new System.Drawing.Font("Pyidaungsu", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmGCS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Glasgow Coma Scale (GCS)";
            this.grpEye.ResumeLayout(false);
            this.grpEye.PerformLayout();
            this.grpVerbal.ResumeLayout(false);
            this.grpVerbal.PerformLayout();
            this.grpMotor.ResumeLayout(false);
            this.grpMotor.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpEye;
        private System.Windows.Forms.RadioButton rdoEye4;
        private System.Windows.Forms.RadioButton rdoEye3;
        private System.Windows.Forms.RadioButton rdoEye2;
        private System.Windows.Forms.RadioButton rdoEye1;

        private System.Windows.Forms.GroupBox grpVerbal;
        private System.Windows.Forms.RadioButton rdoVerbal5;
        private System.Windows.Forms.RadioButton rdoVerbal4;
        private System.Windows.Forms.RadioButton rdoVerbal3;
        private System.Windows.Forms.RadioButton rdoVerbal2;
        private System.Windows.Forms.RadioButton rdoVerbal1;

        private System.Windows.Forms.GroupBox grpMotor;
        private System.Windows.Forms.RadioButton rdoMotor6;
        private System.Windows.Forms.RadioButton rdoMotor5;
        private System.Windows.Forms.RadioButton rdoMotor4;
        private System.Windows.Forms.RadioButton rdoMotor3;
        private System.Windows.Forms.RadioButton rdoMotor2;
        private System.Windows.Forms.RadioButton rdoMotor1;

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}