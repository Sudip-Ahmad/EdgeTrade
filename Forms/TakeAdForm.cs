using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Take someone's ad: buy from a seller, or sell to a buyer.
    /// The money is NOT paid yet. It is held until the seller confirms and an admin approves.
    /// </summary>
    public partial class TakeAdForm : Form
    {
        private readonly OrderRepository _orders = new OrderRepository();
        private readonly int _orderId;
        private Order _order;
        private decimal _feePct;

        /// <summary>The trade that was opened (after OK).</summary>
        public int TradeId { get; private set; }

        public TakeAdForm(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
        }

        private bool IAmBuying
        {
            get { return _order is SellOrder; }   // taking a Sell ad means I am the buyer
        }

        private void TakeAdForm_Load(object sender, EventArgs e)
        {
            DataRow row = _orders.GetOrder(_orderId);
            _order = Order.FromRow(row);
            _feePct = (decimal)new AdminRepository().GetSettings()["FeePct"];
            string advertiser = (string)row["Advertiser"];

            if (IAmBuying)
            {
                lblTitle.Text = "Buy " + _order.Currency + " from @" + advertiser;
                btnConfirm.Text = "Buy " + _order.Currency;
            }
            else
            {
                lblTitle.Text = "Sell " + _order.Currency + " to @" + advertiser;
                btnConfirm.Text = "Sell " + _order.Currency;
                btnConfirm.BackColor = AppColors.Sell;
                btnConfirm.FlatAppearance.MouseOverBackColor = AppColors.Sell;
                lblAdPrice.ForeColor = AppColors.Sell;
            }

            lblAdPrice.Text = _order.Price.ToString("N4") + " " + _order.PriceCurrency;
            lblAdAvailable.Text = Validator.Money(_order.RemainingQuantity, _order.Currency);
            lblQuantity.Text = "How much " + _order.Currency + "?";
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = _order.RemainingQuantity.ToString("0.00");
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            decimal quantity;
            if (!Validator.TryReadAmount(txtQuantity.Text, 2, out quantity))
            {
                lblSummary.Text = "";
                return;
            }

            decimal total = _order.TotalFor(quantity);
            decimal fee = Math.Round(total * _feePct / 100, 2);
            if (IAmBuying)
            {
                lblSummary.Text = "You pay " + Validator.Money(total, _order.PriceCurrency) +
                                  "\nYou receive " + Validator.Money(quantity, _order.Currency) + " after approval";
            }
            else
            {
                lblSummary.Text = "You give " + Validator.Money(quantity, _order.Currency) +
                                  "\nYou receive " + Validator.Money(total - fee, _order.PriceCurrency) +
                                  " after approval (fee " + fee.ToString("N2") + ")";
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            decimal quantity;
            if (!Validator.TryReadAmount(txtQuantity.Text, 2, out quantity))
            {
                lblError.Text = "Enter an amount greater than 0 (at most 2 decimals).";
                txtQuantity.Focus();
                return;
            }

            try
            {
                TradeId = _orders.TakeOrder(_orderId, Session.CurrentUser.UserId, quantity);
                DialogResult = DialogResult.OK;
            }
            catch (SelfTradeException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (InsufficientFundsException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
