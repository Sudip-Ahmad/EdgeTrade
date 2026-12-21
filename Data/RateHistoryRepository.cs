using System.Data;

namespace EdgeTrade.Data
{
    /// <summary>Daily rate snapshots, used by the Analytics chart.</summary>
    public class RateHistoryRepository
    {
        /// <summary>
        /// The price of 1 <paramref name="currency"/> in <paramref name="priceCurrency"/> for each of the
        /// last <paramref name="days"/> days, oldest first. Columns: RateDate, Rate.
        /// Both currencies are stored in BDT, so the price is one divided by the other
        /// (the same rule as everywhere else in EdgeTrade).
        /// </summary>
        public DataTable GetHistory(string currency, string priceCurrency, int days)
        {
            return Db.Query(
                "SELECT c.RateDate, c.RateToBdt / p.RateToBdt AS Rate " +
                "FROM dbo.RateHistory c " +
                "JOIN dbo.RateHistory p ON p.RateDate = c.RateDate AND p.CurrencyCode = @PriceCurrency " +
                "WHERE c.CurrencyCode = @Currency " +
                "  AND c.RateDate > DATEADD(DAY, -@Days, CAST(GETDATE() AS DATE)) " +
                "ORDER BY c.RateDate",
                Db.P("@Currency", currency), Db.P("@PriceCurrency", priceCurrency), Db.P("@Days", days));
        }
    }
}
