using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.UserControls;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Trader main window. The top ribbon shows ticker pills priced in the user's
    /// BaseCurrency (TargetRateToBdt / BaseRateToBdt), the live API status pill and a
    /// Refresh API button. A 30-second timer re-polls open.er-api.com and checks the
    /// user's TargetWatchers against the live cross rates.
    /// </summary>
    public partial class TraderShellForm : Form
    {
        private readonly Trader _trader;
        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly Dictionary<string, decimal> _previousTicker = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _tickerDirection = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private MarketplaceView _marketplaceView;
        private AnalyticsView _analyticsView;
        private bool _refreshing;

        public TraderShellForm(Trader trader)
        {
            if (trader == null)
            {
                throw new ArgumentNullException("trader");
            }

            _trader = trader;
            InitializeComponent();

            Text = "EdgeTrade — Trader: " + trader.Username;
            lblUser.Text = trader.FullName + "  ·  " + trader.BaseCurrency;
            Theme.StyleSecondaryButton(btnRefreshApi);
            Theme.StyleSecondaryButton(btnLogout);
            StyleNavButton(btnNavMarketplace);
            StyleNavButton(btnNavAnalytics);
        }

        public Trader CurrentTrader
        {
            get { return _trader; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LiveRateStore.RatesUpdated += LiveRateStore_RatesUpdated;
            RenderRateHeader();
            ShowMarketplace();
            tmrLiveRates.Start();

            // Rates normally arrive from the splash; refresh now if they are stale or missing.
            RefreshRatesAndWatchersAsync(false);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrLiveRates.Stop();
            LiveRateStore.RatesUpdated -= LiveRateStore_RatesUpdated;
            Session.Logout();
            base.OnFormClosed(e);
        }

        // ---------------------------------------------------------------
        // Live rates + target watchers
        // ---------------------------------------------------------------

        private void tmrLiveRates_Tick(object sender, EventArgs e)
        {
            RefreshRatesAndWatchersAsync(true);
        }

        private void btnRefreshApi_Click(object sender, EventArgs e)
        {
            RefreshRatesAndWatchersAsync(true);
        }

        /// <summary>Polls the live API (or cache) and then evaluates the user's 'Watching' target watchers.</summary>
        private async void RefreshRatesAndWatchersAsync(bool force)
        {
            if (_refreshing)
            {
                return;
            }

            _refreshing = true;
            btnRefreshApi.Enabled = false;
            btnRefreshApi.Text = "Refreshing…";
            try
            {
                if (force)
                {
                    await LiveRateStore.RefreshAsync();
                }
                else
                {
                    await LiveRateStore.RefreshIfStaleAsync(TimeSpan.FromSeconds(30));
                }

                if (IsDisposed)
                {
                    return;
                }

                Dictionary<string, decimal> rates = LiveRateStore.Rates;
                int userId = _trader.UserId;
                DataTable triggered = await Task.Run(() => _orders.CheckTargetWatchers(userId, rates));
                if (!IsDisposed && triggered.Rows.Count > 0)
                {
                    NotifyTriggered(triggered);
                }
            }
            catch (Exception ex)
            {
                Theme.ApplyApiStatusPill(lblApiStatus, false, "OFFLINE CACHE");
                toolTip.SetToolTip(lblApiStatus, "Refresh failed: " + ex.Message);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnRefreshApi.Enabled = true;
                    btnRefreshApi.Text = "Refresh API";
                }
                _refreshing = false;
            }
        }

        private void NotifyTriggered(DataTable triggered)
        {
            StringBuilder message = new StringBuilder();
            foreach (DataRow row in triggered.Rows)
            {
                string baseCode = (string)row["BaseCurrency"];
                string quoteCode = (string)row["QuoteCurrency"];
                bool buy = (string)row["Direction"] == MarketOrderRepository.DirectionBuyBelow;
                message.AppendLine(string.Format("{0} {1} {2}/{3}: live rate {4} {5} your target {6}.",
                    buy ? "BUY" : "SELL",
                    CurrencyConverter.FormatAmount((decimal)row["Amount"], baseCode),
                    baseCode, quoteCode,
                    CurrencyConverter.FormatRate((decimal)row["CurrentRate"]),
                    buy ? "is at or below" : "is at or above",
                    CurrencyConverter.FormatRate((decimal)row["TargetRate"])));
            }

            System.Media.SystemSounds.Asterisk.Play();
            MessageBox.Show(this, message.ToString(), "Target rate reached", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LiveRateStore_RatesUpdated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(RenderRateHeader));
            }
        }

        /// <summary>Status pill + one ticker pill per active currency, priced in the user's BaseCurrency.</summary>
        private void RenderRateHeader()
        {
            if (IsDisposed)
            {
                return;
            }

            Theme.ApplyApiStatusPill(lblApiStatus, LiveRateStore.IsLiveApiConnected, LiveRateStore.StatusText);
            toolTip.SetToolTip(lblApiStatus, LiveRateStore.IsLiveApiConnected
                ? "Rates from " + LiveApiRateService.ApiUrl
                : "Live API unreachable – showing the last cached rates from EdgeTradeDB.");

            string baseCurrency = Session.CurrentUser != null ? Session.CurrentUser.BaseCurrency : _trader.BaseCurrency;
            lblUser.Text = _trader.FullName + "  ·  " + baseCurrency;

            List<string> codes = new List<string>(LiveRateStore.Rates.Keys);
            codes.Sort(StringComparer.Ordinal);

            flpTickers.SuspendLayout();
            flpTickers.Controls.Clear();
            foreach (string code in codes)
            {
                if (code == baseCurrency)
                {
                    continue;
                }

                decimal rate = LiveRateStore.GetCrossRate(code, baseCurrency);
                if (rate <= 0m)
                {
                    continue;
                }

                // Arrow shows the direction of the last change since the previous poll.
                string key = code + "/" + baseCurrency;
                decimal previous;
                if (_previousTicker.TryGetValue(key, out previous) && previous != rate)
                {
                    _tickerDirection[key] = rate > previous ? 1 : -1;
                }
                _previousTicker[key] = rate;

                int direction;
                _tickerDirection.TryGetValue(key, out direction);
                string arrow = direction > 0 ? " ▲" : direction < 0 ? " ▼" : "";
                Color color = direction > 0 ? Theme.AskGreen : direction < 0 ? Theme.BidRed : Theme.Text;

                Label pill = new Label();
                pill.AutoSize = true;
                pill.Margin = new Padding(0, 14, 8, 0);
                pill.Padding = new Padding(6, 4, 6, 4);
                pill.BackColor = Theme.Card;
                pill.ForeColor = color;
                pill.Font = Theme.SmallFont;
                pill.Text = code + "  " + CurrencyConverter.FormatRate(rate) + " " + baseCurrency + arrow;
                toolTip.SetToolTip(pill, "1 " + code + " = " + CurrencyConverter.FormatRate(rate) + " " + baseCurrency
                                          + "  (" + code + "→BDT " + CurrencyConverter.FormatRate(LiveRateStore.GetRateToBdt(code))
                                          + " / " + baseCurrency + "→BDT " + CurrencyConverter.FormatRate(LiveRateStore.GetRateToBdt(baseCurrency)) + ")");
                flpTickers.Controls.Add(pill);
            }
            flpTickers.ResumeLayout();
        }

        // ---------------------------------------------------------------
        // Navigation
        // ---------------------------------------------------------------

        private void btnNavMarketplace_Click(object sender, EventArgs e)
        {
            ShowMarketplace();
        }

        private void btnNavAnalytics_Click(object sender, EventArgs e)
        {
            if (_analyticsView == null)
            {
                _analyticsView = new AnalyticsView();
                _analyticsView.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(_analyticsView);
            }
            ShowView(_analyticsView, btnNavAnalytics);
        }

        private void ShowMarketplace()
        {
            if (_marketplaceView == null)
            {
                _marketplaceView = new MarketplaceView();
                _marketplaceView.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(_marketplaceView);
            }
            ShowView(_marketplaceView, btnNavMarketplace);
        }

        private void ShowView(Control view, Button navButton)
        {
            foreach (Control child in pnlContent.Controls)
            {
                child.Visible = child == view;
            }
            view.BringToFront();

            foreach (Button button in new[] { btnNavMarketplace, btnNavAnalytics })
            {
                button.ForeColor = button == navButton ? Theme.Accent : Theme.Muted;
            }
        }

        private static void StyleNavButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Theme.Card;
            button.BackColor = Theme.Panel;
            button.ForeColor = Theme.Muted;
            button.Font = Theme.BoldFont;
            button.Cursor = Cursors.Hand;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult = LoginForm.LogoutResult;
            Close();
        }
    }
}
