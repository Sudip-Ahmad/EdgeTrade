using System;
using System.Globalization;

namespace EdgeTrade.Models
{
    /// <summary>
    /// Thrown when an offered rate deviates from the live API benchmark by more than
    /// PlatformSettings.MaxPriceBandPct. The message states the exact allowed range.
    /// </summary>
    public class PriceBandViolationException : Exception
    {
        public PriceBandViolationException(decimal offeredRate, decimal benchmarkRate, decimal deviationPct, decimal maxBandPct)
            : this(offeredRate, benchmarkRate, deviationPct, maxBandPct, null, null)
        {
        }

        public PriceBandViolationException(decimal offeredRate, decimal benchmarkRate, decimal deviationPct, decimal maxBandPct,
                                           string baseCurrency, string quoteCurrency)
            : base(BuildMessage(offeredRate, benchmarkRate, deviationPct, maxBandPct, baseCurrency, quoteCurrency))
        {
            OfferedRate = offeredRate;
            BenchmarkRate = benchmarkRate;
            DeviationPct = deviationPct;
            MaxBandPct = maxBandPct;
            BaseCurrency = baseCurrency;
            QuoteCurrency = quoteCurrency;
        }

        public decimal OfferedRate { get; private set; }

        public decimal BenchmarkRate { get; private set; }

        public decimal DeviationPct { get; private set; }

        public decimal MaxBandPct { get; private set; }

        public string BaseCurrency { get; private set; }

        public string QuoteCurrency { get; private set; }

        public decimal LowerBound
        {
            get { return CalculateLowerBound(BenchmarkRate, MaxBandPct); }
        }

        public decimal UpperBound
        {
            get { return CalculateUpperBound(BenchmarkRate, MaxBandPct); }
        }

        public static decimal CalculateLowerBound(decimal benchmarkRate, decimal maxBandPct)
        {
            return Math.Round(benchmarkRate * (1m - maxBandPct / 100m), 6, MidpointRounding.AwayFromZero);
        }

        public static decimal CalculateUpperBound(decimal benchmarkRate, decimal maxBandPct)
        {
            return Math.Round(benchmarkRate * (1m + maxBandPct / 100m), 6, MidpointRounding.AwayFromZero);
        }

        private static string BuildMessage(decimal offeredRate, decimal benchmarkRate, decimal deviationPct, decimal maxBandPct,
                                           string baseCurrency, string quoteCurrency)
        {
            CultureInfo inv = CultureInfo.InvariantCulture;
            string quote = string.IsNullOrEmpty(quoteCurrency) ? string.Empty : " " + quoteCurrency;
            string pairText = string.IsNullOrEmpty(baseCurrency)
                ? benchmarkRate.ToString("0.######", inv) + quote
                : "1 " + baseCurrency + " = " + benchmarkRate.ToString("0.######", inv) + quote;

            return "Rate " + offeredRate.ToString("0.######", inv) + quote
                   + " is " + deviationPct.ToString("+0.00;-0.00", inv) + "% away from the live API benchmark (" + pairText + "). "
                   + "Allowed range (±" + maxBandPct.ToString("0.00", inv) + "%): "
                   + CalculateLowerBound(benchmarkRate, maxBandPct).ToString("0.######", inv) + " – "
                   + CalculateUpperBound(benchmarkRate, maxBandPct).ToString("0.######", inv) + quote + ".";
        }
    }
}
