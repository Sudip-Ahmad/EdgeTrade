using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace EdgeTrade.Utils
{
    /// <summary>Small helpers for the few places that draw their own graphics.</summary>
    public static class Shapes
    {
        /// <summary>A rectangle with round corners.</summary>
        public static GraphicsPath Rounded(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Fills (and optionally outlines) a rounded rectangle.</summary>
        public static void FillRounded(Graphics g, RectangleF r, float radius, Color fill, Color border)
        {
            using (GraphicsPath path = Rounded(r, radius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
                if (border != Color.Empty)
                {
                    using (Pen pen = new Pen(border))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        /// <summary>Mixes two colours: amount 0 = all a, 1 = all b.</summary>
        public static Color Mix(Color a, Color b, double amount)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }
    }
}
