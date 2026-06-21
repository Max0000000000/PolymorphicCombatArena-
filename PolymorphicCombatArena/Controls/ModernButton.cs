using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PolymorphicCombatArena.Controls
{
    public class ModernButton : Button
    {
        private bool _isHovered = false;
        private bool _isPressed = false;

        public Color BorderColor { get; set; } = Color.FromArgb(0, 150, 255);
        public Color HoverBackColor { get; set; } = Color.FromArgb(45, 45, 50);
        public Color PressedBackColor { get; set; } = Color.FromArgb(60, 60, 65);
        public int BorderRadius { get; set; } = 6;

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(30, 30, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            Size = new Size(120, 35);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            _isPressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Determine active background color
            Color activeBgColor = BackColor;
            if (_isPressed)
            {
                activeBgColor = PressedBackColor;
            }
            else if (_isHovered)
            {
                activeBgColor = HoverBackColor;
            }

            // Create rounded path
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = GetRoundedRectPath(rect, BorderRadius))
            {
                // Fill Background
                using (Brush bgBrush = new SolidBrush(activeBgColor))
                {
                    g.FillPath(bgBrush, path);
                }

                // Draw Border
                Color activeBorderColor = _isHovered ? BorderColor : Color.FromArgb(60, 60, 65);
                using (Pen borderPen = new Pen(activeBorderColor, _isHovered ? 2f : 1.2f))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            // Draw Text
            TextRenderer.DrawText(
                g,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                Color.Transparent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            if (radius <= 0)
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
