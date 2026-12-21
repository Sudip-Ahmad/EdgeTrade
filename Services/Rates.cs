using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Keeps the latest rates for the whole app.
    /// Call "await Rates.RefreshAsync();" to update them (at sign-in and on the Refresh button).
    /// </summary>
    public static class Rates
    {
        private static Dictionary<string, decimal> _ratesToBdt = new Dictionary<string, decimal>();

        public static bool IsLive { get; private set; }
        public static string Source { get; private set; }
        public static DateTime LastUpdated { get; private set; }

        public static async Task RefreshAsync()
        {
            IRateProvider live = new LiveRateService();
            IRateProvider offline = new OfflineRateService();
            try
            {
                _ratesToBdt = await live.GetRatesToBdtAsync();
                IsLive = true;
                Source = live.SourceName;
            }
            catch (Exception)
            {
                // No internet, timeout or a bad answer: fall back to the saved rates.
                _ratesToBdt = await offline.GetRatesToBdtAsync();
                IsLive = false;
                Source = offline.SourceName;
            }
            LastUpdated = DateTime.Now;
        }

        /// <summary>BDT value of 1 unit of the currency.</summary>
        public static decimal ToBdt(string currency)
        {
            decimal rate;
            return _ratesToBdt.TryGetValue(currency, out rate) ? rate : 0;
        }

        /// <summary>Price of 1 <paramref name="currency"/> in <paramref name="priceCurrency"/>, e.g. USD in BDT.</summary>
        public static decimal Price(string currency, string priceCurrency)
        {
            decimal a = ToBdt(currency), b = ToBdt(priceCurrency);
            return a == 0 || b == 0 ? 0 : a / b;
        }

        /// <summary>"LIVE · 14:05:22" or "OFFLINE" for the status labels.</summary>
        public static string StatusText
        {
            get { return IsLive ? "LIVE · " + LastUpdated.ToString("HH:mm:ss") : "OFFLINE · saved rates"; }
        }
    }
}
