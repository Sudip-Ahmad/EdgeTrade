using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>
    /// Admin: approve or reject trader deposit requests (approval credits the wallet atomically) and
    /// held P2P trades (approval releases the held funds once the seller has confirmed the payment).
    /// </summary>
    public partial class ApprovalsView : ViewBase
    {
        private readonly AdminRepository _admin = new AdminRepository();
        private readonly SegmentedSwitch _filter;
        private readonly ThemedGrid _grid;
        private readonly ThemedGrid _trades;

        public ApprovalsView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Approvals";

            _filter = new SegmentedSwitch();
            _filter.SetItems(new[] { "Pending", "All requests" }, new[] { Theme.Gold, Theme.Violet });
            _filter.Width = Theme.S(260);
            _filter.SelectedIndexChanged += delegate { Reload(); };

            RoundedPanel header = Ui.HeaderCard("Approvals",
                "Deposits: verify the payment reference before crediting. P2P trades: funds stay held by EdgeTrade until the seller "
                + "confirms the payment arrived — only then can you approve the release.",
                null, _filter);

            _grid = new ThemedGrid();
            _grid.RowTemplate.Height = Theme.S(58);
            _grid.MaxVisibleRows = 12;
            _grid.MinVisibleRows = 4;
            _grid.AddColumn("id", "Request", 8, CellKind.Mono, false);
            _grid.AddColumn("trader", "Trader", 20, CellKind.Person, false);
            _grid.AddColumn("amount", "Amount", 15, CellKind.TwoLine, false);
            _grid.AddColumn("channel", "Channel / reference", 20, CellKind.TwoLine, false);
            _grid.AddColumn("status", "Status", 10, CellKind.Badge, false);
            _grid.AddColumn("action", "Decision", 20, CellKind.Buttons, true);
            _grid.ButtonClick += Grid_ButtonClick;

            _trades = new ThemedGrid();
            _trades.RowTemplate.Height = Theme.S(58);
            _trades.MaxVisibleRows = 12;
            _trades.MinVisibleRows = 3;
            _trades.AddColumn("id", "Trade", 8, CellKind.Mono, false);
            _trades.AddColumn("buyer", "Buyer", 16, CellKind.Person, false);
            _trades.AddColumn("seller", "Seller", 16, CellKind.Person, false);
            _trades.AddColumn("amount", "Quantity / payment", 18, CellKind.TwoLine, false);
            _trades.AddColumn("status", "Status", 12, CellKind.Badge, false);
            _trades.AddColumn("action", "Decision", 20, CellKind.Buttons, true);
            _trades.ButtonClick += Trades_ButtonClick;

            Page.AddRange(header, Ui.GridCard("P2P trades held by EdgeTrade", null, _trades), Ui.GridCard("Deposit requests", null, _grid));
        }

        protected override void LoadData()
        {
            bool pendingOnly = _filter.SelectedIndex == 0;
            DataTable table = pendingOnly ? _admin.GetPendingDepositRequests() : _admin.GetDepositRequests(null);
            _grid.EmptyText = pendingOnly ? "All caught up — no deposits waiting for review." : "No deposit requests yet.";
            LoadTrades(pendingOnly);
            _grid.Rows.Clear();
            foreach (DataRow row in table.Rows)
            {
                string status = DbHelper.GetString(row, "Status");
                bool pending = status == "Pending";
                string reviewed = pending ? null
                    : "by @" + (DbHelper.GetString(row, "ReviewedBy") ?? "admin") + (DbHelper.GetString(row, "AdminNote") == null ? string.Empty : " · " + DbHelper.GetString(row, "AdminNote"));
                _grid.AddRow(row,
                    "D-" + DbHelper.GetInt(row, "RequestId").ToString("00000", CultureInfo.InvariantCulture),
                    new GridPerson(DbHelper.GetString(row, "FullName"), "@" + DbHelper.GetString(row, "Username"), null),
                    new GridTwoLine(Ui.Money(DbHelper.GetDecimal(row, "Amount"), DbHelper.GetString(row, "CurrencyCode")),
                        "requested " + Ui.TimeAgo(DbHelper.GetDateTime(row, "RequestedAt")), Theme.Gold),
                    new GridTwoLine(DbHelper.GetString(row, "PaymentMethod"), DbHelper.GetString(row, "ReferenceNo"), Theme.Text),
                    new GridBadge(status, Ui.StatusColor(status)),
                    pending
                        ? new GridButtons(new GridButton("Approve", ButtonVariant.Buy, "approve"), new GridButton("Reject", ButtonVariant.Danger, "reject"))
                        : (object)new GridButtons(new GridButton(reviewed.Length > 28 ? reviewed.Substring(0, 28) + "…" : reviewed, ButtonVariant.Ghost, "none")));
            }
        }

        private void LoadTrades(bool pendingOnly)
        {
            _trades.EmptyText = pendingOnly ? "No P2P trades are being held right now." : "No P2P trades have been reviewed yet.";
            _trades.Rows.Clear();
            foreach (DataRow row in _admin.GetTradeApprovals(pendingOnly).Rows)
            {
                string status = DbHelper.GetString(row, "Status");
                object decision;
                if (status == TradeStatus.AwaitingAdmin)
                {
                    decision = new GridButtons(new GridButton("Approve", ButtonVariant.Buy, "approve"), new GridButton("Reject", ButtonVariant.Danger, "reject"));
                }
                else if (status == TradeStatus.AwaitingSeller)
                {
                    // The seller has not confirmed the payment yet: approval is not possible, rejection (refund) is.
                    decision = new GridButtons(new GridButton("Reject", ButtonVariant.Danger, "reject"));
                }
                else
                {
                    string reviewed = "by @" + (DbHelper.GetString(row, "ReviewedBy") ?? "admin");
                    decision = new GridButtons(new GridButton(reviewed, ButtonVariant.Ghost, "none"));
                }

                string when = status == TradeStatus.AwaitingAdmin && row["SellerConfirmedAt"] != DBNull.Value
                    ? "seller confirmed " + Ui.TimeAgo(DbHelper.GetDateTime(row, "SellerConfirmedAt"))
                    : "opened " + Ui.TimeAgo(DbHelper.GetDateTime(row, "ExecutedAt"));
                int index = _trades.AddRow(row,
                    "T-" + DbHelper.GetInt(row, "TradeId").ToString("00000", CultureInfo.InvariantCulture),
                    new GridPerson(DbHelper.GetString(row, "BuyerFullName"), "@" + DbHelper.GetString(row, "BuyerUsername"), null),
                    new GridPerson(DbHelper.GetString(row, "SellerFullName"), "@" + DbHelper.GetString(row, "SellerUsername"), null),
                    new GridTwoLine(Ui.Money(DbHelper.GetDecimal(row, "TradedQuantity"), DbHelper.GetString(row, "BaseCurrency")),
                        "for " + Ui.Money(DbHelper.GetDecimal(row, "QuoteTotalAmount"), DbHelper.GetString(row, "QuoteCurrency")) + " · " + when, Theme.Gold),
                    new GridBadge(TradeStatus.Label(status), Ui.StatusColor(status)),
                    decision);
                _trades.Rows[index].Cells["amount"].Style.ForeColor = Theme.Gold;
            }
        }

        private void Trades_ButtonClick(object sender, GridButtonEventArgs e)
        {
            DataRow row = e.RowTag as DataRow;
            if (row == null || (e.Command != "approve" && e.Command != "reject"))
            {
                return;
            }
            int id = DbHelper.GetInt(row, "TradeId");
            string reference = "T-" + id.ToString("00000", CultureInfo.InvariantCulture);
            string coins = Ui.Money(DbHelper.GetDecimal(row, "TradedQuantity"), DbHelper.GetString(row, "BaseCurrency"));
            decimal total = DbHelper.GetDecimal(row, "QuoteTotalAmount");
            decimal fee = DbHelper.GetDecimal(row, "PlatformFeeAmount");
            string quote = DbHelper.GetString(row, "QuoteCurrency");
            string buyer = DbHelper.GetString(row, "BuyerFullName");
            string seller = DbHelper.GetString(row, "SellerFullName");
            try
            {
                if (e.Command == "approve")
                {
                    if (!ConfirmModal.Ask(FindForm(), "Approve trade " + reference,
                            seller + " confirmed receiving the payment. Release " + coins + " to " + buyer + " and "
                            + Ui.Money(total - fee, quote) + " to " + seller + " (platform fee " + Ui.Money(fee, quote) + ")?",
                            "Approve & release", ButtonVariant.Buy))
                    {
                        return;
                    }
                    _admin.ApproveTrade(id, CurrentUser.UserId, "Released by admin");
                    Toast("Trade " + reference + " approved — funds released to both traders.", ToastKind.Success);
                }
                else
                {
                    if (!ConfirmModal.Ask(FindForm(), "Reject trade " + reference,
                            "Reject the trade between " + buyer + " and " + seller + "? Nothing is released: every held amount goes back "
                            + "to its owner and the quantity returns to the ad.", "Reject & refund", ButtonVariant.Danger))
                    {
                        return;
                    }
                    _admin.RejectTrade(id, CurrentUser.UserId, "Rejected by admin");
                    Toast("Trade " + reference + " rejected — all held funds refunded.", ToastKind.Info);
                }
                NotifyDataChanged();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }

        private void Grid_ButtonClick(object sender, GridButtonEventArgs e)
        {
            DataRow row = e.RowTag as DataRow;
            if (row == null || (e.Command != "approve" && e.Command != "reject"))
            {
                return;
            }
            int id = DbHelper.GetInt(row, "RequestId");
            string amount = Ui.Money(DbHelper.GetDecimal(row, "Amount"), DbHelper.GetString(row, "CurrencyCode"));
            string who = DbHelper.GetString(row, "FullName");
            try
            {
                if (e.Command == "approve")
                {
                    if (!ConfirmModal.Ask(FindForm(), "Approve deposit D-" + id.ToString("00000"),
                            "Credit " + amount + " to " + who + "'s Available balance? Make sure reference "
                            + DbHelper.GetString(row, "ReferenceNo") + " has been received.", "Approve & credit", ButtonVariant.Buy))
                    {
                        return;
                    }
                    _admin.ApproveDepositRequest(id, CurrentUser.UserId, "Verified by admin");
                    Toast("Approved — " + amount + " credited to " + who + ".", ToastKind.Success);
                }
                else
                {
                    if (!ConfirmModal.Ask(FindForm(), "Reject deposit D-" + id.ToString("00000"),
                            "Reject " + who + "'s deposit of " + amount + "? Nothing will be credited.", "Reject", ButtonVariant.Danger))
                    {
                        return;
                    }
                    _admin.RejectDepositRequest(id, CurrentUser.UserId, "Payment could not be verified");
                    Toast("Rejected the deposit of " + amount + " from " + who + ".", ToastKind.Info);
                }
                NotifyDataChanged();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }
    }
}
