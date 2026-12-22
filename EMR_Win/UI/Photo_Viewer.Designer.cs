
namespace EMR_Win.UI
{
    partial class Photo_Viewer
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
            this.imageSliderPhoto = new EMR_Win.ImageSlider();
            this.txtInterval = new System.Windows.Forms.TextBox();
            this.txtDocID = new System.Windows.Forms.TextBox();
            this.txtPhotoID = new System.Windows.Forms.TextBox();
            this.txtDesp = new System.Windows.Forms.TextBox();
            this.txtDocTypeID = new System.Windows.Forms.TextBox();
            this.txtPhotoIndex = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // imageSliderPhoto
            // 
            this.imageSliderPhoto.Animation = false;
            this.imageSliderPhoto.CaptionAnimationSpeed = 0;
            this.imageSliderPhoto.CaptionBackgrounColor = System.Drawing.Color.Black;
            this.imageSliderPhoto.CaptionHeight = 50;
            this.imageSliderPhoto.CaptionOpacity = 100;
            this.imageSliderPhoto.CaptionTextLeft = 20;
            this.imageSliderPhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imageSliderPhoto.Font = new System.Drawing.Font("Pyidaungsu", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.imageSliderPhoto.ForeColor = System.Drawing.Color.White;
            this.imageSliderPhoto.Location = new System.Drawing.Point(0, 0);
            this.imageSliderPhoto.Name = "imageSliderPhoto";
            this.imageSliderPhoto.Size = new System.Drawing.Size(800, 650);
            this.imageSliderPhoto.TabIndex = 60;
            // 
            // txtInterval
            // 
            this.txtInterval.Location = new System.Drawing.Point(12, 616);
            this.txtInterval.Name = "txtInterval";
            this.txtInterval.Size = new System.Drawing.Size(29, 22);
            this.txtInterval.TabIndex = 2;
            // 
            // txtDocID
            // 
            this.txtDocID.Location = new System.Drawing.Point(47, 616);
            this.txtDocID.Name = "txtDocID";
            this.txtDocID.Size = new System.Drawing.Size(29, 22);
            this.txtDocID.TabIndex = 3;
            // 
            // txtPhotoID
            // 
            this.txtPhotoID.Location = new System.Drawing.Point(82, 616);
            this.txtPhotoID.Name = "txtPhotoID";
            this.txtPhotoID.Size = new System.Drawing.Size(29, 22);
            this.txtPhotoID.TabIndex = 4;
            // 
            // txtDesp
            // 
            this.txtDesp.Location = new System.Drawing.Point(117, 616);
            this.txtDesp.Name = "txtDesp";
            this.txtDesp.Size = new System.Drawing.Size(29, 22);
            this.txtDesp.TabIndex = 5;
            // 
            // txtDocTypeID
            // 
            this.txtDocTypeID.Location = new System.Drawing.Point(152, 616);
            this.txtDocTypeID.Name = "txtDocTypeID";
            this.txtDocTypeID.Size = new System.Drawing.Size(29, 22);
            this.txtDocTypeID.TabIndex = 6;
            // 
            // txtPhotoIndex
            // 
            this.txtPhotoIndex.Location = new System.Drawing.Point(187, 616);
            this.txtPhotoIndex.Name = "txtPhotoIndex";
            this.txtPhotoIndex.Size = new System.Drawing.Size(29, 22);
            this.txtPhotoIndex.TabIndex = 7;
            // 
            // Photo_Viewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 650);
            this.Controls.Add(this.imageSliderPhoto);
            this.Name = "Photo_Viewer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Photo";
            this.Load += new System.EventHandler(this.Photo_Viewer_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ImageSlider imageSliderPhoto;
        private System.Windows.Forms.TextBox txtInterval;
        private System.Windows.Forms.TextBox txtDesp;
        private System.Windows.Forms.TextBox txtPhotoID;
        private System.Windows.Forms.TextBox txtDocID;
        private System.Windows.Forms.TextBox txtDocTypeID;
        private System.Windows.Forms.TextBox txtPhotoIndex;
    }
}