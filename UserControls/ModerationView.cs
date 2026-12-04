using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>Admin: freeze / unfreeze trader accounts and force-cancel live ads (escrow is refunded).</summary>
    public partial class ModerationView : ViewBase
    {
        private readonly AdminRepository _admin = new AdminRepository();
        private readonly ThemedGrid _users;
        private readonly ThemedGrid _ads;
        private readonly ThemedTextBox _search;

        public ModerationView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Users & ad moderation";

            _search = new ThemedTextBox();
            _search.Glyph = Theme.Glyph.Search;
            _search.Placeholder = "Search users or ads";
            _search.Width = Theme.S(280);
            _search.TextChanged += delegate { Reload(); };
            RoundedPanel header = Ui.HeaderCard("Users & ad moderation",
                "Frozen accounts cannot sign in or trade, and their ads are hidden. Force-cancelling an ad refunds its escrow.",
                null, _search);

            _users = new ThemedGrid();
            _users.RowTemplate.Height = Theme.S(56);
            _users.MaxVisibleRows = 8;
            _users.AddColumn("user", "Trader", 24, CellKind.Person, false);
            _users.AddColumn("pricing", "Pricing", 8, CellKind.Mono, false);
            _users.AddColumn("portfolio", "Portfolio (BDT)", 16, CellKind.MonoBold, true);
            _users.AddColumn("activity", "Activity", 15, CellKind.TwoLine, true);
            _users.AddColumn("status", "Status", 10, CellKind.Badge, false);
            _users.AddColumn("action", string.Empty, 15, CellKind.Button, true);
            _users.ButtonClick += Users_ButtonClick;

            _ads = new ThemedGrid();
            _ads.RowTemplate.Height = Theme.S(52);
            _ads.MaxVisibleRows = 10;
            _ads.EmptyText = "No live ads.";
            _ads.AddColumn("id", "Ad", 7, CellKind.Mono, false);
            _ads.AddColumn("side", "Side", 9, CellKind.Badge, false);
            _ads.AddColumn("maker", "Maker", 18, CellKind.TwoLine, false);
            _ads.AddColumn("pair", "Pair", 9, CellKind.Text, false);
            _ads.AddColumn("rate", "Price", 13, CellKind.Mono, true);
            _ads.AddColumn("spread", "vs. API", 10, CellKind.Badge, true);
            _ads.AddColumn("escrow", "Escrow locked", 15, CellKind.MonoBold, true);
            _ads.AddColumn("action", string.Empty, 16, CellKind.Button, true);
            _ads.ButtonClick += Ads_ButtonClick;

            Page.AddRange(header, Ui.GridCard("Registered traders", null, _users), Ui.GridCard("All live marketplace ads", null, _ads));
        }

        private bool Matches(params string[] values)
        {
            string filter = _search.Text.Trim();
            if (filter.Length == 0)
            {
                return true;
            }
            foreach (string v in values)
            {
                if (v != null && v.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        protected override void LoadData()
        {
            _users.Rows.Clear();
            foreach (DataRow row in _admin.GetAllUsers().Rows)
            {
                if (DbHelper.GetString(row, "Role") != User.RoleTrader)
                {
                    continue;
                }
                string name = DbHelper.GetString(row, "FullName");
                string username = DbHelper.GetString(row, "Username");
                if (!Matches(name, username, DbHelper.GetString(row, "Email")))
                {
                    continue;
                }
                string status = DbHelper.GetString(row, "Status");
                bool active = status == User.StatusActive;
                int index = _users.AddRow(row,
                    new GridPerson(name, "@" + username + " · joined " + DbHelper.GetDateTime(row, "CreatedAt").ToString("dd MMM yyyy", CultureInfo.InvariantCulture), null),
                    DbHelper.GetString(row, "BaseCurrency"),
                    "৳ " + Ui.Amount(DbHelper.GetDecimal(row, "PortfolioBdt")),
                    new GridTwoLine(DbHelper.GetInt(row, "TradeCount") + " trades", DbHelper.GetInt(row, "OpenOrders") + " open ads", Theme.Text),
                    new GridBadge(active ? "Active" : status == User.StatusSuspended ? "Frozen" : status, active ? Theme.Buy : Theme.Sell),
                    new GridButton(active ? "Freeze account" : "Unfreeze", active ? ButtonVariant.Danger : ButtonVariant.Buy, active ? "freeze" : "unfreeze"));
                _users.Rows[index].Cells["portfolio"].Style.ForeColor = Theme.Gold;
            }
            _users.EmptyText = "No traders match.";

            _ads.Rows.Clear();
            foreach (DataRow row in _admin.GetAllActiveOrders().Rows)
            {
                string pair = DbHelper.GetString(row, "Pair");
                string creator = DbHelper.GetString(row, "Creator");
                if (!Matches(pair, creator, DbHelper.GetString(row, "CreatorName"), "#" + DbHelper.GetInt(row, "OrderId")))
                {
                    continue;
                }
                bool sell = DbHelper.GetString(row, "OrderSide") == MarketOrder.SideSellOffer;
                decimal rate = DbHelper.GetDecimal(row, "OfferedRate");
                decimal bench = LiveRateStore.GetCrossRate(DbHelper.GetString(row, "BaseCurrency"), DbHelper.GetString(row, "QuoteCurrency"));
                decimal spread = bench > 0m ? CurrencyConverter.DeviationPercent(rate, bench) : 0m;
                _ads.AddRow(row,
                    "#" + DbHelper.GetInt(row, "OrderId"),
                    new GridBadge(sell ? "SELL" : "BUY", sell ? Theme.Sell : Theme.Buy),
                    new GridTwoLine(DbHelper.GetString(row, "CreatorName"), "@" + creator, Theme.Text),
                    pair,
                    Ui.Rate(rate) + " " + DbHelper.GetString(row, "QuoteCurrency"),
                    new GridBadge(Ui.Pct(spread), Math.Abs(spread) > 2.5m ? Theme.Gold : Theme.Muted),
                    Ui.Money(DbHelper.GetDecimal(row, "EscrowLockedAmount"), DbHelper.GetString(row, "EscrowCurrency")),
                    new GridButton("Force-cancel & refund", ButtonVariant.Danger, "cancel"));
            }
        }

        private void Users_ButtonClick(object sender, GridButtonEventArgs e)
        {
            DataRow row = e.RowTag as DataRow;
            if (row == null)
            {
                return;
            }
            bool freeze = e.Command == "freeze";
            string name = DbHelper.GetString(row, "FullName");
            if (freeze && !ConfirmModal.Ask(FindForm(), "Freeze " + name,
                    name + " will be signed out of trading: they cannot log in, post or take ads until you unfreeze the account. Their ads are hidden from the marketplace.",
                    "Freeze account", ButtonVariant.Danger))
            {
                return;
            }
            try
            {
                _admin.SetUserStatus(DbHelper.GetInt(row, "UserId"), freeze ? User.StatusSuspended : User.StatusActive, CurrentUser.UserId);
                Toast(name + (freeze ? " is now frozen." : " is active again."), freeze ? ToastKind.Warning : ToastKind.Success);
                NotifyDataChanged();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }

        private void Ads_ButtonClick(object sender, GridButtonEventArgs e)
        {
            DataRow row = e.RowTag as DataRow;
            if (row == null)
            {
                return;
            }
            int id = DbHelper.GetInt(row, "OrderId");
            string escrow = Ui.Money(DbHelper.GetDecimal(row, "EscrowLockedAmount"), DbHelper.GetString(row, "EscrowCurrency"));
            if (!ConfirmModal.Ask(FindForm(), "Force-cancel ad #" + id,
                    "Cancel @" + DbHelper.GetString(row, "Creator") + "'s " + DbHelper.GetString(row, "Pair") + " ad and refund " + escrow + " to their Available balance?",
                    "Force-cancel", ButtonVariant.Danger))
            {
                return;
            }
            try
            {
                _admin.ForceCancelOrder(id);
                Toast("Ad #" + id + " cancelled and " + escrow + " refunded.", ToastKind.Success);
                NotifyDataChanged();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }
    }
}
