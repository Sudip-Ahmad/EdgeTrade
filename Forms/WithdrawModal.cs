using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Withdraws from the Available (non-escrowed) balance to an external account.</summary>
    public partial class WithdrawModal : ModalBase
    {
        private readonly WalletRepository _wallets = new WalletRepository();
        private readonly ThemedDropDown _currency;
        private readonly TextBlock _available;
        private readonly ThemedTextBox _amount;
        private readonly ThemedTextBox _destination;
        private readonly FlatButton _submit;
        private decimal _availableAmount;

        public WithdrawModal()
            : this("BDT")
        {
        }

        public WithdrawModal(string currency)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            SetTitle("Withdraw funds", Theme.Glyph.Withdraw, Theme.Lavender);

            _currency = new ThemedDropDown();
            _currency.ShowSubText = true;
            _currency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, null), currency);
            _currency.SelectionChanged += delegate { LoadAvailable(); };

            _available = new TextBlock("—", Theme.MonoSemibold(10f), Theme.Buy);

            _amount = new ThemedTextBox();
            _amount.Mono = true;
            _amount.SuffixText = "Max";
            _amount.SuffixClick += delegate { _amount.SetDecimal(_availableAmount, 4); };
            _amount.TextChanged += delegate
            {
                decimal a;
                _amount.Invalid = _amount.TryGetDecimal(out a) && a > _availableAmount;
            };

            _destination = new ThemedTextBox();
            _destination.Placeholder = "e.g. City Bank A/C ****4821 or bKash 017XXXXXXXX";
            _destination.MaxLength = 100;

            RowPanel top = new RowPanel();
            top.Add(Ui.Field("Currency", _currency, null), 1.2f);
            top.Add(Ui.Field("Available (unlocked)", Ui.ValueBox(_available), null), 1f);

            TextBlock info;
            RoundedPanel callout = Ui.Callout(
                "Only your Available balance can be withdrawn — funds locked in escrow by open ads stay locked until the ad is filled or cancelled. Withdrawals are sent immediately.",
                Theme.Violet, out info);

            Body.AddRange(top, Ui.Field("Amount", _amount, null), Ui.Field("Destination account", _destination, null), callout, ErrorBox);
            _submit = AddFooterButton("Confirm withdrawal", ButtonVariant.Primary, btnConfirmWithdrawal_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, btnCancel_Click);
            AcceptButton = _submit;
        }

        public string SubmittedSummary { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            LoadAvailable();
            base.OnLoad(e);
        }

        private void LoadAvailable()
        {
            string code = _currency.SelectedValue as string;
            try
            {
                CurrencyWallet wallet = code == null ? null : _wallets.GetWallet(Session.RequireUser().UserId, code);
                _availableAmount = wallet == null ? 0m : wallet.AvailableBalance;
            }
            catch (Exception)
            {
                _availableAmount = 0m;
            }
            _available.Text = Ui.Money(_availableAmount, code ?? string.Empty);
            _available.ForeColor = _availableAmount > 0m ? Theme.Buy : Theme.Muted;
        }

        private void Submit()
        {
            ClearError();
            decimal amount;
            string code = _currency.SelectedValue as string;
            if (code == null) { ShowError("Choose a currency."); return; }
            if (!_amount.TryGetDecimal(out amount)) { ShowError("Enter an amount greater than zero."); _amount.Focus(); return; }
            if (amount > _availableAmount) { ShowError("You only have " + Ui.Money(_availableAmount, code) + " available."); return; }
            if (!Validator.IsRequired(_destination.Text)) { ShowError("Enter the destination account."); _destination.Focus(); return; }

            try
            {
                _wallets.Withdraw(Session.RequireUser().UserId, code, amount, _destination.Text);
                SubmittedSummary = Ui.Money(amount, code) + " to " + _destination.Text.Trim();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InsufficientAvailableFundsException ex) { ShowError(ex.Message); }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (SqlException ex) { ShowError("Could not complete the withdrawal: " + ex.Message); }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnConfirmWithdrawal_Click(object sender, EventArgs e)
        {
            Submit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
