using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>The price band, the platform fee and the live rates.</summary>
    public partial class MarketSettingsPage : UserControl
    {
        private readonly AdminRepository _admin = new AdminRepository();

        public MarketSettingsPage()
        {
            InitializeComponent();
            dgvRates.AutoGenerateColumns = false;
        }

        private void MarketSettingsPage_Load(object sender, EventArgs e)
        {
            DataRow settings = _admin.GetSettings();
            txtPriceBand.Text = ((decimal)settings["PriceBandPct"]).ToString("0.00");
            txtFee.Text = ((decimal)settings["FeePct"]).ToString("0.00");
            LoadRates();
        }

        private void LoadRates()
        {
            dgvRates.DataSource = new CurrencyRepository().GetCurrencies();
            lblRatesStatus.Text = "Source: " + Rates.Source + "   ·   " + Rates.StatusText;
            lblRatesStatus.ForeColor = Rates.IsLive ? AppColors.Buy : AppColors.Offline;
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            decimal band, fee;
            if (!Validator.TryReadAmount(txtPriceBand.Text, 2, out band) || band > 50)
            {
                MessageBox.Show("The price band must be a number between 0.01 and 50.", "Market settings");
                return;
            }
            if (!decimal.TryParse(txtFee.Text, out fee) || fee < 0 || fee > 10)
            {
                MessageBox.Show("The fee must be a number between 0 and 10.", "Market settings");
                return;
            }

            _admin.SaveSettings(band, fee);
            MessageBox.Show("Settings saved. They apply to every new ad and trade.", "Market settings",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnRefreshRates_Click(object sender, EventArgs e)
        {
            btnRefreshRates.Enabled = false;
            await Rates.RefreshAsync();
            LoadRates();
            ((AdminForm)ParentForm).RefreshSidebar();
            btnRefreshRates.Enabled = true;
        }
    }
}
