using System;
using System.Windows.Forms;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Placeholder Trader main window. Created polymorphically by Trader.CreateDashboard().
    /// </summary>
    public partial class TraderShellForm : Form
    {
        private readonly Trader _trader;

        public TraderShellForm(Trader trader)
        {
            if (trader == null)
            {
                throw new ArgumentNullException("trader");
            }

            _trader = trader;
            InitializeComponent();

            Text = "EdgeTrade — Trader: " + trader.Username;
            lblWelcome.Text = "Welcome, " + trader.FullName + "  ·  Pricing currency: " + trader.BaseCurrency;
        }

        public Trader CurrentTrader
        {
            get { return _trader; }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Session.Logout();
            base.OnFormClosed(e);
        }
    }
}
