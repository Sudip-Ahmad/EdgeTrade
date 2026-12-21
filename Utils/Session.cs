using EdgeTrade.Models;

namespace EdgeTrade.Utils
{
    /// <summary>Remembers who is signed in, so every form can read it.</summary>
    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static void Start(User user)
        {
            CurrentUser = user;
        }

        public static void End()
        {
            CurrentUser = null;
        }
    }
}
