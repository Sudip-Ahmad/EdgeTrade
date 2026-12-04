using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Input validation helpers shared by forms and repositories.
    /// </summary>
    public static class Validator
    {
        public const int MinPasswordLength = 4;

        private static readonly Regex EmailRegex =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex UsernameRegex =
            new Regex(@"^[A-Za-z0-9_.]{3,30}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex PhoneRegex =
            new Regex(@"^\+?[0-9]{7,15}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly Regex CurrencyCodeRegex =
            new Regex(@"^[A-Z]{3}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static bool IsRequired(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidEmail(string email)
        {
            return IsRequired(email) && email.Trim().Length <= 100 && EmailRegex.IsMatch(email.Trim());
        }

        public static bool IsValidUsername(string username)
        {
            return IsRequired(username) && UsernameRegex.IsMatch(username.Trim());
        }

        /// <summary>Phone is optional; when given it must be 7–15 digits with an optional leading '+'.</summary>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return true;
            }
            string cleaned = phone.Replace(" ", string.Empty).Replace("-", string.Empty);
            return PhoneRegex.IsMatch(cleaned);
        }

        public static bool IsValidPassword(string password)
        {
            return password != null && password.Length >= MinPasswordLength;
        }

        public static bool IsValidFullName(string fullName)
        {
            return IsRequired(fullName) && fullName.Trim().Length <= 100;
        }

        public static bool IsValidCurrencyCode(string code)
        {
            return code != null && CurrencyCodeRegex.IsMatch(code.Trim().ToUpperInvariant());
        }

        public static bool IsPositive(decimal value)
        {
            return value > 0m;
        }

        public static bool IsInRange(decimal value, decimal min, decimal max)
        {
            return value >= min && value <= max;
        }

        /// <summary>Parses a strictly positive decimal using the current or invariant culture.</summary>
        public static bool TryParsePositiveDecimal(string text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string trimmed = text.Trim();
            bool parsed = decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out value)
                          || decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
            return parsed && value > 0m;
        }

        public static string NormalizeCurrencyCode(string code)
        {
            if (!IsValidCurrencyCode(code))
            {
                throw new ArgumentException("Currency code must be exactly three letters (e.g. BDT).", "code");
            }
            return code.Trim().ToUpperInvariant();
        }
    }
}
