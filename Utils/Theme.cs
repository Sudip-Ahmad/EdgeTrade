using System.Drawing;
using System.Windows.Forms;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// EdgeTrade violet palette and control styling helpers.
    /// Base colors: Violet #C549FF, Deep Purple #380052, Lavender #EBBFFF, Black #000000;
    /// Panel, Border and Muted are mixes of those. Green/red/amber are kept only as
    /// semantic accents (ask/bid, up/down, live/offline, errors).
    /// </summary>
    public static class Theme
    {
        // Base palette
        public static readonly Color Violet = ColorTranslator.FromHtml("#C549FF");
        public static readonly Color DeepPurple = ColorTranslator.FromHtml("#380052");
        public static readonly Color Lavender = ColorTranslator.FromHtml("#EBBFFF");
        public static readonly Color Black = ColorTranslator.FromHtml("#000000");

        // Roles
        public static readonly Color Background = Black;
        public static readonly Color Panel = ColorTranslator.FromHtml("#1C0029");   // 50% Deep Purple + Black
        public static readonly Color Card = DeepPurple;
        public static readonly Color Border = ColorTranslator.FromHtml("#5B127D");  // 75% Deep Purple + 25% Violet
        public static readonly Color Accent = Violet;
        public static readonly Color Text = Lavender;
        public static readonly Color Muted = ColorTranslator.FromHtml("#9260A9");   // 50% Lavender + Deep Purple

        // Semantic accents
        public static readonly Color AskGreen = ColorTranslator.FromHtml("#0ECB81");
        public static readonly Color BidRed = ColorTranslator.FromHtml("#F6465D");
        public static readonly Color Amber = ColorTranslator.FromHtml("#F0B90B");

        public static readonly Font BodyFont = new Font("Segoe UI", 9.75F);
        public static readonly Font BoldFont = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.25F);
        public static readonly Font TitleFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Panel;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 32;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 30;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Card;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = SmallFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Card;

            grid.DefaultCellStyle.BackColor = Panel;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = Border;
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Panel;
        }

        public static DataGridViewTextBoxColumn AddTextColumn(DataGridView grid, string name, string header,
                                                              float fillWeight, bool alignRight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.HeaderText = header;
            column.FillWeight = fillWeight;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (alignRight)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            grid.Columns.Add(column);
            return column;
        }

        public static void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Accent;
            button.ForeColor = Background;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Border;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Card;
            button.ForeColor = Text;
            button.Font = BodyFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleInput(Control input)
        {
            input.BackColor = Card;
            input.ForeColor = Text;
            input.Font = BodyFont;

            TextBox textBox = input as TextBox;
            if (textBox != null)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }

            ComboBox combo = input as ComboBox;
            if (combo != null)
            {
                combo.FlatStyle = FlatStyle.Flat;
                combo.DropDownStyle = ComboBoxStyle.DropDownList;

                // DropDownList ignores BackColor under visual styles; owner-draw keeps it on-palette.
                combo.DrawMode = DrawMode.OwnerDrawFixed;
                combo.DrawItem -= DrawThemedComboItem;
                combo.DrawItem += DrawThemedComboItem;
            }
        }

        private static void DrawThemedComboItem(object sender, DrawItemEventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                            && (e.State & DrawItemState.ComboBoxEdit) != DrawItemState.ComboBoxEdit;

            using (SolidBrush back = new SolidBrush(selected ? Border : Card))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
            }
            if (e.Index >= 0)
            {
                TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font, e.Bounds,
                    Text, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }

        /// <summary>Styles a label as a status pill: LIVE (green) or OFFLINE (amber).</summary>
        public static void ApplyApiStatusPill(Label pill, bool isLive, string text)
        {
            pill.Text = "  ● " + text + "  ";
            pill.ForeColor = isLive ? AskGreen : Amber;
            pill.BackColor = isLive ? Color.FromArgb(32, 14, 203, 129) : Color.FromArgb(32, 240, 185, 11);
        }

        public static Color SpreadColor(decimal spreadPct, decimal maxBandPct)
        {
            decimal abs = spreadPct < 0 ? -spreadPct : spreadPct;
            if (abs > maxBandPct)
            {
                return BidRed;
            }
            return abs > maxBandPct / 2m ? Amber : Muted;
        }
    }
}
