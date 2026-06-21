using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PolymorphicCombatArena.Controls
{
    public class ModernProgressBar : UserControl
    {
        private int _value = 100;
        private int _maximum = 100;

        public int Value
        {
            get => _value;
            set
            {
                _value = Math.Max(0, Math.Min(_maximum, value));
                Invalidate();
            }
        }

        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = Math.Max(1, value);
                _value = Math.Min(_value, _maximum);
                Invalidate();
            }
        }

        public Color StartColor { get; set; } = Color.FromArgb(0, 230, 118); // Neon Green
        public Color EndColor { get; set; } = Color.FromArgb(0, 176, 255);   // Neon Blue
        public Color CustomBackColor { get; set; } = Color.FromArgb(35, 35, 40);
        public string TextPrefix { get; set; } = "HP: ";

        public ModernProgressBar()
        {
            DoubleBuffered = true;
            Size = new Size(150, 18);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw Background Track
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int radius = Math.Min(4, Height / 2 - 1);
            using (GraphicsPath trackPath = GetRoundedRectPath(rect, radius))
            {
                using (Brush trackBrush = new SolidBrush(CustomBackColor))
                {
                    g.FillPath(trackBrush, trackPath);
                }
                using (Pen trackPen = new Pen(Color.FromArgb(50, 50, 55), 1))
                {
                    g.DrawPath(trackPen, trackPath);
                }
            }

            // Draw Progress Fill
            float percentage = (float)Value / Maximum;
            if (percentage > 0.01f)
            {
                int fillWidth = (int)(rect.Width * percentage);
                Rectangle fillRect = new Rectangle(0, 0, fillWidth, Height - 1);
                
                using (GraphicsPath fillPath = GetRoundedRectPath(fillRect, radius))
                {
                    // Draw nice linear gradient
                    using (LinearGradientBrush fillBrush = new LinearGradientBrush(
                        rect, StartColor, EndColor, LinearGradientMode.Horizontal))
                    {
                        g.FillPath(fillBrush, fillPath);
                    }
                }
            }

            // Draw Centered Text (e.g. "HP: 75/100")
            string text = $"{TextPrefix}{Value}/{Maximum}";
            using (Font font = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                SizeF textSize = g.MeasureString(text, font);
                PointF textPoint = new PointF(
                    (Width - textSize.Width) / 2f,
                    (Height - textSize.Height) / 2f - 0.5f
                );

                // Subtle text shadow/halo for legibility
                using (Brush shadowBrush = new SolidBrush(Color.FromArgb(150, 10, 10, 15)))
                {
                    g.DrawString(text, font, shadowBrush, textPoint.X + 1, textPoint.Y + 1);
                }

                using (Brush textBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(text, font, textBrush, textPoint);
                }
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            if (radius <= 0 || rect.Width <= diameter)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
