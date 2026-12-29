using System;
using System.Data;
using EdgeTrade.Models;

namespace EdgeTrade.Data
{
    /// <summary>Ads on the marketplace: list, post, cancel and take.</summary>
    public class OrderRepository
    {
        /// <summary>
        /// Open ads priced in <paramref name="priceCurrency"/>.
        /// side = "Sell" shows sellers (cheapest first), side = "Buy" shows buyers (highest first).
        /// currency = null shows every currency. search = "" shows every trader.
        /// </summary>
        public DataTable GetOrderBook(string side, string priceCurrency, string currency, string search)
        {
            return Db.Query(
                "SELECT o.OrderId, u.Username AS Advertiser, u.FullName AS AdvertiserName, o.Currency, o.Price, o.PriceCurrency, " +
                "       o.Quantity, o.RemainingQuantity, " +
                "       (o.Price - c.RateToBdt / p.RateToBdt) / (c.RateToBdt / p.RateToBdt) * 100 AS VsLive, " +
                "       (SELECT COUNT(*) FROM dbo.Trades t WHERE (t.BuyerId = u.UserId OR t.SellerId = u.UserId) AND t.Status = 'Completed') AS CompletedTrades, " +
                "       (SELECT COUNT(*) FROM dbo.Trades t WHERE (t.BuyerId = u.UserId OR t.SellerId = u.UserId) AND t.Status = 'Rejected') AS RejectedTrades, " +
                "       (SELECT ISNULL(AVG(CAST(r.Stars AS DECIMAL(5,2))), 0) FROM dbo.Ratings r WHERE r.RatedUserId = u.UserId) AS Rating " +
                "FROM dbo.Orders o " +
                "JOIN dbo.Users u ON u.UserId = o.UserId " +
                "JOIN dbo.Currencies c ON c.CurrencyCode = o.Currency " +
                "JOIN dbo.Currencies p ON p.CurrencyCode = o.PriceCurrency " +
                "WHERE o.Side = @Side AND o.PriceCurrency = @PriceCurrency AND o.Status = 'Open' " +
                "  AND u.Status = 'Active' AND (@Currency IS NULL OR o.Currency = @Currency) " +
                "  AND (u.FullName LIKE '%' + @Search + '%' OR u.Username LIKE '%' + @Search + '%' " +
                "       OR o.Currency LIKE '%' + @Search + '%' OR c.CurrencyName LIKE '%' + @Search + '%') " +
                "ORDER BY CASE WHEN @Side = 'Sell' THEN o.Price END ASC, " +
                "         CASE WHEN @Side = 'Buy' THEN o.Price END DESC, o.CreatedAt",
                Db.P("@Side", side), Db.P("@PriceCurrency", priceCurrency),
                Db.P("@Currency", currency), Db.P("@Search", search));
        }

        /// <summary>My own ads.</summary>
        public DataTable GetMyOrders(int userId)
        {
            return Db.Query(
                "SELECT OrderId, Side, Currency, Price, PriceCurrency, Quantity, RemainingQuantity, EscrowAmount, Status, CreatedAt " +
                "FROM dbo.Orders WHERE UserId = @UserId " +
                "ORDER BY CASE WHEN Status = 'Open' THEN 0 ELSE 1 END, CreatedAt DESC",
                Db.P("@UserId", userId));
        }

        /// <summary>Posts an ad. Checks the price band and locks the money in escrow.</summary>
        public int PostOrder(int userId, string side, string currency, string priceCurrency, decimal quantity, decimal price)
        {
            // Build a SellOrder or a BuyOrder; each one knows what has to be locked (polymorphism).
            Order order = side == "Sell"
                ? (Order)new SellOrder(0, userId, currency, priceCurrency, quantity, quantity, price)
                : new BuyOrder(0, userId, currency, priceCurrency, quantity, quantity, price);

            int newId = 0;
            Db.RunInTransaction((conn, tx) =>
            {
                // 1. The price must be within the allowed band around the live rate.
                decimal bandPct, feePct;
                AdminRepository.GetSettings(conn, tx, out bandPct, out feePct);
                decimal liveRate = CurrencyRepository.GetLiveRate(conn, tx, currency, priceCurrency);
                if (Math.Abs(price - liveRate) / liveRate * 100 > bandPct)
                {
                    throw new PriceBandException(price, liveRate, bandPct);
                }

                // 2. Lock the money behind the ad (throws if the wallet does not have enough).
                decimal escrow = order.EscrowFor(quantity);
                WalletRepository.Lock(conn, tx, userId, order.EscrowCurrency, escrow);

                // 3. Save the ad.
                newId = (int)Db.Scalar(conn, tx,
                    "INSERT INTO dbo.Orders (UserId, Side, Currency, PriceCurrency, Quantity, RemainingQuantity, Price, EscrowAmount) " +
                    "VALUES (@UserId, @Side, @Currency, @PriceCurrency, @Qty, @Qty, @Price, @Escrow); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@UserId", userId), Db.P("@Side", side), Db.P("@Currency", currency),
                    Db.P("@PriceCurrency", priceCurrency), Db.P("@Qty", quantity), Db.P("@Price", price),
                    Db.P("@Escrow", escrow));
            });
            return newId;
        }

        /// <summary>Cancels my ad and gives its locked money back.</summary>
        public void CancelOrder(int orderId, int userId)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                DataTable table = Db.Query(conn, tx,
                    "SELECT * FROM dbo.Orders WITH (UPDLOCK) WHERE OrderId = @OrderId AND UserId = @UserId AND Status = 'Open'",
                    Db.P("@OrderId", orderId), Db.P("@UserId", userId));
                if (table.Rows.Count == 0)
                {
                    throw new InvalidOperationException("This ad is no longer open.");
                }

