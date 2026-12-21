using System.Collections.Generic;
using System.Threading.Tasks;

namespace EdgeTrade.Services
{
    /// <summary>
    /// INTERFACE: anything that can give us exchange rates.
    /// LiveRateService gets them from the internet, OfflineRateService from the database.
    /// Rates are "BDT value of 1 unit", e.g. USD = 124.82.
    /// </summary>
    public interface IRateProvider
    {
        string SourceName { get; }

        Task<Dictionary<string, decimal>> GetRatesToBdtAsync();
    }
}
