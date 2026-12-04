using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Split-screen sign-in: brand panel with live reference rates on the left, credentials
    /// card on the right. Opens the role-specific dashboard via <see cref="User.CreateDashboard"/>
    /// and returns here on logout.
    /// </summary>
    public partial class LoginForm : Form
    {
        /// <summary>DialogResult a dashboard returns when the user clicks Logout (vs. closing the app).</summary>
        public const DialogResult LogoutResult = DialogResult.Retry;

        private static readonly string[] TickerCodes = { "USD", "EUR", "GBP", "SAR", "AED", "INR", "MYR", "SGD" };

        private readonly UserRepository _users = new UserRepository();
        private readonly ThemedTextBox _username;
        private readonly ThemedTextBox _password;
        private readonly FlatButton _signIn;
        private readonly StatusPill _apiPill;
        private readonly WrapGrid _rateTiles;
        private readonly Dictionary<string, decimal> _yesterday = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private RoundedPanel _errorBox;
        private TextBlock _errorText;

        public LoginForm()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.BodyFont;
            Text = "EdgeTrade — Sign in";
            BackColor = Theme.Background;
            ClientSize = new Size(Theme.S(1180), Theme.S(720));
            MinimumSize = new Size(Theme.S(980), Theme.S(660));
            StartPosition = FormStartPosition.CenterScreen;
            Theme.ApplyWindowChrome(this);

            // ---------------- Left brand panel ----------------
            BrandPanel brand = new BrandPanel();
            brand.Dock = DockStyle.Left;
            brand.Width = Theme.S(620);
            brand.Padding = Theme.S(56, 48, 56, 36);

            StackPanel left = new StackPanel();
            left.Gap = Theme.S(18);

            RowPanel logoRow = new RowPanel();
            logoRow.CenterVertically = true;
            logoRow.Gap = Theme.S(14);
            LogoBox logo = new LogoBox();
            logo.Size = new Size(Theme.S(58), Theme.S(58));
            logoRow.AddFixed(logo);
            StackPanel wordmark = new StackPanel();
            wordmark.Gap = Theme.S(0);
            wordmark.AddRange(new TextBlock("EdgeTrade", Theme.DisplayBold(17f), Theme.Text),
                new TextBlock("P2P multi-currency escrow exchange", Theme.Ui(8.75f), Theme.Muted));
            logoRow.Add(wordmark, 1f);

            TextBlock headline1 = new TextBlock("Trade global currencies directly,", Theme.DisplayBold(20f), Theme.Text);
            TextBlock headline2 = new TextBlock("with escrow protection.", Theme.DisplayBold(20f), Theme.Violet);
            StackPanel headline = new StackPanel();
            headline.Gap = 0;
            headline.AddRange(headline1, headline2);

            TextBlock description = new TextBlock(
                "Set your own exchange rates within ±5% of live interbank rates, lock funds in automated escrow and settle P2P trades instantly across 60 currencies.",
                Theme.Ui(10.5f), Theme.TextSoft);

            // Live reference rates card
            RoundedPanel ratesCard = new RoundedPanel();
            ratesCard.AutoHeight = true;
            ratesCard.FillColor = Theme.Blend(Theme.Panel, Theme.Background, 0.25);
            ratesCard.BorderColor = Theme.Border;
            StackPanel ratesStack = new StackPanel();
            ratesStack.Gap = Theme.S(14);
            RowPanel ratesHeader = new RowPanel();
            ratesHeader.CenterVertically = true;
            TextBlock ratesTitle = new TextBlock("Live reference rates (BDT)", Theme.UiSemibold(9.5f), Theme.Text);
            ratesTitle.SingleLine = true;
            ratesHeader.Add(ratesTitle, 1f);
            _apiPill = new StatusPill();
            _apiPill.SetStatus("LOADING", Theme.Amber);
            ratesHeader.AddFixed(_apiPill);
            ratesHeader.RowHeight = Theme.S(28);
            _rateTiles = new WrapGrid();
            _rateTiles.MinTileWidth = Theme.S(104);
            _rateTiles.MaxColumns = 4;
            _rateTiles.Gap = Theme.S(10);
            _rateTiles.TileHeight = Theme.S(70);
            ratesStack.AddRange(ratesHeader, _rateTiles);
            ratesCard.Controls.Add(ratesStack);

            TextBlock footer = new TextBlock("60 currencies  ·  Rates by open.er-api.com  ·  Escrow-settled trades", Theme.Ui(8.5f), Theme.Faint);

            left.AddRange(logoRow, Ui.Spacer(Theme.S(18)), headline, description, ratesCard, footer);
            brand.Controls.Add(left);
            brand.Resize += delegate
            {
                left.SetBounds(brand.Padding.Left, brand.Padding.Top, brand.ClientSize.Width - brand.Padding.Horizontal,
                    left.GetDesiredHeight(brand.ClientSize.Width - brand.Padding.Horizontal));
            };

            // ---------------- Right sign-in card ----------------
            Panel right = new Panel();
            right.Dock = DockStyle.Fill;
            right.BackColor = Theme.Background;

            RoundedPanel card = new RoundedPanel();
            card.AutoHeight = true;
            card.Width = Theme.S(430);
            card.FillColor = Theme.Panel;
            card.BorderColor = Theme.Border;
            card.Radius = 18;
            card.Padding = Theme.S(32, 30, 32, 30);

            StackPanel form = new StackPanel();
            form.Gap = Theme.S(16);

            _username = new ThemedTextBox();
            _username.Glyph = Theme.Glyph.User;
            _username.Placeholder = "Username";
            _username.MaxLength = 30;
            _password = new ThemedTextBox();
            _password.Glyph = Theme.Glyph.Lock;
            _password.Placeholder = "Password";
            _password.UseSystemPasswordChar = true;
            _password.SuffixText = "Show";
            _password.SuffixClick += delegate
            {
                _password.UseSystemPasswordChar = !_password.UseSystemPasswordChar;
                _password.SuffixText = _password.UseSystemPasswordChar ? "Show" : "Hide";
            };

            _signIn = Ui.Button("Sign in", ButtonVariant.Primary, null, btnSignIn_Click);
            _signIn.Height = Theme.S(44);
            _errorBox = Ui.Callout(string.Empty, Theme.Sell, out _errorText);
            _errorBox.Visible = false;

            RowPanel registerRow = new RowPanel();
            registerRow.CenterVertically = true;
            TextBlock newHere = new TextBlock("New to EdgeTrade?", Theme.Ui(9.25f), Theme.Muted);
            newHere.SingleLine = true;
            registerRow.Add(newHere, 1f);
            FlatButton register = Ui.Button("Create an account", ButtonVariant.Link, null, lnkCreateAccount_Click);
            registerRow.AddFixed(register);

            form.AddRange(
                new TextBlock("Welcome back", Theme.Display(17f), Theme.Text),
                new TextBlock("Sign in to trade, manage your wallets and track live rates.", Theme.Ui(9.25f), Theme.Muted),
                Ui.Spacer(Theme.S(2)),
                Ui.Field("Username", _username, null),
                Ui.Field("Password", _password, null),
                _errorBox,
                _signIn,
                Ui.Divider(),
                registerRow);
            card.Controls.Add(form);
            right.Controls.Add(card);
            right.Resize += delegate { CenterCard(right, card); };
            form.SizeChanged += delegate { CenterCard(right, card); };

            Controls.Add(right);
            Controls.Add(brand);
            AcceptButton = _signIn;
        }

        private static void CenterCard(Panel host, RoundedPanel card)
        {
            int height = card.GetDesiredHeight(card.Width);
            card.SetBounds((host.ClientSize.Width - card.Width) / 2, Math.Max(Theme.S(20), (host.ClientSize.Height - height) / 2), card.Width, height);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LiveRateStore.RatesUpdated += Rates_Updated;
            LoadYesterday();
            RenderRates();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _username.Focus();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            LiveRateStore.RatesUpdated -= Rates_Updated;
            base.OnFormClosed(e);
        }

        private void Rates_Updated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(RenderRates));
            }
        }

        private void LoadYesterday()
        {
            try
            {
                Dictionary<string, SortedDictionary<DateTime, decimal>> history = new RateHistoryRepository().GetRateHistoryToBdt(2);
                foreach (KeyValuePair<string, SortedDictionary<DateTime, decimal>> pair in history)
                {
                    decimal value;
                    if (pair.Value.TryGetValue(DateTime.Today.AddDays(-1), out value))
                    {
                        _yesterday[pair.Key] = value;
                    }
                }
            }
            catch (Exception)
            {
                // Changes are optional decoration.
            }
        }

        private void RenderRates()
        {
            _apiPill.SetStatus(LiveRateStore.IsLiveApiConnected ? "open.er-api.com · LIVE" : "OFFLINE CACHE",
                LiveRateStore.IsLiveApiConnected ? Theme.Buy : Theme.Amber);
            _rateTiles.SuspendLayout();
            _rateTiles.Controls.Clear();
            foreach (string code in TickerCodes)
            {
                decimal rate = LiveRateStore.GetCrossRate(code, "BDT");
                if (rate <= 0m)
                {
                    continue;
                }
                decimal before;
                decimal change = _yesterday.TryGetValue(code, out before) && before > 0m
                    ? CurrencyConverter.DeviationPercent(rate, before) : 0m;
                _rateTiles.Controls.Add(new RateTile(code, rate, change));
            }
            _rateTiles.ResumeLayout(true);
            _rateTiles.Parent.PerformLayout();
        }

        private void ShowError(string message)
        {
            _errorText.Text = message ?? string.Empty;
            _errorBox.Visible = !string.IsNullOrEmpty(message);
        }

        private void OpenRegister()
        {
            ShowError(null);
            using (RegisterForm register = new RegisterForm())
            {
                if (register.ShowModal(this) == DialogResult.OK)
                {
                    _username.Text = register.RegisteredUsername;
                    _password.Text = string.Empty;
                    _password.Focus();
                    Toaster.Show(this, "Account created — sign in as @" + register.RegisteredUsername + ".", ToastKind.Success);
                }
            }
        }

        private async void SignIn()
        {
            ShowError(null);
            if (!Validator.IsRequired(_username.Text) || string.IsNullOrEmpty(_password.Text))
            {
                ShowError("Enter your username and password.");
                return;
            }

            string username = _username.Text;
            string password = _password.Text;
            User user;
            _signIn.Enabled = false;
            _signIn.Text = "Signing in…";
            try
            {
                user = await Task.Run(() => _users.Login(username, password));
            }
            catch (SqlException ex)
            {
                ShowError("Cannot reach the database. Make sure LocalDB is running and setup.sql has been run. (" + ex.Message + ")");
                return;
            }
            finally
            {
                _signIn.Enabled = true;
                _signIn.Text = "Sign in";
            }

            if (user == null)
            {
                ShowError("Invalid username or password.");
                _password.SelectAll();
                _password.Focus();
                return;
            }
            if (!user.IsActive)
            {
                ShowError(user.Status == User.StatusSuspended
                    ? "This account has been frozen by an administrator. Contact support."
                    : "Your account is " + user.Status.ToLowerInvariant() + ". Contact an administrator.");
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
                _password.Text = string.Empty;
                RenderRates();
                Show();
                Activate();
                _password.Focus();
            }
            else
            {
                Close();
            }
        }

        // -----------------------------------------------------------------

        /// <summary>Gradient brand panel with a soft violet glow.</summary>
        private sealed class BrandPanel : Panel
        {
            public BrandPanel()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Theme.Chrome;
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                Rectangle r = ClientRectangle;
                using (LinearGradientBrush bg = new LinearGradientBrush(r, Theme.Blend(Theme.Panel, Theme.DeepPurple, 0.35), Theme.Chrome, 60f))
                {
                    g.FillRectangle(bg, r);
                }
                using (GraphicsPath glow = new GraphicsPath())
                {
                    glow.AddEllipse(r.Width - Theme.S(380), -Theme.S(160), Theme.S(560), Theme.S(480));
                    using (PathGradientBrush brush = new PathGradientBrush(glow))
                    {
                        brush.CenterColor = Color.FromArgb(60, Theme.Violet);
                        brush.SurroundColors = new[] { Color.FromArgb(0, Theme.Violet) };
                        g.FillPath(brush, glow);
                    }
                }
                using (GraphicsPath glow2 = new GraphicsPath())
                {
                    glow2.AddEllipse(-Theme.S(200), r.Height - Theme.S(260), Theme.S(480), Theme.S(420));
                    using (PathGradientBrush brush = new PathGradientBrush(glow2))
                    {
                        brush.CenterColor = Color.FromArgb(45, Theme.Magenta);
                        brush.SurroundColors = new[] { Color.FromArgb(0, Theme.Magenta) };
                        g.FillPath(brush, glow2);
                    }
                }
                using (Pen edge = new Pen(Theme.BorderSoft))
                {
                    g.DrawLine(edge, r.Right - 1, 0, r.Right - 1, r.Bottom);
                }
            }
        }

        /// <summary>One currency tile in the live rates card.</summary>
        private sealed class RateTile : PaintedControl
        {
            private readonly string _code;
            private readonly decimal _rate;
            private readonly decimal _change;

            public RateTile(string code, decimal rate, decimal change)
            {
                _code = code;
                _rate = rate;
                _change = change;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                Color surface = Surface;
                RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                Theme.FillRounded(g, rect, Theme.S(10f), Theme.Blend(surface, Theme.Violet, 0.08));
                Theme.DrawRounded(g, rect, Theme.S(10f), Theme.BorderSoft, 1f);
                int pad = Theme.S(12);
                Theme.DrawText(g, _code, Theme.UiSemibold(9f), new Rectangle(pad, Theme.S(9), Width, Theme.S(18)), Theme.Lavender, TextFormatFlags.Left);
                Color changeColor = _change > 0m ? Theme.Buy : _change < 0m ? Theme.Sell : Theme.Muted;
                Theme.DrawText(g, (_change >= 0m ? "+" : string.Empty) + _change.ToString("0.00") + "%", Theme.Mono(7.75f),
                    new Rectangle(0, Theme.S(10), Width - pad, Theme.S(18)), changeColor, TextFormatFlags.Right);
                Theme.DrawText(g, "৳ " + Ui.Rate(_rate), Theme.MonoSemibold(11f), new Rectangle(pad, Theme.S(32), Width - pad, Theme.S(26)),
                    Theme.Text, TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            SignIn();
        }

        private void lnkCreateAccount_Click(object sender, EventArgs e)
        {
            OpenRegister();
        }
    }
}
