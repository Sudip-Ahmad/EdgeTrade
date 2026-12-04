using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Forms;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>
    /// Base for every page inside a shell: a vertically scrolling page with a content stack,
    /// lazy (re)loading when the page becomes visible, and a hook for live-rate updates.
    /// </summary>
    public partial class ViewBase : UserControl
    {
        private bool _stale = true;

        public ViewBase()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            Font = Theme.BodyFont;

            ScrollHost = new ScrollPage();
            ScrollHost.Dock = DockStyle.Fill;
            Page = new StackPanel();
            Page.Gap = Theme.S(18);
            ScrollHost.Content = Page;
            Controls.Add(ScrollHost);
            Title = "EdgeTrade";
        }

        /// <summary>Window title suffix.</summary>
        public string Title { get; protected set; }

        public ShellFormBase Shell { get; set; }

        protected ScrollPage ScrollHost { get; private set; }

        /// <summary>Vertical stack the page content is added to.</summary>
        protected StackPanel Page { get; private set; }

        protected User CurrentUser
        {
            get { return Session.RequireUser(); }
        }

        /// <summary>Marks the data as outdated; it reloads next time the page is shown.</summary>
        public void MarkStale()
        {
            _stale = true;
        }

        /// <summary>Called by the shell when the page is shown.</summary>
        public void Activate()
        {
            if (_stale)
            {
                _stale = false;
                SafeReload();
            }
            ScrollHost.LayoutContent();
        }

        /// <summary>Reloads the page now.</summary>
        public void Reload()
        {
            _stale = false;
            SafeReload();
        }

        private void SafeReload()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Page.SuspendLayout();
                LoadData();
            }
            catch (SqlException ex)
            {
                Toaster.Show(this, "Could not load data: " + ex.Message, ToastKind.Error);
            }
            finally
            {
                Page.ResumeLayout(true);
                Cursor = Cursors.Default;
                ScrollHost.LayoutContent();
            }
        }

        /// <summary>Loads/refreshes the page's data. Override in each view.</summary>
        protected virtual void LoadData()
        {
        }

        /// <summary>Live rates changed; update rate-dependent text without hitting the database.</summary>
        public virtual void OnRatesUpdated()
        {
        }

        protected void Toast(string message, ToastKind kind)
        {
            Toaster.Show(this, message, kind);
        }

        /// <summary>Asks the shell to refresh every view (after money moved).</summary>
        protected void NotifyDataChanged()
        {
            if (Shell != null)
            {
                Shell.RefreshAllViews();
            }
            else
            {
                Reload();
            }
        }
    }
}
