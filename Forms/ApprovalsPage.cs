using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Held P2P trades (top) and deposit requests (bottom). Select a row, then Approve or Reject.</summary>
    public partial class ApprovalsPage : UserControl
    {
        private readonly AdminRepository _admin = new AdminRepository();

        public ApprovalsPage()
        {
            InitializeComponent();
            dgvTrades.AutoGenerateColumns = false;
            dgvDeposits.AutoGenerateColumns = false;
        }

        private void ApprovalsPage_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvTrades.DataSource = _admin.GetHeldTrades();
            dgvDeposits.DataSource = _admin.GetPendingDeposits();
            ((AdminForm)ParentForm).RefreshSidebar();
        }

        // ---------------------------------------------------------------
        // Held trades
        // ---------------------------------------------------------------

        private bool SelectedTradeIsBkash()
        {
            return (string)((DataRowView)dgvTrades.CurrentRow.DataBoundItem)["PaymentMethod"] == "bKash";
        }

        private void btnApproveTrade_Click(object sender, EventArgs e)
        {
            if (dgvTrades.CurrentRow == null)
            {
                MessageBox.Show("Select a trade first.", "Approve trade");
                return;
            }
            int tradeId = (int)dgvTrades.CurrentRow.Cells[colHeldId.Index].Value;
            string effect = SelectedTradeIsBkash()
                ? "The buyer receives the currency. The seller was already paid by bKash, so only the fee is taken."
                : "The buyer receives the currency and the seller is paid (minus the fee).";
            if (MessageBox.Show("Release trade T-" + tradeId + "? " + effect,
                                "Approve trade", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _admin.ApproveTrade(tradeId);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Approve trade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRejectTrade_Click(object sender, EventArgs e)
        {
            if (dgvTrades.CurrentRow == null)
            {
                MessageBox.Show("Select a trade first.", "Reject trade");
                return;
            }
            int tradeId = (int)dgvTrades.CurrentRow.Cells[colHeldId.Index].Value;
            string effect = SelectedTradeIsBkash()
                ? "The seller gets the held currency back. Any bKash payment must be returned to the buyer outside EdgeTrade."
                : "Both traders get their held money back.";
            if (MessageBox.Show("Reject trade T-" + tradeId + "? " + effect,
                                "Reject trade", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _admin.RejectTrade(tradeId);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Reject trade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------------------------------------------------------------
        // Deposits
        // ---------------------------------------------------------------

        private void btnApproveDeposit_Click(object sender, EventArgs e)
        {
            if (dgvDeposits.CurrentRow == null)
            {
                MessageBox.Show("Select a deposit first.", "Approve deposit");
                return;
            }
            DataGridViewRow row = dgvDeposits.CurrentRow;
            int requestId = (int)row.Cells[colDepositId.Index].Value;
            string amount = Validator.Money((decimal)row.Cells[colDepositAmount.Index].Value, (string)row.Cells[colDepositCurrency.Index].Value);
            if (MessageBox.Show("Credit " + amount + " to @" + row.Cells[colDepositUser.Index].Value + "?",
                                "Approve deposit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _admin.ApproveDeposit(requestId);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Approve deposit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRejectDeposit_Click(object sender, EventArgs e)
        {
            if (dgvDeposits.CurrentRow == null)
            {
                MessageBox.Show("Select a deposit first.", "Reject deposit");
                return;
            }
            int requestId = (int)dgvDeposits.CurrentRow.Cells[colDepositId.Index].Value;
            if (MessageBox.Show("Reject deposit request #" + requestId + "?", "Reject deposit",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _admin.RejectDeposit(requestId);
                LoadData();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Reject deposit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvTrades_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colHeldStatus.Index)
            {
                StatusStyle.Apply(e);
            }
        }
    }
}
