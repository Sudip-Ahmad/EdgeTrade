using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>
    /// Live FX analytics priced in the signed-in user's BaseCurrency: cross-rate
    /// comparison table (API vs. best P2P ask/bid), a conversion calculator and a
    /// 7-day trend chart, all bound to <see cref="LiveRateStore"/>.
    /// </summary>
    public partial class AnalyticsView : UserControl
    {
        private const int TrendDays = 7;

        private readonly MarketOrderRepository _orders = new MarketOrderRepository();
        private readonly WalletRepository _wallets = new WalletRepository();
        private readonly RateHistoryRepository _history = new RateHistoryRepository();
        private readonly TrendChart _chart = new TrendChart();

        private readonly Dictionary<string, string> _currencyNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, decimal> _bestAsk = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, decimal> _bestBid = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, SortedDictionary<DateTime, decimal>> _rateHistory =
            new Dictionary<string, SortedDictionary<DateTime, decimal>>(StringComparer.OrdinalIgnoreCase);

        public AnalyticsView()
        {
            InitializeComponent();

            Theme.StyleGrid(gridCross);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleSecondaryButton(btnSwap);
            foreach (Control input in new Control[] { txtAmount, cmbFrom, cmbTo, cmbTrendCurrency })
            {
                Theme.StyleInput(input);
            }

            Theme.AddTextColumn(gridCross, "colCode", "Currency", 10, false);
            Theme.AddTextColumn(gridCross, "colName", "Name", 18, false);
            Theme.AddTextColumn(gridCross, "colInBase", "1 unit in base", 15, true).DefaultCellStyle.Font = Theme.BoldFont;
            Theme.AddTextColumn(gridCross, "colBaseIn", "1 base in unit", 14, true);
            Theme.AddTextColumn(gridCross, "colToBdt", "API rate → BDT", 13, true);
            Theme.AddTextColumn(gridCross, "colChange", "7d change", 10, true);
            Theme.AddTextColumn(gridCross, "colAsk", "Best P2P ask", 14, true).DefaultCellStyle.ForeColor = Theme.AskGreen;
            Theme.AddTextColumn(gridCross, "colBid", "Best P2P bid", 14, true).DefaultCellStyle.ForeColor = Theme.BidRed;

            _chart.Dock = DockStyle.Fill;
            pnlChartHost.Controls.Add(_chart);
        }

        private string BaseCurrency
        {
            get { return Session.RequireUser().BaseCurrency; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || Session.CurrentUser == null)
            {
                return;
            }

            LiveRateStore.RatesUpdated += LiveRateStore_RatesUpdated;
            ReloadAll();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            LiveRateStore.RatesUpdated -= LiveRateStore_RatesUpdated;
            base.OnHandleDestroyed(e);
        }

        private void LiveRateStore_RatesUpdated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(RenderLiveData));
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            LiveRateStore.RefreshAsync().ContinueWith(delegate
            {
                if (IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke(new Action(delegate
                    {
                        ReloadAll();
                        btnRefresh.Enabled = true;
                    }));
                }
            });
        }

        // ---------------------------------------------------------------
        // Loading
        // ---------------------------------------------------------------

        /// <summary>Reloads DB-backed data (names, P2P best prices, rate history) and re-renders.</summary>
        private void ReloadAll()
        {
            string baseCurrency = BaseCurrency;
            try
            {
                _currencyNames.Clear();
                foreach (DataRow row in _wallets.GetActiveCurrencies().Rows)
                {
                    _currencyNames[DbHelper.GetString(row, "CurrencyCode")] = DbHelper.GetString(row, "CurrencyName");
                }

                _bestAsk.Clear();
                _bestBid.Clear();
                foreach (string code in _currencyNames.Keys)
                {
                    if (code == baseCurrency)
                    {
                        continue;
                    }
                    List<MarketOrder> asks = _orders.GetOrderBook(MarketOrder.SideSellOffer, baseCurrency, code);
                    List<MarketOrder> bids = _orders.GetOrderBook(MarketOrder.SideBuyBid, baseCurrency, code);
                    if (asks.Count > 0)
                    {
                        _bestAsk[code] = asks[0].OfferedRate;
                    }
                    if (bids.Count > 0)
                    {
                        _bestBid[code] = bids[0].OfferedRate;
                    }
                }

                _rateHistory = _history.GetRateHistoryToBdt(TrendDays);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Could not load analytics data: " + ex.Message;
                lblStatus.ForeColor = Theme.BidRed;
            }

            FillCurrencyCombos();
            RenderLiveData();
        }

        private void FillCurrencyCombos()
        {
            string baseCurrency = BaseCurrency;
            List<string> codes = new List<string>(LiveRateStore.Rates.Keys);
            codes.Sort(StringComparer.Ordinal);

            FillCombo(cmbFrom, codes, "USD", null);
            FillCombo(cmbTo, codes, baseCurrency, null);
            FillCombo(cmbTrendCurrency, codes, "USD", baseCurrency);
        }

        private static void FillCombo(ComboBox combo, List<string> codes, string preferred, string exclude)
        {
            string previous = combo.SelectedItem as string;
            combo.BeginUpdate();
            combo.Items.Clear();
            foreach (string code in codes)
            {
                if (code != exclude)
                {
                    combo.Items.Add(code);
                }
            }
            combo.EndUpdate();

            if (previous != null && combo.Items.Contains(previous))
            {
                combo.SelectedItem = previous;
            }
            else if (combo.Items.Contains(preferred))
            {
                combo.SelectedItem = preferred;
            }
            else if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
        }

        // ---------------------------------------------------------------
        // Rendering
        // ---------------------------------------------------------------

        /// <summary>Re-renders everything that depends on live rates (no database calls).</summary>
        private void RenderLiveData()
        {
            if (IsDisposed || Session.CurrentUser == null)
            {
                return;
            }

            string baseCurrency = BaseCurrency;
            lblStatus.Text = "Priced in " + baseCurrency + "  ·  " + LiveRateStore.StatusText;
            lblStatus.ForeColor = LiveRateStore.IsLiveApiConnected ? Theme.AskGreen : Theme.Amber;
            gridCross.Columns["colInBase"].HeaderText = "1 unit = ? " + baseCurrency;
            gridCross.Columns["colBaseIn"].HeaderText = "1 " + baseCurrency + " = ? unit";
            gridCross.Columns["colAsk"].HeaderText = "Best P2P ask (" + baseCurrency + ")";
            gridCross.Columns["colBid"].HeaderText = "Best P2P bid (" + baseCurrency + ")";

            RenderCrossTable(baseCurrency);
            RenderConversion();
            RenderTrend();
        }

        private void RenderCrossTable(string baseCurrency)
        {
            List<string> codes = new List<string>(LiveRateStore.Rates.Keys);
            codes.Sort(StringComparer.Ordinal);

            gridCross.SuspendLayout();
            gridCross.Rows.Clear();
            foreach (string code in codes)
            {
                if (code == baseCurrency)
                {
                    continue;
                }

                decimal inBase = LiveRateStore.GetCrossRate(code, baseCurrency);
                decimal baseIn = LiveRateStore.GetCrossRate(baseCurrency, code);
                if (inBase <= 0m)
                {
                    continue;
                }

                string name;
                _currencyNames.TryGetValue(code, out name);

                decimal change;
                bool hasChange = TryGetSevenDayChange(code, baseCurrency, inBase, out change);

                int index = gridCross.Rows.Add(
                    code,
                    name ?? code,
                    CurrencyConverter.FormatRate(inBase),
                    CurrencyConverter.FormatRate(baseIn),
                    CurrencyConverter.FormatRate(LiveRateStore.GetRateToBdt(code)),
                    hasChange ? change.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) + "%" : "–",
                    FormatP2P(_bestAsk, code, inBase),
                    FormatP2P(_bestBid, code, inBase));

                DataGridViewCell changeCell = gridCross.Rows[index].Cells["colChange"];
                changeCell.Style.ForeColor = !hasChange || change == 0m ? Theme.Muted : change > 0m ? Theme.AskGreen : Theme.BidRed;
            }
            gridCross.ResumeLayout();
        }

        /// <summary>"122.75 (+0.31%)" — best P2P price and its spread vs. the live API rate.</summary>
        private static string FormatP2P(Dictionary<string, decimal> best, string code, decimal apiRate)
        {
            decimal price;
            if (!best.TryGetValue(code, out price))
            {
                return "–";
            }
            decimal spread = CurrencyConverter.DeviationPercent(price, apiRate);
            return CurrencyConverter.FormatRate(price) + "  (" + spread.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) + "%)";
        }

        private bool TryGetSevenDayChange(string code, string baseCurrency, decimal liveRate, out decimal changePct)
        {
            changePct = 0m;
            List<KeyValuePair<DateTime, decimal>> series = RateHistoryRepository.BuildCrossSeries(_rateHistory, code, baseCurrency);
            if (series.Count == 0 || series[0].Key >= DateTime.Today)
            {
                return false;
            }
            changePct = CurrencyConverter.DeviationPercent(liveRate, series[0].Value);
            return true;
        }

        private void RenderConversion()
        {
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;
            decimal amount;
            if (from == null || to == null)
            {
                return;
            }

            decimal rate = from == to ? 1m : LiveRateStore.GetCrossRate(from, to);
            lblConvRate.Text = rate > 0m
                ? "1 " + from + " = " + CurrencyConverter.FormatRate(rate) + " " + to + "   (" + LiveRateStore.StatusText + ")"
                : "No live rate for " + from + "/" + to;

            if (!Validator.TryParsePositiveDecimal(txtAmount.Text, out amount) || rate <= 0m)
            {
                lblResult.Text = "—";
                return;
            }

            decimal converted = CurrencyConverter.Convert(amount, from, to, LiveRateStore.Rates);
            lblResult.Text = CurrencyConverter.FormatAmount(amount, from) + "  =  " + CurrencyConverter.FormatAmount(converted, to);
        }

        private void RenderTrend()
        {
            string target = cmbTrendCurrency.SelectedItem as string;
            string baseCurrency = BaseCurrency;
            if (target == null)
            {
                _chart.SetData(new List<KeyValuePair<DateTime, decimal>>(), string.Empty, baseCurrency);
                return;
            }

            // Stored daily snapshots for previous days + today's point from the live rate.
            List<KeyValuePair<DateTime, decimal>> points = new List<KeyValuePair<DateTime, decimal>>();
            foreach (KeyValuePair<DateTime, decimal> point in RateHistoryRepository.BuildCrossSeries(_rateHistory, target, baseCurrency))
            {
                if (point.Key < DateTime.Today)
                {
                    points.Add(point);
                }
            }
            decimal live = LiveRateStore.GetCrossRate(target, baseCurrency);
            if (live > 0m)
            {
                points.Add(new KeyValuePair<DateTime, decimal>(DateTime.Today, live));
            }

            _chart.SetData(points, "1 " + target + " in " + baseCurrency + " — last " + TrendDays + " days", baseCurrency);
        }

        // ---------------------------------------------------------------
        // Converter / trend events
        // ---------------------------------------------------------------

        private void Converter_Changed(object sender, EventArgs e)
        {
            RenderConversion();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object from = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = from;
            RenderConversion();
        }

        private void cmbTrendCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            RenderTrend();
        }

        // ---------------------------------------------------------------
        // Lightweight GDI+ line chart (no external charting libraries)
        // ---------------------------------------------------------------

        private sealed class TrendChart : Control
        {
            private List<KeyValuePair<DateTime, decimal>> _points = new List<KeyValuePair<DateTime, decimal>>();
            private string _title = string.Empty;
            private string _unit = string.Empty;

            public TrendChart()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                         | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Panel;
            }

            public void SetData(List<KeyValuePair<DateTime, decimal>> points, string title, string unit)
            {
                _points = points ?? new List<KeyValuePair<DateTime, decimal>>();
                _title = title;
                _unit = unit;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (SolidBrush muted = new SolidBrush(Theme.Muted))
                using (SolidBrush text = new SolidBrush(Theme.Text))
                {
                    g.DrawString(_title, Theme.BoldFont, text, 8, 6);

                    if (_points.Count < 2)
                    {
                        g.DrawString("Not enough history yet — each live refresh stores a daily snapshot.",
                            Theme.SmallFont, muted, 8, 34);
                        return;
                    }

                    Rectangle plot = new Rectangle(70, 36, Math.Max(10, Width - 100), Math.Max(10, Height - 70));
                    decimal min = decimal.MaxValue;
                    decimal max = decimal.MinValue;
                    foreach (KeyValuePair<DateTime, decimal> p in _points)
                    {
                        min = Math.Min(min, p.Value);
                        max = Math.Max(max, p.Value);
                    }
                    decimal pad = (max - min) == 0m ? Math.Max(max * 0.001m, 0.0001m) : (max - min) * 0.15m;
                    min -= pad;
                    max += pad;

                    // Horizontal grid lines + y labels.
                    using (Pen grid = new Pen(Theme.Border))
                    {
                        for (int i = 0; i <= 4; i++)
                        {
                            float y = plot.Top + plot.Height * i / 4f;
                            g.DrawLine(grid, plot.Left, y, plot.Right, y);
                            decimal value = max - (max - min) * i / 4m;
                            g.DrawString(CurrencyConverter.FormatRate(Math.Round(value, 4)), Theme.SmallFont, muted, 4, y - 7);
                        }
                    }

                    PointF[] pts = new PointF[_points.Count];
                    for (int i = 0; i < _points.Count; i++)
                    {
                        float x = plot.Left + plot.Width * i / (float)(_points.Count - 1);
                        float y = plot.Bottom - (float)((_points[i].Value - min) / (max - min)) * plot.Height;
                        pts[i] = new PointF(x, y);
                        string label = _points[i].Key == DateTime.Today ? "Live" : _points[i].Key.ToString("dd MMM", CultureInfo.InvariantCulture);
                        SizeF size = g.MeasureString(label, Theme.SmallFont);
                        g.DrawString(label, Theme.SmallFont, muted, x - size.Width / 2f, plot.Bottom + 6);
                    }

                    bool up = _points[_points.Count - 1].Value >= _points[0].Value;
                    Color lineColor = up ? Theme.AskGreen : Theme.BidRed;

                    using (GraphicsPath area = new GraphicsPath())
                    {
                        area.AddLines(pts);
                        area.AddLine(pts[pts.Length - 1].X, pts[pts.Length - 1].Y, pts[pts.Length - 1].X, plot.Bottom);
                        area.AddLine(pts[pts.Length - 1].X, plot.Bottom, pts[0].X, plot.Bottom);
                        area.CloseFigure();
                        using (SolidBrush fill = new SolidBrush(Color.FromArgb(36, lineColor)))
                        {
                            g.FillPath(fill, area);
                        }
                    }
                    using (Pen line = new Pen(lineColor, 2.2f))
                    {
                        g.DrawLines(line, pts);
                    }
                    using (SolidBrush dot = new SolidBrush(Theme.Accent))
                    {
                        foreach (PointF p in pts)
                        {
                            g.FillEllipse(dot, p.X - 3, p.Y - 3, 6, 6);
                        }
                    }

                    PointF last = pts[pts.Length - 1];
                    string lastText = CurrencyConverter.FormatRate(_points[_points.Count - 1].Value) + " " + _unit;
                    SizeF lastSize = g.MeasureString(lastText, Theme.BoldFont);
                    g.DrawString(lastText, Theme.BoldFont, text,
                        Math.Min(last.X - lastSize.Width / 2f, Width - lastSize.Width - 4), Math.Max(plot.Top - 2, last.Y - lastSize.Height - 6));
                }
            }
        }
    }
}
