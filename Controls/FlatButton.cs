using System;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Ghost,
        Soft,
        Buy,
        Sell,
        Gold,
        Danger,
        Link
    }

    /// <summary>Rounded, flat, custom-painted button with hover/pressed states and an optional Fluent icon.</summary>
    public class FlatButton : PaintedControl, IButtonControl
    {
        private ButtonVariant _variant = ButtonVariant.Secondary;
        private string _glyph;
        private bool _hover;
        private bool _pressed;
        private bool _compact;

        public FlatButton()
        {
            SetStyle(ControlStyles.Selectable | ControlStyles.StandardClick, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Font = Theme.UiSemibold(9.5f);
            Radius = 10;
            Height = Theme.S(38);
        }

        public FlatButton(string text, ButtonVariant variant) : this()
        {
            Text = text;
            Variant = variant;
        }

        public FlatButton(string text, ButtonVariant variant, string glyph) : this(text, variant)
        {
            Glyph = glyph;
        }

        public ButtonVariant Variant
        {
            get { return _variant; }
            set { _variant = value; Invalidate(); }
        }

        /// <summary>Segoe Fluent Icons glyph drawn before the text.</summary>
        public string Glyph
        {
            get { return _glyph; }
            set { _glyph = value; Invalidate(); }
        }

        /// <summary>Smaller height and padding (table actions).</summary>
        public bool Compact
        {
            get { return _compact; }
            set
            {
                _compact = value;
                Font = value ? Theme.UiSemibold(8.75f) : Theme.UiSemibold(9.5f);
                Height = value ? Theme.S(30) : Theme.S(38);
                Invalidate();
            }
        }

        public int Radius { get; set; }

        /// <summary>Optional explicit colors (override the variant).</summary>
        public Color CustomBack { get; set; }
        public Color CustomFore { get; set; }

        public DialogResult DialogResult { get; set; }

        public void NotifyDefault(bool value)
        {
        }

        public void PerformClick()
        {
            if (CanSelect || (Enabled && Visible))
            {
                OnClick(EventArgs.Empty);
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = Theme.MeasureText(Text, Font);
            int glyph = string.IsNullOrEmpty(_glyph) ? 0 : Theme.S(_compact ? 18 : 22);
            int pad = _variant == ButtonVariant.Link ? Theme.S(2) : Theme.S(_compact ? 12 : 18);
            return new Size(text.Width + glyph + pad * 2, Height);
        }

        protected override void OnClick(EventArgs e)
        {
            if (!Enabled)
            {
                return;
            }
            base.OnClick(e);
            Form form = FindForm();
            if (form != null && DialogResult != DialogResult.None)
            {
                form.DialogResult = DialogResult;
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                PerformClick();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        private void ResolveColors(Color surface, out Color back, out Color fore, out Color border)
        {
            border = Color.Empty;
            switch (_variant)
            {
                case ButtonVariant.Primary:
                    back = _pressed ? Theme.VioletPressed : _hover ? Theme.VioletHover : Theme.Violet;
                    fore = Theme.OnAccent;
                    break;
                case ButtonVariant.Buy:
                    back = _hover ? Theme.Blend(Theme.Buy, Color.White, 0.18) : Theme.Buy;
                    fore = Theme.OnAccent;
                    break;
                case ButtonVariant.Sell:
                    back = _hover ? Theme.Blend(Theme.Sell, Color.White, 0.18) : Theme.Sell;
                    fore = Theme.OnAccent;
                    break;
                case ButtonVariant.Gold:
                    back = _hover ? Theme.Blend(Theme.Gold, Color.White, 0.25) : Theme.Gold;
                    fore = Theme.OnAccent;
                    break;
                case ButtonVariant.Danger:
                    back = _hover ? Theme.Sell : Theme.Blend(surface, Theme.Sell, 0.16);
                    fore = _hover ? Theme.OnAccent : Theme.Sell;
                    border = _hover ? Color.Empty : Theme.Blend(surface, Theme.Sell, 0.45);
                    break;
                case ButtonVariant.Soft:
                    back = Theme.Blend(surface, Theme.Violet, _hover ? 0.3 : 0.18);
                    fore = Theme.Lavender;
                    break;
                case ButtonVariant.Ghost:
                    back = _hover ? Theme.Blend(surface, Theme.Violet, 0.14) : Color.Empty;
                    fore = _hover ? Theme.Text : Theme.Muted;
                    break;
                case ButtonVariant.Link:
                    back = Color.Empty;
                    fore = _hover ? Theme.Lavender : Theme.Violet;
                    break;
                default:
                    back = _hover ? Theme.Blend(Theme.Elevated, Theme.Violet, 0.16) : Theme.Elevated;
                    fore = Theme.Text;
                    border = _hover ? Theme.Blend(Theme.Border, Theme.Violet, 0.5) : Theme.Border;
                    break;
            }

            if (CustomBack != Color.Empty)
            {
                back = _hover ? Theme.Blend(CustomBack, Color.White, 0.15) : CustomBack;
            }
            if (CustomFore != Color.Empty)
            {
                fore = CustomFore;
            }
            if (!Enabled)
            {
                back = back == Color.Empty ? back : Theme.Blend(back, surface, 0.55);
                fore = Theme.Blend(fore, surface, 0.5);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Color surface = Surface;
            Color back;
            Color fore;
            Color border;
            ResolveColors(surface, out back, out fore, out border);

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float radius = Theme.S((float)Radius);
            if (back != Color.Empty)
            {
                Theme.FillRounded(g, rect, radius, back);
            }
            if (border != Color.Empty)
            {
                Theme.DrawRounded(g, rect, radius, border, 1f);
            }
            if (Focused && ShowFocusCues && _variant != ButtonVariant.Link)
            {
                Theme.DrawRounded(g, RectangleF.Inflate(rect, -2f, -2f), radius - 2f, Theme.Blend(fore, back == Color.Empty ? surface : back, 0.5), 1f);
            }

            Size textSize = Theme.MeasureText(Text, Font);
            int glyphWidth = string.IsNullOrEmpty(_glyph) ? 0 : Theme.S(_compact ? 18 : 22);
            int total = textSize.Width + glyphWidth;
            int x = (Width - total) / 2;
            if (glyphWidth > 0)
            {
                Rectangle glyphRect = new Rectangle(x, 0, glyphWidth - Theme.S(6), Height);
                Theme.DrawText(g, _glyph, Theme.Icon(_compact ? 9f : 10.5f), glyphRect, fore,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
            Rectangle textRect = new Rectangle(x + glyphWidth, 0, textSize.Width + 2, Height);
            Font font = Font;
            if (_variant == ButtonVariant.Link && _hover)
            {
                font = new Font(Font, FontStyle.Underline);
            }
            Theme.DrawText(g, Text, font, textRect, fore, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            if (!ReferenceEquals(font, Font))
            {
                font.Dispose();
            }
        }
    }
}
