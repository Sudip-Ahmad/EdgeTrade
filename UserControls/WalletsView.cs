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
    /// Multi-currency wallets: portfolio KPIs, a card per currency (available vs escrow-locked
    /// split bar, deposit/withdraw), search + hide-empty filter and the deposit/withdrawal history.
    /// </summary>
    public partial class WalletsView : ViewBase
    {
        private readonly WalletRepository _wallets = new WalletRepository();
        private readonly TextBlock _kpiTotal;
        private readonly TextBlock _kpiTotalSub;
        private readonly TextBlock _kpiAvailable;
        private readonly TextBlock _kpiAvailableSub;
        private readonly TextBlock _kpiEscrow;
        private readonly TextBlock _kpiEscrowSub;
        private readonly TextBlock _kpiHeld;
        private readonly TextBlock _kpiHeldSub;
        private readonly ThemedTextBox _search;
        private readonly ToggleSwitch _hideEmpty;
        private readonly WrapGrid _cards;
        private readonly TextBlock _emptyCards;
        private readonly ThemedGrid _requests;
        private List<CurrencyWallet> _data = new List<CurrencyWallet>();

        public WalletsView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Wallets";

            RoundedPanel header = Ui.HeaderCard("Wallets",
                "Funds in open ads are locked in escrow until the ad is filled or cancelled. Deposits are credited after admin review.",
                null,
                Ui.Button("Withdraw", ButtonVariant.Secondary, Theme.Glyph.Withdraw, btnWithdraw_Click),
                Ui.Button("Deposit", ButtonVariant.Gold, Theme.Glyph.Deposit, btnDeposit_Click));

            WrapGrid kpis = new WrapGrid();
            kpis.MinTileWidth = Theme.S(230);
            kpis.MaxColumns = 4;
            kpis.Controls.Add(Ui.Kpi("Total portfolio", Theme.Glyph.Wallet, Theme.Gold, out _kpiTotal, out _kpiTotalSub));
            kpis.Controls.Add(Ui.Kpi("Available to trade", Theme.Glyph.Check, Theme.Buy, out _kpiAvailable, out _kpiAvailableSub));
            kpis.Controls.Add(Ui.Kpi("Locked in escrow", Theme.Glyph.Lock, Theme.Lavender, out _kpiEscrow, out _kpiEscrowSub));
            kpis.Controls.Add(Ui.Kpi("Currencies held", Theme.Glyph.Coins, Theme.Sky, out _kpiHeld, out _kpiHeldSub));

            _search = new ThemedTextBox();
            _search.Glyph = Theme.Glyph.Search;
            _search.Placeholder = "Search currencies";
            _search.Width = Theme.S(300);
            _search.TextChanged += delegate { RenderCards(); };
            _hideEmpty = new ToggleSwitch();
            _hideEmpty.Text = "Hide zero balances";
            _hideEmpty.Checked = true;
            _hideEmpty.Width = _hideEmpty.GetPreferredSize(Size.Empty).Width;
            _hideEmpty.CheckedChanged += delegate { RenderCards(); };
            RowPanel filters = new RowPanel();
            filters.CenterVertically = true;
            filters.Gap = Theme.S(18);
            filters.AddFixed(_search);
            filters.AddFixed(_hideEmpty);
            filters.Add(Ui.Flex(), 1f);
            filters.RowHeight = Theme.S(40);

            _cards = new WrapGrid();
            _cards.MinTileWidth = Theme.S(300);
            _cards.MaxColumns = 4;
            _cards.TileHeight = Theme.S(200);
            _emptyCards = new TextBlock(string.Empty, Theme.Ui(9.5f), Theme.Muted);
            _emptyCards.TextAlign = ContentAlignment.MiddleCenter;
            _emptyCards.Visible = false;

            _requests = new ThemedGrid();
            _requests.MaxVisibleRows = 8;
            _requests.EmptyText = "No deposits or withdrawals yet.";
            _requests.AddColumn("ref", "Reference", 11, CellKind.Mono, false);
            _requests.AddColumn("type", "Type", 12, CellKind.Badge, false);
            _requests.AddColumn("amount", "Amount", 17, CellKind.MonoBold, false);
            _requests.AddColumn("method", "Channel / destination", 28, CellKind.Muted, false);
            _requests.AddColumn("status", "Status", 12, CellKind.Badge, false);
            _requests.AddColumn("date", "Date", 16, CellKind.Muted, true);

            Page.AddRange(header, kpis, filters, _cards, _emptyCards,
                Ui.GridCard("Deposit & withdrawal history", null, _requests));
        }

        protected override void LoadData()
        {
            _data = _wallets.GetWallets(CurrentUser.UserId);
            RenderKpis();
            RenderCards();

            _requests.Rows.Clear();
            foreach (DataRow row in _wallets.GetWalletRequests(CurrentUser.UserId).Rows)
            {
                bool deposit = DbHelper.GetString(row, "Type") == "Deposit";
                string status = DbHelper.GetString(row, "Status");
                int index = _requests.AddRow(row,
                    DbHelper.GetString(row, "Ref"),
                    new GridBadge(deposit ? "DEPOSIT" : "WITHDRAW", deposit ? Theme.Buy : Theme.Sell),
                    Ui.Money(DbHelper.GetDecimal(row, "Amount"), DbHelper.GetString(row, "CurrencyCode")),
                    DbHelper.GetString(row, "Method"),
                    new GridBadge(status, Ui.StatusColor(status)),
                    DbHelper.GetDateTime(row, "CreatedAt").ToString("dd MMM yyyy, HH:mm", CultureInfo.InvariantCulture));
                _requests.Rows[index].Cells["amount"].Style.ForeColor = deposit ? Theme.Buy : Theme.Text;
            }
        }

        public override void OnRatesUpdated()
        {
            if (Visible)
            {
                RenderKpis();
                foreach (Control c in _cards.Controls)
                {
                    c.Invalidate();
                }
            }
        }

        private void RenderKpis()
        {
            string pricing = CurrentUser.BaseCurrency;
            decimal pricingRate = LiveRateStore.GetRateToBdt(pricing);
            decimal available = 0m;
            decimal escrow = 0m;
            int held = 0;
            foreach (CurrencyWallet w in _data)
            {
                decimal rate = LiveRateStore.GetRateToBdt(w.CurrencyCode);
                available += w.AvailableBalance * rate;
                escrow += w.EscrowLockedBalance * rate;
                if (w.TotalBalance > 0m)
                {
                    held++;
                }
            }
            if (pricingRate <= 0m)
            {
                pricingRate = 1m;
            }
            string symbol = CurrencyCatalog.SymbolOf(pricing) + " ";
            _kpiTotal.Text = symbol + Ui.Amount((available + escrow) / pricingRate);
            _kpiTotalSub.Text = "Valued at live rates in " + pricing;
            _kpiAvailable.Text = symbol + Ui.Amount(available / pricingRate);
            _kpiAvailableSub.Text = "Spendable now";
            _kpiEscrow.Text = symbol + Ui.Amount(escrow / pricingRate);
            _kpiEscrowSub.Text = "Backing your open ads";
            _kpiHeld.Text = held + " of " + _data.Count;
            _kpiHeldSub.Text = "Wallets with a balance";
        }

        private void RenderCards()
        {
            string filter = _search.Text.Trim();
            _cards.SuspendLayout();
            foreach (Control c in _cards.Controls)
            {
                c.Dispose();
            }
            _cards.Controls.Clear();
            int shown = 0;
            foreach (CurrencyWallet wallet in _data)
            {
                string name = CurrencyCatalog.NameOf(wallet.CurrencyCode);
                bool matches = filter.Length == 0
                               || wallet.CurrencyCode.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0
                               || (name != null && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);
                bool empty = wallet.TotalBalance == 0m && wallet.CurrencyCode != CurrentUser.BaseCurrency;
                if (!matches || (_hideEmpty.Checked && empty && filter.Length == 0))
                {
                    continue;
                }
                WalletCard card = new WalletCard(wallet, name, CurrentUser.BaseCurrency);
                card.DepositClicked += delegate { Deposit(wallet.CurrencyCode); };
                card.WithdrawClicked += delegate { Withdraw(wallet.CurrencyCode); };
                _cards.Controls.Add(card);
                shown++;
            }
            _cards.ResumeLayout(true);
            _emptyCards.Text = filter.Length > 0 ? "No currency matches \"" + filter + "\"." : "No balances yet — make a deposit to get started.";
            _emptyCards.Visible = shown == 0;
            _emptyCards.Height = Theme.S(60);
            Page.PerformLayout();
            ScrollHost.LayoutContent();
        }

        private void Deposit(string code)
        {
            using (DepositRequestModal modal = new DepositRequestModal(code))
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast("Deposit request submitted: " + modal.SubmittedSummary + ". It will be credited after admin review.", ToastKind.Success);
                    NotifyDataChanged();
                }
            }
        }

        private void Withdraw(string code)
        {
            using (WithdrawModal modal = new WithdrawModal(code))
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast("Withdrawal sent: " + modal.SubmittedSummary + ".", ToastKind.Success);
                    NotifyDataChanged();
                }
            }
        }

        // -----------------------------------------------------------------

        /// <summary>Painted wallet card with two clickable buttons.</summary>
        private sealed class WalletCard : PaintedControl
        {
            private readonly CurrencyWallet _wallet;
            private readonly string _name;
            private readonly string _pricing;
            private Rectangle _depositRect;
            private Rectangle _withdrawRect;
            private int _hover;

            public event EventHandler DepositClicked;
            public event EventHandler WithdrawClicked;

            public WalletCard(CurrencyWallet wallet, string name, string pricing)
            {
                _wallet = wallet;
                _name = name;
                _pricing = pricing;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int hover = _depositRect.Contains(e.Location) ? 1 : _withdrawRect.Contains(e.Location) ? 2 : 0;
                if (hover != _hover)
                {
                    _hover = hover;
                    Cursor = hover == 0 ? Cursors.Default : Cursors.Hand;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _hover = 0;
                Invalidate();
            }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);
                EventHandler handler = _depositRect.Contains(e.Location) ? DepositClicked
                    : _withdrawRect.Contains(e.Location) ? WithdrawClicked : null;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                Color surface = Surface;
                RectangleF card = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                bool home = _wallet.CurrencyCode == _pricing;
                Theme.FillRounded(g, card, Theme.S(14f), Theme.Card);
                Theme.DrawRounded(g, card, Theme.S(14f), home ? Theme.Blend(Theme.Card, Theme.Violet, 0.5) : Theme.BorderSoft, 1f);

                int pad = Theme.S(18);
                // Symbol tile
                Rectangle tile = new Rectangle(pad, pad, Theme.S(42), Theme.S(42));
                Theme.FillRounded(g, tile, Theme.S(11f), Theme.Blend(Theme.Card, Theme.Violet, 0.14));
                string symbol = CurrencyCatalog.SymbolOf(_wallet.CurrencyCode);
                Theme.DrawText(g, symbol, symbol.Length > 2 ? Theme.UiSemibold(8.5f) : Theme.UiSemibold(13f), tile, Theme.Lavender,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

                int textX = tile.Right + Theme.S(12);
                Theme.DrawText(g, _wallet.CurrencyCode, Theme.UiSemibold(10.5f),
                    new Rectangle(textX, pad, Width / 2 - textX, Theme.S(22)), home ? Theme.Lavender : Theme.Text, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                Theme.DrawText(g, _name, Theme.Ui(8.5f), new Rectangle(textX, pad + Theme.S(22), Width / 2 - textX, Theme.S(18)),
                    Theme.Muted, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                decimal total = _wallet.TotalBalance;
                Theme.DrawText(g, Ui.Amount(total), Theme.MonoSemibold(11f), new Rectangle(Width / 2, pad, Width / 2 - pad, Theme.S(22)),
                    Theme.Text, TextFormatFlags.Right);
                decimal valueInPricing = 0m;
                decimal rate = LiveRateStore.GetCrossRate(_wallet.CurrencyCode, _pricing);
                if (rate > 0m)
                {
                    valueInPricing = total * rate;
                }
                Theme.DrawText(g, "≈ " + Ui.Money(valueInPricing, _pricing), Theme.Mono(8f),
                    new Rectangle(Width / 2 - Theme.S(20), pad + Theme.S(22), Width / 2 - pad + Theme.S(20), Theme.S(18)), Theme.Muted, TextFormatFlags.Right);

                // Split bar
                int barY = Theme.S(84);
                RectangleF bar = new RectangleF(pad, barY, Width - pad * 2, Theme.S(8));
                Theme.FillRounded(g, bar, bar.Height / 2f, Theme.Input);
                if (total > 0m)
                {
                    float availW = (float)(_wallet.AvailableBalance / total) * bar.Width;
                    using (System.Drawing.Drawing2D.GraphicsPath clip = Theme.RoundedRect(bar, bar.Height / 2f))
                    {
                        g.SetClip(clip);
                        using (SolidBrush a = new SolidBrush(Theme.Buy)) { g.FillRectangle(a, bar.X, bar.Y, availW, bar.Height); }
                        using (SolidBrush b = new SolidBrush(Theme.Gold)) { g.FillRectangle(b, bar.X + availW, bar.Y, bar.Width - availW, bar.Height); }
                        g.ResetClip();
                    }
                }

                // Legend
                int ly = barY + Theme.S(20);
                DrawLegend(g, pad, ly, "Available", Ui.Amount(_wallet.AvailableBalance), Theme.Buy);
                DrawLegend(g, pad, ly + Theme.S(22), "Escrow locked", Ui.Amount(_wallet.EscrowLockedBalance), Theme.Gold);

                // Buttons
                int by = Height - pad - Theme.S(32);
                int bw = (Width - pad * 2 - Theme.S(10)) / 2;
                _depositRect = new Rectangle(pad, by, bw, Theme.S(32));
                _withdrawRect = new Rectangle(pad + bw + Theme.S(10), by, bw, Theme.S(32));
                DrawButton(g, _depositRect, "+ Deposit", Theme.Gold, _hover == 1);
                DrawButton(g, _withdrawRect, "Withdraw", Theme.TextSoft, _hover == 2);
            }

            private void DrawLegend(Graphics g, int x, int y, string label, string value, Color color)
            {
                using (SolidBrush dot = new SolidBrush(color))
                {
                    g.FillEllipse(dot, x, y + Theme.S(5), Theme.S(8), Theme.S(8));
                }
                Theme.DrawText(g, label, Theme.Ui(8.75f), new Rectangle(x + Theme.S(14), y, Width / 2, Theme.S(18)), Theme.Muted, TextFormatFlags.Left);
                Theme.DrawText(g, value, Theme.MonoSemibold(9f), new Rectangle(Width / 2, y, Width / 2 - x, Theme.S(18)), color, TextFormatFlags.Right);
            }

            private static void DrawButton(Graphics g, Rectangle rect, string text, Color fore, bool hover)
            {
                Theme.FillRounded(g, rect, Theme.S(9f), hover ? Theme.Blend(Theme.Elevated, Theme.Violet, 0.18) : Theme.Elevated);
                Theme.DrawRounded(g, new RectangleF(rect.X + 0.5f, rect.Y + 0.5f, rect.Width - 1f, rect.Height - 1f), Theme.S(9f), Theme.Border, 1f);
                Theme.DrawText(g, text, Theme.UiSemibold(8.75f), rect, fore, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            Withdraw("BDT");
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            Deposit(CurrentUser.BaseCurrency);
        }
    }
}
