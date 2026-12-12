using System;
using System.Data;

namespace EdgeTrade.Data
{
    /// <summary>Read-side queries over executed trades (ledger, receipts, analytics).</summary>
    public class TradeRepository
    {
        /// <summary>
        /// The user's trade ledger. Side is relative to the user; the platform fee is
        /// paid by the seller in QuoteCurrency, so NetQuoteAmount is what the user
        /// paid (Buy) or received (Sell) in QuoteCurrency.
        /// </summary>
        public DataTable GetTradesByUser(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT t.TradeId, t.OrderId, t.ExecutedAt, t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, " +
                "       CASE WHEN t.BuyerUserId = @UserId THEN 'Buy' ELSE 'Sell' END AS Side, " +
                "       cp.Username AS Counterparty, t.TradedQuantity, t.BaseCurrency, t.AgreedRate, " +
                "       t.QuoteTotalAmount, t.QuoteCurrency, " +
                "       CASE WHEN t.SellerUserId = @UserId THEN t.PlatformFeeAmount ELSE 0 END AS FeePaid, " +
                "       CASE WHEN t.SellerUserId = @UserId THEN t.QuoteTotalAmount - t.PlatformFeeAmount " +
                "            ELSE t.QuoteTotalAmount END AS NetQuoteAmount, " +
                "       t.Status, t.SellerConfirmedAt, t.ReviewedAt, t.AdminNote, t.BuyerUserId, t.SellerUserId, cp.FullName AS CounterpartyName " +
                "FROM dbo.Trades t " +
                "INNER JOIN dbo.Users cp ON cp.UserId = CASE WHEN t.BuyerUserId = @UserId THEN t.SellerUserId ELSE t.BuyerUserId END " +
                "WHERE t.BuyerUserId = @UserId OR t.SellerUserId = @UserId " +
                "ORDER BY t.ExecutedAt DESC, t.TradeId DESC;",
                DbHelper.Param("@UserId", userId));
        }

