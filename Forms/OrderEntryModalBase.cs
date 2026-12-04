using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Shared UI for posting a SellOffer or BuyBid priced in the user's BaseCurrency.
    /// Shows the live API benchmark, the ±MaxPriceBandPct allowed range and the escrow
    /// that will be locked. The server re-validates the band against the freshest live
    /// rate and throws <see cref="PriceBandViolationException"/> with the exact range.
    /// </summary>
    public partial class OrderEntryModalBase : Form
    {
        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly WalletRepository _wallets = new WalletRepository();
        private readonly string _preselectedCurrency;
        private decimal _maxBandPct = 5.00m;

        /// <summary>Designer-only constructor.</summary>
        public OrderEntryModalBase()
            : this(null)
        {
        }

        public OrderEntryModalBase(string preselectedCurrency)
        {
            _preselectedCurrency = preselectedCurrency;
            InitializeComponent();

            foreach (Control input in new Control[] { cmbCurrency, txtQuantity, txtRate, txtMin, txtMax })
            {
                Theme.StyleInput(input);
            }
            Theme.StylePrimaryButton(btnSubmit);
            Theme.StyleSecondaryButton(btnCancel);
            Theme.StyleSecondaryButton(btnUseApiRate);
        }

        /// <summary>SellOffer or BuyBid; overridden by the concrete modals.</summary>
        protected virtual string OrderSide
        {
            get { return MarketOrder.SideSellOffer; }
        }

        /// <summary>Posts the order and returns its OrderId; overridden by the concrete modals.</summary>
        protected virtual int SubmitOrder(MarketOrderRepository orders, int userId, string baseCurrency, string quoteCurrency,
                                          decimal quantity, decimal minLimit, decimal maxLimit, decimal rate)
        {
            throw new NotSupportedException("Use CreateSellModal or CreateBuyBidModal.");
        }

        protected string QuoteCurrency
        {
            get { return Session.CurrentUser == null ? User.DefaultBaseCurrency : Session.CurrentUser.BaseCurrency; }
        }

        private string SelectedCurrency
        {
            get { return cmbCurrency.SelectedItem as string; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || Session.CurrentUser == null)
            {
                return;
            }

            bool sell = OrderSide == MarketOrder.SideSellOffer;
            lblHeading.Text = sell ? "Post Sell Offer" : "Post Buy Bid";
            lblHeading.ForeColor = sell ? Theme.AskGreen : Theme.BidRed;
            lblSubheading.Text = (sell ? "Sell a currency, priced in " : "Buy a currency, paying in ") + QuoteCurrency
                                 + ". Funds are locked in escrow until filled or cancelled.";
            btnSubmit.Text = sell ? "Post Sell Offer" : "Post Buy Bid";
            lblRate.Text = "Rate (" + QuoteCurrency + " per 1 unit)";

            try
            {
                _maxBandPct = _orders.GetMaxPriceBandPct();
            }
            catch (Exception)
            {
                _maxBandPct = 5.00m;
            }

            List<string> codes = new List<string>(LiveRateStore.Rates.Keys);
            codes.Remove(QuoteCurrency);
            codes.Sort(StringComparer.Ordinal);
            foreach (string code in codes)
            {
                cmbCurrency.Items.Add(code);
            }

            if (_preselectedCurrency != null && cmbCurrency.Items.Contains(_preselectedCurrency))
            {
                cmbCurrency.SelectedItem = _preselectedCurrency;
            }
            else if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedItem = cmbCurrency.Items.Contains("USD") ? "USD" : cmbCurrency.Items[0];
            }

            LiveRateStore.RatesUpdated += LiveRateStore_RatesUpdated;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LiveRateStore.RatesUpdated -= LiveRateStore_RatesUpdated;
            base.OnFormClosed(e);
        }

        private void LiveRateStore_RatesUpdated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(UpdatePreview));
            }
        }

        // ---------------------------------------------------------------
        // Live preview
        // ---------------------------------------------------------------

        private decimal CurrentBenchmark()
        {
            string target = SelectedCurrency;
            return target == null ? 0m : LiveRateStore.GetCrossRate(target, QuoteCurrency);
        }

        private void UpdatePreview()
        {
            if (IsDisposed || Session.CurrentUser == null)
            {
                return;
            }

            string target = SelectedCurrency;
            decimal benchmark = CurrentBenchmark();
            string source = LiveRateStore.IsLiveApiConnected
                ? "LIVE API • " + LiveRateStore.LastUpdated.ToString("HH:mm:ss")
                : "OFFLINE CACHE";

            if (target == null || benchmark <= 0m)
            {
                lblBenchmark.Text = "Live API benchmark unavailable.";
                lblRange.Text = string.Empty;
                lblDeviation.Text = string.Empty;
                lblEscrow.Text = string.Empty;
                return;
            }

            decimal lower = PriceBandViolationException.CalculateLowerBound(benchmark, _maxBandPct);
            decimal upper = PriceBandViolationException.CalculateUpperBound(benchmark, _maxBandPct);
            lblBenchmark.Text = "Benchmark (" + source + "):  1 " + target + " = " + CurrencyConverter.FormatRate(benchmark) + " " + QuoteCurrency;
            lblBenchmark.ForeColor = LiveRateStore.IsLiveApiConnected ? Theme.Text : Theme.Amber;
            lblRange.Text = "Allowed rate (±" + _maxBandPct.ToString("0.00", CultureInfo.InvariantCulture) + "%):  "
                            + CurrencyConverter.FormatRate(lower) + " – " + CurrencyConverter.FormatRate(upper) + " " + QuoteCurrency;

            decimal rate;
            if (Validator.TryParsePositiveDecimal(txtRate.Text, out rate))
            {
                decimal deviation = CurrencyConverter.DeviationPercent(rate, benchmark);
                bool inBand = Math.Abs(deviation) <= _maxBandPct;
                lblDeviation.Text = "Your rate is " + deviation.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture)
                                    + "% vs. API" + (inBand ? "  ✓ within band" : "  ✗ outside the allowed band");
                lblDeviation.ForeColor = inBand ? Theme.AskGreen : Theme.BidRed;
            }
            else
            {
                lblDeviation.Text = "Enter a rate to compare it with the live API.";
                lblDeviation.ForeColor = Theme.Muted;
            }

            UpdateEscrowPreview(target, rate);
        }

        private void UpdateEscrowPreview(string target, decimal rate)
        {
            MarketOrder draft = MarketOrder.Create(OrderSide, 0, 0, null, target, QuoteCurrency,
                1m, 1m, 1m, 1m, rate > 0m ? rate : 1m, 0m, MarketOrder.StatusOpen, DateTime.Now);

            string available = string.Empty;
            try
            {
                CurrencyWallet wallet = _wallets.GetWallet(Session.CurrentUser.UserId, draft.EscrowCurrency);
                available = "   ·   Available: " + CurrencyConverter.FormatAmount(
                    wallet == null ? 0m : wallet.AvailableBalance, draft.EscrowCurrency);
            }
            catch (Exception)
            {
                // Balance preview is informational only.
            }

            decimal quantity;
            if (Validator.TryParsePositiveDecimal(txtQuantity.Text, out quantity) && rate > 0m)
            {
                lblEscrow.Text = "Escrow to lock: " + CurrencyConverter.FormatAmount(draft.CalculateEscrowAmount(quantity), draft.EscrowCurrency)
                                 + available;
            }
            else
            {
                lblEscrow.Text = "Escrow currency: " + draft.EscrowCurrency + available;
            }
        }

        private void Input_Changed(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            UseApiRate();
        }

        private void btnUseApiRate_Click(object sender, EventArgs e)
        {
            UseApiRate();
        }

        private void UseApiRate()
        {
            decimal benchmark = CurrentBenchmark();
            if (benchmark > 0m)
            {
                txtRate.Text = benchmark.ToString("0.######", CultureInfo.InvariantCulture);
            }
            UpdatePreview();
        }

        // ---------------------------------------------------------------
        // Submit
        // ---------------------------------------------------------------

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            lblError.ForeColor = Theme.BidRed;
            lblError.Text = string.Empty;

            string target = SelectedCurrency;
            decimal quantity;
            decimal rate;
            if (target == null)
            {
                lblError.Text = "Choose a currency.";
                return;
            }
            if (!Validator.TryParsePositiveDecimal(txtQuantity.Text, out quantity))
            {
                lblError.Text = "Enter a quantity greater than zero.";
                return;
            }
            if (!Validator.TryParsePositiveDecimal(txtRate.Text, out rate))
            {
                lblError.Text = "Enter a rate greater than zero.";
                return;
            }

            decimal maxLimit;
            if (string.IsNullOrWhiteSpace(txtMax.Text))
            {
                maxLimit = quantity;
            }
            else if (!Validator.TryParsePositiveDecimal(txtMax.Text, out maxLimit))
            {
                lblError.Text = "Max limit must be a positive number.";
                return;
            }

            decimal minLimit;
            if (string.IsNullOrWhiteSpace(txtMin.Text))
            {
                minLimit = Math.Max(0.0001m, Math.Round(Math.Min(quantity, maxLimit) / 10m, 2));
            }
            else if (!Validator.TryParsePositiveDecimal(txtMin.Text, out minLimit))
            {
                lblError.Text = "Min limit must be a positive number.";
                return;
            }

            int userId = Session.RequireUser().UserId;
            string quote = QuoteCurrency;
            SetBusy(true);
            try
            {
                // Make sure the server-side band check uses the freshest live API rate.
                lblError.ForeColor = Theme.Muted;
                lblError.Text = "Checking the live API rate…";
                await LiveRateStore.RefreshIfStaleAsync(TimeSpan.FromSeconds(30));
                UpdatePreview();

                int orderId = await Task.Run(() =>
                    SubmitOrder(_orders, userId, target, quote, quantity, minLimit, maxLimit, rate));

                MessageBox.Show(this,
                    (OrderSide == MarketOrder.SideSellOffer ? "Sell offer" : "Buy bid") + " #" + orderId + " posted: "
                    + CurrencyConverter.FormatAmount(quantity, target) + " @ " + CurrencyConverter.FormatRate(rate) + " " + quote + ".",
                    "Order posted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (PriceBandViolationException ex)
            {
                ShowError(ex.Message);
                txtRate.Focus();
                txtRate.SelectAll();
            }
            catch (InsufficientAvailableFundsException ex)
            {
                ShowError(ex.Message);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message.Split('\r', '\n')[0]);
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("Database error: " + ex.Message);
            }
            finally
            {
                if (!IsDisposed)
                {
                    SetBusy(false);
                }
            }
        }

        private void ShowError(string message)
        {
            lblError.ForeColor = Theme.BidRed;
            lblError.Text = message;
        }

        private void SetBusy(bool busy)
        {
            btnSubmit.Enabled = !busy;
            btnCancel.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
