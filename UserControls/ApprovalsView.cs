using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>Admin: approve or reject trader deposit requests (approval credits the wallet atomically).</summary>
    public partial class ApprovalsView : ViewBase
    {
        private readonly AdminRepository _admin = new AdminRepository();
        private readonly SegmentedSwitch _filter;
        private readonly ThemedGrid _grid;

        public ApprovalsView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Deposit approvals";

            _filter = new SegmentedSwitch();
            _filter.SetItems(new[] { "Pending", "All requests" }, new[] { Theme.Gold, Theme.Violet });
            _filter.Width = Theme.S(260);
            _filter.SelectedIndexChanged += delegate { Reload(); };

            RoundedPanel header = Ui.HeaderCard("Deposit approvals",
                "Verify each payment reference before approving — approval credits the trader's Available balance immediately.",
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

            Page.AddRange(header, Ui.GridCard("Requests", null, _grid));
        }

        protected override void LoadData()
        {
            bool pendingOnly = _filter.SelectedIndex == 0;
            DataTable table = pendingOnly ? _admin.GetPendingDepositRequests() : _admin.GetDepositRequests(null);
            _grid.EmptyText = pendingOnly ? "All caught up — no deposits waiting for review." : "No deposit requests yet.";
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
