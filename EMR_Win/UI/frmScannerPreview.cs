using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace EMR_Win.UI
{
    public partial class frmScannerPreview : Form
    {
        int paddingLeft = -5;
        int paddingRight = -80;
        int paddingTop = -5;
        int paddingBottom = 50;

        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource;

        public byte[] CapturedJpgBytes { get; private set; }
        public string CapturedFileName { get; private set; }

        public int CapturedDocTypeID { get; private set; }
        public string CapturedDescription { get; private set; }

        public frmScannerPreview()
        {
            InitializeComponent();

            this.Load += FrmScannerPreview_Load;
            this.FormClosing += FrmScannerPreview_FormClosing;
            this.btnCapture.Click += btnCapture_Click;
            this.btnClose.Click += (s, e) => this.Close();

            this.lblStatus.Click += (s, e) => ForceRefreshCamera();
            this.lblStatus.Cursor = Cursors.Hand;
        }

        private void FrmScannerPreview_Load(object sender, EventArgs e)
        {
            this.cboDocType.DataSource = UtilitySql.GetDataTable("Select Category_ID, CategoryDesp From Category Where IsNull(Active,0)<>0 Order By CategoryDesp", 0);
            this.cboDocType.ValueMember = "Category_ID";
            this.cboDocType.DisplayMember = "CategoryDesp";

            this.cboQuality.Items.Clear();
            this.cboQuality.Items.Add("Low Quality (Default)");
            this.cboQuality.Items.Add("Medium Quality");
            this.cboQuality.Items.Add("High Quality");
            this.cboQuality.SelectedIndex = 0;

            picPreview.BackColor = Color.Black;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;

            UtilitySystem.Sys_Top = paddingTop;
            UtilitySystem.Sys_Left = paddingLeft;
            UtilitySystem.Sys_Bottom = paddingBottom;
            UtilitySystem.Sys_Right = paddingRight;

            this.txtTop.Text = paddingTop.ToString();
            this.txtLeft.Text = paddingLeft.ToString();
            this.txtBottom.Text = paddingBottom.ToString();
            this.txtRight.Text = paddingRight.ToString();

            InitializeCamera();
        }

        private void InitializeCamera()
        {
            try
            {
                if (videoSource != null && videoSource.IsRunning)
                {
                    return;
                }

                videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (videoDevices.Count > 0)
                {
                    int selectedDeviceIndex = 0;
                    for (int i = 0; i < videoDevices.Count; i++)
                    {
                        if (videoDevices[i].Name.ToLower().Contains("czur") || videoDevices[i].Name.ToLower().Contains("et") || videoDevices[i].Name.ToLower().Contains("camera"))
                        {
                            selectedDeviceIndex = i;
                            break;
                        }
                    }

                    videoSource = new VideoCaptureDevice(videoDevices[selectedDeviceIndex].MonikerString);
                    videoSource.NewFrame += VideoSource_NewFrame;
                    videoSource.Start();

                    lblStatus.Text = "Live Preview Active";
                    btnCapture.Enabled = true;
                }
                else
                {
                    lblStatus.Text = "No Camera Found! (Click to Retry)";
                    btnCapture.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Camera Error: " + ex.Message;
                btnCapture.Enabled = false;
            }
        }

        private void ForceRefreshCamera()
        {
            try
            {
                if (videoSource != null)
                {
                    videoSource.NewFrame -= VideoSource_NewFrame;
                    if (videoSource.IsRunning)
                    {
                        videoSource.SignalToStop();
                    }
                    videoSource = null;
                }

                InitializeCamera();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Refresh Error: " + ex.Message;
            }
        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            try
            {
                Bitmap img = (Bitmap)eventArgs.Frame.Clone();
                this.Invoke(new Action(() => {
                    var old = picPreview.Image;
                    picPreview.Image = img;
                    old?.Dispose();
                }));
            }
            catch { }
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            btnCapture.Enabled = false;

            try
            {
                if (picPreview.Image != null)
                {
                    using (Bitmap bmp = new Bitmap(picPreview.Image))
                    {
                        Bitmap finalBmp = bmp;

                        if (chkAutoCrop != null && chkAutoCrop.Checked)
                        {
                            lblStatus.Text = "Auto-Cropping Document...";
                            finalBmp = CropDocumentEdges(bmp);
                        }
                        else
                        {
                            lblStatus.Text = "Capturing Normal Image...";
                        }

                        ProcessAndSaveImage(finalBmp);

                        if (finalBmp != bmp)
                        {
                            finalBmp.Dispose();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Preview ပုံရိပ် မရှိသေးပါ။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RestartLivePreview();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Capture Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestartLivePreview();
            }
        }

        private Bitmap CropDocumentEdges(Bitmap sourceBmp)
        {
            try
            {
                int width = sourceBmp.Width;
                int height = sourceBmp.Height;

                int minX = width, minY = height, maxX = 0, maxY = 0;
                int threshold = 90;

                for (int y = 0; y < height; y += 2)
                {
                    for (int x = 0; x < width; x += 2)
                    {
                        Color pixel = sourceBmp.GetPixel(x, y);
                        int brightness = (pixel.R + pixel.G + pixel.B) / 3;

                        if (brightness > threshold)
                        {
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }
                    }
                }

                if (minX >= maxX || minY >= maxY)
                {
                    return sourceBmp;
                }

                paddingLeft = Convert.ToInt32(this.txtLeft.Text);
                paddingRight = Convert.ToInt32(this.txtRight.Text);
                paddingTop = Convert.ToInt32(this.txtTop.Text);
                paddingBottom = Convert.ToInt32(this.txtBottom.Text);

                minX = Math.Max(0, minX - paddingLeft);
                minY = Math.Max(0, minY - paddingTop);
                maxX = Math.Min(width, maxX + paddingRight);
                maxY = Math.Min(height, maxY + paddingBottom);

                int cropWidth = maxX - minX;
                int cropHeight = maxY - minY;

                if (cropWidth < 100 || cropHeight < 100)
                {
                    return sourceBmp;
                }

                Rectangle cropRect = new Rectangle(minX, minY, cropWidth, cropHeight);
                Bitmap croppedBmp = new Bitmap(cropRect.Width, cropRect.Height);

                using (Graphics g = Graphics.FromImage(croppedBmp))
                {
                    g.DrawImage(sourceBmp, new Rectangle(0, 0, croppedBmp.Width, croppedBmp.Height), cropRect, GraphicsUnit.Pixel);
                }

                return croppedBmp;
            }
            catch
            {
                return sourceBmp;
            }
        }

        // --- ပုံအရွယ်အစားကို အချိုးကျ သေးပေးမည့် Method အသစ် ---
        private Bitmap ResizeImage(Bitmap image, int maxWidth)
        {
            if (image.Width <= maxWidth) return image;

            int newWidth = maxWidth;
            int newHeight = (int)(image.Height * ((float)newWidth / image.Width));

            Bitmap newImage = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            return newImage;
        }

        private void ProcessAndSaveImage(Bitmap bmp)
        {
            Bitmap processedBmp = bmp;

            // --- Quality ပေါ်မူတည်၍ ပုံအရွယ်အစား (Pixel Dimension) ကိုပါ ချုံ့ပေးမည် ---
            if (cboQuality.SelectedIndex == 0) // Low Quality
            {
                processedBmp = ResizeImage(bmp, 1200); // အကျယ် 1200px အထိ ချုံ့မည်
            }
            else if (cboQuality.SelectedIndex == 1) // Medium Quality
            {
                processedBmp = ResizeImage(bmp, 1800); // အကျယ် 1800px အထိ ချုံ့မည်
            }

            using (var msOut = new MemoryStream())
            {
                processedBmp.SetResolution(100, 100);
                var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                long qualityValue = 35L; // Low Quality အတွက် JPEG Compression ကိုပါ ထပ်လျှော့မည်

                if (cboQuality.SelectedIndex == 1) // Medium Quality
                {
                    qualityValue = 65L;
                }
                else if (cboQuality.SelectedIndex == 2) // High Quality
                {
                    qualityValue = 90L;
                }

                var encParams = new EncoderParameters(1);
                encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, qualityValue);

                processedBmp.Save(msOut, jpgEncoder, encParams);
                CapturedJpgBytes = msOut.ToArray();
            }

            // Memory Leak မဖြစ်စေရန် Resize လုပ်ထားသော Object ကို ဖျက်မည်
            if (processedBmp != bmp)
            {
                processedBmp.Dispose();
            }

            CapturedFileName = Guid.NewGuid() + ".jpg";
            CapturedDescription = !string.IsNullOrEmpty(txtDescription.Text) ? txtDescription.Text : CapturedFileName;
            CapturedDocTypeID = cboDocType.SelectedValue != null ? Convert.ToInt32(cboDocType.SelectedValue) : 106;

            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void RestartLivePreview()
        {
            btnCapture.Enabled = true;
            lblStatus.Text = "Live Preview Active";

            if (videoSource == null || !videoSource.IsRunning)
            {
                InitializeCamera();
            }
        }

        private void FrmScannerPreview_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource = null;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPaddingSetting_Click(object sender, EventArgs e)
        {
            UtilitySystem.Sys_Top = paddingTop;
            UtilitySystem.Sys_Left = paddingLeft;
            UtilitySystem.Sys_Bottom = paddingBottom;
            UtilitySystem.Sys_Right = paddingRight;

            Form frmPopup = new AutoCrop_Padding_Setting();
            frmPopup.ShowDialog();

            paddingTop = UtilitySystem.Sys_Top;
            paddingLeft = UtilitySystem.Sys_Left;
            paddingBottom = UtilitySystem.Sys_Bottom;
            paddingRight = UtilitySystem.Sys_Right;

            this.txtTop.Text = paddingTop.ToString();
            this.txtLeft.Text = paddingLeft.ToString();
            this.txtBottom.Text = paddingBottom.ToString();
            this.txtRight.Text = paddingRight.ToString();
        }
    }
}