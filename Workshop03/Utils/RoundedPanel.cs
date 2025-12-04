using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Workshop03.Utils
{
    public class RoundedPanel : Panel
    {
        // Properties
        private int borderRadius = 8;
        private Color borderColor = Color.Transparent;
        private int borderSize = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderSize
        {
            get => borderSize;
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }

        // Constructor
        public RoundedPanel()
        {
            this.BackColor = Color.White;
        }

        // Methods
        private static GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            GraphicsPath path = new();
            int diameter = radius * 2;

            // Ensure we don't exceed rectangle bounds
            if (diameter > rect.Width) diameter = rect.Width;
            if (diameter > rect.Height) diameter = rect.Height;

            // Top left arc
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            // Top right arc
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            // Bottom right arc
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            // Bottom left arc
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);

            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectSurface = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);
            int smoothSize = borderSize > 0 ? borderSize : 1;

            if (borderRadius > 2)
            {
                using GraphicsPath pathSurface = GetRoundedRectangle(rectSurface, borderRadius);
                using GraphicsPath pathBorder = GetRoundedRectangle(rectBorder, borderRadius - borderSize);
                using Pen penSurface = new(this.Parent.BackColor, smoothSize);
                using Pen penBorder = new(borderColor, borderSize);
                penBorder.Alignment = PenAlignment.Inset;

                // Set the region for rounded corners
                this.Region = new Region(pathSurface);

                // Draw surface border for edge smoothing
                e.Graphics.DrawPath(penSurface, pathSurface);

                // Draw border
                if (borderSize > 0)
                    e.Graphics.DrawPath(penBorder, pathBorder);
            }
            else
            {
                // Normal rectangle
                this.Region = new Region(rectSurface);

                if (borderSize > 0)
                {
                    using Pen penBorder = new(borderColor, borderSize);
                    penBorder.Alignment = PenAlignment.Inset;
                    e.Graphics.DrawRectangle(penBorder, 0, 0, this.Width - 1, this.Height - 1);
                }
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            this.Invalidate();
        }
    }
}
