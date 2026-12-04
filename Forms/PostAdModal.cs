using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Post a P2P ad with a Binance-style "I want to buy | I want to sell" switch.
    /// Buy ads lock BaseCurrency-priced funds (Quantity × Rate) in escrow; sell ads lock the quantity.
    /// The rate must stay within ±MaxPriceBandPct of the live API benchmark.
    /// </summary>
    public partial class PostAdModal : ModalBase
    {
        private const int SideBuy = 0;
        private const int SideSell = 1;

        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly WalletRepository _wallets = new WalletRepository();
        private readonly SegmentedSwitch _side;
        private readonly ThemedDropDown _currency;
        private readonly TextBlock _available;
        private readonly TextBlock _availableLabel;
        private readonly ThemedTextBox _rate;
        private readonly TextBlock _bandHint;
        private readonly TextBlock _spread;
        private readonly ThemedTextBox _quantity;
        private readonly ThemedTextBox _min;
        private readonly ThemedTextBox _max;
        private readonly TextBlock _benchmark;
        private readonly TextBlock _escrow;
        private readonly TextBlock _payout;
        private readonly TextBlock _payoutLabel;
        private readonly FlatButton _submit;
        private decimal _bandPct = 5m;
        private decimal _feePct = 0.5m;
        private decimal _availableAmount;

        public PostAdModal()
            : this(true, null)
        {
        }

        public PostAdModal(bool sellSide, string currency)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Width = Theme.S(540);
            SetTitle("Post a P2P ad", Theme.Glyph.Add, Theme.Violet);
            string quote = QuoteCurrency;

            _side = new SegmentedSwitch();
            _side.SetItems(new[] { "I want to buy", "I want to sell" }, new[] { Theme.Buy, Theme.Sell });
            _side.Height = Theme.S(44);
            _side.SelectedIndex = sellSide ? SideSell : SideBuy;
            _side.SelectedIndexChanged += delegate { OnSideChanged(); };

            _currency = new ThemedDropDown();
            _currency.ShowSubText = true;
            _currency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, quote),
                currency ?? (quote == "USD" ? "EUR" : "USD"));
            _currency.SelectionChanged += delegate { UseApiRate(); UpdateAvailable(); UpdatePreview(); };

            _available = new TextBlock("—", Theme.MonoSemibold(10f), Theme.Buy);
            _availableLabel = new TextBlock("Available", Theme.UiSemibold(8.75f), Theme.Muted);

            _rate = new ThemedTextBox();
            _rate.Mono = true;
            _rate.SuffixText = "Use API rate";
            _rate.SuffixClick += delegate { UseApiRate(); };
            _rate.TextChanged += delegate { UpdatePreview(); };
            _bandHint = new TextBlock(string.Empty, Theme.Mono(8.5f), Theme.Gold);
            _bandHint.SingleLine = true;
            _bandHint.TextAlign = ContentAlignment.MiddleRight;
            _bandHint.Width = Theme.S(240);
            _spread = new TextBlock(string.Empty, Theme.UiSemibold(8.75f), Theme.Muted);

            _quantity = new ThemedTextBox();
            _quantity.Mono = true;
            _quantity.Placeholder = "e.g. 250";
            _quantity.SuffixText = "Max";
            _quantity.SuffixClick += delegate { FillMax(); };
            _quantity.TextChanged += delegate { UpdatePreview(); };

            _min = new ThemedTextBox();
            _min.Mono = true;
            _min.Placeholder = "10% of quantity";
            _max = new ThemedTextBox();
            _max.Mono = true;
            _max.Placeholder = "Full quantity";

            StackPanel rows;
            RoundedPanel summary = Ui.SummaryBox(out rows);
            rows.AddRange(
                Ui.SummaryRow("Live benchmark", out _benchmark, Theme.Lavender, false),
                Ui.SummaryRow("Locked in escrow", out _escrow, Theme.Gold, false),
                Ui.SummaryRow("You will receive", out _payout, Theme.Buy, true));
            _payoutLabel = (TextBlock)((RowPanel)rows.Controls[2]).Controls[0];

            RowPanel currencyRow = new RowPanel();
            currencyRow.Add(Ui.Field("Currency", _currency, null), 1.2f);
            currencyRow.Add(Ui.Field(_availableLabel, Ui.ValueBox(_available), null), 1f);

            RowPanel limits = new RowPanel();
            limits.AddWeighted(Ui.Field("Min per trade", _min, null), Ui.Field("Max per trade", _max, null));

            StackPanel rateField = Ui.Field("Your price (" + quote + " per unit)", _rate, _bandHint);
            rateField.AddRange(_spread);

            Body.AddRange(_side, currencyRow, rateField, Ui.Field("Quantity", _quantity, null), limits, summary, ErrorBox);

            _submit = AddFooterButton("Post ad", ButtonVariant.Primary, btnPostAd_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, btnCancel_Click);
            AcceptButton = _submit;
        }

        private string QuoteCurrency
        {
            get { return Session.CurrentUser == null ? User.DefaultBaseCurrency : Session.CurrentUser.BaseCurrency; }
        }

        private string Target
        {
            get { return _currency.SelectedValue as string; }
        }

        private bool IsSell
        {
            get { return _side.SelectedIndex == SideSell; }
        }

        protected override void OnLoad(EventArgs e)
        {
            try
            {
                DataRow settings = new AdminRepository().GetPlatformSettings();
                if (settings != null)
                {
                    _bandPct = DbHelper.GetDecimal(settings, "MaxPriceBandPct");
                    _feePct = DbHelper.GetDecimal(settings, "PlatformFeePct");
                }
            }
            catch (Exception)
            {
                // Keep defaults; the server re-validates anyway.
            }
            OnSideChanged();
            UseApiRate();
            LiveRateStore.RatesUpdated += Rates_Updated;
            base.OnLoad(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LiveRateStore.RatesUpdated -= Rates_Updated;
            base.OnFormClosed(e);
        }

        private void Rates_Updated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(UpdatePreview));
            }
        }

        private void OnSideChanged()
        {
            _submit.Text = IsSell ? "Post sell ad" : "Post buy ad";
            _submit.Variant = IsSell ? ButtonVariant.Sell : ButtonVariant.Buy;
            _submit.Width = Math.Max(_submit.GetPreferredSize(Size.Empty).Width, Theme.S(140));
            _payoutLabel.Text = IsSell ? "Payout after fee" : "You will receive";
            UpdateAvailable();
            UpdatePreview();
        }

        private void UpdateAvailable()
        {
            string target = Target;
            if (target == null || Session.CurrentUser == null)
            {
                return;
            }
            string escrowCurrency = IsSell ? target : QuoteCurrency;
            try
            {
                CurrencyWallet wallet = _wallets.GetWallet(Session.CurrentUser.UserId, escrowCurrency);
                _availableAmount = wallet == null ? 0m : wallet.AvailableBalance;
            }
            catch (Exception)
            {
                _availableAmount = 0m;
            }
            _availableLabel.Text = "Available " + escrowCurrency;
            _available.Text = Ui.Money(_availableAmount, escrowCurrency);
            _available.ForeColor = _availableAmount > 0m ? Theme.Buy : Theme.Muted;
        }

        private decimal Benchmark
        {
            get { return Target == null ? 0m : LiveRateStore.GetCrossRate(Target, QuoteCurrency); }
        }

        private void UseApiRate()
        {
            decimal bench = Benchmark;
            if (bench > 0m)
            {
                _rate.SetDecimal(bench, bench >= 10m ? 2 : bench >= 1m ? 4 : 6);
            }
        }

        private void FillMax()
        {
            decimal rate;
            if (IsSell)
            {
                _quantity.SetDecimal(Math.Floor(_availableAmount * 100m) / 100m, 2);
            }
            else if (_rate.TryGetDecimal(out rate) && rate > 0m)
            {
                _quantity.SetDecimal(Math.Floor(_availableAmount / rate * 100m) / 100m, 2);
            }
        }

        private void UpdatePreview()
        {
            if (IsDisposed || Target == null)
            {
                return;
            }
            string quote = QuoteCurrency;
            decimal bench = Benchmark;
            decimal lower = PriceBandViolationException.CalculateLowerBound(bench, _bandPct);
            decimal upper = PriceBandViolationException.CalculateUpperBound(bench, _bandPct);
            _bandHint.Text = bench > 0m ? "Band " + Ui.Rate(lower) + " – " + Ui.Rate(upper) : string.Empty;
            _benchmark.Text = bench > 0m ? "1 " + Target + " = " + Ui.Rate(bench) + " " + quote : "unavailable";

            decimal rate;
            bool hasRate = _rate.TryGetDecimal(out rate);
            if (hasRate && bench > 0m)
            {
                decimal dev = CurrencyConverter.DeviationPercent(rate, bench);
                bool ok = Math.Abs(dev) <= _bandPct;
                _spread.Text = Ui.Pct(dev) + " vs. live API  " + (ok ? "· within the ±" + _bandPct.ToString("0.0#") + "% band" : "· outside the allowed band");
                _spread.ForeColor = ok ? Theme.Buy : Theme.Sell;
                _rate.Invalid = !ok;
            }
            else
            {
                _spread.Text = "Enter your price to compare it with the live API rate.";
                _spread.ForeColor = Theme.Muted;
                _rate.Invalid = false;
            }

            decimal qty;
            if (_quantity.TryGetDecimal(out qty) && hasRate)
            {
                decimal total = Math.Round(qty * rate, 4);
                if (IsSell)
                {
                    _escrow.Text = Ui.Money(qty, Target);
                    _payout.Text = Ui.Money(total - Math.Round(total * _feePct / 100m, 4), quote);
                }
                else
                {
                    _escrow.Text = Ui.Money(total, quote);
                    _payout.Text = Ui.Money(qty, Target);
                }
                decimal needed = IsSell ? qty : total;
                _quantity.Invalid = needed > _availableAmount;
            }
            else
            {
                _escrow.Text = "—";
                _payout.Text = "—";
                _quantity.Invalid = false;
            }
        }

        private async void Submit()
        {
            ClearError();
            string target = Target;
            decimal rate;
            decimal qty;
            if (target == null) { ShowError("Choose a currency."); return; }
            if (!_rate.TryGetDecimal(out rate)) { ShowError("Enter a price greater than zero."); _rate.Focus(); return; }
            if (!_quantity.TryGetDecimal(out qty)) { ShowError("Enter a quantity greater than zero."); _quantity.Focus(); return; }

            decimal max;
            if (string.IsNullOrWhiteSpace(_max.Text)) { max = qty; }
            else if (!_max.TryGetDecimal(out max)) { ShowError("Max per trade must be a positive number."); return; }
            decimal min;
            if (string.IsNullOrWhiteSpace(_min.Text)) { min = Math.Max(0.01m, Math.Round(Math.Min(qty, max) / 10m, 2)); }
            else if (!_min.TryGetDecimal(out min)) { ShowError("Min per trade must be a positive number."); return; }

            int userId = Session.RequireUser().UserId;
            string quote = QuoteCurrency;
            bool sell = IsSell;
            SetBusy(true);
            try
            {
                // Make sure the server-side band check uses the freshest live API rate.
                await LiveRateStore.RefreshIfStaleAsync(TimeSpan.FromSeconds(30));
                int orderId = await Task.Run(() => sell
                    ? _orders.CreateSellOffer(userId, target, quote, qty, min, max, rate)
                    : _orders.CreateBuyBid(userId, target, quote, qty, min, max, rate));
                PostedOrderId = orderId;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (PriceBandViolationException ex) { ShowError(ex.Message); _rate.Focus(); }
            catch (InsufficientAvailableFundsException ex) { ShowError(ex.Message); }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (UnauthorizedAccessException ex) { ShowError(ex.Message); }
            catch (SqlException ex) { ShowError("Database error: " + ex.Message); }
            finally
            {
                if (!IsDisposed)
                {
                    SetBusy(false);
                }
            }
        }

        /// <summary>OrderId of the ad that was posted (when DialogResult is OK).</summary>
        public int PostedOrderId { get; private set; }

        /// <summary>True when the posted ad is a sell ad.</summary>
        public bool PostedSell
        {
            get { return IsSell; }
        }

        private void SetBusy(bool busy)
        {
            _submit.Enabled = !busy;
            _submit.Text = busy ? "Posting…" : (IsSell ? "Post sell ad" : "Post buy ad");
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnPostAd_Click(object sender, EventArgs e)
        {
            Submit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
