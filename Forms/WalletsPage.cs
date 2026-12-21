using System;
using System.Data;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Wallet balances, with Deposit and Withdraw buttons.</summary>
    public partial class WalletsPage : UserControl
    {
        private readonly WalletRepository _wallets = new WalletRepository();

        public WalletsPage()
        {
            InitializeComponent();
            dgvWallets.AutoGenerateColumns = false;
        }

        private void WalletsPage_Load(object sender, EventArgs e)
        {
            LoadWallets();
        }

        private void LoadWallets()
        {
            string baseCurrency = Session.CurrentUser.BaseCurrency;
            DataTable table = _wallets.GetWallets(Session.CurrentUser.UserId, baseCurrency);
            dgvWallets.DataSource = table;
            colWalletValue.HeaderText = "VALUE (" + baseCurrency + ")";

            // Add up the three summary cards (every wallet converted into my pricing currency).
            decimal total = 0, available = 0, escrow = 0;
            foreach (DataRow row in table.Rows)
            {
                decimal valueInBase = (decimal)row["ValueInBase"];
                decimal walletTotal = (decimal)row["Total"];
                total += valueInBase;
                if (walletTotal > 0)
                {
                    // Split the wallet's value between Available and Escrow in the same proportion.
                    available += valueInBase * (decimal)row["AvailableBalance"] / walletTotal;
                    escrow += valueInBase * (decimal)row["EscrowBalance"] / walletTotal;
                }
            }
            lblTotalValueCaption.Text = "TOTAL VALUE (" + baseCurrency + ")";
            lblTotalValue.Text = Validator.Money(total, baseCurrency);
            lblAvailableValue.Text = Validator.Money(available, baseCurrency);
            lblEscrowValue.Text = Validator.Money(escrow, baseCurrency);
        }

        /// <summary>The currency of the selected row, or the pricing currency if nothing is selected.</summary>
        private string SelectedCurrency()
        {
            if (dgvWallets.CurrentRow == null)
            {
                return Session.CurrentUser.BaseCurrency;
            }
            return (string)dgvWallets.CurrentRow.Cells[colWalletCode.Index].Value;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            using (DepositForm deposit = new DepositForm(SelectedCurrency()))
            {
                if (deposit.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show("Deposit request sent. Your wallet is credited after an admin approves it.",
                                    "Deposit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            using (WithdrawForm withdraw = new WithdrawForm(SelectedCurrency()))
            {
                if (withdraw.ShowDialog(this) == DialogResult.OK)
                {
                    LoadWallets();
                    ((TraderForm)ParentForm).RefreshSidebar();
                }
            }
        }
    }
}
