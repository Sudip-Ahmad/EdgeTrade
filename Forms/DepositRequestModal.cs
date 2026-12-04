using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Queues a deposit request for admin approval.</summary>
    public partial class DepositRequestModal : ModalBase
    {
        private readonly ThemedDropDown _currency;
        private readonly ThemedTextBox _amount;
        private readonly ThemedDropDown _method;
        private readonly ThemedTextBox _reference;
        private readonly FlatButton _submit;

        public DepositRequestModal()
            : this("BDT")
        {
        }

        public DepositRequestModal(string currency)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            SetTitle("Request a deposit", Theme.Glyph.Deposit, Theme.Gold);

            _currency = new ThemedDropDown();
            _currency.ShowSubText = true;
            _currency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, null), currency);

            _amount = new ThemedTextBox();
            _amount.Mono = true;
            _amount.Placeholder = "e.g. 50000";

            _method = new ThemedDropDown();
            _method.Searchable = false;
            List<DropItem> methods = new List<DropItem>();
            foreach (string m in new[] { "bKash", "Nagad", "Rocket", "Bank Transfer", "Debit / Credit Card", "SWIFT Wire" })
            {
                methods.Add(new DropItem(m, m, null));
            }
            _method.SetItems(methods, "bKash");

            _reference = new ThemedTextBox();
            _reference.Placeholder = "Transaction ID / reference number";
            _reference.MaxLength = 50;

            RowPanel top = new RowPanel();
            top.Add(Ui.Field("Currency", _currency, null), 1.2f);
            top.Add(Ui.Field("Amount", _amount, null), 1f);
            RowPanel channel = new RowPanel();
            channel.Add(Ui.Field("Payment channel", _method, null), 1f);
            channel.Add(Ui.Field("Reference", _reference, null), 1.3f);

            TextBlock info;
            RoundedPanel callout = Ui.Callout(
                "Send the money through the chosen channel first, then submit the reference. An administrator verifies it and credits your Available balance — usually within a few minutes.",
                Theme.Gold, out info);

            Body.AddRange(top, channel, callout, ErrorBox);
            _submit = AddFooterButton("Submit request", ButtonVariant.Gold, btnSubmitRequest_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, btnCancel_Click);
            AcceptButton = _submit;
        }

        public string SubmittedSummary { get; private set; }

        private void Submit()
        {
            ClearError();
            decimal amount;
            string code = _currency.SelectedValue as string;
            if (code == null) { ShowError("Choose a currency."); return; }
            if (!_amount.TryGetDecimal(out amount)) { ShowError("Enter an amount greater than zero."); _amount.Focus(); return; }
            if (!Validator.IsRequired(_reference.Text)) { ShowError("Enter the payment reference so the admin can verify it."); _reference.Focus(); return; }

            try
            {
                new WalletRepository().SubmitDepositRequest(Session.RequireUser().UserId, code, amount,
                    (string)_method.SelectedValue, _reference.Text);
                SubmittedSummary = Ui.Money(amount, code) + " via " + _method.SelectedValue;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (SqlException ex) { ShowError("Could not submit the request: " + ex.Message); }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            Submit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
