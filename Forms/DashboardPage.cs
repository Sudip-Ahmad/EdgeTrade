using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Platform totals and the most recent trades.</summary>
    public partial class DashboardPage : UserControl
    {
        private readonly AdminRepository _admin = new AdminRepository();

        public DashboardPage()
        {
            InitializeComponent();
            dgvRecent.AutoGenerateColumns = false;
        }

        private void DashboardPage_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            DataRow s = _admin.GetStats();
            lblVolume.Text = Validator.Money((decimal)s["VolumeBdt"], "BDT");
            lblFees.Text = Validator.Money((decimal)s["FeesBdt"], "BDT");
            lblEscrow.Text = Validator.Money((decimal)s["EscrowBdt"], "BDT");
            lblTrades.Text = s["CompletedTrades"].ToString();
            lblToApprove.Text = s["TradesToApprove"].ToString();
            lblWaitingSeller.Text = s["TradesWaitingSeller"].ToString();
            lblDeposits.Text = s["DepositsToApprove"].ToString();
            lblTraders.Text = s["Traders"] + "  (" + s["Frozen"] + ")";

            dgvRecent.DataSource = _admin.GetRecentTrades();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            ((AdminForm)ParentForm).RefreshSidebar();
        }

        private void dgvRecent_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colRecentStatus.Index)
            {
                StatusStyle.Apply(e);
            }
        }
    }
}
