using System.Data;
using System.Windows.Forms;

namespace EdgeTrade.Models
{
    /// <summary>
    /// ABSTRACT base class for everyone who can sign in.
    /// Trader and Admin INHERIT from it, and each one decides which main window
    /// to open (POLYMORPHISM through the abstract CreateDashboard method).
    /// </summary>
    public abstract class User
    {
        // ENCAPSULATION: other classes can read these, but only this class can change them.//brivo
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string Status { get; private set; }
        public string BaseCurrency { get; private set; }

        protected User(int userId, string fullName, string username, string email, string status, string baseCurrency)
        {
            UserId = userId;
            FullName = fullName;
            Username = username;
            Email = email;
            Status = status;
            BaseCurrency = baseCurrency;
        }

        /// <summary>"Trader" or "Admin". Each child class answers differently.</summary>
        public abstract string Role { get; }

        /// <summary>Opens the right main window for this kind of user.</summary>
        public abstract Form CreateDashboard();

        public void ChangeBaseCurrency(string currency)
        {
            BaseCurrency = currency;
        }

        /// <summary>Builds a Trader or an Admin from a row of dbo.Users.</summary>
        public static User FromRow(DataRow row)
        {
            int id = (int)row["UserId"];
            string fullName = (string)row["FullName"];
            string username = (string)row["Username"];
            string email = (string)row["Email"];
            string status = (string)row["Status"];
            string baseCurrency = (string)row["BaseCurrency"];

            if ((string)row["Role"] == "Admin")
            {
                return new Admin(id, fullName, username, email, status, baseCurrency);
            }
            return new Trader(id, fullName, username, email, status, baseCurrency);
        }
    }
}
