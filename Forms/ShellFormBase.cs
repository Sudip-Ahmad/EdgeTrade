using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Services;
using EdgeTrade.UserControls;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Shared main window for traders and admins: live-rate ribbon with a scrolling ticker,
    /// sidebar (logo, profile card, navigation with badges, sign out), content host and a
    /// status bar. Rates refresh every 30 seconds.
    /// </summary>
    public partial class ShellFormBase : Form
    {
        private readonly Dictionary<string, NavButton> _navButtons = new Dictionary<string, NavButton>();
        private readonly Dictionary<string, Func<ViewBase>> _factories = new Dictionary<string, Func<ViewBase>>();
        private readonly Dictionary<string, ViewBase> _views = new Dictionary<string, ViewBase>();
        private readonly Dictionary<string, decimal> _previousTicker = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, int> _tickerDirection = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private readonly Panel _sidebar;
        private readonly StackPanel _nav;
        private readonly Panel _content;
        private readonly StatusPill _apiPill;
        private readonly TickerStrip _ticker;
        private readonly TextBlock _updated;
        private readonly FlatButton _refresh;
        private readonly TextBlock _statusLeft;
        private readonly TextBlock _statusRight;
        private readonly TextBlock _profileName;
        private readonly TextBlock _profileHandle;
        private readonly TextBlock _portfolioValue;
        private readonly TextBlock _portfolioCaption;
        private readonly AvatarBox _avatar;
        private readonly Timer _refreshTimer = new Timer();
        private bool _refreshing;
        private string _activeKey;

        /// <summary>Designer-only constructor.</summary>
        public ShellFormBase()
            : this(null)
        {
        }

        protected ShellFormBase(User account)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Account = account;
            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.BodyFont;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            StartPosition = FormStartPosition.CenterScreen;
            Rectangle work = Screen.PrimaryScreen.WorkingArea;
            ClientSize = new Size(Math.Min(Theme.S(1440), work.Width - Theme.S(40)), Math.Min(Theme.S(880), work.Height - Theme.S(60)));
            MinimumSize = new Size(Math.Min(Theme.S(1160), work.Width), Math.Min(Theme.S(700), work.Height));
            Theme.ApplyWindowChrome(this);

            // ---------------- Ribbon ----------------
            Panel ribbon = new Panel();
            ribbon.Dock = DockStyle.Top;
            ribbon.Height = Theme.S(54);
            ribbon.BackColor = Theme.Chrome;
            ribbon.Padding = Theme.S(16, 0, 16, 0);
            ribbon.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.BorderSoft))
                {
                    e.Graphics.DrawLine(pen, 0, ribbon.Height - 1, ribbon.Width, ribbon.Height - 1);
                }
            };
            RowPanel ribbonRow = new RowPanel();
            ribbonRow.Dock = DockStyle.Fill;
            ribbonRow.CenterVertically = true;
            ribbonRow.Gap = Theme.S(14);
            _apiPill = new StatusPill();
            _apiPill.SetStatus("CONNECTING", Theme.Amber);
            _ticker = new TickerStrip();
            _updated = new TextBlock(string.Empty, Theme.Ui(8.5f), Theme.Muted);
            _updated.SingleLine = true;
            _updated.TextAlign = ContentAlignment.MiddleRight;
            _updated.Width = Theme.S(124);
            _refresh = Ui.Button("Refresh", ButtonVariant.Secondary, Theme.Glyph.Refresh, Refresh_Click);
            _refresh.Compact = true;
            _refresh.Width = _refresh.GetPreferredSize(Size.Empty).Width + Theme.S(8);
            ribbonRow.AddFixed(_apiPill);
            ribbonRow.Add(_ticker, 1f);
            ribbonRow.AddFixed(_updated);
            ribbonRow.AddFixed(_refresh);
            ribbonRow.RowHeight = Theme.S(32);
            ribbon.Controls.Add(ribbonRow);

            // ---------------- Status bar ----------------
            Panel status = new Panel();
            status.Dock = DockStyle.Bottom;
            status.Height = Theme.S(30);
            status.BackColor = Theme.Chrome;
            status.Padding = Theme.S(16, 0, 16, 0);
            status.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.BorderSoft))
                {
                    e.Graphics.DrawLine(pen, 0, 0, status.Width, 0);
                }
            };
            RowPanel statusRow = new RowPanel();
            statusRow.Dock = DockStyle.Fill;
            statusRow.CenterVertically = true;
            _statusLeft = new TextBlock(string.Empty, Theme.Ui(8.25f), Theme.Muted);
            _statusLeft.SingleLine = true;
            _statusRight = new TextBlock(string.Empty, Theme.Ui(8.25f), Theme.Muted);
            _statusRight.SingleLine = true;
            _statusRight.TextAlign = ContentAlignment.MiddleRight;
            statusRow.Add(_statusLeft, 1f);
            statusRow.Add(_statusRight, 1f);
            statusRow.RowHeight = Theme.S(20);
            status.Controls.Add(statusRow);

            // ---------------- Sidebar ----------------
            _sidebar = new Panel();
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = Theme.S(272);
            _sidebar.BackColor = Theme.Panel;
            _sidebar.Padding = Theme.S(16, 18, 16, 16);
            _sidebar.Paint += delegate (object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(Theme.BorderSoft))
                {
                    e.Graphics.DrawLine(pen, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
                }
            };

            RowPanel brand = new RowPanel();
            brand.CenterVertically = true;
            brand.Gap = Theme.S(12);
            LogoBox logo = new LogoBox();
            logo.Size = new Size(Theme.S(42), Theme.S(42));
            logo.TileRadius = 10;
            brand.AddFixed(logo);
            StackPanel brandText = new StackPanel();
            brandText.Gap = 0;
            brandText.AddRange(new TextBlock("EdgeTrade", Theme.DisplayBold(13f), Theme.Text),
                new TextBlock(account != null && account.IsAdmin ? "Admin console" : "P2P FX exchange", Theme.Ui(8.25f), Theme.Muted));
            brand.Add(brandText, 1f);

            // Profile card
            RoundedPanel profile = new RoundedPanel();
            profile.AutoHeight = true;
            profile.FillColor = Theme.Background;
            profile.BorderColor = account != null && account.IsAdmin ? Theme.Blend(Theme.Background, Theme.Sell, 0.45) : Theme.Border;
            profile.Padding = Theme.S(14, 12, 14, 12);
            StackPanel profileStack = new StackPanel();
            profileStack.Gap = Theme.S(10);
            RowPanel who = new RowPanel();
            who.CenterVertically = true;
            who.Gap = Theme.S(10);
            _avatar = new AvatarBox(account == null ? "?" : account.FullName);
            _avatar.Size = new Size(Theme.S(38), Theme.S(38));
            who.AddFixed(_avatar);
            StackPanel names = new StackPanel();
            names.Gap = 0;
            _profileName = new TextBlock(account == null ? string.Empty : account.FullName, Theme.UiSemibold(9.75f), Theme.Text);
            _profileName.SingleLine = true;
            _profileHandle = new TextBlock(string.Empty, Theme.Ui(8f), account != null && account.IsAdmin ? Theme.Sell : Theme.Muted);
            _profileHandle.SingleLine = true;
            names.AddRange(_profileName, _profileHandle);
            who.Add(names, 1f);
            StackPanel worth = new StackPanel();
            worth.Gap = Theme.S(2);
            _portfolioCaption = new TextBlock("Est. portfolio", Theme.Ui(8.25f), Theme.Muted);
            _portfolioCaption.SingleLine = true;
            _portfolioValue = new TextBlock("—", Theme.Display(13f), Theme.Gold);
            _portfolioValue.SingleLine = true;
            worth.AddRange(_portfolioCaption, _portfolioValue);
            profileStack.AddRange(who, Ui.Divider(), worth);
            profile.Controls.Add(profileStack);

            _nav = new StackPanel();
            _nav.Gap = Theme.S(4);

            StackPanel top = new StackPanel();
            top.Gap = Theme.S(18);
            top.AddRange(brand, profile, Ui.Caption("Menu"), _nav);

            FlatButton signOut = Ui.Button("Sign out", ButtonVariant.Danger, Theme.Glyph.SignOut, SignOut_Click);
            signOut.Height = Theme.S(40);

            _sidebar.Controls.Add(top);
            _sidebar.Controls.Add(signOut);
            _sidebar.Resize += delegate
            {
                int inner = _sidebar.ClientSize.Width - _sidebar.Padding.Horizontal;
                top.SetBounds(_sidebar.Padding.Left, _sidebar.Padding.Top, inner, top.GetDesiredHeight(inner));
                signOut.SetBounds(_sidebar.Padding.Left, _sidebar.ClientSize.Height - _sidebar.Padding.Bottom - signOut.Height, inner, signOut.Height);
            };

            // ---------------- Content ----------------
            _content = new Panel();
            _content.Dock = DockStyle.Fill;
            _content.BackColor = Theme.Background;

            Controls.Add(_content);
            Controls.Add(_sidebar);
            Controls.Add(status);
            Controls.Add(ribbon);

            Toaster.SetBottomOffset(this, status.Height);
            _refreshTimer.Interval = 30000;
            _refreshTimer.Tick += delegate { RefreshNow(true); };
        }

        protected User Account { get; private set; }

        /// <summary>Pricing currency of the signed-in user.</summary>
        public string PricingCurrency
        {
            get { return Session.CurrentUser != null ? Session.CurrentUser.BaseCurrency : (Account == null ? "BDT" : Account.BaseCurrency); }
        }

        // ---------------------------------------------------------------
        // Navigation
        // ---------------------------------------------------------------

        protected NavButton AddNav(string key, string glyph, string text, Func<ViewBase> factory)
        {
            NavButton button = new NavButton(glyph, text);
            button.Click += delegate { Navigate(key); };
            _navButtons[key] = button;
            _factories[key] = factory;
            _nav.AddRange(button);
            return button;
        }

        protected void SetNavBadge(string key, string badge, Color color)
        {
            NavButton button;
            if (_navButtons.TryGetValue(key, out button))
            {
                button.Badge = badge;
                button.BadgeColor = color;
            }
        }

        /// <summary>Shows the view registered under <paramref name="key"/> (creating it on first use).</summary>
        public void Navigate(string key)
        {
            Func<ViewBase> factory;
            if (!_factories.TryGetValue(key, out factory))
            {
                return;
            }
            ViewBase view;
            if (!_views.TryGetValue(key, out view))
            {
                view = factory();
                view.Shell = this;
                view.Dock = DockStyle.Fill;
                _views[key] = view;
                _content.Controls.Add(view);
            }
            _activeKey = key;
            foreach (KeyValuePair<string, ViewBase> pair in _views)
            {
                pair.Value.Visible = pair.Key == key;
            }
            foreach (KeyValuePair<string, NavButton> pair in _navButtons)
            {
                pair.Value.Active = pair.Key == key;
            }
            view.BringToFront();
            Text = "EdgeTrade — " + view.Title;
            view.Activate();
        }

        public ViewBase ActiveView
        {
            get
            {
                ViewBase view;
                return _activeKey != null && _views.TryGetValue(_activeKey, out view) ? view : null;
            }
        }

        /// <summary>Refreshes every created view (after a trade, approval, etc.).</summary>
        public void RefreshAllViews()
        {
            foreach (ViewBase view in _views.Values)
            {
                view.MarkStale();
            }
            ViewBase active = ActiveView;
            if (active != null)
            {
                active.Activate();
            }
            RefreshChrome();
        }

        // ---------------------------------------------------------------
        // Live rates + chrome
        // ---------------------------------------------------------------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Account == null)
            {
                return;
            }
            _profileHandle.Text = "@" + Account.Username + (Account.IsAdmin ? " · Super admin" : " · Verified trader");
            LiveRateStore.RatesUpdated += Rates_Updated;
            RenderRibbon();
            RefreshChrome();
            _refreshTimer.Start();
            RefreshNow(false);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
            }
            LiveRateStore.RatesUpdated -= Rates_Updated;
            base.OnFormClosed(e);
        }

        private void Rates_Updated(object sender, EventArgs e)
        {
            if (IsHandleCreated && !IsDisposed)
            {
                BeginInvoke(new Action(delegate
                {
                    RenderRibbon();
                    RefreshPortfolio();
                    foreach (ViewBase view in _views.Values)
                    {
                        view.OnRatesUpdated();
                    }
                }));
            }
        }

        private async void RefreshNow(bool force)
        {
            if (_refreshing)
            {
                return;
            }
            _refreshing = true;
            _refresh.Enabled = false;
            try
            {
                if (force)
                {
                    await LiveRateStore.RefreshAsync();
                }
                else
                {
                    await LiveRateStore.RefreshIfStaleAsync(TimeSpan.FromSeconds(30));
                }
                if (!IsDisposed)
                {
                    RenderRibbon();
                    await OnPeriodicRefreshAsync();
                }
            }
            catch (Exception ex)
            {
                _apiPill.SetStatus("OFFLINE CACHE", Theme.Amber);
                Toaster.Show(this, "Rate refresh failed: " + ex.Message, ToastKind.Warning);
            }
            finally
            {
                if (!IsDisposed)
                {
                    _refresh.Enabled = true;
                }
                _refreshing = false;
            }
        }

        /// <summary>Hook for subclasses (watchers, badge counts) after each rate refresh.</summary>
        protected virtual System.Threading.Tasks.Task OnPeriodicRefreshAsync()
        {
            RefreshChrome();
            return System.Threading.Tasks.Task.FromResult(true);
        }

        private void RenderRibbon()
        {
            bool live = LiveRateStore.IsLiveApiConnected;
            _apiPill.SetStatus(live ? "LIVE API" : "OFFLINE CACHE", live ? Theme.Buy : Theme.Amber);
            _updated.Text = "Updated " + LiveRateStore.LastUpdated.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
            _statusRight.Text = (live ? "Rates: open.er-api.com (live)" : "Rates: cached in EdgeTradeDB") + "   ·   EdgeTrade 1.0";

            string pricing = PricingCurrency;
            List<TickerItem> items = new List<TickerItem>();
            foreach (string code in CurrencyCatalog.ActiveCodes)
            {
                if (code == pricing)
                {
                    continue;
                }
                decimal rate = LiveRateStore.GetCrossRate(code, pricing);
                if (rate <= 0m)
                {
                    continue;
                }
                string key = code + "/" + pricing;
                decimal previous;
                if (_previousTicker.TryGetValue(key, out previous) && previous != rate)
                {
                    _tickerDirection[key] = rate > previous ? 1 : -1;
                }
                _previousTicker[key] = rate;
                int direction;
                _tickerDirection.TryGetValue(key, out direction);
                items.Add(new TickerItem(code, Ui.Rate(rate) + " " + pricing, direction));
            }
            _ticker.SetItems(items);
        }

        /// <summary>Updates profile card, status bar and nav badges.</summary>
        public virtual void RefreshChrome()
        {
            if (Account == null)
            {
                return;
            }
            if (Session.CurrentUser != null)
            {
                _profileName.Text = Session.CurrentUser.FullName;
                _avatar.PersonName = Session.CurrentUser.FullName;
                _avatar.Invalidate();
            }
            string error;
            bool db = DbHelper.TestConnection(out error);
            _statusLeft.Text = (db ? "●  Connected to EdgeTradeDB" : "●  Database offline") + "   ·   Signed in as @" + Account.Username
                               + " (" + Account.Role + ")   ·   Pricing in " + PricingCurrency;
            _statusLeft.ForeColor = db ? Theme.Muted : Theme.Sell;
            RefreshPortfolio();
        }

        private void RefreshPortfolio()
        {
            if (Account == null)
            {
                return;
            }
            try
            {
                string pricing = PricingCurrency;
                decimal pricingRate = LiveRateStore.GetRateToBdt(pricing);
                decimal totalBdt = 0m;
                foreach (CurrencyWallet wallet in new WalletRepository().GetWallets(Account.UserId))
                {
                    decimal rate = LiveRateStore.GetRateToBdt(wallet.CurrencyCode);
                    totalBdt += wallet.TotalBalance * rate;
                }
                decimal total = pricingRate > 0m ? totalBdt / pricingRate : 0m;
                _portfolioValue.Text = CurrencyCatalog.SymbolOf(pricing) + " " + Ui.Amount(total);
                _portfolioCaption.Text = "Est. portfolio (" + pricing + ")";
            }
            catch (Exception)
            {
                _portfolioValue.Text = "—";
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_refreshTimer != null)
                {
                    _refreshTimer.Dispose();
                }
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        /// <summary>Reloads live rates and the current page.</summary>
        protected void RefreshRates()
        {
            RefreshNow(true);
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            RefreshRates();
        }

        /// <summary>Signs out and returns to the login screen.</summary>
        protected void SignOut()
        {
            DialogResult = LoginForm.LogoutResult;
            Close();
        }

        private void SignOut_Click(object sender, EventArgs e)
        {
            SignOut();
        }
    }
}
