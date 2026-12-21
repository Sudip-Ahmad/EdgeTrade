using System;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Withdraw from the Available balance. Escrow cannot be withdrawn.</summary>
    public partial class WithdrawForm : Form
    {
        private readonly WalletRepository _wallets = new WalletRepository();
        private readonly string _startCurrency;

        public WithdrawForm(string currency)
        {
            InitializeComponent();
            _startCurrency = currency;
        }

        private string SelectedCurrency
        {
            get { return (string)cboCurrency.SelectedValue; }
        }

        private void WithdrawForm_Load(object sender, EventArgs e)
        {
            cboMethod.Items.AddRange(new object[] { "Bank transfer", "bKash", "Nagad" });
            cboMethod.SelectedIndex = 0;

            cboCurrency.DisplayMember = "CurrencyCode";
            cboCurrency.ValueMember = "CurrencyCode";
            cboCurrency.DataSource = new CurrencyRepository().GetCurrencies();
            cboCurrency.SelectedValue = _startCurrency;
        }

        private void cboCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SelectedCurrency != null)
            {
                decimal available = _wallets.GetAvailable(Session.CurrentUser.UserId, SelectedCurrency);
                lblAvailable.Text = "Available: " + Validator.Money(available, SelectedCurrency);
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!Validator.TryReadAmount(txtAmount.Text, 2, out amount))
            {
                lblError.Text = "Enter an amount greater than 0 (at most 2 decimals).";
                txtAmount.Focus();
                return;
            }
            if (Validator.IsBlank(txtDestination.Text))
            {
                lblError.Text = "Enter the account or phone number to send the money to.";
                txtDestination.Focus();
                return;
            }

            try
            {
                _wallets.Withdraw(Session.CurrentUser.UserId, SelectedCurrency, amount,
                                  (string)cboMethod.SelectedItem, txtDestination.Text.Trim());
                MessageBox.Show(Validator.Money(amount, SelectedCurrency) + " is on its way.", "Withdraw",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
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

        private void cboMethod_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
