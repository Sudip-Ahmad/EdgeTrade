using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    // =====================================================================
    // ThemedTextBox
    // =====================================================================

    /// <summary>Rounded dark text input with placeholder, optional leading icon and a trailing link button.</summary>
    public class ThemedTextBox : PaintedControl
    {
        private readonly TextBox _box;
        private string _glyph;
        private string _suffixText;
        private Rectangle _suffixRect;
        private bool _suffixHover;
        private bool _invalid;

        public event EventHandler SuffixClick;

        public ThemedTextBox()
        {
            _box = new TextBox();
            _box.BorderStyle = BorderStyle.None;
            _box.BackColor = Theme.Input;
            _box.ForeColor = Theme.Text;
            _box.Font = Theme.Native(Theme.Ui(10f));
            _box.TextChanged += delegate { OnTextChanged(EventArgs.Empty); };
            _box.GotFocus += delegate { Invalidate(); };
            _box.LostFocus += delegate { Invalidate(); };
            _box.KeyDown += delegate (object s, KeyEventArgs e) { OnKeyDown(e); };
            _box.KeyPress += delegate (object s, KeyPressEventArgs e) { OnKeyPress(e); };
            Controls.Add(_box);
            Height = Theme.S(40);
            Cursor = Cursors.IBeam;
        }

        public TextBox Inner
        {
            get { return _box; }
        }

        public override string Text
        {
            get { return _box == null ? string.Empty : _box.Text; }
            set { if (_box != null) { _box.Text = value; } }
        }

        public string Placeholder
        {
            set
            {
                if (_box.IsHandleCreated)
                {
                    SendMessage(_box.Handle, 0x1501, (IntPtr)1, value ?? string.Empty);
                }
                else
                {
                    string text = value;
                    _box.HandleCreated += delegate { SendMessage(_box.Handle, 0x1501, (IntPtr)1, text ?? string.Empty); };
                }
            }
        }

        public bool Mono
        {
            set { _box.Font = Theme.Native(value ? Theme.Mono(10.5f) : Theme.Ui(10f)); LayoutBox(); }
        }

        public bool UseSystemPasswordChar
        {
            get { return _box.UseSystemPasswordChar; }
            set { _box.UseSystemPasswordChar = value; }
        }

        public bool ReadOnly
        {
            get { return _box.ReadOnly; }
            set { _box.ReadOnly = value; _box.BackColor = Theme.Input; }
        }

        public int MaxLength
        {
            get { return _box.MaxLength; }
            set { _box.MaxLength = value; }
        }

        /// <summary>Leading Fluent icon (e.g. search).</summary>
        public string Glyph
        {
            get { return _glyph; }
            set { _glyph = value; LayoutBox(); Invalidate(); }
        }

        /// <summary>Clickable trailing text such as "Max" or "Show".</summary>
        public string SuffixText
        {
            get { return _suffixText; }
            set { _suffixText = value; LayoutBox(); Invalidate(); }
        }

        /// <summary>Red border for validation errors.</summary>
        public bool Invalid
        {
            get { return _invalid; }
            set { _invalid = value; Invalidate(); }
        }

        public new void Focus()
        {
            _box.Focus();
        }

        public void SelectAll()
        {
            _box.SelectAll();
        }

        public bool TryGetDecimal(out decimal value)
        {
            return Validator.TryParsePositiveDecimal(_box.Text, out value);
        }

        public void SetDecimal(decimal value, int maxDecimals)
        {
            _box.Text = Math.Round(value, maxDecimals).ToString("0.########", CultureInfo.InvariantCulture);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutBox();
        }

        private void LayoutBox()
        {
            int left = Theme.S(12) + (string.IsNullOrEmpty(_glyph) ? 0 : Theme.S(22));
            int right = Theme.S(12);
            if (!string.IsNullOrEmpty(_suffixText))
            {
                int w = Theme.MeasureText(_suffixText, Theme.UiSemibold(9f)).Width + Theme.S(16);
                _suffixRect = new Rectangle(Width - w - Theme.S(4), 0, w, Height);
                right = w + Theme.S(6);
            }
            int boxHeight = _box.PreferredHeight;
            _box.SetBounds(left, (Height - boxHeight) / 2, Math.Max(10, Width - left - right), boxHeight);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!string.IsNullOrEmpty(_suffixText) && _suffixRect.Contains(e.Location))
            {
                EventHandler handler = SuffixClick;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
                return;
            }
            _box.Focus();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hover = !string.IsNullOrEmpty(_suffixText) && _suffixRect.Contains(e.Location);
            if (hover != _suffixHover)
            {
                _suffixHover = hover;
                Cursor = hover ? Cursors.Hand : Cursors.IBeam;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float radius = Theme.S(10f);
            Theme.FillRounded(g, rect, radius, Theme.Input);
            Color border = _invalid ? Theme.Sell : _box.Focused ? Theme.Violet : Theme.Border;
            Theme.DrawRounded(g, rect, radius, border, _box.Focused || _invalid ? 1.5f : 1f);

            if (!string.IsNullOrEmpty(_glyph))
            {
                Theme.DrawText(g, _glyph, Theme.Icon(10f), new Rectangle(Theme.S(12), 0, Theme.S(18), Height), Theme.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
            if (!string.IsNullOrEmpty(_suffixText))
            {
                Theme.DrawText(g, _suffixText, Theme.UiSemibold(9f), _suffixRect,
                    _suffixHover ? Theme.Lavender : Theme.Violet, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
    }

    // =====================================================================
    // ThemedDropDown (searchable)
    // =====================================================================

    public class DropItem
    {
        public DropItem(object value, string text, string subText)
        {
            Value = value;
            Text = text;
            SubText = subText;
        }

        public object Value { get; private set; }
        public string Text { get; private set; }
        public string SubText { get; private set; }

        public override string ToString()
        {
            return Text;
        }
    }

    /// <summary>Dark dropdown with an optional search box (used for the 60-currency lists).</summary>
    public class ThemedDropDown : PaintedControl
    {
        private readonly List<DropItem> _items = new List<DropItem>();
        private DropItem _selected;
        private bool _hover;
        private ToolStripDropDown _popup;

        public event EventHandler SelectionChanged;

        public ThemedDropDown()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Height = Theme.S(40);
            Searchable = true;
            Font = Theme.UiSemibold(10f);
        }

        public bool Searchable { get; set; }

        /// <summary>Show the item's sub-text next to the selected value.</summary>
        public bool ShowSubText { get; set; }

        public string Placeholder { get; set; }

        public List<DropItem> Items
        {
            get { return _items; }
        }

        public void SetItems(IEnumerable<DropItem> items, object selectValue)
        {
            _items.Clear();
            _items.AddRange(items);
            DropItem match = null;
            foreach (DropItem item in _items)
            {
                if (Equals(item.Value, selectValue))
                {
                    match = item;
                    break;
                }
            }
            _selected = match ?? (_items.Count > 0 ? _items[0] : null);
            Invalidate();
        }

        public object SelectedValue
        {
            get { return _selected == null ? null : _selected.Value; }
            set
            {
                foreach (DropItem item in _items)
                {
                    if (Equals(item.Value, value))
                    {
                        Select(item, true);
                        return;
                    }
                }
            }
        }

        public DropItem SelectedItem
        {
            get { return _selected; }
        }

        private void Select(DropItem item, bool raise)
        {
            if (ReferenceEquals(item, _selected))
            {
                return;
            }
            _selected = item;
            Invalidate();
            if (raise)
            {
                EventHandler handler = SelectionChanged;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (Enabled)
            {
                ShowPopup();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.F4 || (e.Alt && e.KeyCode == Keys.Down))
            {
                ShowPopup();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        private void ShowPopup()
        {
            if (_popup != null && _popup.Visible)
            {
                _popup.Close();
                return;
            }

            int itemHeight = Theme.S(36);
            int width = Math.Max(Width, Theme.S(280));

            Panel host = new Panel();
            host.BackColor = Theme.Elevated;
            host.Padding = Theme.S(6, 6, 6, 6);

            ListBox list = new ListBox();
            list.DrawMode = DrawMode.OwnerDrawFixed;
            list.ItemHeight = itemHeight;
            list.BorderStyle = BorderStyle.None;
            list.BackColor = Theme.Elevated;
            list.ForeColor = Theme.Text;
            list.IntegralHeight = false;
            Theme.ApplyDarkScrollbars(list);

            ThemedTextBox search = null;
            if (Searchable && _items.Count > 8)
            {
                search = new ThemedTextBox();
                search.Glyph = Theme.Glyph.Search;
                search.Placeholder = "Search…";
                search.Height = Theme.S(36);
            }

            Action<string> fill = delegate (string filter)
            {
                list.BeginUpdate();
                list.Items.Clear();
                foreach (DropItem item in _items)
                {
                    if (string.IsNullOrEmpty(filter)
                        || item.Text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
                        || (item.SubText != null && item.SubText.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0))
                    {
                        list.Items.Add(item);
                    }
                }
                list.EndUpdate();
                int index = _selected == null ? -1 : list.Items.IndexOf(_selected);
                list.SelectedIndex = index >= 0 ? index : (list.Items.Count > 0 ? 0 : -1);
            };
            fill(null);

            list.DrawItem += delegate (object s, DrawItemEventArgs e)
            {
                if (e.Index < 0)
                {
                    return;
                }
                DropItem item = (DropItem)list.Items[e.Index];
                bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                using (SolidBrush back = new SolidBrush(Theme.Elevated))
                {
                    g.FillRectangle(back, e.Bounds);
                }
                if (selected)
                {
                    Theme.FillRounded(g, Rectangle.Inflate(e.Bounds, -2, -2), Theme.S(8f), Theme.Blend(Theme.Elevated, Theme.Violet, 0.28));
                }
                Rectangle textRect = new Rectangle(e.Bounds.X + Theme.S(10), e.Bounds.Y, e.Bounds.Width - Theme.S(20), e.Bounds.Height);
                Theme.DrawText(g, item.Text, Theme.UiSemibold(9.75f), textRect, Theme.Text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                if (!string.IsNullOrEmpty(item.SubText))
                {
                    int offset = Theme.MeasureText(item.Text, Theme.UiSemibold(9.75f)).Width + Theme.S(10);
                    Rectangle sub = new Rectangle(textRect.X + offset, textRect.Y, textRect.Width - offset, textRect.Height);
                    Theme.DrawText(g, item.SubText, Theme.Ui(9f), sub, Theme.Muted,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                }
            };

            int visibleRows = Math.Min(10, Math.Max(1, _items.Count));
            int listHeight = visibleRows * itemHeight;
            int top = 0;
            if (search != null)
            {
                search.SetBounds(host.Padding.Left, host.Padding.Top, width - host.Padding.Horizontal, search.Height);
                host.Controls.Add(search);
                top = search.Bottom + Theme.S(6);
            }
            else
            {
                top = host.Padding.Top;
            }
            list.SetBounds(host.Padding.Left, top, width - host.Padding.Horizontal, listHeight);
            host.Controls.Add(list);
            host.Size = new Size(width, list.Bottom + host.Padding.Bottom);

            ToolStripControlHost toolHost = new ToolStripControlHost(host);
            toolHost.Margin = Padding.Empty;
            toolHost.Padding = Padding.Empty;
            toolHost.AutoSize = false;
            toolHost.Size = host.Size;

            _popup = new ToolStripDropDown();
            _popup.Padding = new Padding(1);
            _popup.BackColor = Theme.Border;
            _popup.Renderer = new PopupRenderer();
            _popup.Items.Add(toolHost);
            _popup.Closed += delegate { Invalidate(); };

            Action commit = delegate
            {
                DropItem item = list.SelectedItem as DropItem;
                if (item != null)
                {
                    Select(item, true);
                }
                _popup.Close();
            };
            list.MouseClick += delegate { commit(); };
            list.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { commit(); e.Handled = true; }
                if (e.KeyCode == Keys.Escape) { _popup.Close(); e.Handled = true; }
            };
            if (search != null)
            {
                search.TextChanged += delegate { fill(search.Text.Trim()); };
                search.KeyDown += delegate (object s, KeyEventArgs e)
                {
                    if (e.KeyCode == Keys.Down && list.Items.Count > 0) { list.Focus(); e.Handled = true; }
                    if (e.KeyCode == Keys.Enter) { commit(); e.Handled = true; }
                    if (e.KeyCode == Keys.Escape) { _popup.Close(); e.Handled = true; }
                };
            }

            _popup.Show(this, new Point(0, Height + Theme.S(4)));
            if (search != null)
            {
                search.Focus();
            }
            else
            {
                list.Focus();
            }
            if (list.SelectedIndex >= 0)
            {
                list.TopIndex = Math.Max(0, list.SelectedIndex - 3);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float radius = Theme.S(10f);
            bool open = _popup != null && _popup.Visible;
            Theme.FillRounded(g, rect, radius, _hover ? Theme.Blend(Theme.Input, Theme.Violet, 0.08) : Theme.Input);
            Theme.DrawRounded(g, rect, radius, open || Focused ? Theme.Violet : Theme.Border, open || Focused ? 1.5f : 1f);

            Rectangle textRect = new Rectangle(Theme.S(12), 0, Width - Theme.S(44), Height);
            if (_selected == null)
            {
                Theme.DrawText(g, Placeholder ?? "Select…", Theme.Ui(10f), textRect, Theme.Faint,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            }
            else
            {
                Theme.DrawText(g, _selected.Text, Font, textRect, Enabled ? Theme.Text : Theme.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                if (ShowSubText && !string.IsNullOrEmpty(_selected.SubText))
                {
                    int offset = Theme.MeasureText(_selected.Text, Font).Width + Theme.S(8);
                    Rectangle sub = new Rectangle(textRect.X + offset, 0, Math.Max(0, textRect.Width - offset), Height);
                    Theme.DrawText(g, _selected.SubText, Theme.Ui(9f), sub, Theme.Muted,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                }
            }
            Theme.DrawText(g, Theme.Glyph.ChevronDown, Theme.Icon(8.5f), new Rectangle(Width - Theme.S(34), 0, Theme.S(24), Height),
                Theme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private sealed class PopupRenderer : ToolStripRenderer
        {
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (SolidBrush brush = new SolidBrush(Theme.Elevated))
                {
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);
                }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (Pen pen = new Pen(Theme.Border))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
                }
            }
        }
    }

    // =====================================================================
    // SegmentedSwitch (Binance-style Buy | Sell)
    // =====================================================================

    /// <summary>Pill switch with a sliding thumb; each segment can have its own active color.</summary>
    public class SegmentedSwitch : PaintedControl
    {
        private readonly Timer _animation = new Timer();
        private string[] _items = new string[0];
        private Color[] _colors = new Color[0];
        private int _selectedIndex;
        private float _thumbX = -1f;
        private int _hoverIndex = -1;

        public event EventHandler SelectedIndexChanged;

        public SegmentedSwitch()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Height = Theme.S(40);
            Font = Theme.UiSemibold(10f);
            _animation.Interval = 15;
            _animation.Tick += delegate { Animate(); };
        }

        public void SetItems(string[] items, Color[] activeColors)
        {
            _items = items ?? new string[0];
            _colors = activeColors ?? new Color[0];
            _selectedIndex = Math.Min(_selectedIndex, Math.Max(0, _items.Length - 1));
            _thumbX = -1f;
            Invalidate();
        }

        public void SetItemText(int index, string text)
        {
            if (index >= 0 && index < _items.Length)
            {
                _items[index] = text;
                Invalidate();
            }
        }

        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                if (value < 0 || value >= _items.Length || value == _selectedIndex)
                {
                    return;
                }
                _selectedIndex = value;
                _animation.Start();
                Invalidate();
                EventHandler handler = SelectedIndexChanged;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int max = 0;
            foreach (string item in _items)
            {
                max = Math.Max(max, Theme.MeasureText(item, Font).Width);
            }
            return new Size((max + Theme.S(36)) * Math.Max(1, _items.Length) + Theme.S(8), Height);
        }

        private float SegmentWidth
        {
            get { return _items.Length == 0 ? 0f : (Width - Theme.S(8)) / (float)_items.Length; }
        }

        private void Animate()
        {
            float target = Theme.S(4) + SegmentWidth * _selectedIndex;
            if (_thumbX < 0f || Math.Abs(target - _thumbX) < 1f)
            {
                _thumbX = target;
                _animation.Stop();
            }
            else
            {
                _thumbX += (target - _thumbX) * 0.3f;
            }
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int index = SegmentWidth <= 0f ? -1 : (int)((e.X - Theme.S(4)) / SegmentWidth);
            if (index != _hoverIndex)
            {
                _hoverIndex = index;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hoverIndex = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (SegmentWidth > 0f)
            {
                int index = (int)((e.X - Theme.S(4)) / SegmentWidth);
                SelectedIndex = Math.Max(0, Math.Min(_items.Length - 1, index));
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) { SelectedIndex = Math.Max(0, _selectedIndex - 1); }
            if (e.KeyCode == Keys.Right) { SelectedIndex = Math.Min(_items.Length - 1, _selectedIndex + 1); }
            base.OnKeyDown(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            _thumbX = -1f;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            RectangleF track = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float radius = Theme.S(12f);
            Theme.FillRounded(g, track, radius, Theme.Input);
            Theme.DrawRounded(g, track, radius, Focused ? Theme.Blend(Theme.Border, Theme.Violet, 0.6) : Theme.Border, 1f);
            if (_items.Length == 0)
            {
                return;
            }

            if (_thumbX < 0f)
            {
                _thumbX = Theme.S(4) + SegmentWidth * _selectedIndex;
            }
            Color active = _selectedIndex < _colors.Length ? _colors[_selectedIndex] : Theme.Violet;
            RectangleF thumb = new RectangleF(_thumbX, Theme.S(4), SegmentWidth, Height - Theme.S(8));
            Theme.FillRounded(g, thumb, radius - Theme.S(3f), active);

            for (int i = 0; i < _items.Length; i++)
            {
                Rectangle seg = new Rectangle((int)(Theme.S(4) + SegmentWidth * i), 0, (int)SegmentWidth, Height);
                Color color = i == _selectedIndex ? Theme.OnAccent : (i == _hoverIndex ? Theme.Text : Theme.Muted);
                Theme.DrawText(g, _items[i], Font, seg, color, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animation.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // =====================================================================
    // ToggleSwitch
    // =====================================================================

    public class ToggleSwitch : PaintedControl
    {
        private bool _checked;

        public event EventHandler CheckedChanged;

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Height = Theme.S(28);
            Font = Theme.Ui(9.5f);
        }

        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value)
                {
                    return;
                }
                _checked = value;
                Invalidate();
                EventHandler handler = CheckedChanged;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            return new Size(Theme.S(48) + Theme.MeasureText(Text, Font).Width, Height);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            int trackW = Theme.S(38);
            int trackH = Theme.S(20);
            RectangleF track = new RectangleF(0.5f, (Height - trackH) / 2f, trackW, trackH);
            Theme.FillRounded(g, track, trackH / 2f, _checked ? Theme.Violet : Theme.Input);
            Theme.DrawRounded(g, track, trackH / 2f, _checked ? Theme.Violet : Theme.Border, 1f);
            float knob = trackH - Theme.S(6);
            float knobX = _checked ? track.Right - knob - Theme.S(3) : track.X + Theme.S(3);
            using (SolidBrush brush = new SolidBrush(_checked ? Theme.OnAccent : Theme.Muted))
            {
                g.FillEllipse(brush, knobX, track.Y + Theme.S(3), knob, knob);
            }
            Theme.DrawText(g, Text, Font, new Rectangle(trackW + Theme.S(10), 0, Width - trackW - Theme.S(10), Height),
                Theme.TextSoft, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }
    }

    // =====================================================================
    // ThemedSlider
    // =====================================================================

    public class ThemedSlider : PaintedControl
    {
        private decimal _value;
        private bool _dragging;

        public event EventHandler ValueChanged;
        public event EventHandler ValueCommitted;

        public ThemedSlider()
        {
            SetStyle(ControlStyles.Selectable, true);
            TabStop = true;
            Cursor = Cursors.Hand;
            Height = Theme.S(28);
            Minimum = 0m;
            Maximum = 10m;
            Step = 0.5m;
            FillColor = Theme.Violet;
        }

        public decimal Minimum { get; set; }
        public decimal Maximum { get; set; }
        public decimal Step { get; set; }
        public Color FillColor { get; set; }

        public decimal Value
        {
            get { return _value; }
            set
            {
                decimal clamped = Math.Max(Minimum, Math.Min(Maximum, value));
                if (Step > 0m)
                {
                    clamped = Math.Round((clamped - Minimum) / Step, MidpointRounding.AwayFromZero) * Step + Minimum;
                }
                if (clamped == _value)
                {
                    return;
                }
                _value = clamped;
                Invalidate();
                EventHandler handler = ValueChanged;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
        }

        private float TrackLeft { get { return Theme.S(10f); } }
        private float TrackRight { get { return Width - Theme.S(10f); } }

        private void SetFromX(int x)
        {
            float ratio = (x - TrackLeft) / Math.Max(1f, TrackRight - TrackLeft);
            ratio = Math.Max(0f, Math.Min(1f, ratio));
            Value = Minimum + (Maximum - Minimum) * (decimal)ratio;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            _dragging = true;
            SetFromX(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
            {
                SetFromX(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_dragging)
            {
                _dragging = false;
                Commit();
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) { Value -= Step; Commit(); }
            if (e.KeyCode == Keys.Right) { Value += Step; Commit(); }
            base.OnKeyDown(e);
        }

        private void Commit()
        {
            EventHandler handler = ValueCommitted;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            float h = Theme.S(6f);
            float y = (Height - h) / 2f;
            RectangleF track = new RectangleF(TrackLeft, y, TrackRight - TrackLeft, h);
            Theme.FillRounded(g, track, h / 2f, Theme.Input);
            float ratio = Maximum == Minimum ? 0f : (float)((_value - Minimum) / (Maximum - Minimum));
            RectangleF fill = new RectangleF(track.X, y, track.Width * ratio, h);
            if (fill.Width > 0f)
            {
                Theme.FillRounded(g, fill, h / 2f, FillColor);
            }
            float knob = Theme.S(18f);
            float kx = track.X + track.Width * ratio - knob / 2f;
            using (SolidBrush brush = new SolidBrush(Theme.Text))
            {
                g.FillEllipse(brush, kx, (Height - knob) / 2f, knob, knob);
            }
            using (Pen pen = new Pen(FillColor, Theme.S(3f)))
            {
                g.DrawEllipse(pen, kx + 1.5f, (Height - knob) / 2f + 1.5f, knob - 3f, knob - 3f);
            }
        }
    }
}
