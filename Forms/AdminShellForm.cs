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
        }

        public AdminShellForm(Admin admin)
            : base(admin)
        {
            if (admin == null)
            {
                throw new ArgumentNullException("admin");
            }
            InitializeComponent();
            _admin = admin;
            Text = "EdgeTrade — Admin console";

            AddNav("dash", Theme.Glyph.Dashboard, "Platform dashboard", () => new AdminDashboardView());
            AddNav("approvals", Theme.Glyph.Approve, "Deposit approvals", () => new ApprovalsView());
            AddNav("config", Theme.Glyph.Sliders, "Market & fee config", () => new MarketConfigView());
            AddNav("moderation", Theme.Glyph.Shield, "Users & ad moderation", () => new ModerationView());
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
                int pending = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.DepositRequests WHERE Status = 'Pending';"));
                SetNavBadge("approvals", pending > 0 ? pending.ToString() : null, Theme.Sell);
            }
            catch (Exception)
            {
                SetNavBadge("approvals", null, Theme.Sell);
            }
        }
    }
}
