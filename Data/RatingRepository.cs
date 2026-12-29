using System;

namespace EdgeTrade.Data
{
    /// <summary>After a trade is completed, the buyer and the seller can rate each other from 1 to 5.</summary>
    public class RatingRepository
    {
        /// <summary>
        /// Saves my rating of the other trader. The WHERE part checks the rules:
        /// the trade is completed, I was part of it, and I have not rated it before.
        /// </summary>
        public void AddRating(int tradeId, int myUserId, int stars)
        {
            int rows = Db.Execute(
                "INSERT INTO dbo.Ratings (TradeId, RaterId, RatedUserId, Stars) " +
                "SELECT t.TradeId, @Me, CASE WHEN t.BuyerId = @Me THEN t.SellerId ELSE t.BuyerId END, @Stars " +
                "FROM dbo.Trades t " +
                "WHERE t.TradeId = @TradeId AND t.Status = 'Completed' AND (t.BuyerId = @Me OR t.SellerId = @Me) " +
                "  AND NOT EXISTS (SELECT 1 FROM dbo.Ratings r WHERE r.TradeId = t.TradeId AND r.RaterId = @Me)",
                Db.P("@TradeId", tradeId), Db.P("@Me", myUserId), Db.P("@Stars", stars));
            if (rows == 0)
            {
                throw new InvalidOperationException("You can only rate a completed trade, and only once.");
            }
        }
    }
}
