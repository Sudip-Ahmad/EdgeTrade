using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Market analytics:
    ///   1. a chart of how one currency moved over 7 or 30 days (the Toolbox Chart control),
    ///   2. a currency converter,
    ///   3. a cross-rate matrix (every currency against every other one).
    /// Prices are shown in the trader's pricing currency.
    /// </summary>
    public partial class AnalyticsPage : UserControl
    {
        private readonly RateHistoryRepository _history = new RateHistoryRepository();
        private readonly Dictionary<string, string> _names = new Dictionary<string, string>();
        private readonly List<string> _codes = new List<string>();
        private int _days = 7;
        private bool _filling = true;   // true while the drop-downs are being filled, so their events are ignored

        public AnalyticsPage()
        {
            InitializeComponent();
            HandleCreated += delegate { DarkScrollBars.Apply(this); };   // this page scrolls: use dark scroll bars
        }

        private string Pricing
        {
            get { return Session.CurrentUser.BaseCurrency; }
        }

        private void AnalyticsPage_Load(object sender, EventArgs e)
        {
            foreach (DataRow row in new CurrencyRepository().GetCurrencies().Rows)
            {
                string code = (string)row["CurrencyCode"];
                _codes.Add(code);
                _names[code] = (string)row["CurrencyName"];
                cboFrom.Items.Add(code);
                cboTo.Items.Add(code);
                if (code != Pricing)
                {
                    cboChartCurrency.Items.Add(code);
                }
            }

            string start = Pricing == "USD" ? "EUR" : "USD";
            cboChartCurrency.SelectedItem = start;
            cboFrom.SelectedItem = start;
            cboTo.SelectedItem = Pricing;
            txtAmount.Text = "100";
            _filling = false;

            DrawChart();
            UpdateConverter();
            FillMatrix();
        }

        // ---------------------------------------------------------------
        // 1. Chart
        // ---------------------------------------------------------------

        private void DrawChart()
        {
            string code = (string)cboChartCurrency.SelectedItem;
            DataTable points = _history.GetHistory(code, Pricing, _days);
            lblChartTitle.Text = code + " / " + Pricing + "  ·  " + _names[code] + " — " + _days + "-day trend";

            // Put every day's rate into both series: "Area" (the gradient) and "Line" (the line with dots).
            Series area = chartRates.Series["Area"];
            Series line = chartRates.Series["Line"];
            area.Points.Clear();
            line.Points.Clear();
            decimal first = 0, last = 0, high = decimal.MinValue, low = decimal.MaxValue;
            foreach (DataRow row in points.Rows)
            {
                DateTime date = (DateTime)row["RateDate"];
                decimal rate = (decimal)row["Rate"];
                area.Points.AddXY(date, (double)rate);
                line.Points.AddXY(date, (double)rate);

                if (first == 0) first = rate;
                last = rate;
                high = Math.Max(high, rate);
                low = Math.Min(low, rate);
            }

            if (points.Rows.Count == 0)
            {
                lblStats.Text = "No history yet for " + code + ".";
                lblChange.Text = "";
                return;
            }

            // Zoom the Y axis onto the data, with a little space above and below.
            decimal space = high > low ? (high - low) * 0.15m : high * 0.001m;
            ChartArea chartArea = chartRates.ChartAreas[0];
            chartArea.AxisY.Minimum = (double)(low - space);
            chartArea.AxisY.Maximum = (double)(high + space);
            chartArea.AxisY.LabelStyle.Format = high >= 10 ? "N2" : "N4";
            chartArea.AxisX.Interval = _days == 7 ? 1 : 5;
            chartArea.AxisX.IntervalType = DateTimeIntervalType.Days;

            // The numbers above the chart.
            string format = high >= 10 ? "N2" : "N4";
            lblStats.Text = "Now " + last.ToString("N4") + "     High " + high.ToString(format) + "     Low " + low.ToString(format);
            decimal change = (last - first) / first * 100;
            lblChange.Text = _days + "d  " + change.ToString("+0.00;-0.00;0.00") + "%";
            lblChange.ForeColor = change >= 0 ? AppColors.Buy : AppColors.Sell;
            lblChange.Left = lblStats.Right + 16;
        }

        private void cboChartCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_filling) DrawChart();
        }

        private void btn7Days_Click(object sender, EventArgs e)
        {
            _days = 7;
            HighlightRange(btn7Days, btn30Days);
            DrawChart();
        }

        private void btn30Days_Click(object sender, EventArgs e)
        {
            _days = 30;
            HighlightRange(btn30Days, btn7Days);
            DrawChart();
        }

        private static void HighlightRange(Button selected, Button other)
        {
            selected.BackColor = AppColors.Violet;
            selected.ForeColor = AppColors.DarkText;
            other.BackColor = AppColors.Input;
            other.ForeColor = AppColors.Muted;
        }

        // ---------------------------------------------------------------
        // 2. Converter
        // ---------------------------------------------------------------

        private void UpdateConverter()
        {
            if (_filling) return;

            string from = (string)cboFrom.SelectedItem;
            string to = (string)cboTo.SelectedItem;
            decimal rate = Rates.Price(from, to);

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Replace(",", ""), out amount) || amount < 0)
            {
                lblResult.Text = "—";
                lblRateLine.Text = "Enter an amount.";
                return;
            }

            lblResult.Text = Validator.Money(amount * rate, to);
            lblRateLine.Text = "1 " + from + " = " + rate.ToString("N4") + " " + to + "     \u00b7     " +
                               "1 " + to + " = " + (rate == 0 ? 0 : 1 / rate).ToString("N4") + " " + from + "     (live rates)";
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            UpdateConverter();
        }

        private void cboFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConverter();
        }

        private void cboTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConverter();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            object from = cboFrom.SelectedItem;
            _filling = true;
            cboFrom.SelectedItem = cboTo.SelectedItem;
            cboTo.SelectedItem = from;
            _filling = false;
            UpdateConverter();
        }

        // ---------------------------------------------------------------
        // 3. Cross-rate matrix
        // ---------------------------------------------------------------

        /// <summary>Builds a table where each cell is "1 row currency = ? column currency".</summary>
        private void FillMatrix()
        {
            DataTable matrix = new DataTable();
            matrix.Columns.Add("BASE");
            foreach (string code in _codes)
            {
                matrix.Columns.Add(code);
            }

            foreach (string rowCode in _codes)
            {
                DataRow row = matrix.NewRow();
                row["BASE"] = rowCode;
                foreach (string columnCode in _codes)
                {
                    row[columnCode] = rowCode == columnCode ? "1" : Short(Rates.Price(rowCode, columnCode));
                }
                matrix.Rows.Add(row);
            }
            dgvMatrix.DataSource = matrix;
            dgvMatrix.Columns[0].FillWeight = 70;   // the BASE column needs less room
        }

        /// <summary>About 4 significant digits: 124.6, 92.57, 1.079, 0.2524, 0.007411.</summary>
        private static string Short(decimal value)
        {
            if (value >= 1000) return value.ToString("N0");
            if (value >= 100) return value.ToString("N1");
            if (value >= 10) return value.ToString("N2");
            if (value >= 1) return value.ToString("N3");
            if (value <= 0) return "—";
            int decimals = 3 - (int)Math.Floor(Math.Log10((double)value));   // 4 significant digits
            return value.ToString("0." + new string('0', decimals));
        }

        private void dgvMatrix_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                e.CellStyle.ForeColor = AppColors.Lavender;   // the BASE column
            }
            else if ((string)e.Value == "1")
            {
                e.CellStyle.ForeColor = AppColors.Muted;      // a currency against itself
            }
        }
    }
}
