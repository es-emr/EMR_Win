using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace EMR_Win.UI
{
    public partial class Signature_Canvas : Form
    {
        private Point currentPoint;
        private bool isMouseDown = false;
        private Bitmap drawingBitmap;
        private readonly string savePath = @"C:\EMR\TMP\sign_001.bmp";

        public Signature_Canvas()
        {
            InitializeComponent();

            if (!Directory.Exists(@"C:\EMR\TMP"))
            {
                Directory.CreateDirectory(@"C:\EMR\TMP");
            }
        }

        private void Signature_Canvas_Load(object sender, EventArgs e)
        {
            InitializeCanvas();
        }

        private void InitializeCanvas()
        {
            if (drawingBitmap != null)
            {
                drawingBitmap.Dispose();
            }

            int width = canvas_signature.Width > 0 ? canvas_signature.Width : 784;
            int height = canvas_signature.Height > 0 ? canvas_signature.Height : 451;

            drawingBitmap = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(drawingBitmap))
            {
                g.Clear(Color.White);
            }

            canvas_signature.Image = drawingBitmap;
        }

        private void canvas1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isMouseDown = true;
                currentPoint = e.Location;
            }
        }

        private void canvas1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMouseDown && e.Button == MouseButtons.Left && drawingBitmap != null)
            {
                using (Graphics g = Graphics.FromImage(drawingBitmap))
                using (Pen pen = new Pen(SystemColors.WindowFrame, 10f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    g.DrawLine(pen, currentPoint, e.Location);
                }

                currentPoint = e.Location;
                canvas_signature.Invalidate();
            }
        }

        private void canvas1_MouseUp(object sender, MouseEventArgs e)
        {
            isMouseDown = false;
        }

        private void CanvasToBitmap()
        {
            if (drawingBitmap == null) return;

            // Save as BMP (matching the .bmp extension).
            // If your downstream code specifically expects JPEG bytes in a .bmp file
            // like the original WPF JpegBitmapEncoder, change ImageFormat.Bmp to ImageFormat.Jpeg.
            drawingBitmap.Save(savePath, ImageFormat.Bmp);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (drawingBitmap != null)
            {
                using (Graphics g = Graphics.FromImage(drawingBitmap))
                {
                    g.Clear(Color.White);
                }
                canvas_signature.Invalidate();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CanvasToBitmap();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Signature_Canvas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (drawingBitmap != null)
            {
                canvas_signature.Image = null;
                drawingBitmap.Dispose();
                drawingBitmap = null;
            }
        }
    }
}