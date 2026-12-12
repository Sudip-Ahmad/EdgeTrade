using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.UserControls;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Trader main window (created by <see cref="Trader.CreateDashboard"/>): marketplace, wallets,
    /// orders &amp; watchers, analytics, ledger and settings. Every 30 seconds the live rates are
    /// re-polled and the trader's target watchers are checked against the live cross rates.
    /// </summary>
    public partial class TraderShellForm : ShellFormBase
    {
        private readonly Trader _trader;
        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private int _awaitingMyConfirmation = -1;

        /// <summary>Designer-only constructor.</summary>
        public TraderShellForm()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
        }

        public TraderShellForm(Trader trader)
            : base(trader)
        {
            if (trader == null)
            {
                throw new ArgumentNullException("trader");
            }
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            _trader = trader;
            Text = "EdgeTrade — " + trader.FullName;

            AddNav("market", Theme.Glyph.Swap, "Marketplace", () => new MarketplaceView());
            AddNav("wallets", Theme.Glyph.Wallet, "Wallets", () => new WalletsView());
            AddNav("orders", Theme.Glyph.Orders, "My orders", () => new MyOrdersView());
            AddNav("analytics", Theme.Glyph.Chart, "Analytics", () => new AnalyticsView());
            AddNav("ledger", Theme.Glyph.Ledger, "Ledger", () => new LedgerView());
            AddNav("settings", Theme.Glyph.Settings, "Settings", () => new UserSettingsView());
        }

        public Trader CurrentTrader
        {
            get { return _trader; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_trader != null)
            {
                Navigate("market");
            }
        }

        public override void RefreshChrome()
        {
            base.RefreshChrome();
            if (_trader == null)
            {
                return;
            }
            try
            {
                int open = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT (SELECT COUNT(*) FROM dbo.MarketOrders WHERE CreatorUserId = @U AND Status IN ('Open','PartiallyFilled')) " +
                    "     + (SELECT COUNT(*) FROM dbo.TargetWatchers WHERE UserId = @U AND Status = 'Watching');",
                    DbHelper.Param("@U", _trader.UserId)));
                // Held trades where I am the seller and still have to confirm the buyer's payment.
                int awaitingMe = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Trades WHERE SellerUserId = @U AND Status = 'AwaitingSeller';",
                    DbHelper.Param("@U", _trader.UserId)));
                if (awaitingMe > 0 && awaitingMe > _awaitingMyConfirmation)
                {
                    Toaster.Show(this, awaitingMe == 1
                        ? "A buyer opened a trade on your ad. Check that the payment arrived, then confirm it in My orders › Trades."
                        : awaitingMe + " trades are waiting for you to confirm the buyer's payment (My orders › Trades).", ToastKind.Warning);
                }
                _awaitingMyConfirmation = awaitingMe;
                int badge = open + awaitingMe;
                SetNavBadge("orders", badge > 0 ? badge.ToString() : null, awaitingMe > 0 ? Theme.Sell : Theme.Gold);
            }
            catch (Exception)
            {
                SetNavBadge("orders", null, Theme.Gold);
            }
        }

        /// <summary>After each refresh: check target watchers against the live cross rates.</summary>
        protected override async Task OnPeriodicRefreshAsync()
        {
            await base.OnPeriodicRefreshAsync();
            if (_trader == null)
            {
                return;
            }
            Dictionary<string, decimal> rates = LiveRateStore.Rates;
            int userId = _trader.UserId;
            DataTable triggered;
            try
            {
                triggered = await Task.Run(() => _orders.CheckTargetWatchers(userId, rates));
            }
            catch (Exception)
            {
                return;
            }
            if (IsDisposed || triggered.Rows.Count == 0)
            {
                return;
            }

            foreach (DataRow row in triggered.Rows)
            {
                string baseCode = (string)row["BaseCurrency"];
                string quoteCode = (string)row["QuoteCurrency"];
                bool buy = (string)row["Direction"] == MarketOrderRepository.DirectionBuyBelow;
                string message = "Target reached: 1 " + baseCode + " = " + Ui.Rate((decimal)row["CurrentRate"]) + " " + quoteCode
                                 + (buy ? " (at or below " : " (at or above ") + Ui.Rate((decimal)row["TargetRate"]) + "). Time to "
                                 + (buy ? "buy " : "sell ") + Ui.Money((decimal)row["Amount"], baseCode) + ".";
                Toaster.Show(this, message, ToastKind.Warning);
                AuditRepository.Log("Target watcher triggered: " + baseCode + "/" + quoteCode + " at " + Ui.Rate((decimal)row["CurrentRate"]),
                    AuditRepository.LevelWarning);
            }
            System.Media.SystemSounds.Asterisk.Play();
            RefreshAllViews();
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshRates();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            SignOut();
        }
    }
}
