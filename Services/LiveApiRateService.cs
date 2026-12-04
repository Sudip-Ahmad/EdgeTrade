using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using EdgeTrade.Data;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Live rates from the keyless open.er-api.com endpoint (USD base).
    /// For every active currency: BDT = 1, USD = usdToBdt, C = usdToBdt / rates[C].
    /// Successful fetches are persisted to dbo.Currencies (and a daily snapshot in
    /// dbo.CurrencyRateHistory); failures fall back to <see cref="OfflineMockRateService"/>.
    /// </summary>
    public class LiveApiRateService : IExchangeRateProvider
    {
        public const string ApiUrl = "https://open.er-api.com/v6/latest/USD";

        public static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(6);

        private static readonly HttpClient Http = CreateClient();

        private readonly OfflineMockRateService _fallback;
        private readonly bool _persistToDatabase;
        private readonly string _apiUrl;

        public LiveApiRateService()
            : this(true)
        {
        }

        public LiveApiRateService(bool persistToDatabase)
            : this(persistToDatabase, ApiUrl)
        {
        }

        /// <param name="apiUrl">Endpoint override (tests / alternative mirrors). Must return the open.er-api.com format.</param>
        public LiveApiRateService(bool persistToDatabase, string apiUrl)
        {
            _persistToDatabase = persistToDatabase;
            _apiUrl = string.IsNullOrWhiteSpace(apiUrl) ? ApiUrl : apiUrl;
            _fallback = new OfflineMockRateService();
        }

        public bool IsLiveApiConnected { get; private set; }

        /// <summary>
        /// Every currency the API quoted on the last successful fetch (BDT per unit), including
        /// ones not traded on EdgeTrade yet. Used by the admin "Add currency" dialog.
        /// </summary>
        public static Dictionary<string, decimal> LastAllRatesToBdt { get; private set; }

        public DateTime LastUpdated { get; private set; }

        /// <summary>Message of the last failed live fetch, or null.</summary>
        public string LastError { get; private set; }

        public async Task<Dictionary<string, decimal>> FetchLatestRatesInBdtAsync()
        {
            try
            {
                string json = await DownloadJsonAsync(_apiUrl).ConfigureAwait(false);
                Dictionary<string, decimal> perUsd = ParseUsdRates(json);
                LastAllRatesToBdt = BuildAllRatesToBdt(perUsd);
                Dictionary<string, decimal> cached = LoadActiveCurrencies();
                Dictionary<string, decimal> ratesToBdt = BuildRatesToBdt(perUsd, cached);

                if (_persistToDatabase)
                {
                    TryPersist(ratesToBdt);
                }

                IsLiveApiConnected = true;
                LastUpdated = DateTime.Now;
                LastError = null;
                return ratesToBdt;
            }
            catch (Exception ex)
            {
                // Network failure, timeout or bad payload: serve cached rates instead of crashing the UI.
                LastError = ex is TaskCanceledException ? "Request timed out" : ex.Message;
                IsLiveApiConnected = false;

                Dictionary<string, decimal> cachedRates = await _fallback.FetchLatestRatesInBdtAsync().ConfigureAwait(false);
                LastUpdated = _fallback.LastUpdated;
                return cachedRates;
            }
        }

        private static async Task<string> DownloadJsonAsync(string url)
        {
            EnsureTls12();
            using (CancellationTokenSource cts = new CancellationTokenSource(RequestTimeout))
            using (HttpResponseMessage response = await Http.GetAsync(url, cts.Token).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
        }

        /// <summary>Parses the "rates" object of the API payload into "units per 1 USD".</summary>
        public static Dictionary<string, decimal> ParseUsdRates(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidOperationException("Exchange rate API returned an empty response.");
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);

            object result;
            if (root == null || !root.TryGetValue("result", out result)
                || !string.Equals(Convert.ToString(result, CultureInfo.InvariantCulture), "success", StringComparison.OrdinalIgnoreCase))
            {
                object errorType;
                string reason = root != null && root.TryGetValue("error-type", out errorType)
                    ? Convert.ToString(errorType, CultureInfo.InvariantCulture)
                    : "unknown error";
                throw new InvalidOperationException("Exchange rate API call failed: " + reason + ".");
            }

            object ratesObject;
            Dictionary<string, object> rawRates = root.TryGetValue("rates", out ratesObject)
                ? ratesObject as Dictionary<string, object>
                : null;
            if (rawRates == null || rawRates.Count == 0)
            {
                throw new InvalidOperationException("Exchange rate API response contained no rates.");
            }

            Dictionary<string, decimal> rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> pair in rawRates)
            {
                decimal value;
                try
                {
                    value = Convert.ToDecimal(pair.Value, CultureInfo.InvariantCulture);
                }
                catch (FormatException)
                {
                    continue;
                }
                catch (OverflowException)
                {
                    continue;
                }

                if (value > 0m)
                {
                    rates[pair.Key.ToUpperInvariant()] = value;
                }
            }
            return rates;
        }

        /// <summary>
        /// Converts "units per USD" into "BDT per unit" for each active currency.
        /// Currencies the API does not quote keep their cached rate.
        /// </summary>
        public static Dictionary<string, decimal> BuildRatesToBdt(Dictionary<string, decimal> perUsd,
                                                                  Dictionary<string, decimal> activeCurrencies)
        {
            decimal usdToBdt;
            if (perUsd == null || !perUsd.TryGetValue("BDT", out usdToBdt) || usdToBdt <= 0m)
            {
                throw new InvalidOperationException("Exchange rate API response is missing the BDT rate.");
            }

            Dictionary<string, decimal> ratesToBdt = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, decimal> currency in activeCurrencies)
            {
                string code = currency.Key;
                decimal unitsPerUsd;
                if (code == "BDT")
                {
                    ratesToBdt[code] = 1.0m;
                }
                else if (code == "USD")
                {
                    ratesToBdt[code] = Round6(usdToBdt);
                }
                else if (perUsd.TryGetValue(code, out unitsPerUsd) && unitsPerUsd > 0m)
                {
                    ratesToBdt[code] = Round6(usdToBdt / unitsPerUsd);
                }
                else if (currency.Value > 0m)
                {
                    ratesToBdt[code] = currency.Value;
                }
            }

            ratesToBdt["BDT"] = 1.0m;
            if (!ratesToBdt.ContainsKey("USD"))
            {
                ratesToBdt["USD"] = Round6(usdToBdt);
            }
            return ratesToBdt;
        }

        /// <summary>Converts every API rate (units per USD) into BDT per unit.</summary>
        public static Dictionary<string, decimal> BuildAllRatesToBdt(Dictionary<string, decimal> perUsd)
        {
            Dictionary<string, decimal> all = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            decimal usdToBdt;
            if (perUsd == null || !perUsd.TryGetValue("BDT", out usdToBdt) || usdToBdt <= 0m)
            {
                return all;
            }
            foreach (KeyValuePair<string, decimal> pair in perUsd)
            {
                decimal rate = Round6(usdToBdt / pair.Value);
                if (rate > 0m)
                {
                    all[pair.Key] = rate;
                }
            }
            all["BDT"] = 1m;
            return all;
        }

        /// <summary>Active currency codes with their cached rate. Falls back to the core set if the DB is down.</summary>
        private static Dictionary<string, decimal> LoadActiveCurrencies()
        {
            Dictionary<string, decimal> active = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataTable table = DbHelper.ExecuteDataTable(
                    "SELECT CurrencyCode, LastApiRateToBdt FROM dbo.Currencies WHERE IsActive = 1;");
                foreach (DataRow row in table.Rows)
                {
                    active[DbHelper.GetString(row, "CurrencyCode")] = DbHelper.GetDecimal(row, "LastApiRateToBdt");
                }
            }
            catch (Exception)
            {
                // Database unreachable: still return live rates for the core currencies.
            }

            if (active.Count == 0)
            {
                foreach (string code in new[] { "BDT", "USD", "EUR", "GBP", "SAR" })
                {
                    active[code] = 0m;
                }
            }
            return active;
        }

        private static void TryPersist(IDictionary<string, decimal> ratesToBdt)
        {
            try
            {
                PersistRates(ratesToBdt);
            }
            catch (Exception)
            {
                // Live rates are still valid for this session even if the cache write fails.
            }
        }

        /// <summary>
        /// Writes LastApiRateToBdt/UpdatedAt for each currency and upserts today's
        /// snapshot in dbo.CurrencyRateHistory, in one transaction.
        /// </summary>
        public static int PersistRates(IDictionary<string, decimal> ratesToBdt)
        {
            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                int updated = 0;
                foreach (KeyValuePair<string, decimal> pair in ratesToBdt)
                {
                    if (pair.Value <= 0m)
                    {
                        continue;
                    }

                    int rows = DbHelper.ExecuteNonQuery(conn, tx,
                        "UPDATE dbo.Currencies SET LastApiRateToBdt = @Rate, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code;",
                        DbHelper.RateParam("@Rate", pair.Value),
                        DbHelper.Param("@Code", pair.Key));
                    if (rows == 0)
                    {
                        continue;
                    }

                    updated += rows;
                    RateHistoryRepository.UpsertTodaySnapshot(conn, tx, pair.Key, pair.Value);
                }
                return updated;
            });
        }

        /// <summary>Forces TLS 1.2 so HTTPS to open.er-api.com works on .NET Framework 4.8.</summary>
        public static void EnsureTls12()
        {
            if ((ServicePointManager.SecurityProtocol & SecurityProtocolType.Tls12) != SecurityProtocolType.Tls12)
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            }
        }

        private static decimal Round6(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }

        private static HttpClient CreateClient()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            HttpClient client = new HttpClient();
            client.Timeout = RequestTimeout;
            client.DefaultRequestHeaders.UserAgent.ParseAdd("EdgeTrade/1.0");
            return client;
        }
    }
}
