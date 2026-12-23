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
        private bool _payByBkash;
        private string _bkashNumber;   // the seller's number, "" if they have not saved one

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

            // The bKash ID box appears only after choosing bKash, and only a buyer paying in BDT can choose it.
            ShowSection(pnlBkash, false);
            if (!IAmBuying || _order.PriceCurrency != "BDT")
            {
                ShowSection(pnlPay, false);
            }

            _bkashNumber = (string)row["BkashNumber"];
            lblPayTo.Text = "Send bKash to " + _bkashNumber + " (@" + advertiser + ")";
            if (_bkashNumber == "")
            {
                btnPayBkash.Text = "bKash not accepted";
            }
        }

        /// <summary>Shows or hides one part of the window, and moves everything below it to fit.</summary>
        private void ShowSection(Panel section, bool show)
        {
            int move = show ? section.Height : -section.Height;
            foreach (Control control in Controls)
            {
                if (control != section && control.Top >= section.Top)
                {
                    control.Top += move;
                }
            }
            section.Visible = show;
            Height += move;
        }

        private void btnPayWallet_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (!_payByBkash)
            {
                return;
            }
            _payByBkash = false;
            ShowSection(pnlBkash, false);
            HighlightPayment(btnPayWallet, btnPayBkash);
            lblHold.Text = "Your money is held by EdgeTrade. Nothing is paid until the seller confirms the payment arrived " +
                           "and an admin approves the trade. If it is rejected, everyone is refunded.";
            UpdateSummary();
        }

        private void btnPayBkash_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (_bkashNumber == "")
            {
                // Without a number the buyer would not know where to send the money.
                lblError.Text = "This seller has not added a bKash number. Please pay from your wallet.";
                return;
            }
            if (_payByBkash)
            {
                return;
            }
            _payByBkash = true;
            ShowSection(pnlBkash, true);
            HighlightPayment(btnPayBkash, btnPayWallet);
            lblHold.Text = "Pay the seller by bKash first, then enter the transaction ID above. The seller checks it and confirms, " +
                           "then an admin releases the " + _order.Currency + " to you.";
            UpdateSummary();
            txtTrxId.Focus();
        }

        private static void HighlightPayment(Button selected, Button other)
        {
            selected.BackColor = AppColors.Violet;
            selected.ForeColor = AppColors.DarkText;
            other.BackColor = AppColors.Input;
            other.ForeColor = AppColors.Muted;
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            txtQuantity.Text = _order.RemainingQuantity.ToString("0.00");
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        /// <summary>Shows what I pay and what I receive.</summary>
        private void UpdateSummary()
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
                                  (_payByBkash ? " by bKash" : " from your wallet") +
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

            string trxId = _payByBkash ? txtTrxId.Text.Trim() : null;   // null = pay from the wallet
            if (_payByBkash && !Validator.IsValidBkashTrxId(trxId))
            {
                lblError.Text = "Enter the 10-character transaction ID from the bKash message.";
                txtTrxId.Focus();
                return;
            }

            try
            {
                TradeId = _orders.TakeOrder(_orderId, Session.CurrentUser.UserId, quantity, trxId);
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
