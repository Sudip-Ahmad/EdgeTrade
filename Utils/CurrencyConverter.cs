using System;
using System.Collections.Generic;
using System.Globalization;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Cross-rate maths. All rates are stored as "BDT value of 1 unit" (RateToBdt).
    /// The price of 1 TARGET expressed in BASE is TargetRateToBdt / BaseRateToBdt.
    /// The marketplace pricing currency is Session.CurrentUser.BaseCurrency.
    /// </summary>
    public static class CurrencyConverter
    {
        public const int RateDecimals = 6;
        public const int AmountDecimals = 4;

        /// <summary>Price of 1 unit of the target currency expressed in the base currency.</summary>
        public static decimal CrossRate(decimal targetRateToBdt, decimal baseRateToBdt)
        {
            if (targetRateToBdt <= 0m)
            {
                throw new ArgumentOutOfRangeException("targetRateToBdt", "Rate must be positive.");
            }
            if (baseRateToBdt <= 0m)
            {
                throw new ArgumentOutOfRangeException("baseRateToBdt", "Rate must be positive.");
            }
            return Math.Round(targetRateToBdt / baseRateToBdt, RateDecimals, MidpointRounding.AwayFromZero);
        }

        public static decimal GetCrossRate(string targetCurrency, string baseCurrency, IDictionary<string, decimal> ratesToBdt)
        {
            if (string.Equals(targetCurrency, baseCurrency, StringComparison.OrdinalIgnoreCase))
            {
                return 1m;
            }
            return CrossRate(LookupRate(targetCurrency, ratesToBdt), LookupRate(baseCurrency, ratesToBdt));
        }

        /// <summary>Price of 1 unit of <paramref name="targetCurrency"/> in the signed-in user's BaseCurrency.</summary>
        public static decimal GetRateInUserBaseCurrency(string targetCurrency, IDictionary<string, decimal> ratesToBdt)
        {
            return GetCrossRate(targetCurrency, Session.RequireUser().BaseCurrency, ratesToBdt);
        }

        public static decimal Convert(decimal amount, string fromCurrency, string toCurrency, IDictionary<string, decimal> ratesToBdt)
        {
            if (string.Equals(fromCurrency, toCurrency, StringComparison.OrdinalIgnoreCase))
            {
                return amount;
            }
            decimal fromRate = LookupRate(fromCurrency, ratesToBdt);
            decimal toRate = LookupRate(toCurrency, ratesToBdt);
            return Math.Round(amount * fromRate / toRate, AmountDecimals, MidpointRounding.AwayFromZero);
        }

        /// <summary>Converts an amount into the signed-in user's BaseCurrency.</summary>
        public static decimal ToUserBaseCurrency(decimal amount, string fromCurrency, IDictionary<string, decimal> ratesToBdt)
        {
            return Convert(amount, fromCurrency, Session.RequireUser().BaseCurrency, ratesToBdt);
        }

        public static decimal ToBdt(decimal amount, decimal rateToBdt)
        {
            return Math.Round(amount * rateToBdt, AmountDecimals, MidpointRounding.AwayFromZero);
        }

        /// <summary>Signed percentage deviation of an offered rate from a benchmark.</summary>
        public static decimal DeviationPercent(decimal offeredRate, decimal benchmarkRate)
        {
            if (benchmarkRate <= 0m)
            {
                throw new ArgumentOutOfRangeException("benchmarkRate", "Benchmark rate must be positive.");
            }
            return Math.Round((offeredRate - benchmarkRate) / benchmarkRate * 100m, 4, MidpointRounding.AwayFromZero);
        }

        public static string FormatAmount(decimal amount, string currencyCode)
        {
            return amount.ToString("#,##0.00##", CultureInfo.InvariantCulture) + " " + currencyCode;
        }

        public static string FormatRate(decimal rate)
        {
            return rate.ToString("#,##0.00####", CultureInfo.InvariantCulture);
        }

        private static decimal LookupRate(string currency, IDictionary<string, decimal> ratesToBdt)
        {
            if (ratesToBdt == null)
            {
                throw new ArgumentNullException("ratesToBdt");
            }
            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new ArgumentException("Currency code is required.", "currency");
            }

            string code = currency.Trim().ToUpperInvariant();
            decimal rate;
            if (code == "BDT" && !ratesToBdt.ContainsKey(code))
            {
                return 1m;
            }
            if (!ratesToBdt.TryGetValue(code, out rate) || rate <= 0m)
            {
                throw new KeyNotFoundException("No exchange rate available for " + code + ".");
            }
            return rate;
        }
    }
}
