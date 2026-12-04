using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    /// <summary>
    /// Card surface with rounded corners, optional border and vertical gradient.
    /// When it holds a single <see cref="IAutoHeight"/> child it sizes itself to that child.
    /// </summary>
    public class RoundedPanel : Panel, IAutoHeight
    {
        private Color _fill = Theme.Card;
        private Color _border = Theme.BorderSoft;
        private Color _gradientEnd = Color.Empty;
        private int _radius = 14;
        private Color _accentBar = Color.Empty;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Padding = Theme.S(18, 16, 18, 16);
        }

        public Color FillColor
        {
            get { return _fill; }
            set { _fill = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _border; }
            set { _border = value; Invalidate(); }
        }

        public Color GradientEnd
        {
            get { return _gradientEnd; }
            set { _gradientEnd = value; Invalidate(); }
        }

        /// <summary>Corner radius in 96-DPI pixels.</summary>
        public int Radius
        {
            get { return _radius; }
            set { _radius = value; Invalidate(); }
        }

        /// <summary>Optional colored strip along the left edge.</summary>
        public Color AccentBar
        {
            get { return _accentBar; }
            set { _accentBar = value; Invalidate(); }
        }

        /// <summary>Sizes to the content child (first IAutoHeight child) when true.</summary>
        public bool AutoHeight { get; set; }

        public int GetDesiredHeight(int width)
        {
            if (!AutoHeight)
            {
                return Height;
            }
            foreach (Control child in Controls)
            {
                if (child.Visible || !IsHandleCreated)
                {
                    return LayoutUtil.DesiredHeight(child, Math.Max(0, width - Padding.Horizontal)) + Padding.Vertical;
                }
            }
            return Padding.Vertical;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (AutoHeight)
            {
                foreach (Control child in Controls)
                {
                    int inner = Math.Max(0, ClientSize.Width - Padding.Horizontal);
                    int h = LayoutUtil.DesiredHeight(child, inner);
                    child.SetBounds(Padding.Left, Padding.Top, inner, h);
                    break;
                }
            }
            base.OnLayout(levent);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(LayoutUtil.SurfaceColor(Parent));
            Theme.PrepareGraphics(g);

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float radius = Theme.S((float)_radius);
            using (GraphicsPath path = Theme.RoundedRect(rect, radius))
            {
                if (_gradientEnd != Color.Empty && Height > 1)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), _fill, _gradientEnd, 90f))
                    {
                        g.FillPath(brush, path);
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(_fill))
                    {
                        g.FillPath(brush, path);
                    }
                }

                if (_accentBar != Color.Empty)
                {
                    Region old = g.Clip;
                    g.SetClip(path, CombineMode.Intersect);
                    using (SolidBrush bar = new SolidBrush(_accentBar))
                    {
                        g.FillRectangle(bar, 0, 0, Theme.S(4), Height);
                    }
                    g.Clip = old;
                }

                if (_border != Color.Empty)
                {
                    using (Pen pen = new Pen(_border, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Background painting does all the work.
        }
    }
}
