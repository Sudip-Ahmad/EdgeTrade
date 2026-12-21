using System.Collections.Generic;
using System.Threading.Tasks;
using EdgeTrade.Data;

namespace EdgeTrade.Services
{
    /// <summary>Used when there is no internet: returns the last rates saved in the database.</summary>
    public class OfflineRateService : IRateProvider
    {
        public string SourceName
        {
            get { return "saved rates (offline)"; }
        }

        public Task<Dictionary<string, decimal>> GetRatesToBdtAsync()
        {
            return Task.Run(() => new CurrencyRepository().GetSavedRates());
        }
    }
}
