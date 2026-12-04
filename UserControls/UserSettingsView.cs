using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>Profile, marketplace pricing currency (BaseCurrency) and password.</summary>
    public partial class UserSettingsView : ViewBase
    {
        private readonly UserRepository _users = new UserRepository();
        private readonly ThemedTextBox _fullName;
        private readonly ThemedTextBox _email;
        private readonly ThemedTextBox _phone;
        private readonly ThemedDropDown _baseCurrency;
        private readonly TextBlock _baseHint;
        private readonly ThemedTextBox _current;
        private readonly ThemedTextBox _new;
        private readonly ThemedTextBox _confirm;
        private readonly TextBlock _accountInfo;

        public UserSettingsView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Settings";

            RoundedPanel header = Ui.HeaderCard("Settings", "Manage your profile, the currency the marketplace is priced in, and your password.", null);

            _fullName = new ThemedTextBox();
            _email = new ThemedTextBox();
            _phone = new ThemedTextBox();
            _phone.Placeholder = "Optional";
            RowPanel contact = new RowPanel();
            contact.AddWeighted(Ui.Field("Email", _email, null), Ui.Field("Phone", _phone, null));
            FlatButton saveProfile = Ui.Button("Save profile", ButtonVariant.Primary, Theme.Glyph.Check, btnSaveProfile_Click);
            RowPanel profileActions = new RowPanel();
            profileActions.Add(Ui.Flex(), 1f);
            profileActions.AddFixed(saveProfile);
            profileActions.RowHeight = saveProfile.Height;
            RoundedPanel profile = Ui.Card(
                new TextBlock("Profile", Theme.UiSemibold(11f), Theme.Text),
                Ui.Field("Full name", _fullName, null), contact, profileActions);

            _baseCurrency = new ThemedDropDown();
            _baseCurrency.ShowSubText = true;
            _baseCurrency.SelectionChanged += delegate { UpdateHint(); };
            _baseHint = new TextBlock(string.Empty, Theme.Ui(9f), Theme.Muted);
            FlatButton saveCurrency = Ui.Button("Use this currency", ButtonVariant.Primary, Theme.Glyph.Globe, btnUseThisCurrency_Click);
            RowPanel currencyActions = new RowPanel();
            currencyActions.Add(Ui.Flex(), 1f);
            currencyActions.AddFixed(saveCurrency);
            currencyActions.RowHeight = saveCurrency.Height;
            RoundedPanel pricing = Ui.Card(
                new TextBlock("Pricing currency", Theme.UiSemibold(11f), Theme.Text),
                new TextBlock("The marketplace order book, your portfolio value and analytics are all priced in this currency.", Theme.Ui(9f), Theme.Muted),
                Ui.Field("Price everything in", _baseCurrency, null), _baseHint, currencyActions);

            _current = Password("Current password");
            _new = Password("At least " + Validator.MinPasswordLength + " characters");
            _confirm = Password("Repeat the new password");
            RowPanel newRow = new RowPanel();
            newRow.AddWeighted(Ui.Field("New password", _new, null), Ui.Field("Confirm new password", _confirm, null));
            FlatButton change = Ui.Button("Change password", ButtonVariant.Secondary, Theme.Glyph.Lock, btnChangePassword_Click);
            RowPanel passwordActions = new RowPanel();
            passwordActions.Add(Ui.Flex(), 1f);
            passwordActions.AddFixed(change);
            passwordActions.RowHeight = change.Height;
            RoundedPanel security = Ui.Card(
                new TextBlock("Password", Theme.UiSemibold(11f), Theme.Text),
                Ui.Field("Current password", _current, null), newRow, passwordActions);

            _accountInfo = new TextBlock(string.Empty, Theme.Mono(9f), Theme.Muted);
            RoundedPanel account = Ui.Card(new TextBlock("Account", Theme.UiSemibold(11f), Theme.Text), _accountInfo);

            RowPanel top = new RowPanel();
            top.Gap = Theme.S(18);
            top.Add(profile, 1f);
            top.Add(pricing, 1f);
            RowPanel bottom = new RowPanel();
            bottom.Gap = Theme.S(18);
            bottom.Add(security, 1f);
            bottom.Add(account, 1f);

            Page.AddRange(header, top, bottom);
        }

        private static ThemedTextBox Password(string placeholder)
        {
            ThemedTextBox box = new ThemedTextBox();
            box.UseSystemPasswordChar = true;
            box.Placeholder = placeholder;
            return box;
        }

        protected override void LoadData()
        {
            User user = CurrentUser;
            _fullName.Text = user.FullName;
            _email.Text = user.Email;
            _phone.Text = user.Phone ?? string.Empty;
            _baseCurrency.SetItems(Ui.CurrencyItems(CurrencyCatalog.ActiveCodes, CurrencyCatalog.Names, null), user.BaseCurrency);
            UpdateHint();
            _accountInfo.Text = "Username      @" + user.Username + "\r\n"
                                + "Role          " + user.Role + "\r\n"
                                + "Status        " + user.Status + "\r\n"
                                + "Member since  " + user.CreatedAt.ToString("dd MMM yyyy", CultureInfo.InvariantCulture) + "\r\n"
                                + "Pricing       " + user.BaseCurrency + " · " + CurrencyCatalog.NameOf(user.BaseCurrency);
        }

        private void UpdateHint()
        {
            string code = _baseCurrency.SelectedValue as string ?? CurrentUser.BaseCurrency;
            string example = code == "USD" ? "EUR" : "USD";
            decimal rate = LiveRateStore.GetCrossRate(example, code);
            _baseHint.Text = rate > 0m ? "Example at today's live rate: 1 " + example + " = " + Ui.Rate(rate) + " " + code + "." : string.Empty;
        }

        private void SaveProfile()
        {
            User user = CurrentUser;
            try
            {
                _users.UpdateUserPreferences(user.UserId, _fullName.Text, _email.Text, _phone.Text, user.BaseCurrency);
                Toast("Profile saved.", ToastKind.Success);
                NotifyDataChanged();
            }
            catch (ArgumentException ex) { Toast(ex.Message.Split('\r', '\n')[0], ToastKind.Error); }
            catch (InvalidOperationException ex) { Toast(ex.Message, ToastKind.Error); }
            catch (SqlException ex) { Toast("Could not save: " + ex.Message, ToastKind.Error); }
        }

        private void SaveCurrency()
        {
            User user = CurrentUser;
            string code = _baseCurrency.SelectedValue as string;
            if (code == null || code == user.BaseCurrency)
            {
                Toast("You are already pricing in " + user.BaseCurrency + ".", ToastKind.Info);
                return;
            }
            try
            {
                _users.UpdateUserPreferences(user.UserId, user.FullName, user.Email, user.Phone, code);
                AuditRepository.Log("Changed pricing currency to " + code, AuditRepository.LevelInfo);
                Toast("Everything is now priced in " + code + ".", ToastKind.Success);
                NotifyDataChanged();
                if (Shell != null)
                {
                    LiveRateStore.RefreshAsync();
                }
            }
            catch (InvalidOperationException ex) { Toast(ex.Message, ToastKind.Error); }
            catch (SqlException ex) { Toast("Could not save: " + ex.Message, ToastKind.Error); }
        }

        private void ChangePassword()
        {
            if (_new.Text != _confirm.Text)
            {
                Toast("The new passwords do not match.", ToastKind.Error);
                return;
            }
            try
            {
                _users.ChangePassword(CurrentUser.UserId, _current.Text, _new.Text);
                _current.Text = _new.Text = _confirm.Text = string.Empty;
                AuditRepository.Log("Changed account password", AuditRepository.LevelInfo);
                Toast("Password changed.", ToastKind.Success);
            }
            catch (UnauthorizedAccessException ex) { Toast(ex.Message, ToastKind.Error); }
            catch (ArgumentException ex) { Toast(ex.Message.Split('\r', '\n')[0], ToastKind.Error); }
            catch (SqlException ex) { Toast("Could not change the password: " + ex.Message, ToastKind.Error); }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            SaveProfile();
        }

        private void btnUseThisCurrency_Click(object sender, EventArgs e)
        {
            SaveCurrency();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePassword();
        }
    }
}
