using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    /// <summary>
    /// A sidebar menu button. It is a normal Button, except that when Selected = true it
    /// draws the "gradient tab": a violet glow fading to the right with a violet bar on the left.
    /// </summary>
    public class MenuButton : Button
    {
        private static readonly Color Violet = Color.FromArgb(197, 73, 255);
        private static readonly Color Lavender = Color.FromArgb(235, 191, 255);
        private bool _selected;

        [Category("Appearance"), Description("Highlights this button as the open page."), DefaultValue(false)]
        public bool Selected
        {
            get { return _selected; }
            set { _selected = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!_selected)
            {
                base.OnPaint(e);   // looks like an ordinary flat button
                return;
            }

            Graphics g = e.Graphics;
            Rectangle area = ClientRectangle;

            // 1. Gradient: violet-tinted on the left, fading into the sidebar colour on the right.
            Color left = Shapes.Mix(BackColor, Violet, 0.32);
            Color right = Shapes.Mix(BackColor, Violet, 0.06);
            using (LinearGradientBrush brush = new LinearGradientBrush(area, left, right, 0f))
            {
                g.FillRectangle(brush, area);
            }

            // 2. The violet bar on the left edge.
            int barWidth = System.Math.Max(3, area.Height / 12);
            using (SolidBrush bar = new SolidBrush(Violet))
            {
                g.FillRectangle(bar, 0, area.Height / 5, barWidth, area.Height - 2 * (area.Height / 5));
            }

            // 3. The text, in lavender.
            Rectangle textArea = new Rectangle(Padding.Left, 0, area.Width - Padding.Left, area.Height);
            TextRenderer.DrawText(g, Text, Font, textArea, Lavender,
                                  TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
