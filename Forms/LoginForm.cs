using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Sign-in screen. Opens the role-specific dashboard via the polymorphic
    /// <see cref="User.CreateDashboard"/> and returns here on logout.
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>DialogResult a dashboard returns when the user clicks Logout (vs. closing the app).</summary>
        public const DialogResult LogoutResult = DialogResult.Retry;

        private readonly UserRepository _users = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            Theme.StyleInput(txtUsername);
            Theme.StyleInput(txtPassword);
            Theme.StylePrimaryButton(btnLogin);
            UpdateRateStatus();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LiveRateStore.RatesUpdated += LiveRateStore_RatesUpdated;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LiveRateStore.RatesUpdated -= LiveRateStore_RatesUpdated;
            base.OnFormClosed(e);
        }

        private void LiveRateStore_RatesUpdated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(UpdateRateStatus));
            }
        }

        private void UpdateRateStatus()
        {
            if (!LiveRateStore.HasRates)
            {
                Theme.ApplyApiStatusPill(lblRateStatus, false, "RATES LOADING");
                return;
            }
            Theme.ApplyApiStatusPill(lblRateStatus, LiveRateStore.IsLiveApiConnected,
                LiveRateStore.StatusText + "   1 USD = " + CurrencyConverter.FormatRate(LiveRateStore.GetCrossRate("USD", "BDT")) + " BDT");
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            lblError.Text = string.Empty;
            using (RegisterForm register = new RegisterForm())
            {
                if (register.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = register.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            if (!Validator.IsRequired(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                lblError.Text = "Enter your username and password.";
                return;
            }

            User user;
            try
            {
                Cursor = Cursors.WaitCursor;
                user = _users.Login(txtUsername.Text, txtPassword.Text);
            }
            catch (SqlException ex)
            {
                lblError.Text = "Cannot reach the database. Run setup.sql on (localdb)\\MSSQLLocalDB. (" + ex.Message + ")";
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (user == null)
            {
                lblError.Text = "Invalid username or password.";
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }
            if (!user.IsActive)
            {
                lblError.Text = "Your account is " + user.Status + ". Contact an administrator.";
                return;
            }

            Session.Start(user);
            Hide();

            DialogResult result;
            using (Form dashboard = user.CreateDashboard())
            {
                result = dashboard.ShowDialog();
            }

            Session.Logout();
            if (result == LogoutResult)
            {
                txtPassword.Clear();
                UpdateRateStatus();
                Show();
                txtPassword.Focus();
            }
            else
            {
                Close();
            }
        }
    }
}
