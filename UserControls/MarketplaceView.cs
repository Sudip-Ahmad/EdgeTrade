using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>
    /// P2P order book priced in the signed-in user's BaseCurrency. Shows the live API
    /// benchmark ("1 TARGET = X BASE") above the Seller Rates (asks) and Buyer Rates
    /// (bids) grids and a "vs. API %" spread on every listing.
    /// </summary>
    public partial class MarketplaceView : UserControl
    {
        private const string AllCurrencies = "All currencies";

        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private decimal _maxBandPct = 5.00m;
        private bool _loadingCurrencies;

        public MarketplaceView()
        {
            InitializeComponent();

            Theme.StyleInput(cmbCurrency);
            Theme.StylePrimaryButton(btnPostSell);
            Theme.StylePrimaryButton(btnPostBid);
            Theme.StyleSecondaryButton(btnRefresh);
            btnPostSell.BackColor = Theme.AskGreen;
            btnPostBid.BackColor = Theme.BidRed;
            btnPostBid.ForeColor = Theme.Text;

            Theme.StyleGrid(gridAsks);
            Theme.StyleGrid(gridBids);
            BuildColumns(gridAsks, true);
            BuildColumns(gridBids, false);
        }

        private User Viewer
        {
            get { return Session.RequireUser(); }
        }

        private string SelectedTarget
        {
            get
            {
                string item = cmbCurrency.SelectedItem as string;
                return item == null || item == AllCurrencies ? null : item;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || Session.CurrentUser == null)
            {
                return;
            }

            LiveRateStore.RatesUpdated += LiveRateStore_RatesUpdated;
            LoadCurrencies();
            ReloadOrderBook();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            LiveRateStore.RatesUpdated -= LiveRateStore_RatesUpdated;
            base.OnHandleDestroyed(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible && IsHandleCreated && !DesignMode && Session.CurrentUser != null)
            {
                ReloadOrderBook();
            }
        }

        private void LiveRateStore_RatesUpdated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(UpdateBenchmarksAndSpreads));
            }
        }

        // ---------------------------------------------------------------
        // Data loading
        // ---------------------------------------------------------------

        private void LoadCurrencies()
        {
            _loadingCurrencies = true;
            try
            {
                string previous = cmbCurrency.SelectedItem as string;
                string baseCurrency = Viewer.BaseCurrency;

                List<string> codes = new List<string>(LiveRateStore.Rates.Keys);
                codes.Remove(baseCurrency);
                codes.Sort(StringComparer.Ordinal);

                cmbCurrency.Items.Clear();
                cmbCurrency.Items.Add(AllCurrencies);
                foreach (string code in codes)
                {
                    cmbCurrency.Items.Add(code);
                }

                string preferred = previous != null && cmbCurrency.Items.Contains(previous) ? previous
                    : codes.Contains("USD") ? "USD"
                    : codes.Count > 0 ? codes[0] : AllCurrencies;
                cmbCurrency.SelectedItem = preferred;
            }
            finally
            {
                _loadingCurrencies = false;
            }
        }

        private void ReloadOrderBook()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _maxBandPct = _orders.GetMaxPriceBandPct();

                User viewer = Viewer;
                string target = SelectedTarget;
                FillGrid(gridAsks, _orders.GetSellOffers(viewer, target), viewer.UserId);
                FillGrid(gridBids, _orders.GetBuyBids(viewer, target), viewer.UserId);

                lblPricedIn.Text = "Prices in " + viewer.BaseCurrency + "  ·  "
                                   + gridAsks.Rows.Count + " asks, " + gridBids.Rows.Count + " bids";
                lblPricedIn.ForeColor = Theme.Muted;
            }
            catch (Exception ex)
            {
                lblPricedIn.Text = "Could not load the order book: " + ex.Message;
                lblPricedIn.ForeColor = Theme.BidRed;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            UpdateBenchmarksAndSpreads();
        }

        private static void FillGrid(DataGridView grid, List<MarketOrder> orders, int viewerId)
        {
            grid.SuspendLayout();
            grid.Rows.Clear();
            foreach (MarketOrder order in orders)
            {
                string trader = order.CreatorUsername + (order.CreatorUserId == viewerId ? " (you)" : string.Empty);
                int index = grid.Rows.Add(
                    trader,
                    order.BaseCurrency,
                    CurrencyConverter.FormatRate(order.OfferedRate) + " " + order.QuoteCurrency,
                    string.Empty,
                    CurrencyConverter.FormatAmount(order.RemainingQuantity, order.BaseCurrency),
                    order.EffectiveMinFill.ToString("#,##0.##", CultureInfo.InvariantCulture) + " – "
                        + order.EffectiveMaxFill.ToString("#,##0.##", CultureInfo.InvariantCulture));
                grid.Rows[index].Tag = order;
            }
            grid.ResumeLayout();
        }

        // ---------------------------------------------------------------
        // Live benchmark + spreads
        // ---------------------------------------------------------------

        private void UpdateBenchmarksAndSpreads()
        {
            if (IsDisposed || Session.CurrentUser == null)
            {
                return;
            }

            string benchmark = BuildBenchmarkText();
            lblAsksBenchmark.Text = benchmark;
            lblBidsBenchmark.Text = benchmark;
            lblAsksBenchmark.ForeColor = LiveRateStore.IsLiveApiConnected ? Theme.Text : Theme.Amber;
            lblBidsBenchmark.ForeColor = lblAsksBenchmark.ForeColor;

            UpdateSpreads(gridAsks);
            UpdateSpreads(gridBids);
        }

        /// <summary>"API benchmark (LIVE 12:00:01): 1 USD = 122.45 BDT · allowed ±5.00%: 116.33 – 128.57".</summary>
        private string BuildBenchmarkText()
        {
            string baseCurrency = Viewer.BaseCurrency;
            string source = LiveRateStore.IsLiveApiConnected
                ? "LIVE " + LiveRateStore.LastUpdated.ToString("HH:mm:ss")
                : "OFFLINE CACHE";
            string target = SelectedTarget;

            if (target != null)
            {
                decimal rate = LiveRateStore.GetCrossRate(target, baseCurrency);
                if (rate <= 0m)
                {
                    return "API benchmark unavailable for " + target + "/" + baseCurrency;
                }
                return "API benchmark (" + source + "):  1 " + target + " = " + CurrencyConverter.FormatRate(rate) + " " + baseCurrency
                       + "   ·   allowed ±" + _maxBandPct.ToString("0.00", CultureInfo.InvariantCulture) + "%:  "
                       + CurrencyConverter.FormatRate(PriceBandViolationException.CalculateLowerBound(rate, _maxBandPct)) + " – "
                       + CurrencyConverter.FormatRate(PriceBandViolationException.CalculateUpperBound(rate, _maxBandPct));
            }

            StringBuilder text = new StringBuilder("API benchmarks (" + source + "):  ");
            bool first = true;
            foreach (object item in cmbCurrency.Items)
            {
                string code = item as string;
                if (code == null || code == AllCurrencies)
                {
                    continue;
                }
                decimal rate = LiveRateStore.GetCrossRate(code, baseCurrency);
                if (rate <= 0m)
                {
                    continue;
                }
                if (!first)
                {
                    text.Append("   ·   ");
                }
                text.Append("1 " + code + " = " + CurrencyConverter.FormatRate(rate) + " " + baseCurrency);
                first = false;
            }
            return text.ToString();
        }

        private void UpdateSpreads(DataGridView grid)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                MarketOrder order = row.Tag as MarketOrder;
                if (order == null)
                {
                    continue;
                }

                DataGridViewCell cell = row.Cells["colSpread"];
                decimal benchmark = LiveRateStore.GetCrossRate(order.BaseCurrency, order.QuoteCurrency);
                if (benchmark <= 0m)
                {
                    cell.Value = "n/a";
                    cell.Style.ForeColor = Theme.Muted;
                    continue;
                }

                decimal spread = CurrencyConverter.DeviationPercent(order.OfferedRate, benchmark);
                cell.Value = spread.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) + "%";
                cell.Style.ForeColor = Theme.SpreadColor(spread, _maxBandPct);
                cell.ToolTipText = "Live API: 1 " + order.BaseCurrency + " = " + CurrencyConverter.FormatRate(benchmark)
                                   + " " + order.QuoteCurrency;
            }
        }

        private static void BuildColumns(DataGridView grid, bool asks)
        {
            Theme.AddTextColumn(grid, "colTrader", asks ? "Seller" : "Buyer", 22, false);
            Theme.AddTextColumn(grid, "colCurrency", "Currency", 12, false);
            DataGridViewTextBoxColumn rate = Theme.AddTextColumn(grid, "colRate", "Rate", 18, true);
            rate.DefaultCellStyle.ForeColor = asks ? Theme.AskGreen : Theme.BidRed;
            rate.DefaultCellStyle.Font = Theme.BoldFont;
            Theme.AddTextColumn(grid, "colSpread", "vs. API %", 12, true);
            Theme.AddTextColumn(grid, "colAvailable", "Available", 18, true);
            Theme.AddTextColumn(grid, "colLimits", "Limits", 18, true);
        }

        // ---------------------------------------------------------------
        // Events
        // ---------------------------------------------------------------

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loadingCurrencies)
            {
                ReloadOrderBook();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCurrencies();
            ReloadOrderBook();
        }

        private void btnPostSell_Click(object sender, EventArgs e)
        {
            using (CreateSellModal modal = new CreateSellModal(SelectedTarget))
            {
                if (modal.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    ReloadOrderBook();
                }
            }
        }

        private void btnPostBid_Click(object sender, EventArgs e)
        {
            using (CreateBuyBidModal modal = new CreateBuyBidModal(SelectedTarget))
            {
                if (modal.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    ReloadOrderBook();
                }
            }
        }
    }
}
