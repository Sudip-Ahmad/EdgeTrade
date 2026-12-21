using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EdgeTrade.Data
{
    /// <summary>The currencies and their saved exchange rates (BDT value of 1 unit).</summary>
    public class CurrencyRepository
    {
        /// <summary>All currencies, for drop-down lists. Columns: CurrencyCode, CurrencyName, RateToBdt.</summary>
        public DataTable GetCurrencies()
        {
            return Db.Query("SELECT CurrencyCode, CurrencyName, RateToBdt FROM dbo.Currencies ORDER BY CurrencyCode");
        }

        /// <summary>The rates saved in the database (used when the internet is down).</summary>
        public Dictionary<string, decimal> GetSavedRates()
        {
            Dictionary<string, decimal> rates = new Dictionary<string, decimal>();
            foreach (DataRow row in GetCurrencies().Rows)
            {
                rates[(string)row["CurrencyCode"]] = (decimal)row["RateToBdt"];
            }
            return rates;
        }

        /// <summary>
        /// Saves fresh live rates so the app has them next time, even offline,
        /// and records today's rate in dbo.RateHistory for the Analytics chart.
        /// </summary>
        public void SaveRates(Dictionary<string, decimal> ratesToBdt)
        {
            foreach (KeyValuePair<string, decimal> rate in ratesToBdt)
            {
                Db.Execute("UPDATE dbo.Currencies SET RateToBdt = @Rate, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code",
                           Db.P("@Rate", rate.Value), Db.P("@Code", rate.Key));

                // Update today's snapshot, or add it if today has none yet.
                Db.Execute("UPDATE dbo.RateHistory SET RateToBdt = @Rate WHERE CurrencyCode = @Code AND RateDate = CAST(GETDATE() AS DATE); " +
                           "IF @@ROWCOUNT = 0 " +
                           "    INSERT INTO dbo.RateHistory (CurrencyCode, RateDate, RateToBdt) " +
                           "    SELECT @Code, CAST(GETDATE() AS DATE), @Rate WHERE EXISTS (SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code)",
                           Db.P("@Rate", rate.Value), Db.P("@Code", rate.Key));
            }
        }

        /// <summary>
        /// Live price of 1 <paramref name="currency"/> in <paramref name="priceCurrency"/>, read inside a transaction.
        /// Example: USD in BDT = 124.82 / 1 = 124.82.   EUR in USD = 135.07 / 124.82 = 1.0821.
        /// </summary>
        public static decimal GetLiveRate(SqlConnection conn, SqlTransaction tx, string currency, string priceCurrency)
        {
            decimal currencyToBdt = (decimal)Db.Scalar(conn, tx, "SELECT RateToBdt FROM dbo.Currencies WHERE CurrencyCode = @Code", Db.P("@Code", currency));
            decimal priceToBdt = (decimal)Db.Scalar(conn, tx, "SELECT RateToBdt FROM dbo.Currencies WHERE CurrencyCode = @Code", Db.P("@Code", priceCurrency));
            return currencyToBdt / priceToBdt;
        }
    }
}
