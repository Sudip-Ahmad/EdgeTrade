using System;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Every trade, deposit and withdrawal of the signed-in trader.</summary>
    public partial class HistoryPage : UserControl
    {
        public HistoryPage()
        {
            InitializeComponent();
            dgvHistory.AutoGenerateColumns = false;
        }

        private void HistoryPage_Load(object sender, EventArgs e)
        {
            dgvHistory.DataSource = new WalletRepository().GetHistory(Session.CurrentUser.UserId);
        }

        private void dgvHistory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colHistoryStatus.Index)
            {
                StatusStyle.Apply(e);
            }
        }
    }
}
