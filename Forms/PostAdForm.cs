using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Post a Buy or Sell ad. The ad is priced in the trader's pricing currency.</summary>
    public partial class PostAdForm : Form
    {
        private readonly OrderRepository _orders = new OrderRepository();
        private string _side = "Sell";
        private decimal _bandPct;

        public PostAdForm()
        {
            InitializeComponent();
        }

        private string PriceCurrency
        {
            get { return Session.CurrentUser.BaseCurrency; }
        }

        private string SelectedCurrency
        {
            get { return (string)cboCurrency.SelectedItem; }
        }

        private void PostAdForm_Load(object sender, EventArgs e)
        {
            _bandPct = (decimal)new AdminRepository().GetSettings()["PriceBandPct"];
            lblPricedIn.Text = "Priced in " + PriceCurrency;
            lblPrice.Text = "Price per unit (" + PriceCurrency + ")";

            foreach (DataRow row in new CurrencyRepository().GetCurrencies().Rows)
            {
                string code = (string)row["CurrencyCode"];
                if (code != PriceCurrency)
                {
                    cboCurrency.Items.Add(code);
                }
            }
            cboCurrency.SelectedItem = cboCurrency.Items.Contains("USD") ? "USD" : cboCurrency.Items[0];
        }

        private void btnSideBuy_Click(object sender, EventArgs e)
        {
            _side = "Buy";
            btnSideBuy.BackColor = AppColors.Buy;
            btnSideBuy.ForeColor = AppColors.DarkText;
            btnSideSell.BackColor = AppColors.Input;
            btnSideSell.ForeColor = AppColors.Muted;
            UpdateSummary();
        }

        private void btnSideSell_Click(object sender, EventArgs e)
        {
            _side = "Sell";
            btnSideSell.BackColor = AppColors.Sell;
            btnSideSell.ForeColor = AppColors.DarkText;
            btnSideBuy.BackColor = AppColors.Input;
            btnSideBuy.ForeColor = AppColors.Muted;
            UpdateSummary();
        }

        private void cboCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Start with the live rate as the suggested price.
            decimal live = Rates.Price(SelectedCurrency, PriceCurrency);
            txtPrice.Text = Math.Round(live, 4).ToString("0.####");
            lblQuantity.Text = "Quantity (" + SelectedCurrency + ")";
            UpdateSummary();
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            UpdateSummary();
        }

        /// <summary>Shows the live rate, the allowed range and how much money the ad will lock.</summary>
        private void UpdateSummary()
        {
            if (SelectedCurrency == null)
            {
                return;
            }

            decimal live = Rates.Price(SelectedCurrency, PriceCurrency);
            lblLiveRate.Text = "Live rate: 1 " + SelectedCurrency + " = " + live.ToString("N4") + " " + PriceCurrency +
                               "\nAllowed price: " + (live * (1 - _bandPct / 100)).ToString("N4") + " to " +
                               (live * (1 + _bandPct / 100)).ToString("N4");

            decimal quantity, price;
            if (Validator.TryReadAmount(txtQuantity.Text, 2, out quantity) && Validator.TryReadAmount(txtPrice.Text, 4, out price))
            {
                // A SellOrder locks the currency, a BuyOrder locks the money (polymorphism).
                Order preview = _side == "Sell"
                    ? (Order)new SellOrder(0, 0, SelectedCurrency, PriceCurrency, quantity, quantity, price)
                    : new BuyOrder(0, 0, SelectedCurrency, PriceCurrency, quantity, quantity, price);
                lblSummary.Text = "This ad will lock " + Validator.Money(preview.EscrowFor(quantity), preview.EscrowCurrency) +
                                  " in escrow.";
            }
            else
            {
                lblSummary.Text = "";
            }
        }

        private void btnPostAd_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            decimal quantity, price;
            if (!Validator.TryReadAmount(txtQuantity.Text, 2, out quantity))
            {
                lblError.Text = "Enter a quantity greater than 0 (at most 2 decimals).";
                txtQuantity.Focus();
                return;
            }
            if (!Validator.TryReadAmount(txtPrice.Text, 4, out price))
            {
                lblError.Text = "Enter a price greater than 0 (at most 4 decimals).";
                txtPrice.Focus();
                return;
            }

            try
            {
                _orders.PostOrder(Session.CurrentUser.UserId, _side, SelectedCurrency, PriceCurrency, quantity, price);
                DialogResult = DialogResult.OK;
            }
            catch (PriceBandException ex)
            {
                lblError.Text = ex.Message;
            }
            catch (InsufficientFundsException ex)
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
