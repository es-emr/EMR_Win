using EMR_Win.Controls;

namespace EMR_Win.UI
{
    partial class frmMedicalRecordGI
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
            this.panelTop = new EMR_Win.Controls.GradientPanel();
            this.panelBody = new EMR_Win.Controls.GradientPanel();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1775, 77);
            this.panelTop.TabIndex = 0;
            // 
            // panelBody
            // 
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 77);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1775, 729);
            this.panelBody.TabIndex = 1;
            // 
            // frmMedicalRecordGI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1775, 806);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelTop);
            this.Name = "frmMedicalRecordGI";
            this.Text = "Medical Record";
            this.Load += new System.EventHandler(this.frmMedicalRecordGI_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private GradientPanel panelTop;
        private GradientPanel panelBody;
    }
}