        /// <summary>
        /// Everything that moved money for a user, newest first: P2P BUY / P2P SELL trades,
        /// DEPOSIT requests and WITHDRAW payouts.
        /// Columns: Ref, RefId, Kind (Trade/Deposit/Withdrawal), At, Pair, Type, Rate, Amount, Currency,
        /// QuoteTotal, QuoteCurrency, Fee, FeeCurrency, Status, Counterparty.
        /// </summary>
        public DataTable GetLedger(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT 'T-' + RIGHT('00000' + CAST(t.TradeId AS VARCHAR(10)), 5) AS Ref, t.TradeId AS RefId, 'Trade' AS Kind, " +
                "       t.ExecutedAt AS At, t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, " +
                "       CASE WHEN t.BuyerUserId = @UserId THEN 'P2P BUY' ELSE 'P2P SELL' END AS Type, " +
                "       t.AgreedRate AS Rate, t.TradedQuantity AS Amount, t.BaseCurrency AS Currency, " +
                "       t.QuoteTotalAmount AS QuoteTotal, t.QuoteCurrency, " +
                "       CASE WHEN t.SellerUserId = @UserId THEN t.PlatformFeeAmount ELSE CAST(0 AS DECIMAL(18,4)) END AS Fee, " +
                "       t.QuoteCurrency AS FeeCurrency, " +
                "       CASE t.Status WHEN 'Completed' THEN 'Settled' WHEN 'AwaitingSeller' THEN 'Awaiting seller' " +
                "            WHEN 'AwaitingAdmin' THEN 'Awaiting admin' ELSE t.Status END AS Status, cp.Username AS Counterparty " +
                "FROM dbo.Trades t " +
                "INNER JOIN dbo.Users cp ON cp.UserId = CASE WHEN t.BuyerUserId = @UserId THEN t.SellerUserId ELSE t.BuyerUserId END " +
                "WHERE t.BuyerUserId = @UserId OR t.SellerUserId = @UserId " +
                "UNION ALL " +
                "SELECT 'D-' + RIGHT('00000' + CAST(d.RequestId AS VARCHAR(10)), 5), d.RequestId, 'Deposit', d.RequestedAt, d.CurrencyCode, " +
                "       'DEPOSIT', NULL, d.Amount, d.CurrencyCode, NULL, NULL, CAST(0 AS DECIMAL(18,4)), d.CurrencyCode, d.Status, " +
                "       d.PaymentMethod + ' · ' + d.ReferenceNo " +
                "FROM dbo.DepositRequests d WHERE d.UserId = @UserId " +
                "UNION ALL " +
                "SELECT 'W-' + RIGHT('00000' + CAST(w.WithdrawalId AS VARCHAR(10)), 5), w.WithdrawalId, 'Withdrawal', w.CreatedAt, w.CurrencyCode, " +
                "       'WITHDRAW', NULL, w.Amount, w.CurrencyCode, NULL, NULL, CAST(0 AS DECIMAL(18,4)), w.CurrencyCode, w.Status, " +
                "       w.Destination " +
                "FROM dbo.Withdrawals w WHERE w.UserId = @UserId " +
                "ORDER BY At DESC;",
                DbHelper.Param("@UserId", userId));
        }

        /// <summary>Full details of one trade for the receipt dialog, or null.</summary>
        public DataRow GetTradeReceipt(int tradeId)
        {
            return DbHelper.ExecuteDataRow(
                "SELECT t.TradeId, t.OrderId, o.OrderSide, t.ExecutedAt, t.BaseCurrency, t.QuoteCurrency, " +
                "       t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, t.TradedQuantity, t.AgreedRate, " +
                "       t.QuoteTotalAmount, t.PlatformFeeAmount, t.QuoteTotalAmount - t.PlatformFeeAmount AS SellerNetAmount, " +
                "       t.BuyerUserId, b.Username AS BuyerUsername, b.FullName AS BuyerFullName, " +
                "       t.SellerUserId, s.Username AS SellerUsername, s.FullName AS SellerFullName, " +
                "       t.Status, t.SellerConfirmedAt, t.ReviewedAt, t.AdminNote " +
                "FROM dbo.Trades t " +
                "INNER JOIN dbo.MarketOrders o ON o.OrderId = t.OrderId " +
                "INNER JOIN dbo.Users b ON b.UserId = t.BuyerUserId " +
                "INNER JOIN dbo.Users s ON s.UserId = t.SellerUserId " +
                "WHERE t.TradeId = @TradeId;",
                DbHelper.Param("@TradeId", tradeId));
        }

        /// <summary>Most recent trades for a pair (market tape).</summary>
        public DataTable GetRecentTrades(string baseCurrency, string quoteCurrency, int top)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT TOP (@Top) t.TradeId, t.ExecutedAt, t.TradedQuantity, t.AgreedRate, t.QuoteTotalAmount " +
                "FROM dbo.Trades t " +
                "WHERE t.BaseCurrency = @Base AND t.QuoteCurrency = @Quote AND t.Status = 'Completed' " +
                "ORDER BY t.ExecutedAt DESC, t.TradeId DESC;",
                DbHelper.Param("@Top", Math.Max(1, top)),
                DbHelper.Param("@Base", baseCurrency),
                DbHelper.Param("@Quote", quoteCurrency));
        }

        /// <summary>Daily OHLC-style summary for a pair over the last <paramref name="days"/> days.</summary>
        public DataTable GetDailyPriceHistory(string baseCurrency, string quoteCurrency, int days)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT CAST(t.ExecutedAt AS DATE) AS TradeDate, " +
                "       MIN(t.AgreedRate) AS LowRate, MAX(t.AgreedRate) AS HighRate, " +
                "       CAST(SUM(t.QuoteTotalAmount) / NULLIF(SUM(t.TradedQuantity), 0) AS DECIMAL(18,6)) AS AvgRate, " +
                "       SUM(t.TradedQuantity) AS Volume, COUNT(*) AS TradeCount " +
                "FROM dbo.Trades t " +
                "WHERE t.BaseCurrency = @Base AND t.QuoteCurrency = @Quote AND t.Status = 'Completed' " +
                "  AND t.ExecutedAt >= DATEADD(DAY, -@Days, CAST(GETDATE() AS DATE)) " +
                "GROUP BY CAST(t.ExecutedAt AS DATE) " +
                "ORDER BY TradeDate;",
                DbHelper.Param("@Base", baseCurrency),
                DbHelper.Param("@Quote", quoteCurrency),
                DbHelper.Param("@Days", Math.Max(1, days)));
        }

        /// <summary>Totals for the analytics view: trade count, volume and fees paid, valued in BDT.</summary>
        public DataRow GetUserTradeSummary(int userId)
        {
            return DbHelper.ExecuteDataRow(
                "SELECT COUNT(*) AS TotalTrades, " +
                "       SUM(CASE WHEN t.BuyerUserId = @UserId THEN 1 ELSE 0 END) AS BuyCount, " +
                "       SUM(CASE WHEN t.SellerUserId = @UserId THEN 1 ELSE 0 END) AS SellCount, " +
                "       CAST(ISNULL(SUM(t.QuoteTotalAmount * q.LastApiRateToBdt), 0) AS DECIMAL(18,4)) AS VolumeBdt, " +
                "       CAST(ISNULL(SUM(CASE WHEN t.SellerUserId = @UserId THEN t.PlatformFeeAmount * q.LastApiRateToBdt ELSE 0 END), 0) " +
                "            AS DECIMAL(18,4)) AS FeesPaidBdt " +
                "FROM dbo.Trades t " +
                "INNER JOIN dbo.Currencies q ON q.CurrencyCode = t.QuoteCurrency " +
                "WHERE (t.BuyerUserId = @UserId OR t.SellerUserId = @UserId) AND t.Status = 'Completed';",
                DbHelper.Param("@UserId", userId));
        }

        /// <summary>All trades, newest first (admin monitoring).</summary>
        public DataTable GetAllTrades(int top)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT TOP (@Top) t.TradeId, t.ExecutedAt, t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, " +
                "       b.Username AS Buyer, s.Username AS Seller, t.TradedQuantity, t.AgreedRate, " +
                "       t.QuoteTotalAmount, t.PlatformFeeAmount, t.QuoteCurrency, t.Status " +
                "FROM dbo.Trades t " +
                "INNER JOIN dbo.Users b ON b.UserId = t.BuyerUserId " +
                "INNER JOIN dbo.Users s ON s.UserId = t.SellerUserId " +
                "ORDER BY t.ExecutedAt DESC, t.TradeId DESC;",
                DbHelper.Param("@Top", Math.Max(1, top)));
        }
    }
}
