using System;
using System.Windows.Forms;
using EdgeTrade.Forms;

namespace EdgeTrade.Models
{
    public class Admin : User
    {
        public Admin(int userId, string fullName, string username, string email, string phone,
                     string status, string baseCurrency, DateTime createdAt)
            : base(userId, fullName, username, email, phone, status, baseCurrency, createdAt)
        {
        }

        public override string Role
        {
            get { return RoleAdmin; }
        }

        public override Form CreateDashboard()
        {
            return new AdminShellForm(this);
        }
    }
}
