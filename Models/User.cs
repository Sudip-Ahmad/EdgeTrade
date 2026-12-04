using System;
using System.Windows.Forms;

namespace EdgeTrade.Models
{
    /// <summary>
    /// Base class for every EdgeTrade account. Each subclass decides which
    /// dashboard it opens through the polymorphic <see cref="CreateDashboard"/>.
    /// </summary>
    public abstract class User
    {
        public const string RoleAdmin = "Admin";
        public const string RoleTrader = "Trader";

        public const string StatusActive = "Active";
        public const string StatusPending = "Pending";
        public const string StatusSuspended = "Suspended";

        public const string DefaultBaseCurrency = "BDT";

        private readonly int _userId;
        private readonly string _username;
        private readonly DateTime _createdAt;

        protected User(int userId, string fullName, string username, string email, string phone,
                       string status, string baseCurrency, DateTime createdAt)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.", "username");
            }

            _userId = userId;
            _username = username.Trim();
            _createdAt = createdAt;

            FullName = fullName;
            Email = email;
            Phone = phone;
            Status = string.IsNullOrWhiteSpace(status) ? StatusActive : status;
            BaseCurrency = NormalizeCurrency(baseCurrency);
        }

        public int UserId
        {
            get { return _userId; }
        }

        public string Username
        {
            get { return _username; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
        }

        public string FullName { get; private set; }

        public string Email { get; private set; }

        public string Phone { get; private set; }

        public string Status { get; private set; }

        /// <summary>Marketplace pricing (quote) currency chosen by the user.</summary>
        public string BaseCurrency { get; private set; }

        public abstract string Role { get; }

        public bool IsActive
        {
            get { return Status == StatusActive; }
        }

        public bool IsAdmin
        {
            get { return Role == RoleAdmin; }
        }

        /// <summary>Polymorphic factory for the user's main window.</summary>
        public abstract Form CreateDashboard();

        public void UpdatePreferences(string fullName, string email, string phone, string baseCurrency)
        {
            FullName = fullName;
            Email = email;
            Phone = phone;
            BaseCurrency = NormalizeCurrency(baseCurrency);
        }

        public void ChangeBaseCurrency(string baseCurrency)
        {
            BaseCurrency = NormalizeCurrency(baseCurrency);
        }

        public void ChangeStatus(string status)
        {
            if (status != StatusActive && status != StatusPending && status != StatusSuspended)
            {
                throw new ArgumentException("Unknown user status: " + status, "status");
            }
            Status = status;
        }

        public override string ToString()
        {
            return FullName + " (@" + Username + ")";
        }

        /// <summary>Builds the right subclass for a database role value.</summary>
        public static User Create(int userId, string fullName, string username, string email, string phone,
                                  string role, string status, string baseCurrency, DateTime createdAt)
        {
            if (string.Equals(role, RoleAdmin, StringComparison.OrdinalIgnoreCase))
            {
                return new Admin(userId, fullName, username, email, phone, status, baseCurrency, createdAt);
            }
            if (string.Equals(role, RoleTrader, StringComparison.OrdinalIgnoreCase))
            {
                return new Trader(userId, fullName, username, email, phone, status, baseCurrency, createdAt);
            }
            throw new ArgumentException("Unknown user role: " + role, "role");
        }

        private static string NormalizeCurrency(string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
            {
                return DefaultBaseCurrency;
            }
            return currency.Trim().ToUpperInvariant();
        }
    }
}
