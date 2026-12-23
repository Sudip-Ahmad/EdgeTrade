using System;
using System.Data;

namespace EdgeTrade.Data
{
    /// <summary>
    /// The life of a trade:
    ///   AwaitingSeller -> (seller confirms payment) -> AwaitingAdmin -> (admin approves) -> Completed
    ///   An admin can also reject it at any point before Completed -> Rejected (everyone refunded).
    /// </summary>
    public class TradeRepository
    {
        /// <summary>Trades I am part of. MyRole says whether I am the buyer or the seller.</summary>
        public DataTable GetMyTrades(int userId)
        {
            return Db.Query(
                "SELECT t.TradeId, CASE WHEN t.BuyerId = @UserId THEN 'Buyer' ELSE 'Seller' END AS MyRole, " +
                "       CASE WHEN t.BuyerId = @UserId THEN s.Username ELSE b.Username END AS OtherTrader, " +
                "       t.Currency, t.Quantity, t.Price, t.Total, t.PriceCurrency, t.Status, t.CreatedAt, " +
                "       t.PaymentMethod, ISNULL(t.BkashTrxId, 'Wallet') AS Payment " +
                "FROM dbo.Trades t " +
                "JOIN dbo.Users b ON b.UserId = t.BuyerId " +
                "JOIN dbo.Users s ON s.UserId = t.SellerId " +
                "WHERE t.BuyerId = @UserId OR t.SellerId = @UserId " +
                "ORDER BY t.CreatedAt DESC",
                Db.P("@UserId", userId));
        }

        /// <summary>How many trades are waiting for this user to confirm a payment.</summary>
        public int CountWaitingForMe(int userId)
        {
            return (int)Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Trades WHERE SellerId = @UserId AND Status = 'AwaitingSeller'",
                Db.P("@UserId", userId));
        }

        /// <summary>
        /// The seller says "I have received the buyer's payment". Only the seller can do this.
        /// On a bKash trade the money never passes through EdgeTrade, so the fee is held from the seller's wallet here.
        /// </summary>
        public void ConfirmPayment(int tradeId, int sellerId)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                DataTable table = Db.Query(conn, tx,
                    "SELECT * FROM dbo.Trades WITH (UPDLOCK) " +
                    "WHERE TradeId = @TradeId AND SellerId = @SellerId AND Status = 'AwaitingSeller'",
                    Db.P("@TradeId", tradeId), Db.P("@SellerId", sellerId));
                if (table.Rows.Count == 0)
                {
                    throw new InvalidOperationException("Only the seller can confirm this trade, and only while it is awaiting the seller.");
                }

                DataRow t = table.Rows[0];
                if ((string)t["PaymentMethod"] == "bKash")
                {
                    WalletRepository.Lock(conn, tx, sellerId, (string)t["PriceCurrency"], (decimal)t["Fee"]);
                }
                Db.Execute(conn, tx, "UPDATE dbo.Trades SET Status = 'AwaitingAdmin' WHERE TradeId = @TradeId",
                           Db.P("@TradeId", tradeId));
            });
        }
    }
}
