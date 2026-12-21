using System;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Ask for a deposit. The wallet is credited only after an admin approves it.</summary>
    public partial class DepositForm : Form
    {
        private readonly string _startCurrency;

        public DepositForm(string currency)
        {
            InitializeComponent();
            _startCurrency = currency;
        }

        private void DepositForm_Load(object sender, EventArgs e)
        {
            cboCurrency.DataSource = new CurrencyRepository().GetCurrencies();
            cboCurrency.DisplayMember = "CurrencyCode";
            cboCurrency.ValueMember = "CurrencyCode";
            cboCurrency.SelectedValue = _startCurrency;

            cboMethod.Items.AddRange(new object[] { "Bank transfer", "bKash", "Nagad", "Card" });
            cboMethod.SelectedIndex = 0;
        }

        private void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!Validator.TryReadAmount(txtAmount.Text, 2, out amount))
            {
                lblError.Text = "Enter an amount greater than 0 (at most 2 decimals).";
                txtAmount.Focus();
                return;
            }
            if (Validator.IsBlank(txtReference.Text))
            {
                lblError.Text = "Enter the payment reference so the admin can check it.";
                txtReference.Focus();
                return;
            }

            new WalletRepository().RequestDeposit(Session.CurrentUser.UserId, (string)cboCurrency.SelectedValue, amount,
                                                  (string)cboMethod.SelectedItem, txtReference.Text.Trim());
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
