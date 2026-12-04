using System.Collections.Generic;
using System.Threading.Tasks;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Source of exchange rates. Rates are returned as "BDT value of 1 unit"
    /// keyed by ISO currency code (BDT itself is always 1).
    /// </summary>
    public interface IExchangeRateProvider
    {
        string ProviderName { get; }

        bool IsLive { get; }

        Dictionary<string, decimal> GetRatesToBdt();

        Task<Dictionary<string, decimal>> GetRatesToBdtAsync();
    }
}
