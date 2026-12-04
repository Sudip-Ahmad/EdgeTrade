using System;

namespace EdgeTrade.Models
{
    /// <summary>Thrown when an offered rate deviates from the live API benchmark by more than the allowed band.</summary>
    public class PriceBandViolationException : Exception
    {
        public PriceBandViolationException(decimal offeredRate, decimal benchmarkRate, decimal deviationPct, decimal maxBandPct)
            : base("Rate " + offeredRate.ToString("0.######") + " is " + deviationPct.ToString("+0.00;-0.00") + "% from the live rate "
                   + benchmarkRate.ToString("0.######") + ". The allowed band is ±" + maxBandPct.ToString("0.00") + "%.")
        {
            OfferedRate = offeredRate;
            BenchmarkRate = benchmarkRate;
            DeviationPct = deviationPct;
            MaxBandPct = maxBandPct;
        }

        public decimal OfferedRate { get; private set; }

        public decimal BenchmarkRate { get; private set; }

        public decimal DeviationPct { get; private set; }

        public decimal MaxBandPct { get; private set; }

        public decimal LowerBound
        {
            get { return Math.Round(BenchmarkRate * (1m - MaxBandPct / 100m), 6); }
        }

        public decimal UpperBound
        {
            get { return Math.Round(BenchmarkRate * (1m + MaxBandPct / 100m), 6); }
        }
    }
}
