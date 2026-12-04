using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using EdgeTrade.Data;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Offline rate source. Reads the last live rates cached in
    /// dbo.Currencies.LastApiRateToBdt; if the database is unreachable too,
    /// returns built-in demo rates so the UI can still render.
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
                { "SAR", 32.530000m }
            };

        public bool IsLiveApiConnected
        {
            get { return false; }
        }

        public DateTime LastUpdated { get; private set; }

        /// <summary>True when the last call used built-in defaults because the database was unavailable.</summary>
        public bool UsedBuiltInDefaults { get; private set; }

        public Task<Dictionary<string, decimal>> FetchLatestRatesInBdtAsync()
        {
            return Task.Run(() => LoadCachedRates());
        }

        /// <summary>Synchronous read of the cached rates (BDT per unit) for active currencies.</summary>
        public Dictionary<string, decimal> LoadCachedRates()
        {
            try
            {
                DataTable table = DbHelper.ExecuteDataTable(
                    "SELECT CurrencyCode, LastApiRateToBdt, UpdatedAt FROM dbo.Currencies WHERE IsActive = 1;");

                Dictionary<string, decimal> rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                DateTime newest = DateTime.MinValue;
                foreach (DataRow row in table.Rows)
                {
                    rates[DbHelper.GetString(row, "CurrencyCode")] = DbHelper.GetDecimal(row, "LastApiRateToBdt");
                    DateTime updated = DbHelper.GetDateTime(row, "UpdatedAt");
                    if (updated > newest)
                    {
                        newest = updated;
                    }
                }

                if (rates.Count > 0)
                {
                    rates["BDT"] = 1m;
                    LastUpdated = newest;
                    UsedBuiltInDefaults = false;
                    return rates;
                }
            }
            catch (Exception)
            {
                // Database unavailable: fall through to built-in demo rates.
            }

            UsedBuiltInDefaults = true;
            LastUpdated = DateTime.Now;
            return new Dictionary<string, decimal>(DefaultRates, StringComparer.OrdinalIgnoreCase);
        }
    }
}
