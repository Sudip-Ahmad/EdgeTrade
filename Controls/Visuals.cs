using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    // =====================================================================
    // SplitBar: available vs escrow (or a single progress fill)
    // =====================================================================

    public class SplitBar : PaintedControl
    {
        private decimal _first;
        private decimal _second;

        public SplitBar()
        {
            Height = Theme.S(10);
            FirstColor = Theme.Buy;
            SecondColor = Theme.Gold;
            TrackColor = Theme.Input;
        }

        public Color FirstColor { get; set; }
        public Color SecondColor { get; set; }
        public Color TrackColor { get; set; }

        /// <summary>When true, Second is the remaining capacity (drawn as track) — a plain progress bar.</summary>
        public bool ProgressMode { get; set; }

        public void SetValues(decimal first, decimal second)
        {
            _first = Math.Max(0m, first);
            _second = Math.Max(0m, second);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            RectangleF track = new RectangleF(0, 0, Width - 1, Height - 1);
            float radius = Height / 2f;
            Theme.FillRounded(g, track, radius, TrackColor);
            decimal total = _first + _second;
            if (total <= 0m)
            {
                return;
            }
            using (GraphicsPath clip = Theme.RoundedRect(track, radius))
            {
                g.SetClip(clip);
                float firstWidth = (float)(_first / total) * track.Width;
                using (SolidBrush a = new SolidBrush(FirstColor))
                {
                    g.FillRectangle(a, 0, 0, firstWidth, Height);
                }
                if (!ProgressMode)
                {
                    using (SolidBrush b = new SolidBrush(SecondColor))
                    {
                        g.FillRectangle(b, firstWidth, 0, track.Width - firstWidth, Height);
                    }
                }
                g.ResetClip();
            }
        }
    }

    // =====================================================================
    // BadgeLabel: small colored pill
    // =====================================================================

    public class BadgeLabel : PaintedControl
    {
        private Color _color = Theme.Violet;

        public BadgeLabel()
        {
            Font = Theme.UiSemibold(8.25f);
            Height = Theme.S(24);
        }

        public BadgeLabel(string text, Color color) : this()
        {
            Text = text;
            BadgeColor = color;
            Width = GetPreferredSize(Size.Empty).Width;
        }

        public Color BadgeColor
        {
            get { return _color; }
            set { _color = value; Invalidate(); }
        }

        public string Glyph { get; set; }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int glyph = string.IsNullOrEmpty(Glyph) ? 0 : Theme.S(16);
            return new Size(Theme.MeasureText(Text, Font).Width + Theme.S(20) + glyph, Height);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Width = GetPreferredSize(Size.Empty).Width;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Color surface = Surface;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Theme.FillRounded(g, rect, Height / 2f, Theme.Blend(surface, _color, 0.17));
            Theme.DrawRounded(g, rect, Height / 2f, Theme.Blend(surface, _color, 0.42), 1f);
            int x = Theme.S(10);
            if (!string.IsNullOrEmpty(Glyph))
            {
                Theme.DrawText(g, Glyph, Theme.Icon(8f), new Rectangle(x, 0, Theme.S(14), Height), _color,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                x += Theme.S(16);
            }
            Theme.DrawText(g, Text, Font, new Rectangle(x, 0, Width - x, Height), _color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }
    }

    // =====================================================================
    // StatusPill: pulsing live dot + text
    // =====================================================================

    public class StatusPill : PaintedControl
    {
        private readonly Timer _pulse = new Timer();
        private float _phase;
        private Color _color = Theme.Buy;

        public StatusPill()
        {
            Font = Theme.UiSemibold(8.5f);
            Height = Theme.S(28);
            _pulse.Interval = 50;
            _pulse.Tick += delegate { _phase += 0.08f; Invalidate(); };
            _pulse.Start();
        }

        public Color DotColor
        {
            get { return _color; }
            set { _color = value; Invalidate(); }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            return new Size(Theme.MeasureText(Text, Font).Width + Theme.S(36), Height);
        }

        public void SetStatus(string text, Color color)
        {
            Text = text;
            _color = color;
            Width = GetPreferredSize(Size.Empty).Width;
            Invalidate();
            if (Parent != null)
            {
                Parent.PerformLayout();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Color surface = Surface;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            Theme.FillRounded(g, rect, Height / 2f, Theme.Blend(surface, _color, 0.15));
            Theme.DrawRounded(g, rect, Height / 2f, Theme.Blend(surface, _color, 0.4), 1f);
            float dot = Theme.S(8f);
            float cx = Theme.S(14f);
            float cy = Height / 2f;
            float halo = dot + (float)(Math.Sin(_phase) + 1) * Theme.S(3f);
            using (SolidBrush glow = new SolidBrush(Color.FromArgb((int)(70 - 30 * Math.Sin(_phase)), _color)))
            {
                g.FillEllipse(glow, cx - halo / 2f, cy - halo / 2f, halo, halo);
            }
            using (SolidBrush brush = new SolidBrush(_color))
            {
                g.FillEllipse(brush, cx - dot / 2f, cy - dot / 2f, dot, dot);
            }
            Theme.DrawText(g, Text, Font, new Rectangle(Theme.S(24), 0, Width - Theme.S(28), Height), _color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _pulse.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // =====================================================================
    // TickerStrip: smooth scrolling marquee of live rates
    // =====================================================================

    public class TickerItem
    {
        public TickerItem(string code, string rate, int direction)
        {
            Code = code;
            Rate = rate;
            Direction = direction;
        }

        public string Code { get; private set; }
        public string Rate { get; private set; }
        public int Direction { get; private set; }
    }

    public class TickerStrip : PaintedControl
    {
        private readonly Timer _timer = new Timer();
        private List<TickerItem> _items = new List<TickerItem>();
        private float _offset;
        private bool _paused;
        private int _contentWidth;

        public TickerStrip()
        {
            Height = Theme.S(30);
            _timer.Interval = 16;
            _timer.Tick += delegate
            {
                if (!_paused && _contentWidth > Width)
                {
                    _offset += Theme.S(0.7f);
                    if (_offset >= _contentWidth)
                    {
                        _offset -= _contentWidth;
                    }
                    Invalidate();
                }
            };
            _timer.Start();
        }

        public void SetItems(List<TickerItem> items)
        {
            _items = items ?? new List<TickerItem>();
            _contentWidth = 0;
            foreach (TickerItem item in _items)
            {
                _contentWidth += ItemWidth(item) + Theme.S(10);
            }
            Invalidate();
        }

        private int ItemWidth(TickerItem item)
        {
            int arrow = item.Direction != 0 ? Theme.S(14) : 0;
            return Theme.MeasureText(item.Code, Theme.UiSemibold(8.75f)).Width
                   + Theme.MeasureText(item.Rate, Theme.Mono(8.75f)).Width + Theme.S(30) + arrow;
        }

        protected override void OnMouseEnter(EventArgs e) { _paused = true; base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _paused = false; base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            if (_items.Count == 0)
            {
                return;
            }
            Color surface = Surface;
            bool scrolling = _contentWidth > Width;
            float x = scrolling ? -_offset : 0f;
            int passes = scrolling ? 2 : 1;
            for (int pass = 0; pass < passes; pass++)
            {
                foreach (TickerItem item in _items)
                {
                    int w = ItemWidth(item);
                    if (x + w >= 0 && x <= Width)
                    {
                        DrawPill(g, item, new Rectangle((int)x, (Height - Theme.S(26)) / 2, w, Theme.S(26)), surface);
                    }
                    x += w + Theme.S(10);
                }
            }

            if (scrolling)
            {
                // Soft fade at both edges.
                int fade = Theme.S(28);
                using (LinearGradientBrush left = new LinearGradientBrush(new Rectangle(0, 0, fade, Height), surface, Color.FromArgb(0, surface), 0f))
                {
                    g.FillRectangle(left, 0, 0, fade, Height);
                }
                using (LinearGradientBrush right = new LinearGradientBrush(new Rectangle(Width - fade, 0, fade, Height), Color.FromArgb(0, surface), surface, 0f))
                {
                    g.FillRectangle(right, Width - fade, 0, fade, Height);
                }
            }
        }

        private static void DrawPill(Graphics g, TickerItem item, Rectangle rect, Color surface)
        {
            Theme.FillRounded(g, rect, rect.Height / 2f, Theme.Blend(surface, Theme.Violet, 0.12));
            int x = rect.X + Theme.S(11);
            Font codeFont = Theme.UiSemibold(8.75f);
            int codeWidth = Theme.MeasureText(item.Code, codeFont).Width;
            Theme.DrawText(g, item.Code, codeFont, new Rectangle(x, rect.Y, codeWidth + 2, rect.Height), Theme.Lavender,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            x += codeWidth + Theme.S(8);
            Color rateColor = item.Direction > 0 ? Theme.Buy : item.Direction < 0 ? Theme.Sell : Theme.Text;
            Font rateFont = Theme.Mono(8.75f);
            int rateWidth = Theme.MeasureText(item.Rate, rateFont).Width;
            Theme.DrawText(g, item.Rate, rateFont, new Rectangle(x, rect.Y, rateWidth + 2, rect.Height), rateColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            if (item.Direction != 0)
            {
                Theme.DrawText(g, item.Direction > 0 ? Theme.Glyph.ArrowUp : Theme.Glyph.ArrowDown, Theme.Icon(7f),
                    new Rectangle(x + rateWidth + Theme.S(2), rect.Y, Theme.S(12), rect.Height), rateColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // =====================================================================
    // LineChart: gradient area chart with hover tooltip
    // =====================================================================

    public class LineChart : PaintedControl
    {
        private List<KeyValuePair<DateTime, decimal>> _points = new List<KeyValuePair<DateTime, decimal>>();
        private int _hover = -1;
        private PointF[] _coords = new PointF[0];

        public LineChart()
        {
            LineColor = Theme.Violet;
            Unit = string.Empty;
            EmptyText = "Not enough history yet.";
        }

        public Color LineColor { get; set; }
        public string Unit { get; set; }
        public string EmptyText { get; set; }

        public void SetPoints(List<KeyValuePair<DateTime, decimal>> points)
        {
            _points = points ?? new List<KeyValuePair<DateTime, decimal>>();
            _hover = -1;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int best = -1;
            float bestDist = float.MaxValue;
            for (int i = 0; i < _coords.Length; i++)
            {
                float d = Math.Abs(_coords[i].X - e.X);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }
            if (best != _hover)
            {
                _hover = best;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            if (_points.Count < 2)
            {
                Theme.DrawText(g, EmptyText, Theme.Ui(9.5f), ClientRectangle, Theme.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                _coords = new PointF[0];
                return;
            }

            decimal min = decimal.MaxValue;
            decimal max = decimal.MinValue;
            foreach (KeyValuePair<DateTime, decimal> p in _points)
            {
                min = Math.Min(min, p.Value);
                max = Math.Max(max, p.Value);
            }
            decimal pad = max == min ? Math.Max(max * 0.002m, 0.000001m) : (max - min) * 0.12m;
            min -= pad;
            max += pad;

            Font axisFont = Theme.Mono(7.75f);
            int labelWidth = Theme.MeasureText(FormatValue(max), axisFont).Width + Theme.S(10);
            Rectangle plot = new Rectangle(labelWidth, Theme.S(12), Width - labelWidth - Theme.S(18), Height - Theme.S(44));
            if (plot.Width < 10 || plot.Height < 10)
            {
                return;
            }

            using (Pen grid = new Pen(Theme.BorderSoft))
            {
                grid.DashStyle = DashStyle.Dash;
                for (int i = 0; i <= 4; i++)
                {
                    float y = plot.Top + plot.Height * i / 4f;
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    decimal v = max - (max - min) * i / 4m;
                    Theme.DrawText(g, FormatValue(v), axisFont, new Rectangle(0, (int)y - Theme.S(8), labelWidth - Theme.S(8), Theme.S(16)),
                        Theme.Faint, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }

            _coords = new PointF[_points.Count];
            for (int i = 0; i < _points.Count; i++)
            {
                float x = plot.Left + plot.Width * i / (float)(_points.Count - 1);
                float y = plot.Bottom - (float)((_points[i].Value - min) / (max - min)) * plot.Height;
                _coords[i] = new PointF(x, y);
            }

            using (GraphicsPath area = new GraphicsPath())
            {
                area.AddLines(_coords);
                area.AddLine(_coords[_coords.Length - 1].X, _coords[_coords.Length - 1].Y, _coords[_coords.Length - 1].X, plot.Bottom);
                area.AddLine(_coords[_coords.Length - 1].X, plot.Bottom, _coords[0].X, plot.Bottom);
                area.CloseFigure();
                using (LinearGradientBrush fill = new LinearGradientBrush(new Rectangle(plot.Left, plot.Top, plot.Width, plot.Height + 1),
                           Color.FromArgb(95, LineColor), Color.FromArgb(0, LineColor), 90f))
                {
                    g.FillPath(fill, area);
                }
            }
            using (Pen line = new Pen(LineColor, Theme.S(2.4f)))
            {
                line.LineJoin = LineJoin.Round;
                g.DrawLines(line, _coords);
            }

            int labelEvery = Math.Max(1, (int)Math.Ceiling(_points.Count / 7.0));
            Color surface = Surface;
            for (int i = 0; i < _coords.Length; i++)
            {
                bool last = i == _coords.Length - 1;
                bool hover = i == _hover;
                if (last || hover || _points.Count <= 10)
                {
                    float r = hover || last ? Theme.S(5f) : Theme.S(3.5f);
                    using (SolidBrush inner = new SolidBrush(surface))
                    using (Pen ring = new Pen(LineColor, Theme.S(2f)))
                    {
                        g.FillEllipse(inner, _coords[i].X - r, _coords[i].Y - r, r * 2, r * 2);
                        g.DrawEllipse(ring, _coords[i].X - r, _coords[i].Y - r, r * 2, r * 2);
                    }
                }
                if (i % labelEvery == 0 || last)
                {
                    string label = last && _points[i].Key.Date == DateTime.Today ? "Live" : _points[i].Key.ToString("dd MMM", CultureInfo.InvariantCulture);
                    Rectangle lr = new Rectangle((int)_coords[i].X - Theme.S(30), plot.Bottom + Theme.S(12), Theme.S(60), Theme.S(16));
                    Theme.DrawText(g, label, axisFont, lr, last ? Theme.Lavender : Theme.Faint, TextFormatFlags.HorizontalCenter);
                }
            }

            if (_hover >= 0 && _hover < _coords.Length)
            {
                PointF p = _coords[_hover];
                using (Pen guide = new Pen(Theme.Blend(surface, LineColor, 0.5)))
                {
                    guide.DashStyle = DashStyle.Dot;
                    g.DrawLine(guide, p.X, plot.Top, p.X, plot.Bottom);
                }
                string date = _points[_hover].Key.ToString("ddd, dd MMM yyyy", CultureInfo.InvariantCulture);
                string value = FormatValue(_points[_hover].Value) + (string.IsNullOrEmpty(Unit) ? string.Empty : " " + Unit);
                Font tipFont = Theme.MonoSemibold(9f);
                Font dateFont = Theme.Ui(8f);
                int w = Math.Max(Theme.MeasureText(value, tipFont).Width, Theme.MeasureText(date, dateFont).Width) + Theme.S(20);
                int h = Theme.S(46);
                float tx = Math.Min(p.X + Theme.S(12), Width - w - Theme.S(4));
                float ty = Math.Max(Theme.S(4), p.Y - h - Theme.S(10));
                RectangleF tip = new RectangleF(tx, ty, w, h);
                Theme.FillRounded(g, tip, Theme.S(8f), Theme.Elevated);
                Theme.DrawRounded(g, tip, Theme.S(8f), Theme.Blend(Theme.Elevated, LineColor, 0.6), 1f);
                Theme.DrawText(g, date, dateFont, new Rectangle((int)tx + Theme.S(10), (int)ty + Theme.S(6), w, Theme.S(16)), Theme.Muted, TextFormatFlags.Left);
                Theme.DrawText(g, value, tipFont, new Rectangle((int)tx + Theme.S(10), (int)ty + Theme.S(23), w, Theme.S(18)), Theme.Text, TextFormatFlags.Left);
            }
        }

        private static string FormatValue(decimal v)
        {
            decimal abs = Math.Abs(v);
            string format = abs >= 1000m ? "#,##0.00" : abs >= 10m ? "0.00" : abs >= 1m ? "0.0000" : "0.000000";
            return v.ToString(format, CultureInfo.InvariantCulture);
        }
    }

    // =====================================================================
    // LogoBox: logo on a light lavender tile
    // =====================================================================

    public class LogoBox : PaintedControl
    {
        public LogoBox()
        {
            TileRadius = 12;
            ShowTile = true;
        }

        public int TileRadius { get; set; }
        public bool ShowTile { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            int side = Math.Min(Width, Height);
            Rectangle rect = new Rectangle((Width - side) / 2, (Height - side) / 2, side, side);
            if (ShowTile)
            {
                Theme.DrawLogoTile(g, rect, Theme.S((float)TileRadius));
            }
            else
            {
                g.DrawImage(Theme.Logo, rect);
            }
        }
    }

    // =====================================================================
    // NavButton: sidebar navigation entry
    // =====================================================================

    public class NavButton : PaintedControl
    {
        private bool _active;
        private bool _hover;
        private string _badge;

        public NavButton(string glyph, string text)
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Glyph = glyph;
            Text = text;
            Cursor = Cursors.Hand;
            Height = Theme.S(42);
            Font = Theme.UiSemibold(9.75f);
        }

        public string Glyph { get; set; }

        public bool Active
        {
            get { return _active; }
            set { _active = value; Invalidate(); }
        }

        /// <summary>Count shown at the right edge (null/empty hides it).</summary>
        public string Badge
        {
            get { return _badge; }
            set { _badge = value; Invalidate(); }
        }

        public Color BadgeColor { get; set; }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Color surface = Surface;
            RectangleF rect = new RectangleF(0, 0, Width - 1, Height - 1);
            if (_active)
            {
                Theme.FillRounded(g, rect, Theme.S(10f), Theme.Blend(surface, Theme.Violet, 0.2));
                Theme.FillRounded(g, new RectangleF(0, Theme.S(10), Theme.S(3), Height - Theme.S(20)), Theme.S(2f), Theme.Violet);
            }
            else if (_hover)
            {
                Theme.FillRounded(g, rect, Theme.S(10f), Theme.Blend(surface, Theme.Violet, 0.08));
            }
            Color fore = _active ? Theme.Lavender : _hover ? Theme.Text : Theme.Muted;
            Theme.DrawText(g, Glyph, Theme.Icon(11f), new Rectangle(Theme.S(14), 0, Theme.S(20), Height), _active ? Theme.Violet : fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            int textRight = string.IsNullOrEmpty(_badge) ? Theme.S(10) : Theme.S(48);
            Theme.DrawText(g, Text, Font, new Rectangle(Theme.S(44), 0, Width - Theme.S(44) - textRight, Height), fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            if (!string.IsNullOrEmpty(_badge))
            {
                Font font = Theme.MonoSemibold(8f);
                int w = Math.Max(Theme.S(22), Theme.MeasureText(_badge, font).Width + Theme.S(12));
                Rectangle pill = new Rectangle(Width - w - Theme.S(10), (Height - Theme.S(20)) / 2, w, Theme.S(20));
                Color color = BadgeColor.IsEmpty ? Theme.Gold : BadgeColor;
                Theme.FillRounded(g, pill, Theme.S(10f), color);
                Theme.DrawText(g, _badge, font, pill, Theme.OnAccent, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
            if (Focused && ShowFocusCues)
            {
                Theme.DrawRounded(g, RectangleF.Inflate(rect, -1, -1), Theme.S(10f), Theme.Blend(surface, Theme.Violet, 0.6), 1f);
            }
        }
    }

    // =====================================================================
    // AvatarBox
    // =====================================================================

    public class AvatarBox : PaintedControl
    {
        public AvatarBox(string name)
        {
            PersonName = name;
        }

        public string PersonName { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            int side = Math.Min(Width, Height) - 1;
            Theme.DrawAvatar(g, new Rectangle(0, (Height - side) / 2, side, side), PersonName, Surface);
        }
    }
}
