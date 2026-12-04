using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>
    /// Market analytics priced in the user's BaseCurrency: historical trend chart (7D/30D)
    /// with stats, currency converter, cross-rate matrix of major currencies and a searchable
    /// table of every currency (live rate, 7d/30d change, best P2P ask/bid).
    /// </summary>
    public partial class AnalyticsView : ViewBase
    {
        private static readonly string[] MatrixCodes = { "USD", "EUR", "GBP", "SAR", "AED", "INR" };

        private readonly RateHistoryRepository _history = new RateHistoryRepository();
        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly ThemedDropDown _pair;
        private readonly SegmentedSwitch _range;
        private readonly TextBlock _stats;
        private readonly LineChart _chart;
        private readonly ThemedTextBox _convAmount;
        private readonly ThemedDropDown _convFrom;
        private readonly ThemedDropDown _convTo;
        private readonly TextBlock _convResult;
        private readonly TextBlock _convRate;
        private readonly ThemedGrid _matrix;
        private readonly ThemedGrid _table;
        private readonly ThemedTextBox _tableSearch;
        private readonly TextBlock _chartTitle;
        private Dictionary<string, SortedDictionary<DateTime, decimal>> _rateHistory =
            new Dictionary<string, SortedDictionary<DateTime, decimal>>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, KeyValuePair<decimal, decimal>> _best = new Dictionary<string, KeyValuePair<decimal, decimal>>();

        public AnalyticsView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Analytics";

            RoundedPanel header = Ui.HeaderCard("Market analytics",
                "Live cross rates, historical corridor performance and P2P spreads, priced in your pricing currency.",
                null,
                Ui.Button("Set target rate", ButtonVariant.Gold, Theme.Glyph.Target, btnSetTargetRate_Click));

            // ---------------- Chart card ----------------
            _pair = new ThemedDropDown();
            _pair.Width = Theme.S(250);
            _pair.ShowSubText = true;
            _pair.SelectionChanged += delegate { RenderChart(); };
            _range = new SegmentedSwitch();
            _range.SetItems(new[] { "7D", "30D" }, new[] { Theme.Violet, Theme.Violet });
            _range.Width = Theme.S(150);
            _range.SelectedIndexChanged += delegate { RenderChart(); };
            _stats = new TextBlock(string.Empty, Theme.Mono(8.75f), Theme.Muted);
            _stats.SingleLine = true;
            RowPanel chartTop = new RowPanel();
            chartTop.CenterVertically = true;
            chartTop.Gap = Theme.S(16);
            chartTop.AddFixed(_pair);
            chartTop.Add(_stats, 1f);
            chartTop.AddFixed(_range);
            chartTop.RowHeight = Theme.S(40);
            _chartTitle = new TextBlock(string.Empty, Theme.UiSemibold(10.5f), Theme.Text);
            _chartTitle.SingleLine = true;
            _chart = new LineChart();
            _chart.Height = Theme.S(300);
            RoundedPanel chartCard = Ui.Card(_chartTitle, chartTop, _chart);

            // ---------------- Converter ----------------
            _convAmount = new ThemedTextBox();
            _convAmount.Mono = true;
            _convAmount.Text = "100";
            _convAmount.TextChanged += delegate { RenderConverter(); };
            _convFrom = new ThemedDropDown();
            _convFrom.SelectionChanged += delegate { RenderConverter(); };
            _convTo = new ThemedDropDown();
            _convTo.SelectionChanged += delegate { RenderConverter(); };
            FlatButton swap = Ui.Button(string.Empty, ButtonVariant.Secondary, Theme.Glyph.Swap, btnSwap_Click);
            swap.Width = Theme.S(44);
            swap.Height = Theme.S(40);
            RowPanel pair = new RowPanel();
            pair.Gap = Theme.S(10);
            pair.Add(Ui.Field("From", _convFrom, null), 1f);
            StackPanel swapStack = new StackPanel();
            swapStack.Gap = Theme.S(6);
            swapStack.AddRange(Ui.Spacer(Theme.S(18)), swap);
            swapStack.Width = Theme.S(44);
            pair.AddFixed(swapStack);
            pair.Add(Ui.Field("To", _convTo, null), 1f);
            _convResult = new TextBlock("—", Theme.MonoSemibold(16f), Theme.Text);
            _convRate = new TextBlock(string.Empty, Theme.Mono(8.5f), Theme.Muted);
            RoundedPanel converter = Ui.Card(
                new TextBlock("Currency converter", Theme.UiSemibold(10.5f), Theme.Text),
                Ui.Field("Amount", _convAmount, null), pair, Ui.Divider(), _convResult, _convRate);

            // ---------------- Cross matrix ----------------
            _matrix = new ThemedGrid();
            _matrix.RowTemplate.Height = Theme.S(38);
            _matrix.MaxVisibleRows = 8;
            RoundedPanel matrixCard = Ui.GridCard("Cross-rate matrix  ·  1 row unit = ? column unit", new BadgeLabel("LIVE", Theme.Buy), _matrix);

            RowPanel middle = new RowPanel();
            middle.Gap = Theme.S(18);
            middle.Add(converter, 1f);
            middle.Add(matrixCard, 2f);

            // ---------------- All currencies ----------------
            _tableSearch = new ThemedTextBox();
            _tableSearch.Glyph = Theme.Glyph.Search;
            _tableSearch.Placeholder = "Search 60 currencies";
            _tableSearch.Width = Theme.S(260);
            _tableSearch.Height = Theme.S(36);
            _tableSearch.TextChanged += delegate { RenderTable(); };
            _table = new ThemedGrid();
            _table.RowTemplate.Height = Theme.S(52);
            _table.MaxVisibleRows = 10;
            _table.AddColumn("ccy", "Currency", 22, CellKind.TwoLine, false);
            _table.AddColumn("inBase", "1 unit =", 15, CellKind.MonoBold, true);
            _table.AddColumn("baseIn", "1 base =", 13, CellKind.Mono, true);
            _table.AddColumn("d7", "7d", 10, CellKind.Badge, true);
            _table.AddColumn("d30", "30d", 10, CellKind.Badge, true);
            _table.AddColumn("ask", "Best P2P ask", 15, CellKind.TwoLine, true);
            _table.AddColumn("bid", "Best P2P bid", 15, CellKind.TwoLine, true);

            Page.AddRange(header, chartCard, middle, Ui.GridCard("All currencies", _tableSearch, _table));
        }

        private string Pricing
        {
            get { return CurrentUser.BaseCurrency; }
        }

        protected override void LoadData()
        {
            _rateHistory = _history.GetRateHistoryToBdt(31);
            _best.Clear();
            foreach (DataRow row in _orders.GetBestPrices(Pricing).Rows)
            {
                decimal ask = row["BestAsk"] == DBNull.Value ? 0m : DbHelper.GetDecimal(row, "BestAsk");
                decimal bid = row["BestBid"] == DBNull.Value ? 0m : DbHelper.GetDecimal(row, "BestBid");
                _best[DbHelper.GetString(row, "BaseCurrency")] = new KeyValuePair<decimal, decimal>(ask, bid);
            }

            string pricing = Pricing;
            List<string> codes = CurrencyCatalog.ActiveCodes;
            Dictionary<string, string> names = CurrencyCatalog.Names;
            object pairSel = _pair.SelectedValue ?? (pricing == "USD" ? "EUR" : "USD");
            _pair.SetItems(Ui.CurrencyItems(codes, names, pricing), pairSel);
            _convFrom.SetItems(Ui.CurrencyItems(codes, names, null), _convFrom.SelectedValue ?? (pricing == "USD" ? "EUR" : "USD"));
            _convTo.SetItems(Ui.CurrencyItems(codes, names, null), _convTo.SelectedValue ?? pricing);
            RenderAll();
        }

        public override void OnRatesUpdated()
        {
            if (Visible)
            {
                RenderAll();
            }
        }

        private void RenderAll()
        {
            RenderChart();
            RenderConverter();
            RenderMatrix();
            RenderTable();
        }

        private List<KeyValuePair<DateTime, decimal>> Series(string code, int days)
        {
            List<KeyValuePair<DateTime, decimal>> points = new List<KeyValuePair<DateTime, decimal>>();
            DateTime from = DateTime.Today.AddDays(-days);
            foreach (KeyValuePair<DateTime, decimal> p in RateHistoryRepository.BuildCrossSeries(_rateHistory, code, Pricing))
            {
                if (p.Key >= from && p.Key < DateTime.Today)
                {
                    points.Add(p);
                }
            }
            decimal live = LiveRateStore.GetCrossRate(code, Pricing);
            if (live > 0m)
            {
                points.Add(new KeyValuePair<DateTime, decimal>(DateTime.Today, live));
            }
            return points;
        }

        private void RenderChart()
        {
            string code = _pair.SelectedValue as string;
            if (code == null)
            {
                return;
            }
            int days = _range.SelectedIndex == 0 ? 7 : 30;
            List<KeyValuePair<DateTime, decimal>> points = Series(code, days);
            _chart.Unit = Pricing;
            _chart.SetPoints(points);
            _chartTitle.Text = code + " / " + Pricing + "  ·  " + CurrencyCatalog.NameOf(code) + " — " + days + "-day trend";
            if (points.Count >= 2)
            {
                decimal high = decimal.MinValue;
                decimal low = decimal.MaxValue;
                foreach (KeyValuePair<DateTime, decimal> p in points)
                {
                    high = Math.Max(high, p.Value);
                    low = Math.Min(low, p.Value);
                }
                decimal current = points[points.Count - 1].Value;
                decimal change = CurrencyConverter.DeviationPercent(current, points[0].Value);
                _stats.Text = "Now " + Ui.Rate(current) + "   High " + Ui.Rate(high) + "   Low " + Ui.Rate(low) + "   " + days + "d " + Ui.Pct(change);
                _stats.ForeColor = change >= 0m ? Theme.Buy : Theme.Sell;
                _chart.LineColor = Theme.Violet;
            }
            else
            {
                _stats.Text = string.Empty;
            }
        }

        private void RenderConverter()
        {
            string from = _convFrom.SelectedValue as string;
            string to = _convTo.SelectedValue as string;
            decimal amount;
            if (from == null || to == null)
            {
                return;
            }
            decimal rate = from == to ? 1m : LiveRateStore.GetCrossRate(from, to);
            _convRate.Text = rate > 0m ? "1 " + from + " = " + Ui.Rate(rate) + " " + to + " (live)" : "No live rate for " + from + "/" + to;
            if (!_convAmount.TryGetDecimal(out amount) || rate <= 0m)
            {
                _convResult.Text = "—";
                return;
            }
            _convResult.Text = Ui.Money(amount * rate, to);
        }

        private void RenderMatrix()
        {
            List<string> codes = new List<string>();
            if (!Array.Exists(MatrixCodes, c => c == Pricing))
            {
                codes.Add(Pricing);
            }
            foreach (string code in MatrixCodes)
            {
                if (CurrencyCatalog.IsKnown(code))
                {
                    codes.Add(code);
                }
            }
            if (_matrix.Columns.Count != codes.Count + 1)
            {
                _matrix.Columns.Clear();
                _matrix.AddColumn("row", "Base", 9, CellKind.MonoBold, false);
                foreach (string code in codes)
                {
                    _matrix.AddColumn(code, code, 12, CellKind.Mono, true);
                }
            }
            _matrix.Rows.Clear();
            foreach (string row in codes)
            {
                object[] values = new object[codes.Count + 1];
                values[0] = row;
                for (int i = 0; i < codes.Count; i++)
                {
                    values[i + 1] = row == codes[i] ? "1" : Ui.ShortRate(LiveRateStore.GetCrossRate(row, codes[i]));
                }
                int index = _matrix.AddRow(row, values);
                _matrix.Rows[index].Cells[0].Style.ForeColor = Theme.Lavender;
                for (int i = 0; i < codes.Count; i++)
                {
                    if (row == codes[i])
                    {
                        _matrix.Rows[index].Cells[i + 1].Style.ForeColor = Theme.Faint;
                    }
                }
            }
        }

        private void RenderTable()
        {
            string pricing = Pricing;
            string filter = _tableSearch.Text.Trim();
            _table.Columns["inBase"].HeaderText = "1 unit = ? " + pricing;
            _table.Columns["baseIn"].HeaderText = "1 " + pricing + " = ? unit";
            _table.Columns["ask"].HeaderText = "Best ask (" + pricing + ")";
            _table.Columns["bid"].HeaderText = "Best bid (" + pricing + ")";
            Dictionary<string, string> names = CurrencyCatalog.Names;

            _table.SuspendLayout();
            _table.Rows.Clear();
            foreach (string code in CurrencyCatalog.ActiveCodes)
            {
                if (code == pricing)
                {
                    continue;
                }
                string name;
                names.TryGetValue(code, out name);
                if (filter.Length > 0 && code.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0
                    && (name == null || name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0))
                {
                    continue;
                }
                decimal inBase = LiveRateStore.GetCrossRate(code, pricing);
                decimal baseIn = LiveRateStore.GetCrossRate(pricing, code);
                KeyValuePair<decimal, decimal> best;
                _best.TryGetValue(code, out best);
                int index = _table.AddRow(code,
                    new GridTwoLine(CurrencyCatalog.SymbolOf(code) + "  " + code, name, Theme.Lavender),
                    inBase > 0m ? Ui.Rate(inBase) : "—",
                    baseIn > 0m ? Ui.Rate(baseIn) : "—",
                    ChangeBadge(code, 7, inBase),
                    ChangeBadge(code, 30, inBase),
                    best.Key > 0m ? new GridTwoLine(Ui.Rate(best.Key), Ui.Pct(CurrencyConverter.DeviationPercent(best.Key, inBase)) + " vs API", Theme.Buy)
                                  : new GridTwoLine("—", "no sellers", Theme.Faint),
                    best.Value > 0m ? new GridTwoLine(Ui.Rate(best.Value), Ui.Pct(CurrencyConverter.DeviationPercent(best.Value, inBase)) + " vs API", Theme.Sell)
                                    : new GridTwoLine("—", "no buyers", Theme.Faint));
            }
            _table.EmptyText = "No currency matches \"" + filter + "\".";
            _table.ResumeLayout();
            Page.PerformLayout();
        }

        private GridBadge ChangeBadge(string code, int days, decimal live)
        {
            List<KeyValuePair<DateTime, decimal>> points = Series(code, days);
            if (points.Count < 2 || live <= 0m || points[0].Value <= 0m)
            {
                return new GridBadge("—", Theme.Faint);
            }
            decimal change = CurrencyConverter.DeviationPercent(live, points[0].Value);
            return new GridBadge(Ui.Pct(change), change > 0m ? Theme.Buy : change < 0m ? Theme.Sell : Theme.Muted);
        }

        private void NewWatcher()
        {
            using (TargetOrderModal modal = new TargetOrderModal(_pair.SelectedValue as string))
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast("Watcher active: " + modal.SubmittedSummary + ". Find it under My orders.", ToastKind.Success);
                    NotifyDataChanged();
                }
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnSetTargetRate_Click(object sender, EventArgs e)
        {
            NewWatcher();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object from = _convFrom.SelectedValue;
            _convFrom.SelectedValue = _convTo.SelectedValue;
            _convTo.SelectedValue = from;
            RenderConverter();
        }
    }
}
