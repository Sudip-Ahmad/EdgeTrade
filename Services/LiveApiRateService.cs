using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using EdgeTrade.Data;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Fetches live USD-based rates from open.er-api.com, converts them to
    /// "BDT per unit", and caches them in dbo.Currencies.LastApiRateToBdt
    /// (the benchmark used for the ±price-band check).
    /// </summary>
    public class LiveApiRateService : IExchangeRateProvider
    {
        public const string ApiUrl = "https://open.er-api.com/v6/latest/USD";

        private static readonly HttpClient Http = CreateClient();

        private readonly bool _persistToDatabase;

        public LiveApiRateService()
            : this(true)
        {
        }

        public LiveApiRateService(bool persistToDatabase)
        {
            _persistToDatabase = persistToDatabase;
        }

        public string ProviderName
        {
            get { return "open.er-api.com (live)"; }
        }

        public bool IsLive
        {
            get { return true; }
        }

        /// <summary>UTC time of the last successful fetch, or DateTime.MinValue.</summary>
        public DateTime LastUpdatedUtc { get; private set; }

        /// <summary>
        /// Synchronous wrapper. Runs on the thread pool so it is safe to call
        /// from the WinForms UI thread without deadlocking.
        /// </summary>
        public Dictionary<string, decimal> GetRatesToBdt()
        {
            return Task.Run(() => GetRatesToBdtAsync()).GetAwaiter().GetResult();
        }

        public async Task<Dictionary<string, decimal>> GetRatesToBdtAsync()
        {
            string json = await Http.GetStringAsync(ApiUrl).ConfigureAwait(false);
            Dictionary<string, decimal> perUsd = ParseUsdRates(json);
            Dictionary<string, decimal> ratesToBdt = ConvertToBdtRates(perUsd);

            if (_persistToDatabase)
            {
                PersistRates(ratesToBdt);
            }

            LastUpdatedUtc = DateTime.UtcNow;
            return ratesToBdt;
        }

        /// <summary>Parses the API payload into "units per 1 USD".</summary>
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

        /// <summary>Converts "units per USD" into "BDT per unit".</summary>
        public static Dictionary<string, decimal> ConvertToBdtRates(Dictionary<string, decimal> perUsd)
        {
            decimal bdtPerUsd;
            if (perUsd == null || !perUsd.TryGetValue("BDT", out bdtPerUsd) || bdtPerUsd <= 0m)
            {
                throw new InvalidOperationException("Exchange rate API response is missing the BDT rate.");
            }

            Dictionary<string, decimal> ratesToBdt = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, decimal> pair in perUsd)
            {
                decimal rate = Math.Round(bdtPerUsd / pair.Value, 6, MidpointRounding.AwayFromZero);
                if (rate > 0m)
                {
                    ratesToBdt[pair.Key] = rate;
                }
            }
            ratesToBdt["BDT"] = 1m;
            return ratesToBdt;
        }

        /// <summary>Updates LastApiRateToBdt for every currency the platform knows about.</summary>
        public static int PersistRates(IDictionary<string, decimal> ratesToBdt)
        {
            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                DataTable currencies = DbHelper.ExecuteDataTable(conn, tx, "SELECT CurrencyCode FROM dbo.Currencies;");
                int updated = 0;
                foreach (DataRow row in currencies.Rows)
                {
                    string code = ((string)row["CurrencyCode"]).Trim();
                    decimal rate;
                    if (!ratesToBdt.TryGetValue(code, out rate) || rate <= 0m)
                    {
                        continue;
                    }

                    updated += DbHelper.ExecuteNonQuery(conn, tx,
                        "UPDATE dbo.Currencies SET LastApiRateToBdt = @Rate, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code;",
                        DbHelper.DecimalParam("@Rate", rate, 18, 6),
                        DbHelper.Param("@Code", code));
                }
                return updated;
            });
        }

        private static HttpClient CreateClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(10);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("EdgeTrade/1.0");
            return client;
        }
    }
}
