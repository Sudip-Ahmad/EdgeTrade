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
    /// <summary>Creates a target-rate watcher that alerts the trader when the live rate crosses a level.</summary>
    public partial class TargetOrderModal : ModalBase
    {
        private readonly SegmentedSwitch _direction;
        private readonly ThemedDropDown _currency;
        private readonly ThemedTextBox _rate;
        private readonly ThemedTextBox _amount;
        private readonly TextBlock _live;
        private readonly TextBlock _explain;
        private readonly FlatButton _submit;

        public TargetOrderModal()
            : this(null)
        {
        }

        public TargetOrderModal(string currency)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            SetTitle("New target-rate watcher", Theme.Glyph.Target, Theme.Gold);
            string quote = QuoteCurrency;

            _direction = new SegmentedSwitch();
            _direction.SetItems(new[] { "Buy when rate falls to", "Sell when rate rises to" }, new[] { Theme.Buy, Theme.Sell });
            _direction.Height = Theme.S(42);
            _direction.SelectedIndexChanged += delegate { SuggestRate(); UpdateExplain(); };

            _currency = new ThemedDropDown();
            _currency.ShowSubText = true;
            _currency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, quote),
                currency ?? (quote == "USD" ? "EUR" : "USD"));
            _currency.SelectionChanged += delegate { SuggestRate(); UpdateExplain(); };

            _live = new TextBlock(string.Empty, Theme.Mono(8.5f), Theme.Lavender);
            _live.SingleLine = true;
            _live.TextAlign = ContentAlignment.MiddleRight;
            _live.Width = Theme.S(220);

            _rate = new ThemedTextBox();
            _rate.Mono = true;
            _rate.TextChanged += delegate { UpdateExplain(); };
            _amount = new ThemedTextBox();
            _amount.Mono = true;
            _amount.Placeholder = "e.g. 500";
            _amount.TextChanged += delegate { UpdateExplain(); };

            RowPanel values = new RowPanel();
            values.AddWeighted(Ui.Field("Target rate (" + quote + ")", _rate, null), Ui.Field("Quantity", _amount, null));

            TextBlock dummy;
            RoundedPanel callout = Ui.Callout(string.Empty, Theme.Gold, out dummy);
            _explain = dummy;

            Body.AddRange(_direction, Ui.Field("Currency", _currency, _live), values, callout, ErrorBox);
            _submit = AddFooterButton("Activate watcher", ButtonVariant.Gold, btnActivateWatcher_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, btnCancel_Click);
            AcceptButton = _submit;
            SuggestRate();
            UpdateExplain();
        }

        private string QuoteCurrency
        {
            get { return Session.CurrentUser == null ? User.DefaultBaseCurrency : Session.CurrentUser.BaseCurrency; }
        }

        private bool BuySide
        {
            get { return _direction.SelectedIndex == 0; }
        }

        private void SuggestRate()
        {
            string code = _currency.SelectedValue as string;
            decimal live = code == null ? 0m : LiveRateStore.GetCrossRate(code, QuoteCurrency);
            _live.Text = live > 0m ? "Live 1 " + code + " = " + Ui.Rate(live) + " " + QuoteCurrency : string.Empty;
            if (live > 0m)
            {
                decimal suggestion = live * (BuySide ? 0.99m : 1.01m);
                _rate.SetDecimal(suggestion, live >= 10m ? 2 : live >= 1m ? 4 : 6);
            }
        }

        private void UpdateExplain()
        {
            string code = _currency.SelectedValue as string ?? "—";
            decimal rate;
            decimal qty;
            string rateText = _rate.TryGetDecimal(out rate) ? Ui.Rate(rate) + " " + QuoteCurrency : "your target";
            string qtyText = _amount.TryGetDecimal(out qty) ? Ui.Money(qty, code) : "the quantity";
            _explain.Text = "EdgeTrade checks the live open.er-api.com rate every 30 seconds. When 1 " + code + " "
                            + (BuySide ? "falls to or below " : "rises to or above ") + rateText
                            + ", you get an alert to " + (BuySide ? "buy " : "sell ") + qtyText + ".";
        }

        private void Submit()
        {
            ClearError();
            string code = _currency.SelectedValue as string;
            decimal rate;
            decimal qty;
            if (code == null) { ShowError("Choose a currency."); return; }
            if (!_rate.TryGetDecimal(out rate)) { ShowError("Enter a target rate greater than zero."); _rate.Focus(); return; }
            if (!_amount.TryGetDecimal(out qty)) { ShowError("Enter a quantity greater than zero."); _amount.Focus(); return; }

            try
            {
                new MarketOrderRepository().CreateTargetWatcher(Session.RequireUser().UserId, code, QuoteCurrency,
                    BuySide ? MarketOrderRepository.DirectionBuyBelow : MarketOrderRepository.DirectionSellAbove, rate, qty);
                AuditRepository.Log("Created a target watcher: " + (BuySide ? "buy " : "sell ") + Ui.Money(qty, code)
                                    + " at " + Ui.Rate(rate) + " " + QuoteCurrency, AuditRepository.LevelInfo);
                SubmittedSummary = (BuySide ? "Buy " : "Sell ") + code + " at " + Ui.Rate(rate) + " " + QuoteCurrency;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (SqlException ex) { ShowError("Could not create the watcher: " + ex.Message); }
        }

        public string SubmittedSummary { get; private set; }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnActivateWatcher_Click(object sender, EventArgs e)
        {
            Submit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
