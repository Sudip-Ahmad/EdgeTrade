using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Trader sign-up. The chosen BaseCurrency (cmbBaseCurrency) becomes the user's marketplace
    /// pricing currency; a zero-balance wallet is created for every active currency.
    /// </summary>
    public partial class RegisterForm : ModalBase
    {
        private readonly UserRepository _users = new UserRepository();
        private readonly ThemedTextBox _fullName;
        private readonly ThemedTextBox _username;
        private readonly ThemedTextBox _email;
        private readonly ThemedTextBox _phone;
        private readonly ThemedDropDown cmbBaseCurrency;
        private readonly TextBlock _baseHint;
        private readonly ThemedTextBox _password;
        private readonly ThemedTextBox _confirm;
        private readonly FlatButton _submit;

        public RegisterForm()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Width = Theme.S(560);
            SetTitle("Create your EdgeTrade account", Theme.Glyph.User, Theme.Violet);

            RowPanel brand = new RowPanel();
            brand.CenterVertically = true;
            brand.Gap = Theme.S(14);
            LogoBox logo = new LogoBox();
            logo.Size = new Size(Theme.S(48), Theme.S(48));
            brand.AddFixed(logo);
            StackPanel intro = new StackPanel();
            intro.Gap = Theme.S(2);
            intro.AddRange(
                new TextBlock("Trade 60 currencies peer-to-peer", Theme.UiSemibold(10.5f), Theme.Text),
                new TextBlock("Escrow-protected trades, priced against live interbank rates.", Theme.Ui(8.75f), Theme.Muted));
            brand.Add(intro, 1f);

            _fullName = Input("e.g. Nadia Islam", false);
            _username = Input("3–30 letters, digits, _ or .", false);
            _username.MaxLength = 30;
            _email = Input("you@example.com", false);
            _phone = Input("+8801XXXXXXXXX (optional)", false);

            cmbBaseCurrency = new ThemedDropDown();
            cmbBaseCurrency.ShowSubText = true;
            cmbBaseCurrency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, null), User.DefaultBaseCurrency);
            cmbBaseCurrency.SelectionChanged += delegate { UpdateHint(); };
            _baseHint = new TextBlock(string.Empty, Theme.Ui(8.5f), Theme.Muted);

            _password = Input("At least " + Validator.MinPasswordLength + " characters", true);
            _password.SuffixText = "Show";
            _password.SuffixClick += delegate { TogglePasswords(); };
            _confirm = Input("Repeat the password", true);

            RowPanel ids = new RowPanel();
            ids.AddWeighted(Ui.Field("Username", _username, null), Ui.Field("Email", _email, null));
            RowPanel contact = new RowPanel();
            contact.AddWeighted(Ui.Field("Phone", _phone, null), Ui.Field("Pricing currency", cmbBaseCurrency, null));
            RowPanel secrets = new RowPanel();
            secrets.AddWeighted(Ui.Field("Password", _password, null), Ui.Field("Confirm password", _confirm, null));

            Body.AddRange(brand, Ui.Divider(), Ui.Field("Full name", _fullName, null), ids, contact, _baseHint, secrets, ErrorBox);

            _submit = AddFooterButton("Create account", ButtonVariant.Primary, btnCreateAccount_Click);
            AddFooterButton("Back to sign in", ButtonVariant.Secondary, btnBackToSignIn_Click);
            AcceptButton = _submit;
            UpdateHint();
        }

        /// <summary>Username of the account just created (valid when DialogResult is OK).</summary>
        public string RegisteredUsername { get; private set; }

        private static ThemedTextBox Input(string placeholder, bool password)
        {
            ThemedTextBox box = new ThemedTextBox();
            box.Placeholder = placeholder;
            box.UseSystemPasswordChar = password;
            return box;
        }

        private void TogglePasswords()
        {
            bool hidden = !_password.UseSystemPasswordChar;
            _password.UseSystemPasswordChar = hidden;
            _confirm.UseSystemPasswordChar = hidden;
            _password.SuffixText = hidden ? "Show" : "Hide";
        }

        private void UpdateHint()
        {
            string code = cmbBaseCurrency.SelectedValue as string ?? User.DefaultBaseCurrency;
            string example = code == "USD" ? "EUR" : "USD";
            decimal rate = LiveRateStore.GetCrossRate(example, code);
            _baseHint.Text = "Marketplace prices, your portfolio and analytics will be shown in " + code
                             + (rate > 0m ? " — e.g. 1 " + example + " = " + Ui.Rate(rate) + " " + code : string.Empty)
                             + ". You can change it later in Settings.";
        }

        private void Submit()
        {
            ClearError();
            if (!Validator.IsValidFullName(_fullName.Text)) { ShowError("Enter your full name."); _fullName.Focus(); return; }
            if (!Validator.IsValidUsername(_username.Text)) { ShowError("Username must be 3–30 letters, digits, '_' or '.'."); _username.Focus(); return; }
            if (!Validator.IsValidEmail(_email.Text)) { ShowError("Enter a valid email address."); _email.Focus(); return; }
            if (!Validator.IsValidPhone(_phone.Text)) { ShowError("Phone must be 7–15 digits with an optional leading +."); _phone.Focus(); return; }
            if (!Validator.IsValidPassword(_password.Text)) { ShowError("Password must be at least " + Validator.MinPasswordLength + " characters."); _password.Focus(); return; }
            if (_password.Text != _confirm.Text) { ShowError("Passwords do not match."); _confirm.Focus(); return; }
            string baseCurrency = cmbBaseCurrency.SelectedValue as string;
            if (baseCurrency == null) { ShowError("Choose your pricing currency."); return; }

            try
            {
                Cursor = Cursors.WaitCursor;
                _users.Register(_fullName.Text, _username.Text, _password.Text, _email.Text, _phone.Text, baseCurrency);
                RegisteredUsername = _username.Text.Trim();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex) { ShowError(ex.Message); }
            catch (ArgumentException ex) { ShowError(ex.Message.Split('\r', '\n')[0]); }
            catch (SqlException ex) { ShowError("Database error: " + ex.Message); }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            Submit();
        }

        private void btnBackToSignIn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
