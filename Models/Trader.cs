using System;
using System.Windows.Forms;
using EdgeTrade.Forms;

namespace EdgeTrade.Models
{
    public class Trader : User
    {
        public Trader(int userId, string fullName, string username, string email, string phone,
                      string status, string baseCurrency, DateTime createdAt)
            : base(userId, fullName, username, email, phone, status, baseCurrency, createdAt)
        {
        }

        public override string Role
        {
            get { return RoleTrader; }
        }

        public override Form CreateDashboard()
        {
            return new TraderShellForm(this);
        }
    }
}
