using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Trader sign-up. The chosen BaseCurrency (cmbBaseCurrency) becomes the user's
    /// marketplace pricing currency; a zero-balance wallet is created for every
    /// active currency.
    /// </summary>
    public partial class RegisterForm : Form
    {
        private readonly UserRepository _users = new UserRepository();
        private readonly WalletRepository _wallets = new WalletRepository();

        public RegisterForm()
        {
            InitializeComponent();
            foreach (Control input in new Control[] { txtFullName, txtUsername, txtEmail, txtPhone, txtPassword, txtConfirm, cmbBaseCurrency })
            {
                Theme.StyleInput(input);
            }
            Theme.StylePrimaryButton(btnRegister);
            Theme.StyleSecondaryButton(btnCancel);
        }

        /// <summary>Username of the account just created (valid when DialogResult is OK).</summary>
        public string RegisteredUsername { get; private set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode)
            {
                return;
            }

            try
            {
                foreach (DataRow row in _wallets.GetActiveCurrencies().Rows)
                {
                    cmbBaseCurrency.Items.Add(DbHelper.GetString(row, "CurrencyCode"));
                }
            }
            catch (SqlException ex)
            {
                ShowError("Cannot reach the database: " + ex.Message);
                btnRegister.Enabled = false;
                return;
            }

            cmbBaseCurrency.SelectedItem = cmbBaseCurrency.Items.Contains(User.DefaultBaseCurrency)
                ? (object)User.DefaultBaseCurrency
                : (cmbBaseCurrency.Items.Count > 0 ? cmbBaseCurrency.Items[0] : null);
        }

        private void cmbBaseCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            string code = cmbBaseCurrency.SelectedItem as string;
            if (code == null)
            {
                lblBaseHint.Text = string.Empty;
                return;
            }

            string example = code == "USD" ? "EUR" : "USD";
            decimal rate = LiveRateStore.GetCrossRate(example, code);
            lblBaseHint.Text = "Marketplace prices will be shown in " + code
                               + (rate > 0m ? "  ·  e.g. 1 " + example + " = " + CurrencyConverter.FormatRate(rate) + " " + code : string.Empty)
                               + ".";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            ShowError(string.Empty);

            if (!Validator.IsValidFullName(txtFullName.Text))
            {
                ShowError("Enter your full name.");
                txtFullName.Focus();
                return;
            }
            if (!Validator.IsValidUsername(txtUsername.Text))
            {
                ShowError("Username must be 3–30 letters, digits, '_' or '.'.");
                txtUsername.Focus();
                return;
            }
            if (!Validator.IsValidEmail(txtEmail.Text))
            {
                ShowError("Enter a valid email address.");
                txtEmail.Focus();
                return;
            }
            if (!Validator.IsValidPhone(txtPhone.Text))
            {
                ShowError("Phone must be 7–15 digits (optional leading +).");
                txtPhone.Focus();
                return;
            }
            if (!Validator.IsValidPassword(txtPassword.Text))
            {
                ShowError("Password must be at least " + Validator.MinPasswordLength + " characters.");
                txtPassword.Focus();
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                ShowError("Passwords do not match.");
                txtConfirm.Focus();
                txtConfirm.SelectAll();
                return;
            }
            string baseCurrency = cmbBaseCurrency.SelectedItem as string;
            if (baseCurrency == null)
            {
                ShowError("Choose your base (pricing) currency.");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                _users.Register(txtFullName.Text, txtUsername.Text, txtPassword.Text, txtEmail.Text, txtPhone.Text, baseCurrency);
            }
            catch (InvalidOperationException ex)
            {
                // Duplicate username / email or inactive currency.
                ShowError(ex.Message);
                return;
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message.Split('\r', '\n')[0]);
                return;
            }
            catch (SqlException ex)
            {
                ShowError("Database error: " + ex.Message);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            RegisteredUsername = txtUsername.Text.Trim();
            MessageBox.Show(this, "Account created. You can now log in as " + RegisteredUsername + ".",
                "Welcome to EdgeTrade", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirm.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
        }
    }
}
