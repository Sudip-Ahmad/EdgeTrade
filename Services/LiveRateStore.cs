using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EdgeTrade.Utils;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Application-wide cache of the latest FX rates (BDT per unit). The splash
    /// screen preloads it, the trader shell refreshes it every 30 seconds, and
    /// every view reads from it and listens to <see cref="RatesUpdated"/>.
    /// Concurrent refresh requests share one in-flight API call.
    /// </summary>
    public static class LiveRateStore
    {
        private static readonly object Sync = new object();

        private static IExchangeRateProvider _provider = new LiveApiRateService();
        private static Dictionary<string, decimal> _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        private static Task<Dictionary<string, decimal>> _inflight;

        /// <summary>Raised after every refresh (live or cached). May be raised on a worker thread.</summary>
        public static event EventHandler RatesUpdated;

        public static IExchangeRateProvider Provider
        {
            get { return _provider; }
        }

        public static bool IsLiveApiConnected
        {
            get { return _provider.IsLiveApiConnected; }
        }

        public static DateTime LastUpdated { get; private set; }

        public static bool HasRates
        {
            get
            {
                lock (Sync)
                {
                    return _rates.Count > 0;
                }
            }
        }

        /// <summary>Snapshot copy of the current rates.</summary>
        public static Dictionary<string, decimal> Rates
        {
            get
            {
                lock (Sync)
                {
                    return new Dictionary<string, decimal>(_rates, StringComparer.OrdinalIgnoreCase);
                }
            }
        }

        /// <summary>"LIVE API • Updated HH:mm:ss" or "OFFLINE CACHE".</summary>
        public static string StatusText
        {
            get
            {
                return IsLiveApiConnected
                    ? "LIVE API • Updated " + LastUpdated.ToString("HH:mm:ss")
                    : "OFFLINE CACHE";
            }
        }

        /// <summary>Replaces the provider (e.g. an OfflineMockRateService for demos without internet).</summary>
        public static void UseProvider(IExchangeRateProvider provider)
        {
            if (provider == null)
            {
                throw new ArgumentNullException("provider");
            }
            _provider = provider;
        }

        public static Task<Dictionary<string, decimal>> RefreshAsync()
        {
            lock (Sync)
            {
                if (_inflight == null || _inflight.IsCompleted)
                {
                    _inflight = RefreshCoreAsync();
                }
                return _inflight;
            }
        }

        public static Task EnsureLoadedAsync()
        {
            return HasRates ? (Task)Task.FromResult(true) : RefreshAsync();
        }

        /// <summary>Refreshes only if the cached rates are older than <paramref name="maxAge"/>.</summary>
        public static Task RefreshIfStaleAsync(TimeSpan maxAge)
        {
            if (HasRates && IsLiveApiConnected && DateTime.Now - LastUpdated < maxAge)
            {
                return Task.FromResult(true);
            }
            return RefreshAsync();
        }

        private static async Task<Dictionary<string, decimal>> RefreshCoreAsync()
        {
            Dictionary<string, decimal> fetched;
            try
            {
                fetched = await _provider.FetchLatestRatesInBdtAsync().ConfigureAwait(false);
            }
            catch (Exception)
            {
                fetched = await new OfflineMockRateService().FetchLatestRatesInBdtAsync().ConfigureAwait(false);
            }

            lock (Sync)
            {
                if (fetched != null && fetched.Count > 0)
                {
                    _rates = new Dictionary<string, decimal>(fetched, StringComparer.OrdinalIgnoreCase);
                }
                LastUpdated = _provider.LastUpdated == DateTime.MinValue ? DateTime.Now : _provider.LastUpdated;
            }

            EventHandler handler = RatesUpdated;
            if (handler != null)
            {
                handler(null, EventArgs.Empty);
            }
            return Rates;
        }

        // ---------------------------------------------------------------
        // Cross-rate helpers (TargetRateToBdt / BaseRateToBdt)
        // ---------------------------------------------------------------

        public static decimal GetRateToBdt(string currency)
        {
            decimal rate;
            lock (Sync)
            {
                if (_rates.TryGetValue(currency, out rate))
                {
                    return rate;
                }
            }
            return currency == "BDT" ? 1m : 0m;
        }

        /// <summary>Price of 1 <paramref name="targetCurrency"/> in <paramref name="baseCurrency"/>, or 0 if unknown.</summary>
        public static decimal GetCrossRate(string targetCurrency, string baseCurrency)
        {
            decimal target = GetRateToBdt(targetCurrency);
            decimal baseRate = GetRateToBdt(baseCurrency);
            if (target <= 0m || baseRate <= 0m)
            {
                return 0m;
            }
            return CurrencyConverter.CrossRate(target, baseRate);
        }

        /// <summary>Price of 1 <paramref name="targetCurrency"/> in the signed-in user's BaseCurrency.</summary>
        public static decimal GetRateInUserBase(string targetCurrency)
        {
            return GetCrossRate(targetCurrency, Session.RequireUser().BaseCurrency);
        }
    }
}
