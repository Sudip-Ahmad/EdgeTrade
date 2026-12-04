using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    /// <summary>A control that knows how tall it wants to be for a given width.</summary>
    public interface IAutoHeight
    {
        int GetDesiredHeight(int width);
    }

    /// <summary>Layout helpers shared by the panels below.</summary>
    internal static class LayoutUtil
    {
        public static int DesiredHeight(Control child, int width)
        {
            IAutoHeight auto = child as IAutoHeight;
            if (auto != null)
            {
                return auto.GetDesiredHeight(width);
            }
            if (child.AutoSize)
            {
                return child.GetPreferredSize(new Size(width, 0)).Height;
            }
            return child.Height;
        }

        /// <summary>Background color actually visible behind <paramref name="control"/>.</summary>
        public static Color SurfaceColor(Control control)
        {
            Control c = control;
            while (c != null)
            {
                RoundedPanel rounded = c as RoundedPanel;
                if (rounded != null && rounded.FillColor != Color.Empty && rounded.FillColor.A == 255)
                {
                    return rounded.FillColor;
                }
                if (!(c is RoundedPanel) && c.BackColor != Color.Transparent && c.BackColor.A == 255)
                {
                    return c.BackColor;
                }
                c = c.Parent;
            }
            return Theme.Background;
        }
    }

    /// <summary>Base class for transparent, double-buffered, custom-painted controls.</summary>
    public class PaintedControl : Control
    {
        public PaintedControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = Theme.Text;
            Font = Theme.BodyFont;
        }

        protected Color Surface
        {
            get { return LayoutUtil.SurfaceColor(Parent); }
        }
    }

    /// <summary>Stacks children vertically at full width with a fixed gap; can size itself to its content.</summary>
    public class StackPanel : Panel, IAutoHeight
    {
        public StackPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            Gap = Theme.S(12);
            AutoHeight = true;
        }

        public int Gap { get; set; }

        /// <summary>When true the panel resizes its own height to fit the children.</summary>
        public bool AutoHeight { get; set; }

        public StackPanel AddRange(params Control[] children)
        {
            SuspendLayout();
            foreach (Control child in children)
            {
                if (child != null)
                {
                    Controls.Add(child);
                }
            }
            ResumeLayout(true);
            return this;
        }

        public int GetDesiredHeight(int width)
        {
            int inner = Math.Max(0, width - Padding.Horizontal);
            int y = Padding.Top;
            bool any = false;
            foreach (Control child in Controls)
            {
                if (!child.Visible)
                {
                    continue;
                }
                y += LayoutUtil.DesiredHeight(child, inner) + Gap;
                any = true;
            }
            if (any)
            {
                y -= Gap;
            }
            return y + Padding.Bottom;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            int inner = Math.Max(0, ClientSize.Width - Padding.Horizontal);
            int y = Padding.Top;
            foreach (Control child in Controls)
            {
                if (!child.Visible)
                {
                    continue;
                }
                int h = LayoutUtil.DesiredHeight(child, inner);
                child.SetBounds(Padding.Left, y, inner, h);
                y += h + Gap;
            }

            if (AutoHeight)
            {
                int desired = GetDesiredHeight(ClientSize.Width);
                if (Height != desired)
                {
                    Height = desired;
                }
            }
            base.OnLayout(levent);
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.VisibleChanged += Child_Changed;
            e.Control.SizeChanged += Child_Changed;
        }

        private void Child_Changed(object sender, EventArgs e)
        {
            PerformLayout();
            if (Parent != null)
            {
                Parent.PerformLayout();
            }
        }
    }

    /// <summary>
    /// Lays children out left to right. Each child gets a weight (share of the free width)
    /// or a fixed width (its own Width when weight is 0).
    /// </summary>
    public class RowPanel : Panel, IAutoHeight
    {
        private readonly Dictionary<Control, float> _weights = new Dictionary<Control, float>();

        public RowPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            Gap = Theme.S(12);
        }

        public int Gap { get; set; }

        /// <summary>Fixed row height; 0 = tallest child.</summary>
        public int RowHeight { get; set; }

        /// <summary>Vertically center children shorter than the row.</summary>
        public bool CenterVertically { get; set; }

        public RowPanel Add(Control child, float weight)
        {
            _weights[child] = weight;
            Controls.Add(child);
            return this;
        }

        /// <summary>Adds a child that keeps its own width.</summary>
        public RowPanel AddFixed(Control child)
        {
            return Add(child, 0f);
        }

        public RowPanel AddWeighted(params Control[] children)
        {
            foreach (Control child in children)
            {
                Add(child, 1f);
            }
            return this;
        }

        private int[] ComputeWidths(int width)
        {
            List<Control> visible = VisibleChildren();
            int[] widths = new int[visible.Count];
            int fixedTotal = 0;
            float weightTotal = 0f;
            for (int i = 0; i < visible.Count; i++)
            {
                float w = WeightOf(visible[i]);
                if (w <= 0f)
                {
                    widths[i] = visible[i].AutoSize ? visible[i].GetPreferredSize(Size.Empty).Width : visible[i].Width;
                    fixedTotal += widths[i];
                }
                else
                {
                    weightTotal += w;
                }
            }
            int free = Math.Max(0, width - Padding.Horizontal - fixedTotal - Gap * Math.Max(0, visible.Count - 1));
            for (int i = 0; i < visible.Count; i++)
            {
                float w = WeightOf(visible[i]);
                if (w > 0f)
                {
                    widths[i] = weightTotal > 0f ? (int)(free * (w / weightTotal)) : 0;
                }
            }
            return widths;
        }

        private float WeightOf(Control c)
        {
            float w;
            return _weights.TryGetValue(c, out w) ? w : 1f;
        }

        private List<Control> VisibleChildren()
        {
            List<Control> list = new List<Control>();
            foreach (Control c in Controls)
            {
                if (c.Visible)
                {
                    list.Add(c);
                }
            }
            return list;
        }

        public int GetDesiredHeight(int width)
        {
            if (RowHeight > 0)
            {
                return RowHeight + Padding.Vertical;
            }
            List<Control> visible = VisibleChildren();
            int[] widths = ComputeWidths(width);
            int max = 0;
            for (int i = 0; i < visible.Count; i++)
            {
                max = Math.Max(max, LayoutUtil.DesiredHeight(visible[i], widths[i]));
            }
            return max + Padding.Vertical;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            List<Control> visible = VisibleChildren();
            int[] widths = ComputeWidths(ClientSize.Width);
            int rowHeight = RowHeight > 0 ? RowHeight : GetDesiredHeight(ClientSize.Width) - Padding.Vertical;
            int x = Padding.Left;
            for (int i = 0; i < visible.Count; i++)
            {
                int h = rowHeight;
                int y = Padding.Top;
                if (CenterVertically)
                {
                    h = Math.Min(rowHeight, LayoutUtil.DesiredHeight(visible[i], widths[i]));
                    y = Padding.Top + (rowHeight - h) / 2;
                }
                visible[i].SetBounds(x, y, widths[i], h);
                x += widths[i] + Gap;
            }
            base.OnLayout(levent);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            _weights.Remove(e.Control);
            base.OnControlRemoved(e);
        }
    }

    /// <summary>Responsive grid of equal-width tiles; the column count follows the available width.</summary>
    public class WrapGrid : Panel, IAutoHeight
    {
        public WrapGrid()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.Transparent;
            Gap = Theme.S(14);
            MinTileWidth = Theme.S(260);
            MaxColumns = 6;
        }

        public int Gap { get; set; }
        public int MinTileWidth { get; set; }
        public int MaxColumns { get; set; }

        /// <summary>Fixed tile height; 0 = each row is as tall as its tallest tile.</summary>
        public int TileHeight { get; set; }

        public int ColumnsFor(int width)
        {
            int inner = Math.Max(1, width - Padding.Horizontal);
            int cols = Math.Max(1, (inner + Gap) / (MinTileWidth + Gap));
            return Math.Min(cols, Math.Max(1, MaxColumns));
        }

        private int TileWidth(int width, int cols)
        {
            int inner = Math.Max(1, width - Padding.Horizontal);
            return (inner - Gap * (cols - 1)) / cols;
        }

        public int GetDesiredHeight(int width)
        {
            int cols = ColumnsFor(width);
            int tileWidth = TileWidth(width, cols);
            int y = Padding.Top;
            int col = 0;
            int rowMax = 0;
            int count = 0;
            foreach (Control child in Controls)
            {
                if (!child.Visible)
                {
                    continue;
                }
                int h = TileHeight > 0 ? TileHeight : LayoutUtil.DesiredHeight(child, tileWidth);
                rowMax = Math.Max(rowMax, h);
                col++;
                count++;
                if (col == cols)
                {
                    y += rowMax + Gap;
                    col = 0;
                    rowMax = 0;
                }
            }
            if (col > 0)
            {
                y += rowMax + Gap;
            }
            if (count > 0)
            {
                y -= Gap;
            }
            return y + Padding.Bottom;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            int cols = ColumnsFor(ClientSize.Width);
            int tileWidth = TileWidth(ClientSize.Width, cols);
            List<Control> row = new List<Control>();
            int y = Padding.Top;
            foreach (Control child in Controls)
            {
                if (!child.Visible)
                {
                    continue;
                }
                row.Add(child);
                if (row.Count == cols)
                {
                    y = PlaceRow(row, y, tileWidth);
                    row.Clear();
                }
            }
            if (row.Count > 0)
            {
                PlaceRow(row, y, tileWidth);
            }
            base.OnLayout(levent);
        }

        private int PlaceRow(List<Control> row, int y, int tileWidth)
        {
            int rowHeight = 0;
            foreach (Control c in row)
            {
                rowHeight = Math.Max(rowHeight, TileHeight > 0 ? TileHeight : LayoutUtil.DesiredHeight(c, tileWidth));
            }
            int x = Padding.Left;
            foreach (Control c in row)
            {
                c.SetBounds(x, y, tileWidth, rowHeight);
                x += tileWidth + Gap;
            }
            return y + rowHeight + Gap;
        }
    }

    /// <summary>Word-wrapping, transparent text block that reports its height for a width.</summary>
    public class TextBlock : PaintedControl, IAutoHeight
    {
        private bool _singleLine;

        public TextBlock()
        {
            TabStop = false;
        }

        public TextBlock(string text, Font font, Color color) : this()
        {
            Text = text;
            Font = font;
            ForeColor = color;
        }

        public ContentAlignment TextAlign { get; set; }

        public bool SingleLine
        {
            get { return _singleLine; }
            set { _singleLine = value; Invalidate(); }
        }

        private TextFormatFlags Flags
        {
            get
            {
                TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
                flags |= _singleLine ? TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis : TextFormatFlags.WordBreak;
                switch (TextAlign)
                {
                    case ContentAlignment.TopCenter:
                    case ContentAlignment.MiddleCenter:
                    case ContentAlignment.BottomCenter:
                        flags |= TextFormatFlags.HorizontalCenter;
                        break;
                    case ContentAlignment.TopRight:
                    case ContentAlignment.MiddleRight:
                    case ContentAlignment.BottomRight:
                        flags |= TextFormatFlags.Right;
                        break;
                }
                if (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.MiddleCenter
                    || TextAlign == ContentAlignment.MiddleRight)
                {
                    flags |= TextFormatFlags.VerticalCenter;
                }
                return flags;
            }
        }

        public int GetDesiredHeight(int width)
        {
            if (string.IsNullOrEmpty(Text))
            {
                return Font.Height;
            }
            if (_singleLine)
            {
                return TextRenderer.MeasureText("Ag", Font).Height;
            }
            Size size = TextRenderer.MeasureText(Text, Font, new Size(Math.Max(1, width), int.MaxValue), Flags);
            return size.Height;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size size = TextRenderer.MeasureText(Text ?? string.Empty, Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            return new Size(size.Width + 1, size.Height);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
            if (Parent != null)
            {
                Parent.PerformLayout();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            TextRenderer.DrawText(e.Graphics, Text ?? string.Empty, Font, ClientRectangle, ForeColor, Flags);
        }
    }

    /// <summary>
    /// Vertically scrolling page host: keeps a single content control at full width and
    /// lets the page (not the inner grids) scroll.
    /// </summary>
    public class ScrollPage : Panel
    {
        private Control _content;

        public ScrollPage()
        {
            AutoScroll = true;
            BackColor = Theme.Background;
            Padding = Theme.S(24, 20, 24, 24);
            Theme.ApplyDarkScrollbars(this);
        }

        public Control Content
        {
            get { return _content; }
            set
            {
                if (_content != null)
                {
                    Controls.Remove(_content);
                }
                _content = value;
                if (_content != null)
                {
                    Controls.Add(_content);
                    LayoutContent();
                }
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            LayoutContent();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            LayoutContent();
        }

        public void LayoutContent()
        {
            if (_content == null)
            {
                return;
            }
            int width = Math.Max(Theme.S(320), ClientSize.Width - Padding.Horizontal);
            int height = LayoutUtil.DesiredHeight(_content, width);
            if (!VerticalScroll.Visible && height + Padding.Vertical > ClientSize.Height)
            {
                // A vertical scrollbar is about to appear: leave room so no horizontal one does.
                width = Math.Max(Theme.S(320), width - SystemInformation.VerticalScrollBarWidth);
                height = LayoutUtil.DesiredHeight(_content, width);
            }
            HorizontalScroll.Visible = false;
            _content.SetBounds(Padding.Left + AutoScrollPosition.X, Padding.Top + AutoScrollPosition.Y, width, height);
            AutoScrollMinSize = new Size(0, height + Padding.Vertical);
        }
    }
}
