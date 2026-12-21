using System.Windows.Forms;
using EdgeTrade.Forms;

namespace EdgeTrade.Models
{
    /// <summary>A normal user who trades currencies. Inherits everything from User.</summary>
    public class Trader : User
    {
        public Trader(int userId, string fullName, string username, string email, string status, string baseCurrency)
            : base(userId, fullName, username, email, status, baseCurrency)
        {
        }

        public override string Role
        {
            get { return "Trader"; }
        }

        public override Form CreateDashboard()
        {
            return new TraderForm();
        }
    }
}
