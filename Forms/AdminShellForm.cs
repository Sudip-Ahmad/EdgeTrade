using System;
using System.Windows.Forms;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Placeholder Admin main window. Created polymorphically by Admin.CreateDashboard().
    /// </summary>
    public partial class AdminShellForm : Form
    {
        private readonly Admin _admin;

        public AdminShellForm(Admin admin)
        {
            if (admin == null)
            {
                throw new ArgumentNullException("admin");
            }

            _admin = admin;
            InitializeComponent();

            Text = "EdgeTrade — Admin: " + admin.Username;
            lblWelcome.Text = "Welcome, " + admin.FullName + "  ·  Pricing currency: " + admin.BaseCurrency;
        }

        public Admin CurrentAdmin
        {
            get { return _admin; }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Session.Logout();
            base.OnFormClosed(e);
        }
    }
}
