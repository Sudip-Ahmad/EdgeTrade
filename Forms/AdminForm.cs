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
    /// <summary>The admin's main window: a menu on the left, and the selected page on the right.</summary>
    public partial class AdminForm : Form
    {
        private MenuButton _currentMenuButton;

        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            ShowPage(new DashboardPage(), btnDashboard);
        }

        // ---------------------------------------------------------------
        // Menu buttons
        // ---------------------------------------------------------------

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(new DashboardPage(), btnDashboard);
        }

        private void btnApprovals_Click(object sender, EventArgs e)
        {
            ShowPage(new ApprovalsPage(), btnApprovals);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            ShowPage(new UsersPage(), btnUsers);
        }

        private void btnMarketSettings_Click(object sender, EventArgs e)
        {
            ShowPage(new MarketSettingsPage(), btnMarketSettings);
        }

        private async void btnRefreshRates_Click(object sender, EventArgs e)
        {
            btnRefreshRates.Enabled = false;
            btnRefreshRates.Text = "Refreshing...";
            await Rates.RefreshAsync();
            btnRefreshRates.Text = "Refresh rates";
            btnRefreshRates.Enabled = true;
            _currentMenuButton.PerformClick();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        private void ShowPage(UserControl page, MenuButton menuButton)
        {
            while (pnlContent.Controls.Count > 0)
            {
                Control old = pnlContent.Controls[0];
                pnlContent.Controls.Remove(old);
                old.Dispose();
            }

            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);

            // Only the open page's button shows the gradient tab.
            foreach (MenuButton button in new[] { btnDashboard, btnApprovals, btnUsers, btnMarketSettings })
            {
                button.Selected = false;
            }
            menuButton.Selected = true;
            _currentMenuButton = menuButton;
            RefreshSidebar();
        }

        /// <summary>Updates the fees, the approvals counter, rates and status bar.</summary>
        public void RefreshSidebar()
        {
            User me = Session.CurrentUser;
            lblUserName.Text = me.FullName;
            lblUserHandle.Text = "@" + me.Username + " · Super admin";

            DataRow stats = new AdminRepository().GetStats();
            lblUserStat.Text = Validator.Money((decimal)stats["FeesBdt"], "BDT");

            int waiting = (int)stats["TradesToApprove"] + (int)stats["DepositsToApprove"];
            btnApprovals.Text = waiting > 0 ? "Approvals   (" + waiting + ")" : "Approvals";

            lblRates.Text = "Rates: " + Rates.StatusText;
            lblRates.ForeColor = Rates.IsLive ? AppColors.Buy : AppColors.Offline;
            lblStatus.Text = "Connected to EdgeTradeDB   ·   Signed in as @" + me.Username +
                             " (Admin)   ·   Rates: " + Rates.Source;
        }
    }
}
