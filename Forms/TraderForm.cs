using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// The trader's main window: a menu on the left, and the selected page on the right.
    /// Each menu button creates its page (a UserControl) and shows it in pnlContent.
    /// </summary>
    public partial class TraderForm : Form
    {
        private MenuButton _currentMenuButton;

        public TraderForm()
        {
            InitializeComponent();
        }

        private void TraderForm_Load(object sender, EventArgs e)
        {
            RefreshSidebar();
            ShowPage(new MarketplacePage(), btnMarketplace);
        }

        // ---------------------------------------------------------------
        // Menu buttons
        // ---------------------------------------------------------------

        private void btnMarketplace_Click(object sender, EventArgs e)
        {
            ShowPage(new MarketplacePage(), btnMarketplace);
        }

        private void btnWallets_Click(object sender, EventArgs e)
        {
            ShowPage(new WalletsPage(), btnWallets);
        }

        private void btnMyOrders_Click(object sender, EventArgs e)
        {
            ShowPage(new MyOrdersPage(), btnMyOrders);
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            ShowPage(new AnalyticsPage(), btnAnalytics);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowPage(new HistoryPage(), btnHistory);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ShowPage(new SettingsPage(), btnSettings);
        }

        private async void btnRefreshRates_Click(object sender, EventArgs e)
        {
            btnRefreshRates.Enabled = false;
            btnRefreshRates.Text = "Refreshing...";
            await Rates.RefreshAsync();
            btnRefreshRates.Text = "Refresh rates";
            btnRefreshRates.Enabled = true;
            _currentMenuButton.PerformClick();   // reload the page that is open
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Close();   // the sign-in screen appears again
        }

        // ---------------------------------------------------------------
        // Helpers the pages can call
        // ---------------------------------------------------------------

        /// <summary>Puts a page in the content area and highlights its menu button.</summary>
        private void ShowPage(UserControl page, MenuButton menuButton)
        {
            // Remove the old page.
            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);

            // Only the open page's button shows the gradient tab.
            foreach (MenuButton button in new[] { btnMarketplace, btnWallets, btnMyOrders, btnAnalytics, btnHistory, btnSettings })
            {
                button.Selected = false;
            }
            menuButton.Selected = true;
            _currentMenuButton = menuButton;
            RefreshSidebar();
        }

        public void ShowMyOrders()
        {
            ShowPage(new MyOrdersPage(), btnMyOrders);
        }

        /// <summary>Updates the name, portfolio value, rates and status bar.</summary>
        public void RefreshSidebar()
        {
            User me = Session.CurrentUser;
            lblUserName.Text = me.FullName;
            lblUserHandle.Text = "@" + me.Username + " · Verified trader";

            DataTable wallets = new WalletRepository().GetWallets(me.UserId, me.BaseCurrency);
            decimal portfolio = Convert.ToDecimal(wallets.Compute("SUM(ValueInBase)", ""));
            lblUserStatCaption.Text = "Est. portfolio (" + me.BaseCurrency + ")";
            lblUserStat.Text = Validator.Money(portfolio, me.BaseCurrency);

            // Show how many trades are waiting for me to confirm a payment.
            int waiting = new TradeRepository().CountWaitingForMe(me.UserId);
            btnMyOrders.Text = waiting > 0 ? "My orders && trades   (" + waiting + ")" : "My orders && trades";

            lblRates.Text = "Rates: " + Rates.StatusText;
            lblRates.ForeColor = Rates.IsLive ? AppColors.Buy : AppColors.Offline;
            lblStatus.Text = "Connected to EdgeTradeDB   ·   Signed in as @" + me.Username +
                             " (Trader)   ·   Pricing in " + me.BaseCurrency + "   ·   Rates: " + Rates.Source;
        }
    }
}
