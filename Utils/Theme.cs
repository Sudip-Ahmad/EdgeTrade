using System.Drawing;
using System.Windows.Forms;

namespace EdgeTrade.Utils
{
    /// <summary>Binance-style dark palette and control styling helpers.</summary>
    public static class Theme
    {
        public static readonly Color Background = ColorTranslator.FromHtml("#0B0E11");
        public static readonly Color Panel = ColorTranslator.FromHtml("#181A20");
        public static readonly Color Card = ColorTranslator.FromHtml("#1E2329");
        public static readonly Color Border = ColorTranslator.FromHtml("#2B3139");
        public static readonly Color Gold = ColorTranslator.FromHtml("#FCD535");
        public static readonly Color AskGreen = ColorTranslator.FromHtml("#0ECB81");
        public static readonly Color BidRed = ColorTranslator.FromHtml("#F6465D");
        public static readonly Color Text = ColorTranslator.FromHtml("#EAECEF");
        public static readonly Color Muted = ColorTranslator.FromHtml("#848E9C");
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
            button.BackColor = Gold;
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
