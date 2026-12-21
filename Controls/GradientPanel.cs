using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EdgeTrade.Controls
{
    /// <summary>
    /// A Panel with a colour gradient background and optional soft glows.
    /// It appears in the Visual Studio Toolbox: drag it onto a form and set
    /// StartColor, EndColor, Angle and ShowGlow in the Properties window.
    ///
    /// Labels placed on it should have BackColor = Transparent so the gradient shows through.
    /// </summary>
    public class GradientPanel : Panel
    {
        private Color _startColor = Color.FromArgb(36, 22, 63);
        private Color _endColor = Color.FromArgb(48, 9, 74);
        private float _angle;
        private bool _showGlow;

        public GradientPanel()
        {
            // Draw smoothly and redraw the whole panel when it is resized.
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Category("Gradient"), Description("Colour at the start of the gradient.")]
        public Color StartColor
        {
            get { return _startColor; }
            set { _startColor = value; Invalidate(); }
        }

        [Category("Gradient"), Description("Colour at the end of the gradient.")]
        public Color EndColor
        {
            get { return _endColor; }
            set { _endColor = value; Invalidate(); }
        }

        [Category("Gradient"), Description("Direction in degrees: 0 = left to right, 90 = top to bottom."), DefaultValue(0f)]
        public float Angle
        {
            get { return _angle; }
            set { _angle = value; Invalidate(); }
        }

        [Category("Gradient"), Description("Adds a soft violet glow at the top right and a magenta glow at the bottom left."), DefaultValue(false)]
        public bool ShowGlow
        {
            get { return _showGlow; }
            set { _showGlow = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Rectangle area = ClientRectangle;
            if (area.Width <= 0 || area.Height <= 0)
            {
                return;
            }

            using (LinearGradientBrush brush = new LinearGradientBrush(area, _startColor, _endColor, _angle))
            {
                e.Graphics.FillRectangle(brush, area);
            }

            if (_showGlow)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Glow(e.Graphics, new RectangleF(area.Width * 0.35f, -area.Height * 0.25f, area.Width * 0.95f, area.Height * 0.7f),
                     Color.FromArgb(60, 197, 73, 255));   // violet
                Glow(e.Graphics, new RectangleF(-area.Width * 0.35f, area.Height * 0.6f, area.Width * 0.8f, area.Height * 0.6f),
                     Color.FromArgb(45, 226, 68, 159));   // magenta
            }
        }

        /// <summary>A soft spot of colour that fades out to its edges.</summary>
        private static void Glow(Graphics g, RectangleF ellipse, Color centre)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(ellipse);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = centre;
                    brush.SurroundColors = new[] { Color.FromArgb(0, centre) };
                    g.FillPath(brush, path);
                }
            }
        }
    }
}
