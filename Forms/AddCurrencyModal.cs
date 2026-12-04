using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Admin: adds a currency corridor. Offers every currency the live API quotes that
    /// EdgeTrade does not list yet, pre-filling the name/symbol (from Windows region data)
    /// and the live BDT rate.
    /// </summary>
    public partial class AddCurrencyModal : ModalBase
    {
        private static Dictionary<string, KeyValuePair<string, string>> _regionData;

        private readonly ThemedDropDown _code;
        private readonly ThemedTextBox _name;
        private readonly ThemedTextBox _symbol;
        private readonly ThemedTextBox _rate;
        private readonly FlatButton _submit;
        private readonly Dictionary<string, decimal> _apiRates;

        public AddCurrencyModal()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            SetTitle("Add a currency corridor", Theme.Glyph.Globe, Theme.Violet);
            _apiRates = LiveApiRateService.LastAllRatesToBdt ?? new Dictionary<string, decimal>();

            List<DropItem> items = new List<DropItem>();
            List<string> codes = new List<string>(_apiRates.Keys);
            codes.Sort(StringComparer.Ordinal);
            foreach (string code in codes)
            {
                if (!CurrencyCatalog.IsKnown(code))
                {
                    items.Add(new DropItem(code, code, RegionName(code)));
                }
            }

            _code = new ThemedDropDown();
            _code.ShowSubText = true;
            _code.Placeholder = items.Count == 0 ? "Live API list unavailable — refresh rates first" : "Choose a currency";
            _code.SetItems(items, null);
            _code.SelectionChanged += delegate { Prefill(); };

            _name = new ThemedTextBox();
            _name.MaxLength = 50;
            _symbol = new ThemedTextBox();
            _symbol.MaxLength = 5;
            _rate = new ThemedTextBox();
            _rate.Mono = true;

            RowPanel nameRow = new RowPanel();
            nameRow.Add(Ui.Field("Currency name", _name, null), 2f);
            nameRow.Add(Ui.Field("Symbol", _symbol, null), 1f);

            TextBlock info;
            RoundedPanel callout = Ui.Callout(
                "Every trader gets a zero-balance wallet in the new currency, and its rate is refreshed from open.er-api.com from now on.",
                Theme.Violet, out info);

            Body.AddRange(
                Ui.Field("Currency (" + items.Count + " available from the live API)", _code, null),
                nameRow,
                Ui.Field("Starting reference rate (BDT per 1 unit)", _rate, null),
                callout, ErrorBox);

            _submit = AddFooterButton("Add corridor", ButtonVariant.Primary, btnAddCorridor_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, btnCancel_Click);
            AcceptButton = _submit;
            Prefill();
        }

        public string AddedCode { get; private set; }

        private void Prefill()
        {
            string code = _code.SelectedValue as string;
            if (code == null)
            {
                return;
            }
            KeyValuePair<string, string> region;
            if (RegionData.TryGetValue(code, out region))
            {
                _name.Text = region.Key;
                _symbol.Text = region.Value.Length <= 5 ? region.Value : code;
            }
            else
            {
                _name.Text = code;
                _symbol.Text = code;
            }
            decimal rate;
            if (_apiRates.TryGetValue(code, out rate))
            {
                _rate.SetDecimal(rate, 6);
            }
        }

        private void Submit()
        {
            ClearError();
            string code = _code.SelectedValue as string;
            decimal rate;
            if (code == null) { ShowError("Choose a currency to add."); return; }
            if (!_rate.TryGetDecimal(out rate)) { ShowError("Enter a reference rate greater than zero."); return; }
            try
            {
                new AdminRepository().AddCurrency(code, _name.Text, _symbol.Text, rate);
                CurrencyCatalog.Reload();
                AddedCode = code;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (SqlException ex) { ShowError("Could not add the currency: " + ex.Message); }
        }

        private static string RegionName(string code)
        {
            KeyValuePair<string, string> region;
            return RegionData.TryGetValue(code, out region) ? region.Key : null;
        }

        private static Dictionary<string, KeyValuePair<string, string>> RegionData
        {
            get
            {
                if (_regionData == null)
                {
                    Dictionary<string, KeyValuePair<string, string>> map = new Dictionary<string, KeyValuePair<string, string>>(StringComparer.OrdinalIgnoreCase);
                    foreach (CultureInfo culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
                    {
                        try
                        {
                            RegionInfo region = new RegionInfo(culture.Name);
                            if (!map.ContainsKey(region.ISOCurrencySymbol))
                            {
                                map[region.ISOCurrencySymbol] = new KeyValuePair<string, string>(region.CurrencyEnglishName, region.CurrencySymbol);
                            }
                        }
                        catch (ArgumentException)
                        {
                            // Neutral or invalid culture.
                        }
                    }
                    _regionData = map;
                }
                return _regionData;
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnAddCorridor_Click(object sender, EventArgs e)
        {
            Submit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
