using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>Admin overview: platform KPIs, most-traded corridors and the live audit feed.</summary>
    public partial class AdminDashboardView : ViewBase
    {
        private readonly AdminRepository _admin = new AdminRepository();
        private readonly AuditRepository _audit = new AuditRepository();
        private readonly TextBlock[] _values = new TextBlock[8];
        private readonly TextBlock[] _subs = new TextBlock[8];
        private readonly ThemedGrid _feed;
        private readonly ThemedGrid _corridors;
        private readonly StatusPill _health;

        public AdminDashboardView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Platform dashboard";

            _health = new StatusPill();
            _health.SetStatus("Escrow engine healthy", Theme.Buy);
            RoundedPanel header = Ui.HeaderCard("Platform overview",
                "Real-time totals across all traders, open ads, escrow and treasury fees.",
                _health,
                Ui.Button("Refresh", ButtonVariant.Secondary, Theme.Glyph.Refresh, btnRefresh_Click));

            WrapGrid kpis = new WrapGrid();
            kpis.MinTileWidth = Theme.S(240);
            kpis.MaxColumns = 4;
            string[] captions = { "Settled P2P volume", "Escrow pool (locked)", "Earned platform fees", "Pending approvals",
                                  "Active traders", "Live ads", "Trades today", "Currencies live" };
            string[] glyphs = { Theme.Glyph.Swap, Theme.Glyph.Lock, Theme.Glyph.Coins, Theme.Glyph.Approve,
                                Theme.Glyph.People, Theme.Glyph.Orders, Theme.Glyph.Chart, Theme.Glyph.Globe };
            Color[] colors = { Theme.Text, Theme.Gold, Theme.Buy, Theme.Sell, Theme.Lavender, Theme.Violet, Theme.Sky, Theme.Buy };
            for (int i = 0; i < captions.Length; i++)
            {
                RoundedPanel kpi = Ui.Kpi(captions[i], glyphs[i], colors[i], out _values[i], out _subs[i]);
                if (i == 3)
                {
                    kpi.Cursor = Cursors.Hand;
                    EventHandler go = delegate { if (Shell != null) { Shell.Navigate("approvals"); } };
                    kpi.Click += go;
                    foreach (Control c in Ui.CardStack(kpi).Controls)
                    {
                        c.Click += go;
                    }
                }
                kpis.Controls.Add(kpi);
            }

            _corridors = new ThemedGrid();
            _corridors.RowTemplate.Height = Theme.S(40);
            _corridors.MaxVisibleRows = 6;
            _corridors.EmptyText = "No trades yet.";
            _corridors.AddColumn("pair", "Corridor", 14, CellKind.MonoBold, false);
            _corridors.AddColumn("trades", "Trades", 9, CellKind.Mono, true);
            _corridors.AddColumn("volume", "Volume (BDT)", 18, CellKind.TwoLine, true);

            _feed = new ThemedGrid();
            _feed.RowTemplate.Height = Theme.S(40);
            _feed.MaxVisibleRows = 12;
            _feed.EmptyText = "No activity yet.";
            _feed.AddColumn("time", "Time", 11, CellKind.Muted, false);
            _feed.AddColumn("actor", "Actor", 13, CellKind.Text, false);
            _feed.AddColumn("action", "Event", 50, CellKind.Text, false);
            _feed.AddColumn("level", "Level", 15, CellKind.Badge, true);

            RowPanel lower = new RowPanel();
            lower.Gap = Theme.S(18);
            lower.Add(Ui.GridCard("Top corridors", null, _corridors), 1.25f);
            lower.Add(Ui.GridCard("Live system audit feed", new BadgeLabel("auto-logged", Theme.Violet), _feed), 2f);

            Page.AddRange(header, kpis, lower);
        }

        protected override void LoadData()
        {
            DataRow stats = _admin.GetDashboardStats();
            DataTable users = _admin.GetAllUsers();
            int traders = 0;
            foreach (DataRow u in users.Rows)
            {
                if (DbHelper.GetString(u, "Role") == "Trader")
                {
                    traders++;
                }
            }
            DataRow settings = _admin.GetPlatformSettings();
            decimal fee = settings == null ? 0m : DbHelper.GetDecimal(settings, "PlatformFeePct");
            int deposits = DbHelper.GetInt(stats, "PendingDeposits");
            int tradesToApprove = DbHelper.GetInt(stats, "TradesAwaitingAdmin");
            int tradesHeld = tradesToApprove + DbHelper.GetInt(stats, "TradesAwaitingSeller");
            int pending = deposits + tradesToApprove;

            Set(0, "৳ " + Ui.Amount(DbHelper.GetDecimal(stats, "TotalVolumeBdt")), DbHelper.GetInt(stats, "TotalTrades") + " trades settled");
            Set(1, "৳ " + Ui.Amount(DbHelper.GetDecimal(stats, "EscrowValueBdt")), "Backing " + DbHelper.GetInt(stats, "OpenOrders") + " open ads");
            Set(2, "৳ " + Ui.Amount(DbHelper.GetDecimal(stats, "TotalEarnedFeesBdt")), "Current fee " + fee.ToString("0.00", CultureInfo.InvariantCulture) + "%");
            Set(3, pending + (pending == 1 ? " request" : " requests"),
                deposits + " deposit" + (deposits == 1 ? "" : "s") + " · " + tradesToApprove + " trade" + (tradesToApprove == 1 ? "" : "s")
                + " to release" + (tradesHeld > tradesToApprove ? " · " + (tradesHeld - tradesToApprove) + " awaiting seller" : string.Empty));
            _values[3].ForeColor = pending > 0 ? Theme.Sell : Theme.Text;
            Set(4, DbHelper.GetInt(stats, "ActiveTraders") + " / " + traders, DbHelper.GetInt(stats, "SuspendedUsers") + " frozen");
            Set(5, DbHelper.GetInt(stats, "OpenOrders").ToString(CultureInfo.InvariantCulture), "Open or partially filled");
            Set(6, DbHelper.GetInt(stats, "TradesToday").ToString(CultureInfo.InvariantCulture), "Since midnight");
            Set(7, CurrencyCatalog.ActiveCodes.Count.ToString(CultureInfo.InvariantCulture), LiveRateStore.IsLiveApiConnected ? "Rates live from open.er-api.com" : "Using cached rates");

            _corridors.Rows.Clear();
            foreach (DataRow row in _admin.GetTopCorridors(6).Rows)
            {
                int index = _corridors.AddRow(row,
                    DbHelper.GetString(row, "Pair"),
                    DbHelper.GetInt(row, "Trades").ToString(CultureInfo.InvariantCulture),
                    new GridTwoLine(Ui.Amount(DbHelper.GetDecimal(row, "VolumeBdt")), "last " + Ui.TimeAgo(DbHelper.GetDateTime(row, "LastTrade")), Theme.Text));
                _corridors.Rows[index].Cells["pair"].Style.ForeColor = Theme.Lavender;
            }

            _feed.Rows.Clear();
            foreach (DataRow row in _audit.GetRecent(40).Rows)
            {
                string level = DbHelper.GetString(row, "Level");
                Color color = level == "success" ? Theme.Buy : level == "error" ? Theme.Sell : level == "warning" ? Theme.Gold : Theme.Violet;
                int index = _feed.AddRow(row,
                    Ui.TimeAgo(DbHelper.GetDateTime(row, "CreatedAt")),
                    "@" + DbHelper.GetString(row, "Actor"),
                    DbHelper.GetString(row, "Action"),
                    new GridBadge(level.ToUpperInvariant(), color));
                _feed.Rows[index].Cells["actor"].Style.ForeColor = Theme.Lavender;
            }
        }

        private void Set(int index, string value, string sub)
        {
            _values[index].Text = value;
            _subs[index].Text = sub;
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Reload();
        }
    }
}
