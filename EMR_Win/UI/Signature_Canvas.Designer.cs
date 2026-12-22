namespace EMR_Win.UI
{
    partial class Signature_Canvas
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
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtAdmissionID = new System.Windows.Forms.TextBox();
            this.txtRegNo = new System.Windows.Forms.TextBox();
            this.txtUCode = new System.Windows.Forms.TextBox();
            this.txtPatientID = new System.Windows.Forms.TextBox();
            this.canvas_signature = new System.Windows.Forms.PictureBox();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.canvas_signature)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.btnAdd);
            this.pnlBottom.Controls.Add(this.btnClear);
            this.pnlBottom.Controls.Add(this.btnClose);
            this.pnlBottom.Controls.Add(this.txtDocID);
            this.pnlBottom.Controls.Add(this.txtAdmissionID);
            this.pnlBottom.Controls.Add(this.txtRegNo);
            this.pnlBottom.Controls.Add(this.txtUCode);
            this.pnlBottom.Controls.Add(this.txtPatientID);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 489);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(746, 114);
            this.pnlBottom.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(614, 34);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(93, 43);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "&Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(417, 34);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(93, 43);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clea&r";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Font = new System.Drawing.Font("Pyidaungsu", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(218, 34);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(93, 43);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "&Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(13, 49);
            this.txtDocID.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(132, 33);
            this.txtDocID.TabIndex = 4;
            this.txtDocID.Visible = false;
            // 
            // txtAdmissionID
            // 
            this.txtAdmissionID.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdmissionID.Location = new System.Drawing.Point(13, 12);
            this.txtAdmissionID.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtAdmissionID.Name = "txtAdmissionID";
            this.txtAdmissionID.Size = new System.Drawing.Size(132, 35);
            this.txtAdmissionID.TabIndex = 3;
            this.txtAdmissionID.Visible = false;
            // 
            // txtRegNo
            // 
            this.txtRegNo.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegNo.Location = new System.Drawing.Point(13, 12);
            this.txtRegNo.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtRegNo.Name = "txtRegNo";
            this.txtRegNo.Size = new System.Drawing.Size(132, 35);
            this.txtRegNo.TabIndex = 2;
            this.txtRegNo.Visible = false;
            // 
            // txtUCode
            // 
            this.txtUCode.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUCode.Location = new System.Drawing.Point(13, 12);
            this.txtUCode.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtUCode.Name = "txtUCode";
            this.txtUCode.Size = new System.Drawing.Size(132, 35);
            this.txtUCode.TabIndex = 1;
            this.txtUCode.Visible = false;
            // 
            // txtPatientID
            // 
            this.txtPatientID.Font = new System.Drawing.Font("Pyidaungsu", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(13, 12);
            this.txtPatientID.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.Size = new System.Drawing.Size(132, 35);
            this.txtPatientID.TabIndex = 0;
            this.txtPatientID.Visible = false;
            // 
            // canvas_signature
            // 
            this.canvas_signature.BackColor = System.Drawing.Color.White;
            this.canvas_signature.Cursor = System.Windows.Forms.Cursors.Cross;
            this.canvas_signature.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvas_signature.Location = new System.Drawing.Point(0, 0);
            this.canvas_signature.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.canvas_signature.Name = "canvas_signature";
            this.canvas_signature.Size = new System.Drawing.Size(746, 489);
            this.canvas_signature.TabIndex = 1;
            this.canvas_signature.TabStop = false;
            this.canvas_signature.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvas1_MouseDown);
            this.canvas_signature.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvas1_MouseMove);
            this.canvas_signature.MouseUp += new System.Windows.Forms.MouseEventHandler(this.canvas1_MouseUp);
            // 
            // Signature_Canvas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 26F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(746, 603);
            this.Controls.Add(this.canvas_signature);
            this.Controls.Add(this.pnlBottom);
            this.Font = new System.Drawing.Font("Pyidaungsu", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "Signature_Canvas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Signature Canvas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Signature_Canvas_FormClosing);
            this.Load += new System.EventHandler(this.Signature_Canvas_Load);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.canvas_signature)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.PictureBox canvas_signature;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClose;

        // Public so calling forms can access them directly just like WPF x:Name controls
        public System.Windows.Forms.TextBox txtPatientID;
        public System.Windows.Forms.TextBox txtUCode;
        public System.Windows.Forms.TextBox txtRegNo;
        public System.Windows.Forms.TextBox txtAdmissionID;
        public System.Windows.Forms.TextBox txtDocID;
    }
}