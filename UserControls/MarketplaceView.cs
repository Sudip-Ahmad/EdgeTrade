using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>
    /// Binance-style P2P marketplace: a Buy | Sell switch, currency tabs (popular chips plus a
    /// searchable picker for all 60 currencies), an amount filter and one order book priced in the
    /// user's BaseCurrency — sellers' ads on the Buy tab, buyers' ads on the Sell tab.
    /// </summary>
    public partial class MarketplaceView : ViewBase
    {
        private const int TabBuy = 0;
        private const int TabSell = 1;

        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly SegmentedSwitch _side;
        private readonly ChipStrip _chips;
        private readonly ThemedDropDown _more;
        private readonly ThemedTextBox _amountFilter;
        private readonly TextBlock _benchmark;
        private readonly BadgeLabel _bandBadge;
        private readonly BadgeLabel _countBadge;
        private readonly ThemedGrid _grid;
        private readonly TextBlock _gridTitle;
        private Dictionary<int, MarketOrderRepository.AdvertiserStats> _stats = new Dictionary<int, MarketOrderRepository.AdvertiserStats>();
        private List<MarketOrder> _book = new List<MarketOrder>();
        private string _currency = "USD";
        private decimal _bandPct = 5m;
        private decimal _feePct = 0.5m;

        public MarketplaceView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "P2P Marketplace";

            _bandBadge = new BadgeLabel("±5.0% API band · 0.50% fee", Theme.Gold);
            RoundedPanel header = Ui.HeaderCard("P2P Marketplace",
                "Trade directly with other traders. Every ad is escrow-backed and priced within the live interbank band.",
                _bandBadge,
                Ui.Button("My ads", ButtonVariant.Secondary, Theme.Glyph.Orders, btnMyAds_Click),
                Ui.Button("Post ad", ButtonVariant.Primary, Theme.Glyph.Add, btnPostAd_Click));

            // Filter card
            _side = new SegmentedSwitch();
            _side.SetItems(new[] { "Buy", "Sell" }, new[] { Theme.Buy, Theme.Sell });
            _side.Width = Theme.S(210);
            _side.SelectedIndexChanged += delegate { RenderBook(); ReloadBook(); };

            _chips = new ChipStrip();
            _chips.SelectedChanged += delegate { SelectCurrency(_chips.Selected); };

            _more = new ThemedDropDown();
            _more.Width = Theme.S(230);
            _more.ShowSubText = true;
            _more.Placeholder = "All currencies";
            _more.SelectionChanged += delegate { SelectCurrency(_more.SelectedValue as string); };

            RowPanel row1 = new RowPanel();
            row1.CenterVertically = true;
            row1.Gap = Theme.S(16);
            row1.AddFixed(_side);
            row1.Add(_chips, 1f);
            row1.AddFixed(_more);
            row1.RowHeight = Theme.S(42);

            _amountFilter = new ThemedTextBox();
            _amountFilter.Glyph = Theme.Glyph.Search;
            _amountFilter.Mono = true;
            _amountFilter.Placeholder = "Filter by amount";
            _amountFilter.Width = Theme.S(250);
            _amountFilter.TextChanged += delegate { RenderBook(); };

            _benchmark = new TextBlock(string.Empty, Theme.Ui(9.25f), Theme.Lavender);
            _benchmark.SingleLine = true;
            FlatButton refresh = Ui.Button("Refresh", ButtonVariant.Secondary, Theme.Glyph.Refresh, btnRefresh_Click);

            RowPanel row2 = new RowPanel();
            row2.CenterVertically = true;
            row2.Gap = Theme.S(16);
            row2.AddFixed(_amountFilter);
            row2.Add(_benchmark, 1f);
            row2.AddFixed(refresh);
            row2.RowHeight = Theme.S(40);

            RoundedPanel filters = Ui.Card(row1, Ui.Divider(), row2);
            Ui.CardStack(filters).Gap = Theme.S(14);

            // Order book
            _grid = new ThemedGrid();
            _grid.RowTemplate.Height = Theme.S(60);
            _grid.MaxVisibleRows = 9;
            _grid.MinVisibleRows = 4;
            _grid.AddColumn("advertiser", "Advertiser", 28, CellKind.Person, false);
            _grid.AddColumn("price", "Price", 16, CellKind.MonoBold, false);
            _grid.AddColumn("spread", "vs. API", 11, CellKind.Badge, false);
            _grid.AddColumn("available", "Available / limits", 24, CellKind.TwoLine, false);
            _grid.AddColumn("action", "Trade", 15, CellKind.Button, true);
            _grid.ButtonClick += Grid_ButtonClick;

            _countBadge = new BadgeLabel("0 ads", Theme.Violet);
            RoundedPanel bookCard = Ui.GridCard("Order book", _countBadge, _grid);
            _gridTitle = (TextBlock)((RowPanel)((StackPanel)bookCard.Controls[0]).Controls[0]).Controls[0];

            Page.AddRange(header, filters, bookCard);
        }

        private bool BuyTab
        {
            get { return _side.SelectedIndex == TabBuy; }
        }

        private string Pricing
        {
            get { return CurrentUser.BaseCurrency; }
        }

        protected override void LoadData()
        {
            System.Data.DataRow settings = new AdminRepository().GetPlatformSettings();
            if (settings != null)
            {
                _bandPct = DbHelper.GetDecimal(settings, "MaxPriceBandPct");
                _feePct = DbHelper.GetDecimal(settings, "PlatformFeePct");
            }
            _bandBadge.Text = "±" + _bandPct.ToString("0.0#", CultureInfo.InvariantCulture) + "% API band · "
                              + _feePct.ToString("0.00", CultureInfo.InvariantCulture) + "% fee";

            string pricing = Pricing;
            List<string> codes = CurrencyCatalog.ActiveCodes;
            codes.Remove(pricing);
            if (!codes.Contains(_currency))
            {
                _currency = codes.Count > 0 ? codes[0] : null;
            }
            _more.SetItems(Ui.CurrencyItems(codes, CurrencyCatalog.Names, null), _currency);
            RenderChips();
            ReloadBook();
        }

        private void RenderChips()
        {
            string pricing = Pricing;
            List<KeyValuePair<string, string>> chips = new List<KeyValuePair<string, string>>();
            List<string> shown = new List<string>();
            foreach (string code in CurrencyCatalog.Popular)
            {
                if (code != pricing && CurrencyCatalog.IsKnown(code))
                {
                    shown.Add(code);
                }
            }
            if (_currency != null && !shown.Contains(_currency))
            {
                shown.Insert(0, _currency);
            }
            foreach (string code in shown)
            {
                chips.Add(new KeyValuePair<string, string>(code, code));
            }
            _chips.SetChips(chips);
            _chips.Selected = _currency;
        }

        private void SelectCurrency(string code)
        {
            if (string.IsNullOrEmpty(code) || code == _currency)
            {
                return;
            }
            _currency = code;
            _more.SelectedValue = code;
            RenderChips();
            ReloadBook();
        }

        private void ReloadBook()
        {
            if (_currency == null)
            {
                return;
            }
            try
            {
                _stats = _orders.GetAdvertiserStats();
                _book = BuyTab ? _orders.GetSellOffers(CurrentUser, _currency) : _orders.GetBuyBids(CurrentUser, _currency);
            }
            catch (Exception ex)
            {
                _book = new List<MarketOrder>();
                Toast("Could not load the order book: " + ex.Message, ToastKind.Error);
            }
            RenderBook();
        }

        private void RenderBook()
        {
            string pricing = Pricing;
            decimal bench = _currency == null ? 0m : LiveRateStore.GetCrossRate(_currency, pricing);
            _benchmark.Text = bench > 0m
                ? "API benchmark  1 " + _currency + " = " + Ui.Rate(bench) + " " + pricing + "   ·   band "
                  + Ui.Rate(PriceBandViolationException.CalculateLowerBound(bench, _bandPct)) + " – "
                  + Ui.Rate(PriceBandViolationException.CalculateUpperBound(bench, _bandPct))
                : "No live rate for " + _currency;

            _gridTitle.Text = BuyTab
                ? "Sellers offering " + _currency + "  ·  priced in " + pricing + ", cheapest first"
                : "Buyers wanting " + _currency + "  ·  priced in " + pricing + ", best price first";
            _grid.EmptyText = BuyTab
                ? "No one is selling " + _currency + " for " + pricing + " right now. Post a sell ad to make the market."
                : "No one is buying " + _currency + " with " + pricing + " right now. Post a buy ad to make the market.";

            decimal filter;
            bool hasFilter = _amountFilter.TryGetDecimal(out filter);
            int viewer = CurrentUser.UserId;

            _grid.SuspendLayout();
            _grid.Rows.Clear();
            int count = 0;
            foreach (MarketOrder order in _book)
            {
                if (hasFilter && (filter < order.EffectiveMinFill || filter > order.EffectiveMaxFill))
                {
                    continue;
                }
                MarketOrderRepository.AdvertiserStats stats;
                _stats.TryGetValue(order.CreatorUserId, out stats);
                bool mine = order.CreatorUserId == viewer;
                string name = stats == null ? order.CreatorUsername : stats.FullName;
                string detail = stats == null ? "@" + order.CreatorUsername
                    : stats.TradeCount + " trades · " + stats.CompletionPct.ToString("0.#", CultureInfo.InvariantCulture) + "% completion";

                decimal spread = bench > 0m ? CurrencyConverter.DeviationPercent(order.OfferedRate, bench) : 0m;
                Color spreadColor = SpreadColor(spread);

                GridButton action = mine
                    ? new GridButton("Cancel", ButtonVariant.Danger, "cancel")
                    : new GridButton((BuyTab ? "Buy " : "Sell ") + _currency, BuyTab ? ButtonVariant.Buy : ButtonVariant.Sell, "trade");

                int index = _grid.AddRow(order,
                    new GridPerson(name, detail, mine ? "YOU" : null),
                    Ui.Rate(order.OfferedRate) + " " + order.QuoteCurrency,
                    new GridBadge(Ui.Pct(spread), spreadColor),
                    new GridTwoLine(Ui.Money(order.RemainingQuantity, order.BaseCurrency),
                        "Limit " + Ui.Amount(order.EffectiveMinFill) + " – " + Ui.Amount(order.EffectiveMaxFill) + " " + order.BaseCurrency, Color.Empty),
                    action);
                _grid.Rows[index].Cells["price"].Style.ForeColor = BuyTab ? Theme.Buy : Theme.Sell;
                count++;
            }
            _grid.ResumeLayout();
            _countBadge.Text = count + (count == 1 ? " ad" : " ads");
            _countBadge.BadgeColor = BuyTab ? Theme.Buy : Theme.Sell;
            Page.PerformLayout();
            ScrollHost.LayoutContent();
        }

        private Color SpreadColor(decimal spread)
        {
            // For buyers a low ask is good; for sellers a high bid is good.
            decimal adverse = BuyTab ? spread : -spread;
            if (adverse <= 0.5m)
            {
                return Theme.Buy;
            }
            return adverse <= _bandPct / 2m ? Theme.Gold : Theme.Sell;
        }

        public override void OnRatesUpdated()
        {
            if (Visible)
            {
                RenderBook();
            }
        }

        private void Grid_ButtonClick(object sender, GridButtonEventArgs e)
        {
            MarketOrder order = e.RowTag as MarketOrder;
            if (order == null)
            {
                return;
            }
            if (e.Command == "cancel")
            {
                CancelOwn(order);
                return;
            }

            MarketOrderRepository.AdvertiserStats stats;
            _stats.TryGetValue(order.CreatorUserId, out stats);
            using (TakeOrderModalBase modal = BuyTab ? (TakeOrderModalBase)new BuyFromSellerModal(order, stats) : new SellToBuyerModal(order, stats))
            {
                if (modal.ShowModal(FindForm()) != DialogResult.OK)
                {
                    return;
                }
                Toast("Trade T-" + modal.TradeId.ToString("00000") + " opened — funds are held by EdgeTrade until the seller confirms the payment "
                      + "and an admin approves. Track it in My orders › Trades.", ToastKind.Success);
                using (ReceiptModal receipt = ReceiptModal.ForTrade(modal.TradeId, CurrentUser.UserId))
                {
                    if (receipt != null)
                    {
                        receipt.ShowModal(FindForm());
                    }
                }
            }
            NotifyDataChanged();
        }

        private void CancelOwn(MarketOrder order)
        {
            string escrow = order.OrderSide == MarketOrder.SideSellOffer
                ? Ui.Money(order.EscrowLockedAmount, order.BaseCurrency)
                : Ui.Money(order.EscrowLockedAmount, order.QuoteCurrency);
            if (!ConfirmModal.Ask(FindForm(), "Cancel ad #" + order.OrderId,
                    "Cancel your " + order.PairSymbol + " ad? " + escrow + " will be released from escrow back to your Available balance.",
                    "Cancel ad", ButtonVariant.Danger))
            {
                return;
            }
            try
            {
                _orders.CancelOrder(order.OrderId, CurrentUser.UserId);
                Toast("Ad #" + order.OrderId + " cancelled — " + escrow + " released.", ToastKind.Success);
                NotifyDataChanged();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }

        private void PostAd()
        {
            using (PostAdModal modal = new PostAdModal(!BuyTab, _currency))
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast("Ad #" + modal.PostedOrderId + " is live and its funds are locked in escrow.", ToastKind.Success);
                    NotifyDataChanged();
                }
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnMyAds_Click(object sender, EventArgs e)
        {
            if (Shell != null)
            {
                Shell.Navigate("orders");
            }
        }

        private void btnPostAd_Click(object sender, EventArgs e)
        {
            PostAd();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Reload();
        }
    }
}
