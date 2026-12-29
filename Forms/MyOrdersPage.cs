using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>My ads (top table) and my trades (bottom table).</summary>
    public partial class MyOrdersPage : UserControl
    {
        private readonly OrderRepository _orders = new OrderRepository();
        private readonly TradeRepository _trades = new TradeRepository();
        private readonly RatingRepository _ratings = new RatingRepository();

        public MyOrdersPage()
        {
            InitializeComponent();
            dgvMyAds.AutoGenerateColumns = false;
            dgvMyTrades.AutoGenerateColumns = false;
        }

        private void MyOrdersPage_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            int me = Session.CurrentUser.UserId;
            dgvMyAds.DataSource = _orders.GetMyOrders(me);
            dgvMyTrades.DataSource = _trades.GetMyTrades(me);
        }

        private void btnCancelAd_Click(object sender, EventArgs e)
        {
            if (dgvMyAds.CurrentRow == null)
            {
                MessageBox.Show("Select an ad in the table first.", "Cancel ad");
                return;
            }

            int orderId = (int)dgvMyAds.CurrentRow.Cells[colAdId.Index].Value;
            if ((string)dgvMyAds.CurrentRow.Cells[colAdStatus.Index].Value != "Open")
            {
                MessageBox.Show("Only open ads can be cancelled.", "Cancel ad");
                return;
            }
            if (MessageBox.Show("Cancel ad #" + orderId + "? Its locked money goes back to your Available balance.",
                                "Cancel ad", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _orders.CancelOrder(orderId, Session.CurrentUser.UserId);
                LoadData();
                ((TraderForm)ParentForm).RefreshSidebar();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cancel ad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>The seller says the buyer's payment has arrived. An admin then approves the trade.</summary>
        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (dgvMyTrades.CurrentRow == null)
            {
                MessageBox.Show("Select a trade in the table first.", "Confirm payment");
                return;
            }

            DataGridViewRow row = dgvMyTrades.CurrentRow;
            int tradeId = (int)row.Cells[colTradeId.Index].Value;
            if ((string)row.Cells[colTradeRole.Index].Value != "Seller" ||
                (string)row.Cells[colTradeStatus.Index].Value != "AwaitingSeller")
            {
                MessageBox.Show("You can only confirm trades where you are the seller and that are awaiting the seller.",
                                "Confirm payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string question = "Confirm that you have received " +
                              Validator.Money((decimal)row.Cells[colTradeTotal.Index].Value, (string)row.Cells[colTradePriceCurrency.Index].Value) +
                              " from " + row.Cells[colTradeWith.Index].Value + " for trade T-" + tradeId + "?";
            if ((string)((DataRowView)row.DataBoundItem)["PaymentMethod"] == "bKash")
            {
                question += "\n\nbKash transaction ID: " + row.Cells[colTradePayment.Index].Value +
                            "\nCheck it in your bKash account first. The platform fee is then held from your wallet.";
            }
            if (MessageBox.Show(question, "Confirm payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _trades.ConfirmPayment(tradeId, Session.CurrentUser.UserId);
                LoadData();
                ((TraderForm)ParentForm).RefreshSidebar();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Confirm payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InsufficientFundsException ex)
            {
                MessageBox.Show("The platform fee is taken from your wallet on bKash trades. " + ex.Message,
                                "Confirm payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Rates the other trader of the selected trade from 1 to 5.</summary>
        private void btnRate_Click(object sender, EventArgs e)
        {
            if (dgvMyTrades.CurrentRow == null)
            {
                MessageBox.Show("Select a trade in the table first.", "Rate trader");
                return;
            }

            int stars;
            if (!int.TryParse(txtRating.Text, out stars) || stars < 1 || stars > 5)
            {
                MessageBox.Show("Enter a whole number from 1 to 5.", "Rate trader");
                return;
            }

            int tradeId = (int)dgvMyTrades.CurrentRow.Cells[colTradeId.Index].Value;
            try
            {
                _ratings.AddRating(tradeId, Session.CurrentUser.UserId, stars);
                txtRating.Clear();
                MessageBox.Show("Your rating was saved.", "Rate trader");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Rate trader", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPostAd_Click(object sender, EventArgs e)
        {
            using (PostAdForm postAd = new PostAdForm())
            {
                if (postAd.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                    ((TraderForm)ParentForm).RefreshSidebar();
                }
            }
        }

        private void dgvMyAds_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colAdStatus.Index)
            {
                StatusStyle.Apply(e);
            }
            if (e.ColumnIndex == colAdSide.Index && e.Value != null)
            {
                e.CellStyle.ForeColor = (string)e.Value == "Sell" ? AppColors.Sell : AppColors.Buy;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;   // keep the colour on the selected row too
            }
        }

        private void dgvMyTrades_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colTradeStatus.Index)
            {
                StatusStyle.Apply(e);
            }
        }
    }
}
