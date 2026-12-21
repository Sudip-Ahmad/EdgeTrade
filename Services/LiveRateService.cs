using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using EdgeTrade.Data;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Gets live rates from https://open.er-api.com/v6/latest/USD (free, no key needed).
    /// The API answers in "units per 1 USD", e.g. { "BDT": 124.8, "EUR": 0.924, ... }.
    /// We convert that to "BDT per 1 unit":  EUR = 124.8 / 0.924 = 135.06 BDT.
    /// </summary>
    public class LiveRateService : IRateProvider
    {
        private const string ApiUrl = "https://open.er-api.com/v6/latest/USD";
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };

        public string SourceName
        {
            get { return "open.er-api.com (live)"; }
        }

        public async Task<Dictionary<string, decimal>> GetRatesToBdtAsync()
        {
            // .NET Framework 4.8 needs this for modern HTTPS sites.
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // 1. Download the JSON text.
            string json = await Http.GetStringAsync(ApiUrl);

            // 2. Read it into a dictionary.
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);
            if ((string)root["result"] != "success")
            {
                throw new Exception("The exchange rate API returned an error.");
            }
            Dictionary<string, object> perUsd = (Dictionary<string, object>)root["rates"];
            decimal usdToBdt = Convert.ToDecimal(perUsd["BDT"]);

            // 3. Convert every currency we trade into "BDT per 1 unit".
            Dictionary<string, decimal> ratesToBdt = new Dictionary<string, decimal>();
            foreach (string code in new CurrencyRepository().GetSavedRates().Keys)
            {
                if (perUsd.ContainsKey(code))
                {
                    decimal unitsPerUsd = Convert.ToDecimal(perUsd[code]);
                    ratesToBdt[code] = Math.Round(usdToBdt / unitsPerUsd, 6);
                }
            }
            ratesToBdt["BDT"] = 1;

            // 4. Save them, so the app still has recent rates the next time it is offline.
            new CurrencyRepository().SaveRates(ratesToBdt);
            return ratesToBdt;
        }
    }
}
