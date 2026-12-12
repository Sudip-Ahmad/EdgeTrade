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
    /// Instant P2P fill of an existing ad. Shows the ad, lets the taker choose a quantity
    /// within the ad's limits and their own balance, previews gross / fee / net and settles
    /// the trade atomically through <see cref="MarketOrderRepository.ExecuteTrade"/>.
    /// </summary>
    public partial class TakeOrderModalBase : ModalBase
    {
        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly MarketOrder _order;
        private readonly bool _buying;
        private readonly ThemedTextBox _quantity;
        private readonly TextBlock _subtotal;
        private readonly TextBlock _fee;
        private readonly TextBlock _total;
        private readonly TextBlock _receive;
        private readonly TextBlock _balance;
        private readonly FlatButton _confirm;
        private decimal _feePct = 0.5m;
        private decimal _available;

        /// <summary>Designer-only constructor.</summary>
        public TakeOrderModalBase()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
        }

        protected TakeOrderModalBase(MarketOrder order, MarketOrderRepository.AdvertiserStats maker, bool buying)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            _order = order;
            _buying = buying;
            Width = Theme.S(520);
            Color accent = buying ? Theme.Buy : Theme.Sell;
            SetTitle((buying ? "Buy " : "Sell ") + order.BaseCurrency + (buying ? " from " : " to ") + (maker == null ? order.CreatorUsername : maker.FullName),
                buying ? Theme.Glyph.Deposit : Theme.Glyph.Withdraw, accent);

            // Ad summary
            RoundedPanel adCard = new RoundedPanel();
            adCard.AutoHeight = true;
            adCard.FillColor = Theme.Blend(Theme.Input, Theme.Panel, 0.35);
            adCard.BorderColor = Theme.BorderSoft;
            adCard.Radius = 12;
            adCard.Padding = Theme.S(14, 12, 14, 12);
            StackPanel adStack = new StackPanel();
            adStack.Gap = Theme.S(10);

            RowPanel who = new RowPanel();
            who.CenterVertically = true;
            who.Gap = Theme.S(12);
            AvatarBox avatar = new AvatarBox(maker == null ? order.CreatorUsername : maker.FullName);
            avatar.Size = new Size(Theme.S(40), Theme.S(40));
            who.AddFixed(avatar);
            StackPanel names = new StackPanel();
            names.Gap = Theme.S(2);
            names.AddRange(
                new TextBlock(maker == null ? order.CreatorUsername : maker.FullName, Theme.UiSemibold(10f), Theme.Text),
                new TextBlock(maker == null ? "@" + order.CreatorUsername
                    : "@" + maker.Username + " · " + maker.TradeCount + " trades · " + maker.CompletionPct.ToString("0.#") + "% completion",
                    Theme.Ui(8.5f), Theme.Muted));
            who.Add(names, 1f);
            BadgeLabel side = new BadgeLabel(buying ? "SELLER AD" : "BUYER AD", accent);
            who.AddFixed(side);

            StackPanel facts;
            RoundedPanel factsBox = Ui.SummaryBox(out facts);
            factsBox.FillColor = Theme.Blend(Theme.Input, Theme.Panel, 0.2);
            TextBlock price;
            TextBlock available;
            TextBlock limits;
            TextBlock vsApi;
            facts.AddRange(
                Ui.SummaryRow("Price", out price, accent, true),
                Ui.SummaryRow("Available", out available, Theme.Text, false),
                Ui.SummaryRow("Limits per trade", out limits, Theme.Text, false),
                Ui.SummaryRow("vs. live API", out vsApi, Theme.Muted, false));
            price.Text = Ui.Rate(order.OfferedRate) + " " + order.QuoteCurrency;
            available.Text = Ui.Money(order.RemainingQuantity, order.BaseCurrency);
            limits.Text = Ui.Amount(order.EffectiveMinFill) + " – " + Ui.Amount(order.EffectiveMaxFill) + " " + order.BaseCurrency;
            decimal bench = LiveRateStore.GetCrossRate(order.BaseCurrency, order.QuoteCurrency);
            vsApi.Text = bench > 0m ? Ui.Pct(CurrencyConverter.DeviationPercent(order.OfferedRate, bench)) : "—";

            adStack.AddRange(who, factsBox);
            adCard.Controls.Add(adStack);

            _balance = new TextBlock(string.Empty, Theme.Mono(8.5f), Theme.Muted);
            _balance.SingleLine = true;
            _balance.TextAlign = ContentAlignment.MiddleRight;
            _balance.Width = Theme.S(260);

            _quantity = new ThemedTextBox();
            _quantity.Mono = true;
            _quantity.SuffixText = "Max";
            _quantity.Placeholder = Ui.Amount(order.EffectiveMinFill) + " – " + Ui.Amount(order.EffectiveMaxFill);
            _quantity.SuffixClick += delegate { FillMax(); };
            _quantity.TextChanged += delegate { Recalculate(); };

            StackPanel calc;
            RoundedPanel calcBox = Ui.SummaryBox(out calc);
            calc.AddRange(
                Ui.SummaryRow(buying ? "Subtotal" : "Gross value", out _subtotal, Theme.Text, false),
                Ui.SummaryRow("Fee (seller pays)", out _fee, Theme.Gold, false),
                Ui.Divider(),
                Ui.SummaryRow(buying ? "Total you pay" : "Net you receive", out _total, buying ? Theme.Sell : Theme.Buy, true),
                Ui.SummaryRow(buying ? "You receive" : "You deliver", out _receive, buying ? Theme.Buy : Theme.Sell, true));

            TextBlock holdText;
            RoundedPanel holdNote = Ui.Callout(buying
                    ? "Your payment is held by EdgeTrade, not sent yet. " + (maker == null ? "The seller" : maker.FullName)
                      + " confirms the money has arrived, then an admin approves and the " + order.BaseCurrency + " is released to you."
                    : "Your " + order.BaseCurrency + " is held by EdgeTrade, not sent yet. Confirm in My orders › Trades once the buyer's "
                      + order.QuoteCurrency + " has arrived; an admin then approves and the payment is released to you.",
                Theme.Gold, out holdText);

            Body.AddRange(adCard,
                Ui.Field("Quantity (" + order.BaseCurrency + ")", _quantity, _balance),
                calcBox, holdNote, ErrorBox);

            _confirm = AddFooterButton(buying ? "Confirm purchase" : "Confirm sale", buying ? ButtonVariant.Buy : ButtonVariant.Sell,
                Confirm_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, Cancel_Click);
            AcceptButton = _confirm;
        }

        /// <summary>TradeId of the executed trade (when DialogResult is OK).</summary>
        public int TradeId { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            if (_order != null)
            {
                try
                {
                    DataRow settings = new AdminRepository().GetPlatformSettings();
                    if (settings != null)
                    {
                        _feePct = DbHelper.GetDecimal(settings, "PlatformFeePct");
                    }
                    string payCurrency = _buying ? _order.QuoteCurrency : _order.BaseCurrency;
                    CurrencyWallet wallet = new WalletRepository().GetWallet(Session.RequireUser().UserId, payCurrency);
                    _available = wallet == null ? 0m : wallet.AvailableBalance;
                    _balance.Text = "Balance " + Ui.Money(_available, payCurrency);
                }
                catch (Exception)
                {
                    _available = 0m;
                }
                Recalculate();
            }
            base.OnLoad(e);
        }

        private decimal MaxFillable
        {
            get
            {
                decimal byBalance = _buying
                    ? (_order.OfferedRate > 0m ? Math.Floor(_available / _order.OfferedRate * 100m) / 100m : 0m)
                    : _available;
                return Math.Max(0m, Math.Min(_order.EffectiveMaxFill, byBalance));
            }
        }

        private void FillMax()
        {
            _quantity.SetDecimal(MaxFillable, 4);
        }

        private void Recalculate()
        {
            decimal qty;
            if (!_quantity.TryGetDecimal(out qty))
            {
                _subtotal.Text = _fee.Text = _total.Text = _receive.Text = "—";
                _quantity.Invalid = false;
                return;
            }
            decimal gross = _order.CalculateQuoteTotal(qty);
            decimal fee = Math.Round(gross * _feePct / 100m, 4, MidpointRounding.AwayFromZero);
            _subtotal.Text = Ui.Money(gross, _order.QuoteCurrency);
            _fee.Text = Ui.Money(fee, _order.QuoteCurrency) + " (" + _feePct.ToString("0.0#") + "%)";
            _total.Text = Ui.Money(_buying ? gross : gross - fee, _order.QuoteCurrency);
            _receive.Text = Ui.Money(qty, _order.BaseCurrency);
            bool outOfLimits = qty < _order.EffectiveMinFill || qty > _order.EffectiveMaxFill;
            bool overBalance = (_buying ? gross : qty) > _available;
            _quantity.Invalid = outOfLimits || overBalance;
        }

        private async void Execute()
        {
            ClearError();
            decimal qty;
            if (!_quantity.TryGetDecimal(out qty))
            {
                ShowError("Enter a quantity between " + Ui.Amount(_order.EffectiveMinFill) + " and " + Ui.Amount(_order.EffectiveMaxFill) + " " + _order.BaseCurrency + ".");
                _quantity.Focus();
                return;
            }

            int takerId = Session.RequireUser().UserId;
            int orderId = _order.OrderId;
            _confirm.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                await LiveRateStore.RefreshIfStaleAsync(TimeSpan.FromSeconds(30));
                TradeId = await Task.Run(() => _orders.ExecuteTrade(orderId, takerId, qty));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SelfTradeException ex) { ShowError(ex.Message); }
            catch (InsufficientAvailableFundsException ex) { ShowError(ex.Message + " Deposit funds from the Wallets page first."); }
            catch (PriceBandViolationException ex) { ShowError("This ad is no longer within the live price band. " + ex.Message); }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (UnauthorizedAccessException ex) { ShowError(ex.Message); }
            catch (SqlException ex) { ShowError("Database error: " + ex.Message); }
            finally
            {
                if (!IsDisposed)
                {
                    _confirm.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        /// <summary>Executes the trade (Confirm purchase / Confirm sale).</summary>
        protected void ConfirmTrade()
        {
            Execute();
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            ConfirmTrade();
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
