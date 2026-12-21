using System;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>All accounts. Select a trader, then Freeze or Unfreeze.</summary>
    public partial class UsersPage : UserControl
    {
        private readonly AdminRepository _admin = new AdminRepository();

        public UsersPage()
        {
            InitializeComponent();
            dgvUsers.AutoGenerateColumns = false;
        }

        private void UsersPage_Load(object sender, EventArgs e)
        {
            dgvUsers.DataSource = _admin.GetUsers();
        }

        private void btnFreeze_Click(object sender, EventArgs e)
        {
            ChangeStatus("Frozen");
        }

        private void btnUnfreeze_Click(object sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void ChangeStatus(string newStatus)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Select a user first.", "Users");
                return;
            }
            if ((string)dgvUsers.CurrentRow.Cells[colUserRole.Index].Value == "Admin")
            {
                MessageBox.Show("Admin accounts cannot be frozen.", "Users");
                return;
            }

            int userId = (int)dgvUsers.CurrentRow.Cells[colUserId.Index].Value;
            _admin.SetUserStatus(userId, newStatus);
            dgvUsers.DataSource = _admin.GetUsers();
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colUserStatus.Index)
            {
                StatusStyle.Apply(e);
            }
        }
    }
}
