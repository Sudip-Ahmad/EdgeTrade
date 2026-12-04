using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Deterministic offline rates (BDT per unit) for demos and when the live API
    /// is unreachable. Does not touch the database.
    /// </summary>
    public class OfflineMockRateService : IExchangeRateProvider
    {
        private static readonly Dictionary<string, decimal> DefaultRates =
            new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                { "BDT", 1.000000m },
                { "USD", 122.000000m },
                { "EUR", 132.500000m },
                { "GBP", 155.000000m },
                { "SAR", 32.530000m },
                { "AED", 33.220000m },
                { "INR", 1.430000m },
                { "MYR", 27.600000m },
                { "SGD", 94.300000m },
                { "CAD", 87.900000m },
                { "AUD", 80.100000m },
                { "JPY", 0.810000m },
                { "CNY", 16.950000m },
                { "KWD", 397.500000m },
                { "QAR", 33.520000m }
            };

        private readonly Dictionary<string, decimal> _rates;

        public OfflineMockRateService()
            : this(null)
        {
        }

        /// <param name="overrides">Optional rates (BDT per unit) that replace or extend the defaults.</param>
        public OfflineMockRateService(IDictionary<string, decimal> overrides)
        {
            _rates = new Dictionary<string, decimal>(DefaultRates, StringComparer.OrdinalIgnoreCase);
            if (overrides != null)
            {
                foreach (KeyValuePair<string, decimal> pair in overrides)
                {
                    if (pair.Value > 0m)
                    {
                        _rates[pair.Key.ToUpperInvariant()] = pair.Value;
                    }
                }
            }
            _rates["BDT"] = 1m;
        }

        public string ProviderName
        {
            get { return "Offline mock rates"; }
        }

        public bool IsLive
        {
            get { return false; }
        }

        public Dictionary<string, decimal> GetRatesToBdt()
        {
            return new Dictionary<string, decimal>(_rates, StringComparer.OrdinalIgnoreCase);
        }

        public Task<Dictionary<string, decimal>> GetRatesToBdtAsync()
        {
            return Task.FromResult(GetRatesToBdt());
        }
    }
}
