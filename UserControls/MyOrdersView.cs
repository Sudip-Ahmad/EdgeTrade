using System;
using System.Collections.Generic;
using System.Data;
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
    /// The trader's own ads (sell / buy) with fill progress and escrow, target-rate watchers,
    /// and a history of filled or cancelled ads.
    /// </summary>
    public partial class MyOrdersView : ViewBase
    {
        private const int TabSell = 0;
        private const int TabBuy = 1;
        private const int TabWatchers = 2;
        private const int TabHistory = 3;

        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly SegmentedSwitch _tabs;
        private readonly WrapGrid _cards;
        private readonly TextBlock _empty;
        private readonly ThemedGrid _history;
        private readonly RoundedPanel _historyCard;
        private List<MarketOrder> _all = new List<MarketOrder>();
        private DataTable _watchers = new DataTable();

        public MyOrdersView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "My orders & watchers";

            RoundedPanel header = Ui.HeaderCard("My orders & watchers",
                "Cancelling an ad immediately releases its escrow back to your Available balance.",
                null,
                Ui.Button("Target watcher", ButtonVariant.Gold, Theme.Glyph.Target, btnTargetWatcher_Click),
                Ui.Button("Post ad", ButtonVariant.Primary, Theme.Glyph.Add, btnPostAd_Click));

            _tabs = new SegmentedSwitch();
            _tabs.SetItems(new[] { "Sell ads", "Buy ads", "Watchers", "History" },
                new[] { Theme.Sell, Theme.Buy, Theme.Gold, Theme.Violet });
            _tabs.Height = Theme.S(42);
            _tabs.SelectedIndexChanged += delegate { Render(); };
            RowPanel tabsRow = new RowPanel();
            tabsRow.Add(_tabs, 0f);
            _tabs.Width = Theme.S(620);
            tabsRow.Add(Ui.Flex(), 1f);
            tabsRow.RowHeight = Theme.S(42);

            _cards = new WrapGrid();
            _cards.MinTileWidth = Theme.S(420);
            _cards.MaxColumns = 3;
            _cards.TileHeight = Theme.S(178);

            _empty = new TextBlock(string.Empty, Theme.Ui(10f), Theme.Muted);
            _empty.TextAlign = ContentAlignment.MiddleCenter;

            _history = new ThemedGrid();
            _history.MaxVisibleRows = 12;
            _history.EmptyText = "No filled or cancelled ads yet.";
            _history.AddColumn("id", "Ad", 8, CellKind.Mono, false);
            _history.AddColumn("side", "Side", 10, CellKind.Badge, false);
            _history.AddColumn("pair", "Pair", 10, CellKind.Text, false);
            _history.AddColumn("price", "Price", 14, CellKind.Mono, false);
            _history.AddColumn("filled", "Filled", 20, CellKind.Mono, false);
            _history.AddColumn("status", "Status", 12, CellKind.Badge, false);
            _history.AddColumn("created", "Posted", 14, CellKind.Muted, true);
            _historyCard = Ui.GridCard("Closed ads", null, _history);

            Page.AddRange(header, tabsRow, _cards, _empty, _historyCard);
        }

        protected override void LoadData()
        {
            _all = _orders.GetOrdersByUser(CurrentUser.UserId, true);
            _watchers = _orders.GetTargetWatchers(CurrentUser.UserId);
            Render();
        }

        public override void OnRatesUpdated()
        {
            if (Visible && _tabs.SelectedIndex == TabWatchers)
            {
                Render();
            }
        }

        private void Render()
        {
            int sells = 0;
            int buys = 0;
            int closed = 0;
            foreach (MarketOrder o in _all)
            {
                if (!o.IsActive) { closed++; }
                else if (o.OrderSide == MarketOrder.SideSellOffer) { sells++; }
                else { buys++; }
            }
            int watching = 0;
            foreach (DataRow row in _watchers.Rows)
            {
                if (DbHelper.GetString(row, "Status") == MarketOrderRepository.WatcherWatching)
                {
                    watching++;
                }
            }
            _tabs.SetItemText(TabSell, "Sell ads (" + sells + ")");
            _tabs.SetItemText(TabBuy, "Buy ads (" + buys + ")");
            _tabs.SetItemText(TabWatchers, "Watchers (" + watching + ")");
            _tabs.SetItemText(TabHistory, "History (" + closed + ")");

            int tab = _tabs.SelectedIndex;
            _cards.SuspendLayout();
            foreach (Control c in _cards.Controls)
            {
                c.Dispose();
            }
            _cards.Controls.Clear();

            int shown = 0;
            if (tab == TabSell || tab == TabBuy)
            {
                string side = tab == TabSell ? MarketOrder.SideSellOffer : MarketOrder.SideBuyBid;
                foreach (MarketOrder order in _all)
                {
                    if (order.IsActive && order.OrderSide == side)
                    {
                        OrderCard card = new OrderCard(order);
                        MarketOrder captured = order;
                        card.ActionClicked += delegate { CancelOrder(captured); };
                        _cards.Controls.Add(card);
                        shown++;
                    }
                }
                _empty.Text = tab == TabSell
                    ? "You have no active sell ads. Post one to sell a currency at your own price."
                    : "You have no active buy ads. Post one to buy a currency at your own price.";
            }
            else if (tab == TabWatchers)
            {
                foreach (DataRow row in _watchers.Rows)
                {
                    if (DbHelper.GetString(row, "Status") == MarketOrderRepository.WatcherCancelled)
                    {
                        continue;
                    }
                    WatcherCard card = new WatcherCard(row);
                    int id = DbHelper.GetInt(row, "WatcherId");
                    card.ActionClicked += delegate { RemoveWatcher(id); };
                    _cards.Controls.Add(card);
                    shown++;
                }
                _empty.Text = "No target-rate watchers. Create one to get an alert when a currency hits your price.";
            }
            _cards.ResumeLayout(true);

            _history.Rows.Clear();
            if (tab == TabHistory)
            {
                foreach (MarketOrder order in _all)
                {
                    if (order.IsActive)
                    {
                        continue;
                    }
                    bool sell = order.OrderSide == MarketOrder.SideSellOffer;
                    _history.AddRow(order,
                        "#" + order.OrderId,
                        new GridBadge(sell ? "SELL" : "BUY", sell ? Theme.Sell : Theme.Buy),
                        order.PairSymbol,
                        Ui.Rate(order.OfferedRate) + " " + order.QuoteCurrency,
                        Ui.Amount(order.FilledQuantity) + " / " + Ui.Amount(order.TotalQuantity) + " " + order.BaseCurrency,
                        new GridBadge(order.Status, Ui.StatusColor(order.Status)),
                        order.CreatedAt.ToString("dd MMM yyyy", CultureInfo.InvariantCulture));
                }
            }

            _cards.Visible = tab != TabHistory && shown > 0;
            _empty.Visible = tab != TabHistory && shown == 0;
            _empty.Height = Theme.S(80);
            _historyCard.Visible = tab == TabHistory;
            Page.PerformLayout();
            ScrollHost.LayoutContent();
        }

        private void CancelOrder(MarketOrder order)
        {
            string escrow = Ui.Money(order.EscrowLockedAmount, order.EscrowCurrency);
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

        private void RemoveWatcher(int watcherId)
        {
            try
            {
                _orders.CancelTargetWatcher(watcherId, CurrentUser.UserId);
                Toast("Watcher removed.", ToastKind.Info);
                Reload();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }

        private void PostAd()
        {
            using (PostAdModal modal = new PostAdModal(_tabs.SelectedIndex != TabBuy, null))
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast("Ad #" + modal.PostedOrderId + " is live and its funds are locked in escrow.", ToastKind.Success);
                    _tabs.SelectedIndex = modal.PostedSell ? TabSell : TabBuy;
                    NotifyDataChanged();
                }
            }
        }

        private void NewWatcher()
        {
            using (TargetOrderModal modal = new TargetOrderModal(null))
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast("Watcher active: " + modal.SubmittedSummary + ".", ToastKind.Success);
                    _tabs.SelectedIndex = TabWatchers;
                    Reload();
                }
            }
        }

        // -----------------------------------------------------------------

        /// <summary>Base for the painted cards: frame, title row and an action button.</summary>
        private abstract class CardBase : PaintedControl
        {
            private bool _hover;

            public event EventHandler ActionClicked;

            protected Rectangle ActionRect { get; set; }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                bool hover = ActionRect.Contains(e.Location);
                if (hover != _hover)
                {
                    _hover = hover;
                    Cursor = hover ? Cursors.Hand : Cursors.Default;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _hover = false;
                Invalidate();
            }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);
                EventHandler handler = ActionClicked;
                if (ActionRect.Contains(e.Location) && handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }

            protected void DrawFrame(Graphics g, Color accent)
            {
                RectangleF card = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                Theme.FillRounded(g, card, Theme.S(14f), Theme.Card);
                Theme.DrawRounded(g, card, Theme.S(14f), Theme.BorderSoft, 1f);
                using (System.Drawing.Drawing2D.GraphicsPath clip = Theme.RoundedRect(card, Theme.S(14f)))
                {
                    g.SetClip(clip);
                    using (SolidBrush bar = new SolidBrush(accent))
                    {
                        g.FillRectangle(bar, 0, 0, Theme.S(4), Height);
                    }
                    g.ResetClip();
                }
            }

            protected int DrawPill(Graphics g, int x, int y, string text, Color color)
            {
                Font font = Theme.UiSemibold(8f);
                int w = Theme.MeasureText(text, font).Width + Theme.S(16);
                Rectangle pill = new Rectangle(x, y, w, Theme.S(22));
                Theme.FillRounded(g, pill, pill.Height / 2f, Theme.Blend(Theme.Card, color, 0.18));
                Theme.DrawText(g, text, font, pill, color, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                return pill.Right;
            }

            protected void DrawAction(Graphics g, string text)
            {
                Font font = Theme.UiSemibold(8.75f);
                int w = Theme.MeasureText(text, font).Width + Theme.S(26);
                ActionRect = new Rectangle(Width - Theme.S(18) - w, Height - Theme.S(18) - Theme.S(32), w, Theme.S(32));
                Theme.FillRounded(g, ActionRect, Theme.S(9f), _hover ? Theme.Sell : Theme.Blend(Theme.Card, Theme.Sell, 0.16));
                if (!_hover)
                {
                    Theme.DrawRounded(g, new RectangleF(ActionRect.X + 0.5f, ActionRect.Y + 0.5f, ActionRect.Width - 1f, ActionRect.Height - 1f),
                        Theme.S(9f), Theme.Blend(Theme.Card, Theme.Sell, 0.45), 1f);
                }
                Theme.DrawText(g, text, font, ActionRect, _hover ? Theme.OnAccent : Theme.Sell, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        private sealed class OrderCard : CardBase
        {
            private readonly MarketOrder _order;

            public OrderCard(MarketOrder order)
            {
                _order = order;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                bool sell = _order.OrderSide == MarketOrder.SideSellOffer;
                Color accent = sell ? Theme.Sell : Theme.Buy;
                DrawFrame(g, accent);

                int pad = Theme.S(20);
                int x = DrawPill(g, pad, pad, sell ? "SELL AD" : "BUY AD", accent);
                Theme.DrawText(g, _order.PairSymbol, Theme.UiSemibold(11f), new Rectangle(x + Theme.S(10), pad, Theme.S(120), Theme.S(22)),
                    Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                Theme.DrawText(g, "#" + _order.OrderId + " · " + Ui.TimeAgo(_order.CreatedAt), Theme.Ui(8.25f),
                    new Rectangle(x + Theme.S(96), pad, Theme.S(140), Theme.S(22)), Theme.Faint, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                Theme.DrawText(g, Ui.Rate(_order.OfferedRate) + " " + _order.QuoteCurrency, Theme.MonoSemibold(11.5f),
                    new Rectangle(Width / 2, pad, Width / 2 - pad, Theme.S(22)), Theme.Gold, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);

                decimal pct = _order.TotalQuantity > 0m ? _order.FilledQuantity / _order.TotalQuantity * 100m : 0m;
                int y = pad + Theme.S(38);
                Theme.DrawText(g, "Filled " + Ui.Amount(_order.FilledQuantity) + " of " + Ui.Amount(_order.TotalQuantity) + " " + _order.BaseCurrency,
                    Theme.Ui(8.75f), new Rectangle(pad, y, Width - pad * 2 - Theme.S(60), Theme.S(18)), Theme.Muted, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                Theme.DrawText(g, pct.ToString("0", CultureInfo.InvariantCulture) + "%", Theme.MonoSemibold(8.75f),
                    new Rectangle(pad, y, Width - pad * 2, Theme.S(18)), pct > 0m ? Theme.Buy : Theme.Muted, TextFormatFlags.Right);

                RectangleF bar = new RectangleF(pad, y + Theme.S(24), Width - pad * 2, Theme.S(8));
                Theme.FillRounded(g, bar, bar.Height / 2f, Theme.Input);
                if (pct > 0m)
                {
                    Theme.FillRounded(g, new RectangleF(bar.X, bar.Y, Math.Max(bar.Height, bar.Width * (float)(pct / 100m)), bar.Height), bar.Height / 2f, Theme.Buy);
                }

                Theme.DrawText(g, "Escrow locked", Theme.Ui(8.5f), new Rectangle(pad, Height - Theme.S(18) - Theme.S(34), Theme.S(200), Theme.S(16)),
                    Theme.Muted, TextFormatFlags.Left);
                Theme.DrawText(g, Ui.Money(_order.EscrowLockedAmount, _order.EscrowCurrency), Theme.MonoSemibold(10f),
                    new Rectangle(pad, Height - Theme.S(18) - Theme.S(18), Theme.S(260), Theme.S(20)), Theme.Gold, TextFormatFlags.Left);
                DrawAction(g, "Cancel ad & release escrow");
            }
        }

        private sealed class WatcherCard : CardBase
        {
            private readonly DataRow _row;

            public WatcherCard(DataRow row)
            {
                _row = row;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                bool buy = DbHelper.GetString(_row, "Direction") == MarketOrderRepository.DirectionBuyBelow;
                string status = DbHelper.GetString(_row, "Status");
                bool watching = status == MarketOrderRepository.WatcherWatching;
                Color accent = buy ? Theme.Buy : Theme.Sell;
                DrawFrame(g, watching ? accent : Theme.Gold);

                string baseCcy = DbHelper.GetString(_row, "BaseCurrency");
                string quoteCcy = DbHelper.GetString(_row, "QuoteCurrency");
                decimal target = DbHelper.GetDecimal(_row, "TargetRate");
                decimal amount = DbHelper.GetDecimal(_row, "Amount");
                decimal live = LiveRateStore.GetCrossRate(baseCcy, quoteCcy);

                int pad = Theme.S(20);
                int x = DrawPill(g, pad, pad, buy ? "BUY BELOW" : "SELL ABOVE", accent);
                Theme.DrawText(g, baseCcy + "/" + quoteCcy, Theme.UiSemibold(11f), new Rectangle(x + Theme.S(10), pad, Theme.S(120), Theme.S(22)),
                    Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                Color statusColor = watching ? Theme.Violet : Theme.Gold;
                Font sf = Theme.UiSemibold(8f);
                int sw = Theme.MeasureText(status, sf).Width + Theme.S(16);
                Rectangle statusPill = new Rectangle(Width - pad - sw, pad, sw, Theme.S(22));
                Theme.FillRounded(g, statusPill, statusPill.Height / 2f, Theme.Blend(Theme.Card, statusColor, 0.2));
                Theme.DrawText(g, status, sf, statusPill, statusColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

                int y = pad + Theme.S(40);
                Theme.DrawText(g, "Target", Theme.Ui(8.5f), new Rectangle(pad, y, Theme.S(150), Theme.S(16)), Theme.Muted, TextFormatFlags.Left);
                Theme.DrawText(g, Ui.Rate(target) + " " + quoteCcy, Theme.MonoSemibold(11f), new Rectangle(pad, y + Theme.S(18), Theme.S(220), Theme.S(22)),
                    Theme.Gold, TextFormatFlags.Left);
                Theme.DrawText(g, "Live now", Theme.Ui(8.5f), new Rectangle(Width / 2, y, Width / 2 - pad, Theme.S(16)), Theme.Muted, TextFormatFlags.Right);
                Theme.DrawText(g, live > 0m ? Ui.Rate(live) + " " + quoteCcy : "—", Theme.MonoSemibold(11f),
                    new Rectangle(Width / 2, y + Theme.S(18), Width / 2 - pad, Theme.S(22)), Theme.Lavender, TextFormatFlags.Right);

                string distance = live > 0m
                    ? Ui.Pct(CurrencyConverter.DeviationPercent(target, live)) + " from live · quantity " + Ui.Money(amount, baseCcy)
                    : "quantity " + Ui.Money(amount, baseCcy);
                Theme.DrawText(g, distance, Theme.Ui(8.5f), new Rectangle(pad, Height - Theme.S(18) - Theme.S(30), Width / 2, Theme.S(28)),
                    Theme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                if (watching)
                {
                    DrawAction(g, "Remove");
                }
                else
                {
                    ActionRect = Rectangle.Empty;
                }
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnTargetWatcher_Click(object sender, EventArgs e)
        {
            NewWatcher();
        }

        private void btnPostAd_Click(object sender, EventArgs e)
        {
            PostAd();
        }
    }
}
