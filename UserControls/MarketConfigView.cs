using System;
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
    /// <summary>Admin: price-band and fee sliders, and enabling/adding currency corridors.</summary>
    public partial class MarketConfigView : ViewBase
    {
        private readonly AdminRepository _admin = new AdminRepository();
        private readonly ThemedSlider _band;
        private readonly ThemedSlider _fee;
        private readonly TextBlock _bandValue;
        private readonly TextBlock _feeValue;
        private readonly ThemedGrid _grid;
        private readonly ThemedTextBox _search;
        private DataTable _currencies = new DataTable();
        private decimal _dailyLimit = 500000m;
        private bool _loading;

        public MarketConfigView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Market & fee config";

            RoundedPanel header = Ui.HeaderCard("Market parameters & corridors",
                "Changes apply immediately to every new ad and trade.",
                null,
                Ui.Button("Add currency", ButtonVariant.Primary, Theme.Glyph.Add, btnAddCurrency_Click));

            _band = new ThemedSlider();
            _band.Minimum = 1m;
            _band.Maximum = 15m;
            _band.Step = 0.5m;
            _band.FillColor = Theme.Gold;
            _bandValue = new TextBlock(string.Empty, Theme.MonoSemibold(13f), Theme.Gold);
            _band.ValueChanged += delegate { _bandValue.Text = "±" + _band.Value.ToString("0.0", CultureInfo.InvariantCulture) + "%"; };
            _band.ValueCommitted += delegate { Save(); };

            _fee = new ThemedSlider();
            _fee.Minimum = 0m;
            _fee.Maximum = 2.5m;
            _fee.Step = 0.05m;
            _fee.FillColor = Theme.Buy;
            _feeValue = new TextBlock(string.Empty, Theme.MonoSemibold(13f), Theme.Buy);
            _fee.ValueChanged += delegate { _feeValue.Text = _fee.Value.ToString("0.00", CultureInfo.InvariantCulture) + "%"; };
            _fee.ValueCommitted += delegate { Save(); };

            RowPanel sliders = new RowPanel();
            sliders.Gap = Theme.S(18);
            sliders.Add(SliderCard("Price-band tolerance", "Ads must be priced within ±this % of the live open.er-api.com rate.", _bandValue, _band), 1f);
            sliders.Add(SliderCard("Platform fee", "Deducted from the seller's proceeds on every settled trade.", _feeValue, _fee), 1f);

            _search = new ThemedTextBox();
            _search.Glyph = Theme.Glyph.Search;
            _search.Placeholder = "Search currencies";
            _search.Width = Theme.S(240);
            _search.Height = Theme.S(36);
            _search.TextChanged += delegate { Render(); };

            _grid = new ThemedGrid();
            _grid.RowTemplate.Height = Theme.S(52);
            _grid.MaxVisibleRows = 12;
            _grid.AddColumn("ccy", "Currency", 24, CellKind.TwoLine, false);
            _grid.AddColumn("rate", "Live rate (BDT)", 15, CellKind.MonoBold, true);
            _grid.AddColumn("band", "Allowed P2P band", 22, CellKind.Mono, true);
            _grid.AddColumn("status", "Status", 10, CellKind.Badge, false);
            _grid.AddColumn("action", string.Empty, 14, CellKind.Button, true);
            _grid.ButtonClick += Grid_ButtonClick;

            Page.AddRange(header, sliders, Ui.GridCard("Supported currency corridors", _search, _grid));
        }

        private static RoundedPanel SliderCard(string title, string description, TextBlock value, ThemedSlider slider)
        {
            RowPanel top = new RowPanel();
            top.CenterVertically = true;
            TextBlock caption = new TextBlock(title, Theme.UiSemibold(10.5f), Theme.Text);
            caption.SingleLine = true;
            top.Add(caption, 1f);
            value.SingleLine = true;
            value.TextAlign = ContentAlignment.MiddleRight;
            value.Width = Theme.S(100);
            top.AddFixed(value);
            top.RowHeight = Theme.S(28);
            return Ui.Card(top, slider, new TextBlock(description, Theme.Ui(8.75f), Theme.Muted));
        }

        protected override void LoadData()
        {
            _loading = true;
            DataRow settings = _admin.GetPlatformSettings();
            if (settings != null)
            {
                _band.Value = DbHelper.GetDecimal(settings, "MaxPriceBandPct");
                _fee.Value = DbHelper.GetDecimal(settings, "PlatformFeePct");
                _dailyLimit = DbHelper.GetDecimal(settings, "DailyLimitBdt");
            }
            _bandValue.Text = "±" + _band.Value.ToString("0.0", CultureInfo.InvariantCulture) + "%";
            _feeValue.Text = _fee.Value.ToString("0.00", CultureInfo.InvariantCulture) + "%";
            _loading = false;
            _currencies = _admin.GetAllCurrencies();
            Render();
        }

        public override void OnRatesUpdated()
        {
            if (Visible)
            {
                Render();
            }
        }

        private void Render()
        {
            string filter = _search.Text.Trim();
            decimal band = _band.Value;
            _grid.SuspendLayout();
            _grid.Rows.Clear();
            foreach (DataRow row in _currencies.Rows)
            {
                string code = DbHelper.GetString(row, "CurrencyCode");
                string name = DbHelper.GetString(row, "CurrencyName");
                if (filter.Length > 0 && code.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0
                    && name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                bool active = DbHelper.GetBool(row, "IsActive");
                decimal live = LiveRateStore.GetRateToBdt(code);
                decimal rate = live > 0m ? live : DbHelper.GetDecimal(row, "LastApiRateToBdt");
                bool isBdt = code == User.DefaultBaseCurrency;
                _grid.AddRow(code,
                    new GridTwoLine(DbHelper.GetString(row, "Symbol") + "  " + code, name, Theme.Lavender),
                    Ui.Rate(rate),
                    isBdt ? "settlement currency" : Ui.Rate(PriceBandViolationException.CalculateLowerBound(rate, band)) + " – " + Ui.Rate(PriceBandViolationException.CalculateUpperBound(rate, band)),
                    new GridBadge(active ? "Enabled" : "Disabled", active ? Theme.Buy : Theme.Sell),
                    isBdt ? null : new GridButton(active ? "Disable" : "Enable", active ? ButtonVariant.Danger : ButtonVariant.Buy, active ? "disable" : "enable"));
            }
            _grid.EmptyText = "No currency matches \"" + filter + "\".";
            _grid.ResumeLayout();
            Page.PerformLayout();
        }

        private void Save()
        {
            if (_loading)
            {
                return;
            }
            try
            {
                _admin.UpdatePlatformSettings(_band.Value, _fee.Value, _dailyLimit);
                Toast("Market config saved: band ±" + _band.Value.ToString("0.0") + "%, fee " + _fee.Value.ToString("0.00") + "%.", ToastKind.Success);
                Render();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }

        private void Grid_ButtonClick(object sender, GridButtonEventArgs e)
        {
            string code = e.RowTag as string;
            if (code == null)
            {
                return;
            }
            bool enable = e.Command == "enable";
            try
            {
                _admin.SetCurrencyActive(code, enable);
                CurrencyCatalog.Reload();
                Toast(code + (enable ? " enabled for trading." : " disabled — it no longer appears in the marketplace."), enable ? ToastKind.Success : ToastKind.Info);
                LiveRateStore.RefreshAsync();
                Reload();
            }
            catch (Exception ex)
            {
                Toast(ex.Message, ToastKind.Error);
            }
        }

        private void AddCurrency()
        {
            using (AddCurrencyModal modal = new AddCurrencyModal())
            {
                if (modal.ShowModal(FindForm()) == DialogResult.OK)
                {
                    Toast(modal.AddedCode + " added — every trader now has a " + modal.AddedCode + " wallet.", ToastKind.Success);
                    LiveRateStore.RefreshAsync();
                    Reload();
                }
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnAddCurrency_Click(object sender, EventArgs e)
        {
            AddCurrency();
        }
    }
}
