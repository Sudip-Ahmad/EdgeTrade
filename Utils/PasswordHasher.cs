using System;
using System.Security.Cryptography;
using System.Text;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// SHA-256 password hashing. Produces a 64-character lowercase hex string
    /// that matches the seeded values in setup.sql.
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string plainText)
        {
            if (plainText == null)
            {
                throw new ArgumentNullException("plainText");
            }

            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plainText));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public static bool Verify(string plainText, string storedHash)
        {
            if (plainText == null || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string computed = Hash(plainText);
            string expected = storedHash.Trim().ToLowerInvariant();
            if (computed.Length != expected.Length)
            {
                return false;
            }

            // Constant-time comparison.
            int diff = 0;
            for (int i = 0; i < computed.Length; i++)
            {
                diff |= computed[i] ^ expected[i];
            }
            return diff == 0;
        }
    }
}
