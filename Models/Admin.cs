using System.Windows.Forms;
using EdgeTrade.Forms;

namespace EdgeTrade.Models
{
    /// <summary>A platform administrator. Inherits everything from User.</summary>
    public class Admin : User
    {
        public Admin(int userId, string fullName, string username, string email, string status, string baseCurrency)
            : base(userId, fullName, username, email, status, baseCurrency)
        {
        }

        public override string Role
        {
            get { return "Admin"; }
        }

        public override Form CreateDashboard()
        {
            return new AdminForm();
        }
    }
}
