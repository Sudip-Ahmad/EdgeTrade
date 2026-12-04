using System;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    public enum CellKind
    {
        Text,
        Muted,
        Mono,
        MonoBold,
        Badge,
        Button,
        Person,
        TwoLine,
        Buttons
    }

    /// <summary>Colored pill value for <see cref="CellKind.Badge"/> cells.</summary>
    public class GridBadge
    {
        public GridBadge(string text, Color color)
        {
            Text = text;
            Color = color;
        }

        public string Text { get; private set; }
        public Color Color { get; private set; }

        public override string ToString() { return Text; }
    }

    /// <summary>Button value for <see cref="CellKind.Button"/> cells (null = no button).</summary>
    public class GridButton
    {
        public GridButton(string text, ButtonVariant variant, string command)
        {
            Text = text;
            Variant = variant;
            Command = command;
        }

        public string Text { get; private set; }
        public ButtonVariant Variant { get; private set; }
        public string Command { get; private set; }

        public override string ToString() { return Text; }
    }

    /// <summary>Several buttons in one cell (e.g. Approve / Reject).</summary>
    public class GridButtons
    {
        public GridButtons(params GridButton[] buttons)
        {
            Buttons = buttons ?? new GridButton[0];
        }

        public GridButton[] Buttons { get; private set; }

        public override string ToString() { return string.Empty; }
    }

    /// <summary>Avatar + two lines (name / detail).</summary>
    public class GridPerson
    {
        public GridPerson(string name, string detail, string tag)
        {
            Name = name;
            Detail = detail;
            Tag = tag;
        }

        public string Name { get; private set; }
        public string Detail { get; private set; }
        /// <summary>Small pill after the name, e.g. "YOU".</summary>
        public string Tag { get; private set; }

        public override string ToString() { return Name; }
    }

    /// <summary>Bold first line + muted second line.</summary>
    public class GridTwoLine
    {
        public GridTwoLine(string top, string bottom, Color topColor)
        {
            Top = top;
            Bottom = bottom;
            TopColor = topColor;
        }

        public string Top { get; private set; }
        public string Bottom { get; private set; }
        public Color TopColor { get; private set; }

        public override string ToString() { return Top; }
    }

    public class GridButtonEventArgs : EventArgs
    {
        public GridButtonEventArgs(int rowIndex, string command, object rowTag)
        {
            RowIndex = rowIndex;
            Command = command;
            RowTag = rowTag;
        }

        public int RowIndex { get; private set; }
        public string Command { get; private set; }
        public object RowTag { get; private set; }
    }

    /// <summary>
    /// Fully themed DataGridView: custom-painted header, hover rows, badges, avatars and
    /// in-row action buttons. Reports a desired height so pages scroll instead of grids.
    /// </summary>
    public class ThemedGrid : DataGridView, IAutoHeight
    {
        private int _hoverRow = -1;
        private Point _mouse = new Point(-1, -1);

        public event EventHandler<GridButtonEventArgs> ButtonClick;

        public ThemedGrid()
        {
            DoubleBuffered = true;
            BackgroundColor = Theme.Card;
            BorderStyle = BorderStyle.None;
            GridColor = Theme.BorderSoft;
            EnableHeadersVisualStyles = false;
            CellBorderStyle = DataGridViewCellBorderStyle.None;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = Theme.S(38);
            RowHeadersVisible = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            AllowUserToResizeColumns = false;
            AllowUserToOrderColumns = false;
            ReadOnly = true;
            MultiSelect = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            RowTemplate.Height = Theme.S(44);
            ScrollBars = ScrollBars.Vertical;
            StandardTab = true;
            MaxVisibleRows = 12;
            MinVisibleRows = 3;

            DefaultCellStyle.BackColor = Theme.Card;
            DefaultCellStyle.ForeColor = Theme.Text;
            DefaultCellStyle.Font = Theme.Ui(9.5f);
            DefaultCellStyle.SelectionBackColor = Theme.Card;
            DefaultCellStyle.SelectionForeColor = Theme.Text;
            DefaultCellStyle.Padding = new Padding(Theme.S(12), 0, Theme.S(12), 0);
            ColumnHeadersDefaultCellStyle.BackColor = Theme.CardHeader;
            ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
            ColumnHeadersDefaultCellStyle.Font = Theme.UiSemibold(8.25f);
            ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.CardHeader;
        }

        /// <summary>Message drawn when there are no rows.</summary>
        public string EmptyText { get; set; }

        public int MaxVisibleRows { get; set; }
        public int MinVisibleRows { get; set; }

        public DataGridViewTextBoxColumn AddColumn(string name, string header, float weight, CellKind kind, bool alignRight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = weight;
            column.Tag = kind;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            column.DefaultCellStyle.Alignment = alignRight ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
            column.HeaderCell.Style.Alignment = column.DefaultCellStyle.Alignment;
            Columns.Add(column);
            return column;
        }

        public int AddRow(object tag, params object[] values)
        {
            int index = Rows.Add(values);
            Rows[index].Tag = tag;
            return index;
        }

        public int GetDesiredHeight(int width)
        {
            int rows = Math.Max(MinVisibleRows, Math.Min(MaxVisibleRows, Rows.Count));
            return ColumnHeadersHeight + rows * RowTemplate.Height + 2;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyDarkScrollbars(VerticalScrollBar);
            Theme.ApplyDarkScrollbars(HorizontalScrollBar);
        }

        protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
        {
            base.OnRowsAdded(e);
            NotifyHeight();
        }

        protected override void OnRowsRemoved(DataGridViewRowsRemovedEventArgs e)
        {
            base.OnRowsRemoved(e);
            NotifyHeight();
        }

        private void NotifyHeight()
        {
            Control parent = Parent;
            while (parent != null)
            {
                parent.PerformLayout();
                if (parent is ScrollPage)
                {
                    break;
                }
                parent = parent.Parent;
            }
        }

        // ---------------------------------------------------------------
        // Mouse / hover / buttons
        // ---------------------------------------------------------------

        protected override void OnCellMouseEnter(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseEnter(e);
            if (e.RowIndex != _hoverRow)
            {
                int old = _hoverRow;
                _hoverRow = e.RowIndex;
                InvalidateRowSafe(old);
                InvalidateRowSafe(_hoverRow);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            int old = _hoverRow;
            _hoverRow = -1;
            _mouse = new Point(-1, -1);
            InvalidateRowSafe(old);
            Cursor = Cursors.Default;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mouse = e.Location;
            HitTestInfo hit = HitTest(e.X, e.Y);
            bool overButton = false;
            if (hit.RowIndex >= 0 && hit.ColumnIndex >= 0)
            {
                Rectangle cell = GetCellDisplayRectangle(hit.ColumnIndex, hit.RowIndex, false);
                overButton = HitButton(hit.ColumnIndex, hit.RowIndex, cell, e.Location) != null;
                InvalidateCell(hit.ColumnIndex, hit.RowIndex);
            }
            Cursor = overButton ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            HitTestInfo hit = HitTest(e.X, e.Y);
            if (hit.RowIndex < 0 || hit.ColumnIndex < 0)
            {
                return;
            }
            Rectangle cell = GetCellDisplayRectangle(hit.ColumnIndex, hit.RowIndex, false);
            GridButton button = HitButton(hit.ColumnIndex, hit.RowIndex, cell, e.Location);
            if (button != null)
            {
                EventHandler<GridButtonEventArgs> handler = ButtonClick;
                if (handler != null)
                {
                    handler(this, new GridButtonEventArgs(hit.RowIndex, button.Command, Rows[hit.RowIndex].Tag));
                }
            }
        }

        private void InvalidateRowSafe(int row)
        {
            if (row >= 0 && row < Rows.Count)
            {
                InvalidateRow(row);
            }
        }

        private GridButton HitButton(int col, int row, Rectangle cell, Point location)
        {
            object value = Rows[row].Cells[col].Value;
            GridButton single = value as GridButton;
            GridButtons many = value as GridButtons;
            if (single != null)
            {
                return ButtonRect(single, cell, col, 0, 1).Contains(location) ? single : null;
            }
            if (many != null)
            {
                Rectangle[] rects = ButtonRects(many, cell, col);
                for (int i = 0; i < rects.Length; i++)
                {
                    if (rects[i].Contains(location))
                    {
                        return many.Buttons[i];
                    }
                }
            }
            return null;
        }

        private Rectangle ButtonRect(GridButton button, Rectangle cell, int col, int offsetRight, int count)
        {
            Font font = Theme.UiSemibold(8.75f);
            int w = Theme.MeasureText(button.Text, font).Width + Theme.S(24);
            int h = Theme.S(30);
            bool right = Columns[col].DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight;
            int x = right ? cell.Right - Theme.S(12) - offsetRight - w : cell.X + Theme.S(12) + offsetRight;
            return new Rectangle(x, cell.Y + (cell.Height - h) / 2, w, h);
        }

        private Rectangle[] ButtonRects(GridButtons many, Rectangle cell, int col)
        {
            Rectangle[] rects = new Rectangle[many.Buttons.Length];
            int offset = 0;
            for (int i = many.Buttons.Length - 1; i >= 0; i--)
            {
                rects[i] = ButtonRect(many.Buttons[i], cell, col, offset, many.Buttons.Length);
                offset += rects[i].Width + Theme.S(8);
            }
            return rects;
        }

        // ---------------------------------------------------------------
        // Painting
        // ---------------------------------------------------------------

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);
            Graphics g = e.Graphics;
            Theme.PrepareGraphics(g);
            Rectangle r = e.CellBounds;

            if (e.RowIndex < 0)
            {
                using (SolidBrush back = new SolidBrush(Theme.CardHeader))
                {
                    g.FillRectangle(back, r);
                }
                if (e.ColumnIndex >= 0)
                {
                    bool right = Columns[e.ColumnIndex].DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight;
                    Rectangle text = new Rectangle(r.X + Theme.S(12), r.Y, r.Width - Theme.S(24), r.Height);
                    Theme.DrawText(g, (Convert.ToString(e.Value) ?? string.Empty).ToUpperInvariant(), Theme.UiSemibold(8f), text, Theme.Muted,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | (right ? TextFormatFlags.Right : TextFormatFlags.Left));
                }
                e.Handled = true;
                return;
            }
            if (e.ColumnIndex < 0)
            {
                return;
            }

            Color surface = e.RowIndex == _hoverRow ? Theme.Blend(Theme.Card, Theme.Violet, 0.08) : Theme.Card;
            using (SolidBrush back = new SolidBrush(surface))
            {
                g.FillRectangle(back, r);
            }
            using (Pen line = new Pen(Theme.BorderSoft))
            {
                g.DrawLine(line, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
            }

            DataGridViewColumn column = Columns[e.ColumnIndex];
            CellKind kind = column.Tag is CellKind ? (CellKind)column.Tag : CellKind.Text;
            bool alignRight = column.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight;
            TextFormatFlags align = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                                    | (alignRight ? TextFormatFlags.Right : TextFormatFlags.Left);
            Rectangle content = new Rectangle(r.X + Theme.S(12), r.Y, r.Width - Theme.S(24), r.Height);
            DataGridViewCellStyle style = Rows[e.RowIndex].Cells[e.ColumnIndex].Style;
            Color fore = style.ForeColor.IsEmpty ? Theme.Text : style.ForeColor;
            object value = e.Value;

            switch (kind)
            {
                case CellKind.Muted:
                    Theme.DrawText(g, Convert.ToString(value), Theme.Ui(9f), content, style.ForeColor.IsEmpty ? Theme.Muted : fore, align);
                    break;
                case CellKind.Mono:
                    Theme.DrawText(g, Convert.ToString(value), Theme.Mono(9.25f), content, fore, align);
                    break;
                case CellKind.MonoBold:
                    Theme.DrawText(g, Convert.ToString(value), Theme.MonoSemibold(10f), content, fore, align);
                    break;
                case CellKind.Badge:
                    PaintBadge(g, value as GridBadge, content, surface, alignRight);
                    break;
                case CellKind.Button:
                    GridButton button = value as GridButton;
                    if (button != null)
                    {
                        PaintButton(g, button, ButtonRect(button, r, e.ColumnIndex, 0, 1), surface);
                    }
                    break;
                case CellKind.Buttons:
                    GridButtons many = value as GridButtons;
                    if (many != null)
                    {
                        Rectangle[] rects = ButtonRects(many, r, e.ColumnIndex);
                        for (int i = 0; i < rects.Length; i++)
                        {
                            PaintButton(g, many.Buttons[i], rects[i], surface);
                        }
                    }
                    break;
                case CellKind.Person:
                    PaintPerson(g, value as GridPerson, content, surface);
                    break;
                case CellKind.TwoLine:
                    PaintTwoLine(g, value as GridTwoLine, content, alignRight);
                    break;
                default:
                    Theme.DrawText(g, Convert.ToString(value), Theme.Ui(9.5f), content, fore, align);
                    break;
            }
            e.Handled = true;
        }

        private static void PaintBadge(Graphics g, GridBadge badge, Rectangle content, Color surface, bool alignRight)
        {
            if (badge == null || string.IsNullOrEmpty(badge.Text))
            {
                return;
            }
            Font font = Theme.UiSemibold(8.25f);
            int w = Theme.MeasureText(badge.Text, font).Width + Theme.S(18);
            int h = Theme.S(24);
            int x = alignRight ? content.Right - w : content.X;
            Rectangle pill = new Rectangle(x, content.Y + (content.Height - h) / 2, w, h);
            Theme.FillRounded(g, pill, h / 2f, Theme.Blend(surface, badge.Color, 0.17));
            Theme.DrawRounded(g, pill, h / 2f, Theme.Blend(surface, badge.Color, 0.4), 1f);
            Theme.DrawText(g, badge.Text, font, pill, badge.Color, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private void PaintButton(Graphics g, GridButton button, Rectangle rect, Color surface)
        {
            bool hover = rect.Contains(_mouse);
            Color back;
            Color fore;
            Color border = Color.Empty;
            switch (button.Variant)
            {
                case ButtonVariant.Buy:
                    back = hover ? Theme.Blend(Theme.Buy, Color.White, 0.18) : Theme.Buy; fore = Theme.OnAccent; break;
                case ButtonVariant.Sell:
                    back = hover ? Theme.Blend(Theme.Sell, Color.White, 0.18) : Theme.Sell; fore = Theme.OnAccent; break;
                case ButtonVariant.Primary:
                    back = hover ? Theme.VioletHover : Theme.Violet; fore = Theme.OnAccent; break;
                case ButtonVariant.Gold:
                    back = hover ? Theme.Blend(Theme.Gold, Color.White, 0.25) : Theme.Gold; fore = Theme.OnAccent; break;
                case ButtonVariant.Danger:
                    back = hover ? Theme.Sell : Theme.Blend(surface, Theme.Sell, 0.16);
                    fore = hover ? Theme.OnAccent : Theme.Sell;
                    border = hover ? Color.Empty : Theme.Blend(surface, Theme.Sell, 0.45);
                    break;
                case ButtonVariant.Soft:
                    back = Theme.Blend(surface, Theme.Violet, hover ? 0.3 : 0.18); fore = Theme.Lavender; break;
                default:
                    back = hover ? Theme.Blend(Theme.Elevated, Theme.Violet, 0.16) : Theme.Elevated;
                    fore = Theme.Text;
                    border = Theme.Border;
                    break;
            }
            Theme.FillRounded(g, rect, Theme.S(8f), back);
            if (border != Color.Empty)
            {
                Theme.DrawRounded(g, new RectangleF(rect.X + 0.5f, rect.Y + 0.5f, rect.Width - 1f, rect.Height - 1f), Theme.S(8f), border, 1f);
            }
            Theme.DrawText(g, button.Text, Theme.UiSemibold(8.75f), rect, fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        private static void PaintPerson(Graphics g, GridPerson person, Rectangle content, Color surface)
        {
            if (person == null)
            {
                return;
            }
            int size = Theme.S(32);
            Rectangle avatar = new Rectangle(content.X, content.Y + (content.Height - size) / 2, size, size);
            Theme.DrawAvatar(g, avatar, person.Name, surface);
            int textX = avatar.Right + Theme.S(10);
            int half = content.Height / 2;
            Font nameFont = Theme.UiSemibold(9.5f);
            Rectangle nameRect = new Rectangle(textX, content.Y + half - Theme.S(18), content.Right - textX, Theme.S(18));
            Theme.DrawText(g, person.Name, nameFont, nameRect, Theme.Text, TextFormatFlags.Bottom | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            if (!string.IsNullOrEmpty(person.Tag))
            {
                int nameWidth = Math.Min(nameRect.Width, Theme.MeasureText(person.Name, nameFont).Width);
                Font tagFont = Theme.UiSemibold(7f);
                int tw = Theme.MeasureText(person.Tag, tagFont).Width + Theme.S(10);
                Rectangle tag = new Rectangle(textX + nameWidth + Theme.S(6), nameRect.Y + Theme.S(2), tw, Theme.S(16));
                Theme.FillRounded(g, tag, Theme.S(4f), Theme.Blend(surface, Theme.Violet, 0.3));
                Theme.DrawText(g, person.Tag, tagFont, tag, Theme.Lavender, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
            Rectangle detail = new Rectangle(textX, content.Y + half + Theme.S(1), content.Right - textX, Theme.S(18));
            Theme.DrawText(g, person.Detail, Theme.Ui(8.25f), detail, Theme.Muted, TextFormatFlags.Top | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private static void PaintTwoLine(Graphics g, GridTwoLine value, Rectangle content, bool alignRight)
        {
            if (value == null)
            {
                return;
            }
            TextFormatFlags h = alignRight ? TextFormatFlags.Right : TextFormatFlags.Left;
            int half = content.Height / 2;
            Theme.DrawText(g, value.Top, Theme.MonoSemibold(9.5f),
                new Rectangle(content.X, content.Y + half - Theme.S(18), content.Width, Theme.S(18)),
                value.TopColor.IsEmpty ? Theme.Text : value.TopColor, TextFormatFlags.Bottom | h | TextFormatFlags.EndEllipsis);
            Theme.DrawText(g, value.Bottom, Theme.Ui(8.25f),
                new Rectangle(content.X, content.Y + half + Theme.S(1), content.Width, Theme.S(18)),
                Theme.Muted, TextFormatFlags.Top | h | TextFormatFlags.EndEllipsis);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Rows.Count == 0 && !string.IsNullOrEmpty(EmptyText))
            {
                Rectangle area = new Rectangle(0, ColumnHeadersHeight, Width, Height - ColumnHeadersHeight);
                Theme.DrawText(e.Graphics, EmptyText, Theme.Ui(9.5f), area, Theme.Muted,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
            }
        }
    }
}
