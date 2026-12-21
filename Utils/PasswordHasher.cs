using System.Security.Cryptography;
using System.Text;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Passwords are never stored. We store the SHA-256 hash (64 hex characters)
    /// and compare hashes when someone signs in.
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder hex = new StringBuilder();
                foreach (byte b in bytes)
                {
                    hex.Append(b.ToString("x2"));
                }
                return hex.ToString();
            }
        }

        public static bool Verify(string password, string storedHash)
        {
            return Hash(password) == storedHash.Trim().ToLower();
        }
    }
}
