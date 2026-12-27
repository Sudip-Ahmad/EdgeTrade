using System;
using System.Windows.Forms;
using EdgeTrade.Data;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository _users = new UserRepository();

        /// <summary>The username that was created, so the sign-in screen can fill it in.</summary>
        public string NewUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            cboBaseCurrency.DataSource = new CurrencyRepository().GetCurrencies();
            cboBaseCurrency.DisplayMember = "CurrencyCode";
            cboBaseCurrency.ValueMember = "CurrencyCode";
            cboBaseCurrency.SelectedValue = "BDT";
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            // Validation: stop at the first problem and say what is wrong.
            if (Validator.IsBlank(fullName)) { ShowError("Enter your full name.", txtFullName); return; }
            if (!Validator.IsValidUsername(username)) { ShowError("Username must be 3-30 letters, numbers, _ or .", txtUsername); return; }
            if (!Validator.IsValidEmail(email)) { ShowError("Enter a valid email address.", txtEmail); return; }
            if (!Validator.IsValidPassword(password)) { ShowError("Password must be at least 4 characters.", txtPassword); return; }
            if (password != txtConfirmPassword.Text) { ShowError("The two passwords do not match.", txtConfirmPassword); return; }
            if (_users.UsernameExists(username)) { ShowError("That username is already taken.", txtUsername); return; }
            if (_users.EmailExists(email)) { ShowError("An account with that email already exists.", txtEmail); return; }

            _users.Register(fullName, username, email, password, (string)cboBaseCurrency.SelectedValue);
            NewUsername = username;
            DialogResult = DialogResult.OK;
        }

        private void btnBackToSignIn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ShowError(string message, Control field)
        {
            lblError.Text = message;
            field.Focus();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
