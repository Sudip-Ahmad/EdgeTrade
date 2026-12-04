using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace EdgeTrade.Data
{
    /// <summary>
    /// Daily snapshots of the live API rate (BDT per unit) in dbo.CurrencyRateHistory.
    /// Every successful live fetch upserts today's row, which feeds the 7-day trend chart.
    /// </summary>
    public class RateHistoryRepository
    {
        internal static void UpsertTodaySnapshot(SqlConnection conn, SqlTransaction tx, string currencyCode, decimal rateToBdt)
        {
            DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.CurrencyRateHistory SET RateToBdt = @Rate, UpdatedAt = GETDATE() " +
                "WHERE CurrencyCode = @Code AND RateDate = CAST(GETDATE() AS DATE); " +
                "IF @@ROWCOUNT = 0 " +
                "    INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt) " +
                "    VALUES (@Code, CAST(GETDATE() AS DATE), @Rate);",
                DbHelper.RateParam("@Rate", rateToBdt),
                DbHelper.Param("@Code", currencyCode));
        }

        /// <summary>Rate history (BDT per unit) per currency for the last <paramref name="days"/> days, oldest first.</summary>
        public Dictionary<string, SortedDictionary<DateTime, decimal>> GetRateHistoryToBdt(int days)
        {
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT CurrencyCode, RateDate, RateToBdt FROM dbo.CurrencyRateHistory " +
                "WHERE RateDate >= DATEADD(DAY, -@Days, CAST(GETDATE() AS DATE)) " +
                "ORDER BY CurrencyCode, RateDate;",
                DbHelper.Param("@Days", Math.Max(1, days)));

            Dictionary<string, SortedDictionary<DateTime, decimal>> history =
                new Dictionary<string, SortedDictionary<DateTime, decimal>>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in table.Rows)
            {
                string code = DbHelper.GetString(row, "CurrencyCode");
                SortedDictionary<DateTime, decimal> series;
                if (!history.TryGetValue(code, out series))
                {
                    series = new SortedDictionary<DateTime, decimal>();
                    history[code] = series;
                }
                series[DbHelper.GetDateTime(row, "RateDate").Date] = DbHelper.GetDecimal(row, "RateToBdt");
            }
            return history;
        }

        /// <summary>
        /// Daily cross rate (price of 1 target in base = TargetRateToBdt / BaseRateToBdt)
        /// for the last <paramref name="days"/> days, built from the stored snapshots.
        /// </summary>
        public static List<KeyValuePair<DateTime, decimal>> BuildCrossSeries(
            Dictionary<string, SortedDictionary<DateTime, decimal>> history,
            string targetCurrency, string baseCurrency)
        {
            List<KeyValuePair<DateTime, decimal>> points = new List<KeyValuePair<DateTime, decimal>>();
            SortedDictionary<DateTime, decimal> target;
            if (!history.TryGetValue(targetCurrency, out target) && targetCurrency != "BDT")
            {
                return points;
            }

            SortedDictionary<DateTime, decimal> baseSeries;
            history.TryGetValue(baseCurrency, out baseSeries);

            IEnumerable<DateTime> dates = target != null ? (IEnumerable<DateTime>)target.Keys
                : baseSeries != null ? (IEnumerable<DateTime>)baseSeries.Keys : new DateTime[0];

            foreach (DateTime date in dates)
            {
                decimal targetRate = targetCurrency == "BDT" ? 1m : LookupOrZero(target, date);
                decimal baseRate = baseCurrency == "BDT" ? 1m : LookupOrZero(baseSeries, date);
                if (targetRate > 0m && baseRate > 0m)
                {
                    points.Add(new KeyValuePair<DateTime, decimal>(date,
                        Math.Round(targetRate / baseRate, 6, MidpointRounding.AwayFromZero)));
                }
            }
            return points;
        }

        private static decimal LookupOrZero(SortedDictionary<DateTime, decimal> series, DateTime date)
        {
            decimal value;
            return series != null && series.TryGetValue(date, out value) ? value : 0m;
        }
    }
}
