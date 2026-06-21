using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EMR_Win.Controls
{
    public class GradientPanel : Panel
    {
        public Color Color1 { get; set; } = Color.White;
        public Color Color2 { get; set; } = Color.White;

        // Gradient direction
        public float Angle { get; set; } = 90f;

        public GradientPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            try
            {
                base.OnPaintBackground(e);

                using (LinearGradientBrush brush =
                    new LinearGradientBrush(
                        this.ClientRectangle,
                        Color1,
                        Color2,
                        Angle))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            }
            catch(Exception ex)
            {

            }            
        }
    }
}
