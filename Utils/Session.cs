using System;
using EdgeTrade.Models;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Holds the signed-in user for the lifetime of the application.
    /// </summary>
    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static DateTime LoginTime { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static Trader CurrentTrader
        {
            get { return CurrentUser as Trader; }
        }

        public static Admin CurrentAdmin
        {
            get { return CurrentUser as Admin; }
        }

        public static void Start(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException("user");
            }

            CurrentUser = user;
            LoginTime = DateTime.Now;
        }

        public static void Logout()
        {
            CurrentUser = null;
            LoginTime = DateTime.MinValue;
        }

        /// <summary>Returns the signed-in user or throws if nobody is signed in.</summary>
        public static User RequireUser()
        {
            if (CurrentUser == null)
            {
                throw new InvalidOperationException("No user is signed in.");
            }
            return CurrentUser;
        }
    }
}
