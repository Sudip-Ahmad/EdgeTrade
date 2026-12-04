using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Source of exchange rates. Rates are returned as "BDT value of 1 unit"
    /// (RateToBdt) keyed by ISO currency code; BDT itself is always 1.
    /// The price of 1 TARGET in BASE is TargetRateToBdt / BaseRateToBdt.
    /// </summary>
    public interface IExchangeRateProvider
    {
        /// <summary>Fetches the latest rate for every active currency. Never throws for network errors.</summary>
        Task<Dictionary<string, decimal>> FetchLatestRatesInBdtAsync();

        /// <summary>True when the last fetch came from the live API, false when cached/offline rates were used.</summary>
        bool IsLiveApiConnected { get; }

        /// <summary>Local time the returned rates were last refreshed (DateTime.MinValue if never).</summary>
        DateTime LastUpdated { get; }
    }
}
