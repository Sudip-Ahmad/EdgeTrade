using System;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.UserControls;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Admin console (created by <see cref="Admin.CreateDashboard"/>): platform dashboard,
    /// deposit approvals, market configuration and user / ad moderation.
    /// </summary>
    public partial class AdminShellForm : ShellFormBase
    {
        private readonly Admin _admin;

        /// <summary>Designer-only constructor.</summary>
        public AdminShellForm()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
        }

        public AdminShellForm(Admin admin)
            : base(admin)
        {
            if (admin == null)
            {
                throw new ArgumentNullException("admin");
            }
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            _admin = admin;
            Text = "EdgeTrade — Admin console";

            AddNav("dash", Theme.Glyph.Dashboard, "Dashboard", () => new AdminDashboardView());
            AddNav("approvals", Theme.Glyph.Approve, "Approvals", () => new ApprovalsView());
            AddNav("config", Theme.Glyph.Sliders, "Market config", () => new MarketConfigView());
            AddNav("moderation", Theme.Glyph.Shield, "Moderation", () => new ModerationView());
        }

        public Admin CurrentAdmin
        {
            get { return _admin; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_admin != null)
            {
                Navigate("dash");
            }
        }

        public override void RefreshChrome()
        {
            base.RefreshChrome();
            if (_admin == null)
            {
                return;
            }
            try
            {
                // Deposits to review + held P2P trades the seller has confirmed (ready for release).
                int pending = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT (SELECT COUNT(*) FROM dbo.DepositRequests WHERE Status = 'Pending') " +
                    "     + (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'AwaitingAdmin');"));
                SetNavBadge("approvals", pending > 0 ? pending.ToString() : null, Theme.Sell);
            }
            catch (Exception)
            {
                SetNavBadge("approvals", null, Theme.Sell);
            }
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

        private void designer62_Click(object sender, EventArgs e)
        {

        }
    }
}
