using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EMR_Win.Controls
{
    public class GradientPanel : Panel
    {
        private Color _color1 = Color.White;
        private Color _color2 = Color.White;
        private float _angle = 90f;

        [Category("Custom Properties")]
        public Color Color1
        {
            get => _color1;
            set { _color1 = value; Invalidate(); }
        }

        [Category("Custom Properties")]
        public Color Color2
        {
            get => _color2;
            set { _color2 = value; Invalidate(); }
        }

        [Category("Custom Properties")]
        public float Angle
        {
            get => _angle;
            set { _angle = value; Invalidate(); }
        }

        public GradientPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Do nothing here to prevent white flicker before OnPaint runs
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.ClientRectangle.Width <= 0 || this.ClientRectangle.Height <= 0)
            {
                base.OnPaint(e);
                return;
            }

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                _color1,
                _color2,
                _angle))
            {
                e.Graphics.SmoothingMode = SmoothingMode.HighSpeed;
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }

            base.OnPaint(e);
        }
    }
}