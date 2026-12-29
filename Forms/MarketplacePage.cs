using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// The P2P marketplace.
    ///   Buy tab  = shows people who SELL (their "Sell" ads), cheapest first.
    ///   Sell tab = shows people who BUY (their "Buy" ads), highest price first.
    /// Every price is in the trader's pricing currency (BaseCurrency).
    /// </summary>
    public partial class MarketplacePage : UserControl
    {
        private readonly OrderRepository _orders = new OrderRepository();
        private string _adSide = "Sell";   // which ads are listed
        private decimal _bandPct = 5;

        // Fonts used when drawing the table rows.
        private readonly Font _nameFont = new Font("Segoe UI Variable Text Semibold", 10f);
        private readonly Font _smallFont = new Font("Segoe UI Variable Text", 8.25f);
        private readonly Font _priceFont = new Font("Bahnschrift SemiBold", 11f);

        public MarketplacePage()
        {
            InitializeComponent();
            dgvAds.AutoGenerateColumns = false;
            Disposed += delegate { _nameFont.Dispose(); _smallFont.Dispose(); _priceFont.Dispose(); };
        }

        private string PriceCurrency
        {
            get { return Session.CurrentUser.BaseCurrency; }
        }

        private void MarketplacePage_Load(object sender, EventArgs e)
        {
            // Fill the currency filter with every currency except the one prices are shown in.
            cboCurrency.Items.Add("All");
            foreach (DataRow row in new CurrencyRepository().GetCurrencies().Rows)
            {
                string code = (string)row["CurrencyCode"];
                if (code != PriceCurrency)
                {
                    cboCurrency.Items.Add(code);
                }
            }

            // Hide the chip for the pricing currency (you cannot buy BDT with BDT).
            foreach (Control chip in flpChips.Controls)
            {
                chip.Visible = (string)chip.Tag != PriceCurrency;
            }

            DataRow settings = new AdminRepository().GetSettings();
            _bandPct = (decimal)settings["PriceBandPct"];
            lblBadge.Text = "±" + _bandPct.ToString("0.0") + "% band  ·  " +
                            ((decimal)settings["FeePct"]).ToString("0.00") + "% fee";

            cboTrader.SelectedIndex = 0;   // All traders
            cboPrice.SelectedIndex = 0;    // Any price

            // Start on USD (or EUR when prices are in USD). This also calls LoadAds().
            cboCurrency.SelectedItem = PriceCurrency == "USD" ? "EUR" : "USD";
        }

        private void LoadAds()
        {
            string currency = cboCurrency.SelectedIndex <= 0 ? null : (string)cboCurrency.SelectedItem;
            DataTable ads = _orders.GetOrderBook(_adSide, PriceCurrency, currency, txtSearch.Text.Trim());

            DataView view = ads.DefaultView;
            view.RowFilter = BuildRowFilter();
            dgvAds.DataSource = view;

            string what = currency ?? "currencies";
            lblGridTitle.Text = _adSide == "Sell"
                ? "Sellers offering " + what + "  ·  priced in " + PriceCurrency + ", cheapest first"
                : "Buyers looking for " + what + "  ·  priced in " + PriceCurrency + ", highest first";
            lblAdCount.Text = view.Count + (view.Count == 1 ? " ad" : " ads");

            // The live rate of the chosen currency and the allowed price band, so traders can compare prices.
            if (currency == null)
            {
                lblBenchmark.Text = "Pick a currency to see its API benchmark and price band.";
            }
            else
            {
                decimal live = Rates.Price(currency, PriceCurrency);
                lblBenchmark.Text = "API benchmark   1 " + currency + " = " + live.ToString("N4") + " " + PriceCurrency +
                                    "    ·    band " + (live * (1 - _bandPct / 100)).ToString("N4") +
                                    " – " + (live * (1 + _bandPct / 100)).ToString("N4");
            }
            HighlightChip(currency ?? "All");
        }

        /// <summary>The trader, price and "Min. amount" filters. They narrow the ads already loaded.</summary>
        private string BuildRowFilter()
        {
            // The drop-down positions match the number of trades: 0 = all, 1 = 1 or more, 2 = 2 or more.
            string filter = "CompletedTrades >= " + cboTrader.SelectedIndex;

            if (cboPrice.SelectedIndex == 1)
            {
                filter += " AND VsLive >= -1 AND VsLive <= 1";
            }
            else if (cboPrice.SelectedIndex == 2)
            {
                filter += " AND VsLive >= -0.5 AND VsLive <= 0.5";
            }

            decimal minimum;
            if (decimal.TryParse(txtMinAmount.Text, out minimum) && minimum > 0)
            {
                filter += " AND RemainingQuantity >= " + minimum.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            return filter;
        }

        // ---------------------------------------------------------------
        // Buttons
        // ---------------------------------------------------------------

        private void btnBuyTab_Click(object sender, EventArgs e)
        {
            _adSide = "Sell";
            btnBuyTab.BackColor = AppColors.Buy;
            btnBuyTab.ForeColor = AppColors.DarkText;
            btnSellTab.BackColor = AppColors.Input;
            btnSellTab.ForeColor = AppColors.Muted;
            colAction.Text = "Buy";
            colAction.DefaultCellStyle.BackColor = AppColors.Buy;
            colAction.DefaultCellStyle.SelectionBackColor = AppColors.Buy;
            colPrice.DefaultCellStyle.ForeColor = AppColors.Buy;
            colPrice.DefaultCellStyle.SelectionForeColor = AppColors.Buy;
            LoadAds();
        }

        private void btnSellTab_Click(object sender, EventArgs e)
        {
            _adSide = "Buy";
            btnSellTab.BackColor = AppColors.Sell;
            btnSellTab.ForeColor = AppColors.DarkText;
            btnBuyTab.BackColor = AppColors.Input;
            btnBuyTab.ForeColor = AppColors.Muted;
            colAction.Text = "Sell";
            colAction.DefaultCellStyle.BackColor = AppColors.Sell;
            colAction.DefaultCellStyle.SelectionBackColor = AppColors.Sell;
            colPrice.DefaultCellStyle.ForeColor = AppColors.Sell;
            colPrice.DefaultCellStyle.SelectionForeColor = AppColors.Sell;
            LoadAds();
        }

        private void cboCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAds();
        }

        /// <summary>A currency chip just picks that currency in the drop-down (which reloads the ads).</summary>
        private void chip_Click(object sender, EventArgs e)
        {
            cboCurrency.SelectedItem = (string)((Button)sender).Tag;
        }

        private void txtMinAmount_TextChanged(object sender, EventArgs e)
        {
            LoadAds();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadAds();
        }

        /// <summary>The trader and price drop-downs.</summary>
        private void cboFilter_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadAds();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAds();
        }

        /// <summary>The Buy / Sell button inside each row of the table.</summary>
        private void dgvAds_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
            {
                return;   // the click was not on a Buy / Sell button
            }

            int orderId = (int)dgvAds.Rows[e.RowIndex].Cells[colOrderId.Index].Value;
            using (TakeAdForm takeAd = new TakeAdForm(orderId))
            {
                if (takeAd.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show("Trade T-" + takeAd.TradeId + " opened.\n\nIt is on hold until the seller confirms the payment " +
                                    "and an admin approves it. You can follow it in My orders & trades.",
                                    "Trade opened", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAds();
                    RefreshMainWindow();
                }
            }
        }

        private void btnPostAd_Click(object sender, EventArgs e)
        {
            using (PostAdForm postAd = new PostAdForm())
            {
                if (postAd.ShowDialog(this) == DialogResult.OK)
                {
                    LoadAds();
                    RefreshMainWindow();
                }
            }
        }

        private void btnMyAds_Click(object sender, EventArgs e)
        {
            ((TraderForm)ParentForm).ShowMyOrders();
        }

        private void RefreshMainWindow()
        {
            ((TraderForm)ParentForm).RefreshSidebar();
        }

        /// <summary>Colours the chip of the selected currency violet.</summary>
        private void HighlightChip(string code)
        {
            foreach (Control chip in flpChips.Controls)
            {
                bool selected = (string)chip.Tag == code;
                chip.BackColor = selected ? AppColors.Violet : AppColors.Input;
                chip.ForeColor = selected ? AppColors.DarkText : AppColors.Muted;
            }
        }

        // ---------------------------------------------------------------
        // How the table looks
        // ---------------------------------------------------------------

        /// <summary>Turns raw values into display text: the price with its currency, and "Buy USD" on the button.</summary>
        private void dgvAds_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataRowView ad = (DataRowView)dgvAds.Rows[e.RowIndex].DataBoundItem;

            if (e.ColumnIndex == colPrice.Index)
            {
                decimal price = (decimal)ad["Price"];
                e.Value = price.ToString(price >= 10 ? "N2" : "N4") + " " + ad["PriceCurrency"];
                e.CellStyle.Font = _priceFont;
                e.CellStyle.ForeColor = _adSide == "Sell" ? AppColors.Buy : AppColors.Sell;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colAction.Index)
            {
                e.Value = (_adSide == "Sell" ? "Buy " : "Sell ") + ad["Currency"];
                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Draws four cells ourselves: the advertiser (avatar + two lines), the "vs. live" pill,
        /// the two-line availability, and a rounded trade button. The others draw normally.
        /// </summary>
        private void dgvAds_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            int column = e.ColumnIndex;
            if (e.RowIndex < 0 || (column != colAdvertiser.Index && column != colVsLive.Index &&
                                   column != colAvailable.Index && column != colAction.Index))
            {
                return;   // headers and the other columns: let the grid draw them
            }

            // The row background (lighter when selected) and the line under the row.
            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            using (SolidBrush background = new SolidBrush(selected ? AppColors.Elevated : AppColors.Card))
            {
                e.Graphics.FillRectangle(background, e.CellBounds);
            }
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            DataRowView ad = (DataRowView)dgvAds.Rows[e.RowIndex].DataBoundItem;
            if (column == colAdvertiser.Index) DrawAdvertiser(e.Graphics, e.CellBounds, ad);
            else if (column == colVsLive.Index) DrawVsLive(e.Graphics, e.CellBounds, (decimal)ad["VsLive"]);
            else if (column == colAvailable.Index) DrawAvailable(e.Graphics, e.CellBounds, ad);
            else DrawTradeButton(e.Graphics, e.CellBounds, (string)e.FormattedValue);
            e.Handled = true;
        }


        private void DrawAdvertiser(Graphics g, Rectangle cell, DataRowView ad)
        {
            float s = g.DpiX / 96f;   // 1 at 100%, 1.5 at 150%
            string name = (string)ad["AdvertiserName"];

            // Avatar: a tinted rounded square with the initials.
            int size = (int)(34 * s);
            Rectangle avatar = new Rectangle(cell.X + (int)(12 * s), cell.Y + (cell.Height - size) / 2, size, size);
            Color tint = AvatarColor(name);
            Shapes.FillRounded(g, avatar, 8 * s, Shapes.Mix(AppColors.Card, tint, 0.22), Shapes.Mix(AppColors.Card, tint, 0.55));
            TextRenderer.DrawText(g, Initials(name), _nameFont, avatar, tint,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Name and rating on top, "3 trades  ·  100% completion" underneath.
            int completed = (int)ad["CompletedTrades"];
            int rejected = (int)ad["RejectedTrades"];
            int completion = completed + rejected == 0 ? 100 : completed * 100 / (completed + rejected);
            string details = completed + (completed == 1 ? " trade" : " trades") + "  ·  " + completion + "% completion";
            decimal rating = (decimal)ad["Rating"];   // 0 = nobody has rated this trader yet
            string stars = rating > 0 ? "★ " + rating.ToString("0.0") + " / 5" : "No ratings yet";

            int left = avatar.Right + (int)(12 * s);
            Rectangle top = new Rectangle(left, cell.Y, cell.Right - left, cell.Height / 2);
            Rectangle bottom = new Rectangle(left, cell.Y + cell.Height / 2, cell.Right - left, cell.Height / 2);
            TextRenderer.DrawText(g, name, _nameFont, top, AppColors.Text, TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);

            // The rating goes right after the name.
            int nameWidth = TextRenderer.MeasureText(name, _nameFont).Width;
            Rectangle afterName = new Rectangle(left + nameWidth, cell.Y, cell.Right - left - nameWidth, cell.Height / 2);
            TextRenderer.DrawText(g, stars, _smallFont, afterName, rating > 0 ? AppColors.Escrow : AppColors.Muted,
                                  TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, details, _smallFont, bottom, AppColors.Muted, TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
        }

        /// <summary>A coloured pill: mint when close to the live rate, gold a little away, coral far away.</summary>
        private void DrawVsLive(Graphics g, Rectangle cell, decimal percent)
        {
            float s = g.DpiX / 96f;   // 1 at 100%, 1.5 at 150%
            string text = percent.ToString("+0.00;-0.00;0.00") + "%";
            decimal distance = Math.Abs(percent);
            Color color = distance < 0.5m ? AppColors.Buy : distance < 1m ? AppColors.Escrow : AppColors.Sell;

            Size textSize = TextRenderer.MeasureText(text, _smallFont);
            RectangleF pill = new RectangleF(cell.X + 10 * s, cell.Y + (cell.Height - 24 * s) / 2, textSize.Width + 14 * s, 24 * s);
            Shapes.FillRounded(g, pill, 12 * s, Shapes.Mix(AppColors.Card, color, 0.18), Shapes.Mix(AppColors.Card, color, 0.55));
            TextRenderer.DrawText(g, text, _smallFont, Rectangle.Round(pill), color,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>"250.00 USD" with "of 350.00 USD posted" underneath.</summary>
        private void DrawAvailable(Graphics g, Rectangle cell, DataRowView ad)
        {
            float s = g.DpiX / 96f;   // 1 at 100%, 1.5 at 150%
            string currency = (string)ad["Currency"];
            Rectangle top = new Rectangle(cell.X + (int)(12 * s), cell.Y, cell.Width - (int)(12 * s), cell.Height / 2);
            Rectangle bottom = new Rectangle(top.X, cell.Y + cell.Height / 2, top.Width, cell.Height / 2);
            TextRenderer.DrawText(g, Validator.Money((decimal)ad["RemainingQuantity"], currency), _nameFont, top,
                                  AppColors.Text, TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, "of " + Validator.Money((decimal)ad["Quantity"], currency) + " posted", _smallFont, bottom,
                                  AppColors.Muted, TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
        }

        /// <summary>A rounded mint (Buy) or coral (Sell) button.</summary>
        private void DrawTradeButton(Graphics g, Rectangle cell, string text)
        {
            float s = g.DpiX / 96f;   // 1 at 100%, 1.5 at 150%
            Color color = _adSide == "Sell" ? AppColors.Buy : AppColors.Sell;
            int width = Math.Min(cell.Width - (int)(20 * s), TextRenderer.MeasureText(text, _nameFont).Width + (int)(32 * s));
            int height = (int)(34 * s);
            Rectangle button = new Rectangle(cell.X + (cell.Width - width) / 2, cell.Y + (cell.Height - height) / 2, width, height);
            Shapes.FillRounded(g, button, 8 * s, color, Color.Empty);
            TextRenderer.DrawText(g, text, _nameFont, button, AppColors.DarkText,
                                  TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private static string Initials(string fullName)
        {
            string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 1 ? parts[0].Substring(0, 1).ToUpper()
                                     : (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        /// <summary>The same person always gets the same avatar colour.</summary>
        private static Color AvatarColor(string name)
        {
            Color[] colors = { AppColors.Buy, AppColors.Escrow, AppColors.Lavender, AppColors.Sell, AppColors.Offline };
            int sum = 0;
            foreach (char c in name)
            {
                sum += c;
            }
            return colors[sum % colors.Length];
        }
    }
}
