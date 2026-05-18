
namespace EMR_Win
{
    partial class ucDay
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbRInfo = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbTInfo = new System.Windows.Forms.Label();
            this.lbRID = new System.Windows.Forms.Label();
            this.lbTID = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lbRInfo);
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.lbTInfo);
            this.panel1.Controls.Add(this.lbRID);
            this.panel1.Controls.Add(this.lbTID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(150, 78);
            this.panel1.TabIndex = 0;
            this.panel1.Click += new System.EventHandler(this.panel1_Click);
            this.panel1.DoubleClick += new System.EventHandler(this.panel1_DoubleClick);
            // 
            // lbRInfo
            // 
            this.lbRInfo.BackColor = System.Drawing.Color.Transparent;
            this.lbRInfo.Font = new System.Drawing.Font("Pyidaungsu", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRInfo.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lbRInfo.Location = new System.Drawing.Point(12, 56);
            this.lbRInfo.Name = "lbRInfo";
            this.lbRInfo.Size = new System.Drawing.Size(129, 22);
            this.lbRInfo.TabIndex = 3;
            this.lbRInfo.Text = "R";
            this.lbRInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbRInfo.Click += new System.EventHandler(this.panel1_Click);
            this.lbRInfo.DoubleClick += new System.EventHandler(this.panel1_DoubleClick);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(9, 13);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 1;
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(109, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "00";
            this.label1.Click += new System.EventHandler(this.panel1_Click);
            this.label1.DoubleClick += new System.EventHandler(this.panel1_DoubleClick);
            // 
            // lbTInfo
            // 
            this.lbTInfo.BackColor = System.Drawing.Color.Transparent;
            this.lbTInfo.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(84)))), ((int)(((byte)(124)))));
            this.lbTInfo.Location = new System.Drawing.Point(9, 29);
            this.lbTInfo.Name = "lbTInfo";
            this.lbTInfo.Size = new System.Drawing.Size(132, 27);
            this.lbTInfo.TabIndex = 2;
            this.lbTInfo.Text = "T";
            this.lbTInfo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbTInfo.Click += new System.EventHandler(this.panel1_Click);
            this.lbTInfo.DoubleClick += new System.EventHandler(this.panel1_DoubleClick);
            // 
            // lbRID
            // 
            this.lbRID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRID.Location = new System.Drawing.Point(55, 8);
            this.lbRID.Name = "lbRID";
            this.lbRID.Size = new System.Drawing.Size(31, 25);
            this.lbRID.TabIndex = 5;
            this.lbRID.Text = "RID";
            this.lbRID.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbRID.Click += new System.EventHandler(this.panel1_Click);
            this.lbRID.DoubleClick += new System.EventHandler(this.panel1_DoubleClick);
            // 
            // lbTID
            // 
            this.lbTID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTID.Location = new System.Drawing.Point(30, 8);
            this.lbTID.Name = "lbTID";
            this.lbTID.Size = new System.Drawing.Size(31, 25);
            this.lbTID.TabIndex = 4;
            this.lbTID.Text = "TID";
            this.lbTID.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lbTID.Click += new System.EventHandler(this.panel1_Click);
            this.lbTID.DoubleClick += new System.EventHandler(this.panel1_DoubleClick);
            // 
            // ucDay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Pyidaungsu", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ucDay";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(152, 80);
            this.Load += new System.EventHandler(this.ucDay_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbRInfo;
        private System.Windows.Forms.Label lbTInfo;
        private System.Windows.Forms.Label lbTID;
        private System.Windows.Forms.Label lbRID;
    }
}
