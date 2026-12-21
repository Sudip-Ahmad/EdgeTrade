using System;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Profile, pricing currency and password.</summary>
    public partial class SettingsPage : UserControl
    {
        private readonly UserRepository _users = new UserRepository();

        public SettingsPage()
        {
            InitializeComponent();
        }

        private void SettingsPage_Load(object sender, EventArgs e)
        {
            User me = Session.CurrentUser;
            lblName.Text = me.FullName;
            lblUsername.Text = "@" + me.Username;
            lblEmail.Text = me.Email;
            lblRole.Text = me.Role + " · " + me.Status;

            cboBaseCurrency.DataSource = new CurrencyRepository().GetCurrencies();
            cboBaseCurrency.DisplayMember = "CurrencyCode";
            cboBaseCurrency.ValueMember = "CurrencyCode";
            cboBaseCurrency.SelectedValue = me.BaseCurrency;
        }

        private void btnUseThisCurrency_Click(object sender, EventArgs e)
        {
            string currency = (string)cboBaseCurrency.SelectedValue;
            _users.ChangeBaseCurrency(Session.CurrentUser.UserId, currency);
            Session.CurrentUser.ChangeBaseCurrency(currency);
            ((TraderForm)ParentForm).RefreshSidebar();
            MessageBox.Show("Prices and totals are now shown in " + currency + ".", "Pricing currency",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!Validator.IsValidPassword(txtNewPassword.Text))
            {
                MessageBox.Show("The new password must be at least 4 characters.", "Change password");
                return;
            }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("The two new passwords do not match.", "Change password");
                return;
            }

            if (_users.ChangePassword(Session.CurrentUser.UserId, txtCurrentPassword.Text, txtNewPassword.Text))
            {
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
                MessageBox.Show("Your password was changed.", "Change password", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Your current password is wrong.", "Change password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