                Order order = Order.FromRow(table.Rows[0]);
                decimal escrow = (decimal)table.Rows[0]["EscrowAmount"];
                WalletRepository.Release(conn, tx, userId, order.EscrowCurrency, escrow);

                Db.Execute(conn, tx,
                    "UPDATE dbo.Orders SET Status = 'Cancelled', EscrowAmount = 0 WHERE OrderId = @OrderId",
                    Db.P("@OrderId", orderId));
            });
        }

        /// <summary>
        /// Takes (part of) someone's ad. NO money is paid yet:
        /// both sides' money is held in escrow until the seller confirms and an admin approves.
        /// bkashTrxId = null means the wallet pays. Otherwise the buyer already paid the seller by bKash,
        /// outside EdgeTrade, so only the seller's side is held.
        /// Returns the new trade number.
        /// </summary>
        public int TakeOrder(int orderId, int takerId, decimal quantity, string bkashTrxId)
        {
            bool payByBkash = bkashTrxId != null;
            int tradeId = 0;
            Db.RunInTransaction((conn, tx) =>
            {
                // UPDLOCK: nobody else can take this ad until our transaction finishes.
                DataTable table = Db.Query(conn, tx,
                    "SELECT * FROM dbo.Orders WITH (UPDLOCK) WHERE OrderId = @OrderId",
                    Db.P("@OrderId", orderId));
                if (table.Rows.Count == 0 || (string)table.Rows[0]["Status"] != "Open")
                {
                    throw new InvalidOperationException("This ad is no longer available.");
                }

                Order order = Order.FromRow(table.Rows[0]);
                if (order.UserId == takerId)
                {
                    throw new SelfTradeException();
                }
                if (quantity > order.RemainingQuantity)
                {
                    throw new InvalidOperationException("Only " + order.RemainingQuantity.ToString("N2") + " " + order.Currency + " is left on this ad.");
                }

                if (payByBkash && !(order is SellOrder && order.PriceCurrency == "BDT"))
                {
                    throw new InvalidOperationException("bKash can only be used to buy from an ad priced in BDT.");
                }
                if (payByBkash && (int)Db.Scalar(conn, tx, "SELECT COUNT(*) FROM dbo.Trades WHERE BkashTrxId = @TrxId", Db.P("@TrxId", bkashTrxId)) > 0)
                {
                    throw new InvalidOperationException("This bKash transaction ID was already used for another trade.");
                }

                decimal bandPct, feePct;
                AdminRepository.GetSettings(conn, tx, out bandPct, out feePct);
                decimal total = order.TotalFor(quantity);
                decimal fee = Math.Round(total * feePct / 100, 6);

                // 1. The taker locks their side (buyer locks the price, seller locks the currency).
                //    A bKash buyer pays outside EdgeTrade, so nothing is taken from their wallet.
                if (!payByBkash)
                {
                    WalletRepository.Lock(conn, tx, takerId, order.TakerCurrency, order.TakerPays(quantity));
                }

                // 2. This part of the ad's escrow now belongs to the trade (it stays in the owner's Escrow).
                decimal left = order.RemainingQuantity - quantity;
                Db.Execute(conn, tx,
                    "UPDATE dbo.Orders SET RemainingQuantity = @Left, EscrowAmount = EscrowAmount - @Used, " +
                    "       Status = CASE WHEN @Left = 0 THEN 'Filled' ELSE 'Open' END " +
                    "WHERE OrderId = @OrderId",
                    Db.P("@Left", left), Db.P("@Used", order.EscrowFor(quantity)), Db.P("@OrderId", orderId));

                // 3. Record the trade. On a Sell ad the taker is the buyer; on a Buy ad the taker is the seller.
                int buyerId = order is SellOrder ? takerId : order.UserId;
                int sellerId = order is SellOrder ? order.UserId : takerId;
                tradeId = (int)Db.Scalar(conn, tx,
                    "INSERT INTO dbo.Trades (OrderId, BuyerId, SellerId, Currency, PriceCurrency, Quantity, Price, Total, Fee, PaymentMethod, BkashTrxId, Status) " +
                    "VALUES (@OrderId, @Buyer, @Seller, @Currency, @PriceCurrency, @Qty, @Price, @Total, @Fee, @Method, @TrxId, 'AwaitingSeller'); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@OrderId", orderId), Db.P("@Buyer", buyerId), Db.P("@Seller", sellerId),
                    Db.P("@Currency", order.Currency), Db.P("@PriceCurrency", order.PriceCurrency),
                    Db.P("@Qty", quantity), Db.P("@Price", order.Price), Db.P("@Total", total), Db.P("@Fee", fee),
                    Db.P("@Method", payByBkash ? "bKash" : "Wallet"),
                    Db.P("@TrxId", bkashTrxId));
            });
            return tradeId;
        }

        /// <summary>One ad, for the "take ad" window.</summary>
        public DataRow GetOrder(int orderId)
        {
            DataTable table = Db.Query(
                "SELECT o.*, u.Username AS Advertiser, ISNULL(u.BkashNumber, '') AS BkashNumber " +
                "FROM dbo.Orders o JOIN dbo.Users u ON u.UserId = o.UserId WHERE o.OrderId = @OrderId",
                Db.P("@OrderId", orderId));
            return table.Rows.Count == 0 ? null : table.Rows[0];
        }
    }
}
