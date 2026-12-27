using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _users = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
            dgvRates.AutoGenerateColumns = false;
        }

        private async void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (Rates.LastUpdated == DateTime.MinValue)
                {
                    await Rates.RefreshAsync();   // the splash screen normally did this already
                }
                dgvRates.DataSource = new CurrencyRepository().GetCurrencies();
                lblRatesStatus.Text = Rates.IsLive ? "● · LIVE" : "● OFFLINE · saved rates";
                lblRatesStatus.ForeColor = Rates.IsLive ? AppColors.Buy : AppColors.Offline;
            }
            catch (SqlException)
            {
                lblRatesStatus.Text = "Database not found";
                lblRatesStatus.ForeColor = AppColors.Sell;
                lblError.Text = "Cannot reach EdgeTradeDB. Run setup.sql first.";
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblError.ForeColor = AppColors.Sell;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // 1. Check the boxes are filled in.
            if (Validator.IsBlank(username) || Validator.IsBlank(password))
            {
                lblError.Text = "Enter your username and password.";
                return;
            }

            // 2. Ask the database (the query uses @Username, so it is safe from SQL injection).
            User user;
            try
            {
                user = _users.Login(username, password);
            }
            catch (SqlException)
            {
                lblError.Text = "Cannot reach the database. Run setup.sql first.";
                return;
            }

            // 3. Same message for "no such user" and "wrong password", so nobody can guess usernames.
            if (user == null)
            {
                lblError.Text = "Wrong username or password.";
                return;
            }
            if (user.Status == "Frozen")
            {
                lblError.Text = "This account has been frozen by an admin.";
                return;
            }

            // 4. Open the right window. CreateDashboard() gives a TraderForm or an AdminForm (polymorphism).
            Session.Start(user);
            txtPassword.Clear();
            Hide();
            using (Form dashboard = user.CreateDashboard())
            {
                dashboard.ShowDialog();
            }
            Session.End();
            Show();
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm register = new RegisterForm())
            {
                if (register.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = register.NewUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    lblError.ForeColor = AppColors.Buy;
                    lblError.Text = "Account created. You can sign in now.";
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
