using System.Globalization;
using System.Text.RegularExpressions;

namespace EdgeTrade.Utils
{
    /// <summary>Input checks used by the forms before anything is saved.</summary>
    public static class Validator
    {
        public static bool IsBlank(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        /// <summary>3-30 letters, digits, underscore or dot.</summary>
        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username ?? "", @"^[A-Za-z0-9_.]{3,30}$");
        }

        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPassword(string password)
        {
            return password != null && password.Length >= 4;
        }

        /// <summary>A bKash account number: 11 digits, e.g. 01712345678.</summary>
        public static bool IsValidBkashNumber(string number)
        {
            return Regex.IsMatch(number ?? "", @"^01[3-9][0-9]{8}\z");
        }

        /// <summary>A bKash transaction ID: exactly 10 capital letters and digits, e.g. CLN4K7QX2M.</summary>
        public static bool IsValidBkashTrxId(string trxId)
        {
            return Regex.IsMatch(trxId ?? "", @"^[A-Z0-9]{10}\z");
        }

        /// <summary>
        /// Reads a positive number with at most <paramref name="maxDecimals"/> digits after the dot.
        /// Amounts use 2 decimals and prices 4, so totals are always exact.
        /// </summary>
        public static bool TryReadAmount(string text, int maxDecimals, out decimal value)
        {
            value = 0;
            string clean = (text ?? "").Replace(",", "").Trim();
            if (!decimal.TryParse(clean, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                return false;
            }
            if (value <= 0)
            {
                return false;
            }
            return decimal.Round(value, maxDecimals) == value;
        }

        /// <summary>Formats money like "1,250.00 USD".</summary>
        public static string Money(decimal amount, string currency)
        {
            return amount.ToString("N2") + " " + currency;
        }
    }
}
