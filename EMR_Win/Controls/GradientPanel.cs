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
            set { _color1 = value; Invalidate(true); }
        }

        [Category("Custom Properties")]
        public Color Color2
        {
            get => _color2;
            set { _color2 = value; Invalidate(true); }
        }

        [Category("Custom Properties")]
        public float Angle
        {
            get => _angle;
            set { _angle = value; Invalidate(true); }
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
            if (this.ClientRectangle.Width <= 0 || this.ClientRectangle.Height <= 0 ||
                e.ClipRectangle.Width <= 0 || e.ClipRectangle.Height <= 0)
            {
                base.OnPaintBackground(e);
                return;
            }

            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                _color1,
                _color2,
                _angle))
            {
                e.Graphics.SmoothingMode = SmoothingMode.HighSpeed;
                e.Graphics.FillRectangle(brush, e.ClipRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }

        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            this.Invalidate(true);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (this.AutoScroll && (this.VerticalScroll.Visible || this.HorizontalScroll.Visible))
            {
                this.Invalidate(true);
            }
        }
    }
}