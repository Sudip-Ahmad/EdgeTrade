using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Data
{
    /// <summary>
    /// Order book, escrow locking, ±price-band validation and atomic trade settlement.
    /// The marketplace is always priced in the viewer's BaseCurrency (QuoteCurrency filter).
    /// </summary>
    public class MarketOrderRepository
    {
        public const string DirectionBuyBelow = "BuyBelow";
        public const string DirectionSellAbove = "SellAbove";

        public const string WatcherWatching = "Watching";
        public const string WatcherTriggered = "Triggered";
        public const string WatcherCancelled = "Cancelled";

        private const string OrderColumns =
            "o.OrderId, o.CreatorUserId, o.OrderSide, o.BaseCurrency, o.QuoteCurrency, o.TotalQuantity, " +
            "o.RemainingQuantity, o.MinOrderLimit, o.MaxOrderLimit, o.OfferedRate, o.EscrowLockedAmount, " +
            "o.Status, o.CreatedAt";

        // ---------------------------------------------------------------
        // Order book queries
        // ---------------------------------------------------------------

        /// <summary>Seller rates (asks) priced in the viewer's BaseCurrency, cheapest first.</summary>
        public List<MarketOrder> GetSellOffers(User viewer)
        {
            return GetSellOffers(viewer, null);
        }

        public List<MarketOrder> GetSellOffers(User viewer, string baseCurrencyFilter)
        {
            RequireViewer(viewer);
            return GetOrderBook(MarketOrder.SideSellOffer, viewer.BaseCurrency, baseCurrencyFilter);
        }

        /// <summary>Buyer rates (bids) priced in the viewer's BaseCurrency, highest first.</summary>
        public List<MarketOrder> GetBuyBids(User viewer)
        {
            return GetBuyBids(viewer, null);
        }

        public List<MarketOrder> GetBuyBids(User viewer, string baseCurrencyFilter)
        {
            RequireViewer(viewer);
            return GetOrderBook(MarketOrder.SideBuyBid, viewer.BaseCurrency, baseCurrencyFilter);
        }

        public List<MarketOrder> GetOrderBook(string orderSide, string quoteCurrency, string baseCurrencyFilter)
        {
            string sortDirection = orderSide == MarketOrder.SideSellOffer ? "ASC" : "DESC";
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT " + OrderColumns + ", u.Username AS CreatorUsername " +
                "FROM dbo.MarketOrders o " +
                "INNER JOIN dbo.Users u ON u.UserId = o.CreatorUserId " +
                "WHERE o.OrderSide = @Side AND o.QuoteCurrency = @Quote " +
                "  AND o.Status IN ('Open', 'PartiallyFilled') AND o.RemainingQuantity > 0 " +
                "  AND u.Status = 'Active' " +
                "  AND (@Base IS NULL OR o.BaseCurrency = @Base) " +
                "ORDER BY o.OfferedRate " + sortDirection + ", o.CreatedAt ASC;",
                DbHelper.Param("@Side", orderSide),
                DbHelper.Param("@Quote", Validator.NormalizeCurrencyCode(quoteCurrency)),
                new SqlParameter("@Base", SqlDbType.Char, 3)
                {
                    Value = string.IsNullOrWhiteSpace(baseCurrencyFilter)
                        ? (object)DBNull.Value
                        : Validator.NormalizeCurrencyCode(baseCurrencyFilter)
                });
            return MapOrders(table);
        }

        public MarketOrder GetOrderById(int orderId)
        {
            DataRow row = DbHelper.ExecuteDataRow(
                "SELECT " + OrderColumns + ", u.Username AS CreatorUsername " +
                "FROM dbo.MarketOrders o INNER JOIN dbo.Users u ON u.UserId = o.CreatorUserId " +
                "WHERE o.OrderId = @OrderId;",
                DbHelper.Param("@OrderId", orderId));
            return row == null ? null : MapOrder(row);
        }

        public List<MarketOrder> GetOrdersByUser(int userId, bool includeClosed)
        {
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT " + OrderColumns + ", u.Username AS CreatorUsername " +
                "FROM dbo.MarketOrders o INNER JOIN dbo.Users u ON u.UserId = o.CreatorUserId " +
                "WHERE o.CreatorUserId = @UserId " +
                "  AND (@IncludeClosed = 1 OR o.Status IN ('Open', 'PartiallyFilled')) " +
                "ORDER BY o.CreatedAt DESC;",
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@IncludeClosed", includeClosed));
            return MapOrders(table);
        }

        // ---------------------------------------------------------------
        // Price band
        // ---------------------------------------------------------------

        /// <summary>Live benchmark: price of 1 BaseCurrency in QuoteCurrency (BaseRateToBdt / QuoteRateToBdt).</summary>
        public decimal GetBenchmarkRate(string baseCurrency, string quoteCurrency)
        {
            using (SqlConnection conn = DbHelper.OpenConnection())
            {
                return GetBenchmarkRate(conn, null, Validator.NormalizeCurrencyCode(baseCurrency),
                    Validator.NormalizeCurrencyCode(quoteCurrency));
            }
        }

        public decimal GetMaxPriceBandPct()
        {
            using (SqlConnection conn = DbHelper.OpenConnection())
            {
                decimal band;
                decimal fee;
                LoadSettings(conn, null, out band, out fee);
                return band;
            }
        }

        /// <summary>Throws <see cref="PriceBandViolationException"/> when |offered − benchmark| exceeds the band.</summary>
        public static void ValidatePriceBand(decimal offeredRate, decimal benchmarkRate, decimal maxBandPct)
        {
            ValidatePriceBand(offeredRate, benchmarkRate, maxBandPct, null, null);
        }

        /// <summary>
        /// Same check, with the pair in the message: the exception states the exact
        /// allowed min/max rate range in <paramref name="quoteCurrency"/>.
        /// </summary>
        public static void ValidatePriceBand(decimal offeredRate, decimal benchmarkRate, decimal maxBandPct,
                                             string baseCurrency, string quoteCurrency)
        {
            decimal deviation = CurrencyConverter.DeviationPercent(offeredRate, benchmarkRate);
            if (Math.Abs(deviation) > maxBandPct)
            {
                throw new PriceBandViolationException(offeredRate, benchmarkRate, deviation, maxBandPct,
                    baseCurrency, quoteCurrency);
            }
        }

        // ---------------------------------------------------------------
        // Order creation / cancellation (escrow)
        // ---------------------------------------------------------------

        /// <summary>Posts a sell offer and locks <paramref name="quantity"/> of BaseCurrency in escrow.</summary>
        public int CreateSellOffer(int userId, string baseCurrency, string quoteCurrency, decimal quantity,
                                   decimal minOrderLimit, decimal maxOrderLimit, decimal offeredRate)
        {
            return CreateOrder(MarketOrder.SideSellOffer, userId, baseCurrency, quoteCurrency,
                quantity, minOrderLimit, maxOrderLimit, offeredRate);
        }

        /// <summary>Posts a buy bid and locks Quantity × OfferedRate of QuoteCurrency in escrow.</summary>
        public int CreateBuyBid(int userId, string baseCurrency, string quoteCurrency, decimal quantity,
                                decimal minOrderLimit, decimal maxOrderLimit, decimal offeredRate)
        {
            return CreateOrder(MarketOrder.SideBuyBid, userId, baseCurrency, quoteCurrency,
                quantity, minOrderLimit, maxOrderLimit, offeredRate);
        }

        private int CreateOrder(string side, int userId, string baseCurrency, string quoteCurrency, decimal quantity,
                                decimal minOrderLimit, decimal maxOrderLimit, decimal offeredRate)
        {
            string baseCode = Validator.NormalizeCurrencyCode(baseCurrency);
            string quoteCode = Validator.NormalizeCurrencyCode(quoteCurrency);
            decimal qty = Math.Round(quantity, 4);
            decimal min = Math.Round(minOrderLimit, 4);
            decimal max = Math.Round(maxOrderLimit, 4);
            decimal rate = Math.Round(offeredRate, 6);

            if (baseCode == quoteCode)
            {
                throw new ArgumentException("Base and quote currency must differ.");
            }
            if (qty <= 0m)
            {
                throw new ArgumentOutOfRangeException("quantity", "Quantity must be greater than zero.");
            }
            if (rate <= 0m)
            {
                throw new ArgumentOutOfRangeException("offeredRate", "Rate must be greater than zero.");
            }
            if (min <= 0m || max < min)
            {
                throw new ArgumentException("Order limits must satisfy 0 < Min ≤ Max.");
            }
            if (min > qty)
            {
                throw new ArgumentException("Minimum order limit cannot exceed the total quantity.");
            }
            if (max > qty)
            {
                max = qty;
            }

            // Escrow uses the same rules as the domain model.
            MarketOrder draft = MarketOrder.Create(side, 0, userId, null, baseCode, quoteCode,
                qty, qty, min, max, rate, 0m, MarketOrder.StatusOpen, DateTime.Now);
            decimal escrow = draft.CalculateEscrowAmount(qty);

            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                RequireActiveUser(conn, tx, userId);
                RequireActiveCurrency(conn, tx, baseCode);
                RequireActiveCurrency(conn, tx, quoteCode);

                decimal band;
                decimal fee;
                LoadSettings(conn, tx, out band, out fee);
                // Benchmark = latest live API rate persisted in dbo.Currencies by LiveApiRateService.
                ValidatePriceBand(rate, GetBenchmarkRate(conn, tx, baseCode, quoteCode), band, baseCode, quoteCode);

                WalletRepository.EnsureWallet(conn, tx, userId, draft.EscrowCurrency);
                WalletRepository.LockEscrow(conn, tx, userId, draft.EscrowCurrency, escrow);

                int orderId = Convert.ToInt32(DbHelper.ExecuteScalar(conn, tx,
                    "INSERT INTO dbo.MarketOrders (CreatorUserId, OrderSide, BaseCurrency, QuoteCurrency, TotalQuantity, " +
                    "    RemainingQuantity, MinOrderLimit, MaxOrderLimit, OfferedRate, EscrowLockedAmount, Status) " +
                    "VALUES (@UserId, @Side, @Base, @Quote, @Qty, @Qty, @Min, @Max, @Rate, @Escrow, 'Open'); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@UserId", userId),
                    DbHelper.Param("@Side", side),
                    DbHelper.Param("@Base", baseCode),
                    DbHelper.Param("@Quote", quoteCode),
                    DbHelper.AmountParam("@Qty", qty),
                    DbHelper.AmountParam("@Min", min),
                    DbHelper.AmountParam("@Max", max),
                    DbHelper.RateParam("@Rate", rate),
                    DbHelper.AmountParam("@Escrow", escrow)));

                AuditRepository.Log(conn, tx,
                    "Posted " + (side == MarketOrder.SideSellOffer ? "a sell" : "a buy") + " ad #" + orderId + ": "
                    + CurrencyConverter.FormatAmount(qty, baseCode) + " @ " + CurrencyConverter.FormatRate(rate) + " " + quoteCode
                    + " (escrow " + CurrencyConverter.FormatAmount(escrow, draft.EscrowCurrency) + ")",
                    AuditRepository.LevelInfo);
                return orderId;
            });
        }

        /// <summary>Cancels the caller's own order and releases the remaining escrow.</summary>
        public void CancelOrder(int orderId, int requestingUserId)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                MarketOrder order = LoadOrderForUpdate(conn, tx, orderId);
                if (order.CreatorUserId != requestingUserId)
                {
                    throw new UnauthorizedAccessException("You can only cancel your own orders.");
                }
                CancelOrderCore(conn, tx, order);
            });
        }

        /// <summary>Cancels any order (admin moderation) inside the caller's transaction.</summary>
        internal static void CancelOrderInternal(SqlConnection conn, SqlTransaction tx, int orderId)
        {
            CancelOrderCore(conn, tx, LoadOrderForUpdate(conn, tx, orderId));
        }

        private static void CancelOrderCore(SqlConnection conn, SqlTransaction tx, MarketOrder order)
        {
            if (!order.IsActive)
            {
                throw new InvalidOperationException("Order #" + order.OrderId + " is already " + order.Status + ".");
            }

            WalletRepository.ReleaseEscrow(conn, tx, order.CreatorUserId, order.EscrowCurrency, order.EscrowLockedAmount);
            DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.MarketOrders SET Status = 'Cancelled', EscrowLockedAmount = 0 WHERE OrderId = @OrderId;",
                DbHelper.Param("@OrderId", order.OrderId));

            bool byOwner = Session.CurrentUser == null || Session.CurrentUser.UserId == order.CreatorUserId;
            AuditRepository.Log(conn, tx,
                (byOwner ? "Cancelled ad #" : "Force-cancelled ad #") + order.OrderId + " (" + order.PairSymbol + ") and released "
                + CurrencyConverter.FormatAmount(order.EscrowLockedAmount, order.EscrowCurrency) + " from escrow",
                byOwner ? AuditRepository.LevelInfo : AuditRepository.LevelWarning);
        }

        // ---------------------------------------------------------------
        // Held trades: open → seller confirms → admin approves (or rejects)
        // ---------------------------------------------------------------

        /// <summary>
        /// Takes <paramref name="quantity"/> (BaseCurrency) from an order and opens a <b>held</b> trade in one
        /// atomic SqlTransaction: self-trade check, fill limits and ±band re-validation against the live
        /// benchmark, then both sides' funds are held by EdgeTrade (escrow) — the buyer's payment and the
        /// seller's currency. No money changes hands yet: the trade waits for the seller to confirm the
        /// payment arrived (<see cref="ConfirmPaymentReceived"/>) and for an admin to approve it
        /// (<see cref="AdminRepository.ApproveTrade"/>). The 0.50% fee is calculated now and collected on approval.
        /// Returns the new TradeId.
        /// </summary>
        public int ExecuteTrade(int orderId, int takerUserId, decimal quantity)
        {
            decimal qty = Math.Round(quantity, 4);
            if (qty <= 0m)
            {
                throw new ArgumentOutOfRangeException("quantity", "Quantity must be greater than zero.");
            }

            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                MarketOrder order = LoadOrderForUpdate(conn, tx, orderId);

                if (order.CreatorUserId == takerUserId)
                {
                    throw new SelfTradeException(orderId, takerUserId);
                }
                RequireActiveUser(conn, tx, takerUserId);
                order.ValidateFillQuantity(qty);

                decimal maxBandPct;
                decimal feePct;
                LoadSettings(conn, tx, out maxBandPct, out feePct);
                ValidatePriceBand(order.OfferedRate, GetBenchmarkRate(conn, tx, order.BaseCurrency, order.QuoteCurrency),
                    maxBandPct, order.BaseCurrency, order.QuoteCurrency);

                decimal quoteTotal = order.CalculateQuoteTotal(qty);
                decimal fee = Math.Round(quoteTotal * feePct / 100m, 4, MidpointRounding.AwayFromZero);

                int buyerId;
                int sellerId;
                decimal orderEscrowUsed;

                if (order is SellOfferOrder)
                {
                    // The maker (seller) already escrowed the BaseCurrency when posting; that quantity is now
                    // reserved for this trade. The taker (buyer) puts the payment on hold: Available → Escrow.
                    sellerId = order.CreatorUserId;
                    buyerId = takerUserId;
                    WalletRepository.LockEscrow(conn, tx, buyerId, order.QuoteCurrency, quoteTotal);
                    orderEscrowUsed = qty;
                }
                else
                {
                    // The maker (buyer) already escrowed the QuoteCurrency payment; the taker (seller) puts the
                    // BaseCurrency on hold: Available → Escrow.
                    buyerId = order.CreatorUserId;
                    sellerId = takerUserId;
                    WalletRepository.LockEscrow(conn, tx, sellerId, order.BaseCurrency, qty);
                    orderEscrowUsed = Math.Min(quoteTotal, order.EscrowLockedAmount);
                    if (quoteTotal > orderEscrowUsed)
                    {
                        // Rounding residue across partial fills: the buyer holds the difference too.
                        WalletRepository.LockEscrow(conn, tx, buyerId, order.QuoteCurrency, quoteTotal - orderEscrowUsed);
                    }
                }

                decimal newRemaining = order.RemainingQuantity - qty;
                decimal newEscrow = order.EscrowLockedAmount - orderEscrowUsed;
                string newStatus = newRemaining == 0m ? MarketOrder.StatusFilled : MarketOrder.StatusPartiallyFilled;
                if (newRemaining == 0m && newEscrow > 0m)
                {
                    // Return any rounding surplus to the order creator.
                    WalletRepository.ReleaseEscrow(conn, tx, order.CreatorUserId, order.EscrowCurrency, newEscrow);
                    newEscrow = 0m;
                }

                DbHelper.ExecuteNonQuery(conn, tx,
                    "UPDATE dbo.MarketOrders SET RemainingQuantity = @Remaining, EscrowLockedAmount = @Escrow, Status = @Status " +
                    "WHERE OrderId = @OrderId;",
                    DbHelper.AmountParam("@Remaining", newRemaining),
                    DbHelper.AmountParam("@Escrow", newEscrow),
                    DbHelper.Param("@Status", newStatus),
                    DbHelper.Param("@OrderId", orderId));

                int tradeId = Convert.ToInt32(DbHelper.ExecuteScalar(conn, tx,
                    "INSERT INTO dbo.Trades (OrderId, BuyerUserId, SellerUserId, BaseCurrency, QuoteCurrency, " +
                    "    TradedQuantity, AgreedRate, QuoteTotalAmount, PlatformFeeAmount, Status, OrderEscrowUsed) " +
                    "VALUES (@OrderId, @Buyer, @Seller, @Base, @Quote, @Qty, @Rate, @Total, @Fee, @Status, @EscrowUsed); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@OrderId", orderId),
                    DbHelper.Param("@Buyer", buyerId),
                    DbHelper.Param("@Seller", sellerId),
                    DbHelper.Param("@Base", order.BaseCurrency),
                    DbHelper.Param("@Quote", order.QuoteCurrency),
                    DbHelper.AmountParam("@Qty", qty),
                    DbHelper.RateParam("@Rate", order.OfferedRate),
                    DbHelper.AmountParam("@Total", quoteTotal),
                    DbHelper.AmountParam("@Fee", fee),
                    DbHelper.Param("@Status", TradeStatus.AwaitingSeller),
                    DbHelper.AmountParam("@EscrowUsed", orderEscrowUsed)));

                string buyerName = UsernameOf(conn, tx, buyerId);
                string sellerName = UsernameOf(conn, tx, sellerId);
                AuditRepository.Log(conn, tx,
                    "Opened trade #" + tradeId + ": " + buyerName + " buys " + CurrencyConverter.FormatAmount(qty, order.BaseCurrency)
                    + " from " + sellerName + " on " + order.PairSymbol + " @ " + CurrencyConverter.FormatRate(order.OfferedRate)
                    + " — funds held by EdgeTrade until " + sellerName + " confirms the payment",
                    AuditRepository.LevelInfo);

                return tradeId;
            });
        }

        /// <summary>
        /// Step 2 of a held trade: the seller confirms the buyer's payment has arrived.
        /// The trade moves from AwaitingSeller to AwaitingAdmin. Funds stay held until an admin approves.
        /// </summary>
        public void ConfirmPaymentReceived(int tradeId, int sellerUserId)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                DataRow trade = LoadTradeForUpdate(conn, tx, tradeId);
                if (DbHelper.GetInt(trade, "SellerUserId") != sellerUserId)
                {
                    throw new UnauthorizedAccessException("Only the seller can confirm that the payment was received.");
                }
                string status = DbHelper.GetString(trade, "Status");
                if (status != TradeStatus.AwaitingSeller)
                {
                    throw new InvalidOperationException("Trade #" + tradeId + " is " + TradeStatus.Label(status).ToLowerInvariant()
                                                        + " and cannot be confirmed again.");
                }

                DbHelper.ExecuteNonQuery(conn, tx,
                    "UPDATE dbo.Trades SET Status = @Status, SellerConfirmedAt = GETDATE() WHERE TradeId = @TradeId;",
                    DbHelper.Param("@Status", TradeStatus.AwaitingAdmin),
                    DbHelper.Param("@TradeId", tradeId));

                AuditRepository.Log(conn, tx,
                    "Confirmed payment of " + CurrencyConverter.FormatAmount(DbHelper.GetDecimal(trade, "QuoteTotalAmount"),
                        DbHelper.GetString(trade, "QuoteCurrency"))
                    + " received from " + DbHelper.GetString(trade, "BuyerUsername") + " for trade #" + tradeId
                    + " — awaiting admin approval",
                    AuditRepository.LevelInfo);
            });
        }

        /// <summary>
        /// Step 3 (admin): releases the held funds — the buyer receives the BaseCurrency, the seller receives the
        /// QuoteCurrency minus the platform fee, and the fee is credited to PlatformSettings.TotalEarnedFeesBdt.
        /// Runs inside the caller's transaction.
        /// </summary>
        internal static void ApproveTradeCore(SqlConnection conn, SqlTransaction tx, int tradeId, int adminUserId, string adminNote)
        {
            DataRow trade = LoadTradeForUpdate(conn, tx, tradeId);
            string status = DbHelper.GetString(trade, "Status");
            if (status == TradeStatus.AwaitingSeller)
            {
                throw new InvalidOperationException("Trade #" + tradeId + " cannot be approved until the seller confirms the payment was received.");
            }
            if (status != TradeStatus.AwaitingAdmin)
            {
                throw new InvalidOperationException("Trade #" + tradeId + " has already been " + TradeStatus.Label(status).ToLowerInvariant() + ".");
            }

            int buyerId = DbHelper.GetInt(trade, "BuyerUserId");
            int sellerId = DbHelper.GetInt(trade, "SellerUserId");
            string baseCcy = DbHelper.GetString(trade, "BaseCurrency");
            string quoteCcy = DbHelper.GetString(trade, "QuoteCurrency");
            decimal qty = DbHelper.GetDecimal(trade, "TradedQuantity");
            decimal total = DbHelper.GetDecimal(trade, "QuoteTotalAmount");
            decimal fee = DbHelper.GetDecimal(trade, "PlatformFeeAmount");

            // Take both held amounts out of escrow, then pay each side.
            WalletRepository.ConsumeEscrow(conn, tx, buyerId, quoteCcy, total);
            WalletRepository.ConsumeEscrow(conn, tx, sellerId, baseCcy, qty);
            WalletRepository.CreditAvailable(conn, tx, buyerId, baseCcy, qty);
            WalletRepository.CreditAvailable(conn, tx, sellerId, quoteCcy, total - fee);

            if (fee > 0m)
            {
                decimal feeBdt = CurrencyConverter.ToBdt(fee, GetRateToBdt(conn, tx, quoteCcy));
                DbHelper.ExecuteNonQuery(conn, tx,
                    "UPDATE dbo.PlatformSettings SET TotalEarnedFeesBdt = TotalEarnedFeesBdt + @FeeBdt, UpdatedAt = GETDATE() " +
                    "WHERE SettingId = 1;",
                    DbHelper.AmountParam("@FeeBdt", feeBdt));
            }

            MarkTradeReviewed(conn, tx, tradeId, TradeStatus.Completed, adminUserId, adminNote);

            AuditRepository.Log(conn, tx,
                "Approved trade #" + tradeId + ": released " + CurrencyConverter.FormatAmount(qty, baseCcy) + " to "
                + DbHelper.GetString(trade, "BuyerUsername") + " and " + CurrencyConverter.FormatAmount(total - fee, quoteCcy)
                + " to " + DbHelper.GetString(trade, "SellerUsername") + " (fee " + CurrencyConverter.FormatAmount(fee, quoteCcy) + ")",
                AuditRepository.LevelSuccess);
        }

        /// <summary>
        /// Admin rejection of a held trade (AwaitingSeller or AwaitingAdmin): everything is refunded.
        /// The taker's held funds go back to their Available balance; the maker's part goes back onto the ad
        /// (quantity and escrow restored) if the ad is still alive, otherwise back to the maker's Available balance.
        /// Runs inside the caller's transaction.
        /// </summary>
        internal static void RejectTradeCore(SqlConnection conn, SqlTransaction tx, int tradeId, int adminUserId, string adminNote)
        {
            DataRow trade = LoadTradeForUpdate(conn, tx, tradeId);
            string status = DbHelper.GetString(trade, "Status");
            if (!TradeStatus.IsPending(status))
            {
                throw new InvalidOperationException("Trade #" + tradeId + " has already been " + TradeStatus.Label(status).ToLowerInvariant() + ".");
            }

            int buyerId = DbHelper.GetInt(trade, "BuyerUserId");
            int sellerId = DbHelper.GetInt(trade, "SellerUserId");
            string baseCcy = DbHelper.GetString(trade, "BaseCurrency");
            string quoteCcy = DbHelper.GetString(trade, "QuoteCurrency");
            decimal qty = DbHelper.GetDecimal(trade, "TradedQuantity");
            decimal total = DbHelper.GetDecimal(trade, "QuoteTotalAmount");
            decimal orderEscrowUsed = DbHelper.GetDecimal(trade, "OrderEscrowUsed");

            MarketOrder order = LoadOrderForUpdate(conn, tx, DbHelper.GetInt(trade, "OrderId"));
            decimal makerHeld;
            if (order is SellOfferOrder)
            {
                WalletRepository.ReleaseEscrow(conn, tx, buyerId, quoteCcy, total);   // taker = buyer: payment refunded
                makerHeld = qty;                                                       // seller's coins, still in escrow
            }
            else
            {
                WalletRepository.ReleaseEscrow(conn, tx, sellerId, baseCcy, qty);      // taker = seller: coins refunded
                makerHeld = total;                                                     // buyer's payment, still in escrow
            }

            if (order.Status != MarketOrder.StatusCancelled)
            {
                // Put the quantity (and the escrow that backed it) back on the ad so others can take it.
                decimal newRemaining = order.RemainingQuantity + qty;
                string newStatus = newRemaining >= order.TotalQuantity ? MarketOrder.StatusOpen : MarketOrder.StatusPartiallyFilled;
                DbHelper.ExecuteNonQuery(conn, tx,
                    "UPDATE dbo.MarketOrders SET RemainingQuantity = @Remaining, EscrowLockedAmount = EscrowLockedAmount + @Escrow, " +
                    "    Status = @Status WHERE OrderId = @OrderId;",
                    DbHelper.AmountParam("@Remaining", newRemaining),
                    DbHelper.AmountParam("@Escrow", orderEscrowUsed),
                    DbHelper.Param("@Status", newStatus),
                    DbHelper.Param("@OrderId", order.OrderId));
                if (makerHeld > orderEscrowUsed)
                {
                    WalletRepository.ReleaseEscrow(conn, tx, order.CreatorUserId, order.EscrowCurrency, makerHeld - orderEscrowUsed);
                }
            }
            else
            {
                // The ad was cancelled meanwhile: give the maker's held funds straight back.
                WalletRepository.ReleaseEscrow(conn, tx, order.CreatorUserId, order.EscrowCurrency, makerHeld);
            }

            MarkTradeReviewed(conn, tx, tradeId, TradeStatus.Rejected, adminUserId, adminNote);

            AuditRepository.Log(conn, tx,
                "Rejected trade #" + tradeId + " (" + DbHelper.GetString(trade, "BuyerUsername") + " ← "
                + DbHelper.GetString(trade, "SellerUsername") + ", " + CurrencyConverter.FormatAmount(qty, baseCcy) + "): all held funds refunded"
                + (string.IsNullOrWhiteSpace(adminNote) ? string.Empty : " (" + adminNote.Trim() + ")"),
                AuditRepository.LevelError);
        }

        private static DataRow LoadTradeForUpdate(SqlConnection conn, SqlTransaction tx, int tradeId)
        {
            DataRow row = DbHelper.ExecuteDataRow(conn, tx,
                "SELECT t.TradeId, t.OrderId, t.BuyerUserId, t.SellerUserId, t.BaseCurrency, t.QuoteCurrency, t.TradedQuantity, " +
                "       t.QuoteTotalAmount, t.PlatformFeeAmount, t.Status, t.OrderEscrowUsed, " +
                "       b.Username AS BuyerUsername, s.Username AS SellerUsername " +
                "FROM dbo.Trades t WITH (UPDLOCK, ROWLOCK) " +
                "INNER JOIN dbo.Users b ON b.UserId = t.BuyerUserId " +
                "INNER JOIN dbo.Users s ON s.UserId = t.SellerUserId " +
                "WHERE t.TradeId = @TradeId;",
                DbHelper.Param("@TradeId", tradeId));
            if (row == null)
            {
                throw new InvalidOperationException("Trade #" + tradeId + " was not found.");
            }
            return row;
        }

        private static void MarkTradeReviewed(SqlConnection conn, SqlTransaction tx, int tradeId, string status,
                                              int adminUserId, string adminNote)
        {
            DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.Trades SET Status = @Status, ReviewedByAdminId = @AdminId, ReviewedAt = GETDATE(), AdminNote = @Note " +
                "WHERE TradeId = @TradeId;",
                DbHelper.Param("@Status", status),
                DbHelper.Param("@AdminId", adminUserId),
                DbHelper.Param("@Note", string.IsNullOrWhiteSpace(adminNote) ? null : adminNote.Trim()),
                DbHelper.Param("@TradeId", tradeId));
        }

        private static string UsernameOf(SqlConnection conn, SqlTransaction tx, int userId)
        {
            return Convert.ToString(DbHelper.ExecuteScalar(conn, tx,
                "SELECT Username FROM dbo.Users WHERE UserId = @UserId;", DbHelper.Param("@UserId", userId)));
        }

        /// <summary>
        /// Best open P2P prices per base currency for ads priced in <paramref name="quoteCurrency"/>:
        /// lowest ask (sell ads) and highest bid (buy ads). Columns: BaseCurrency, BestAsk, BestBid, AdCount.
        /// </summary>
        public DataTable GetBestPrices(string quoteCurrency)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT o.BaseCurrency, " +
                "       MIN(CASE WHEN o.OrderSide = 'SellOffer' THEN o.OfferedRate END) AS BestAsk, " +
                "       MAX(CASE WHEN o.OrderSide = 'BuyBid' THEN o.OfferedRate END) AS BestBid, " +
                "       COUNT(*) AS AdCount " +
                "FROM dbo.MarketOrders o INNER JOIN dbo.Users u ON u.UserId = o.CreatorUserId " +
                "WHERE o.QuoteCurrency = @Quote AND o.Status IN ('Open', 'PartiallyFilled') AND o.RemainingQuantity > 0 " +
                "  AND u.Status = 'Active' " +
                "GROUP BY o.BaseCurrency;",
                DbHelper.Param("@Quote", Validator.NormalizeCurrencyCode(quoteCurrency)));
        }

        // ---------------------------------------------------------------
        // Advertiser reputation (shown next to every ad)
        // ---------------------------------------------------------------

        /// <summary>Public trading stats of an advertiser.</summary>
        public class AdvertiserStats
        {
            public int UserId { get; set; }
            public string FullName { get; set; }
            public string Username { get; set; }
            public int TradeCount { get; set; }
            public decimal CompletionPct { get; set; }
        }

        /// <summary>
        /// Trade count (as buyer or seller) and completion rate (ads not cancelled / all ads)
        /// for every active user, keyed by UserId.
        /// </summary>
        public Dictionary<int, AdvertiserStats> GetAdvertiserStats()
        {
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT u.UserId, u.FullName, u.Username, " +
                "       (SELECT COUNT(*) FROM dbo.Trades t WHERE (t.BuyerUserId = u.UserId OR t.SellerUserId = u.UserId) " +
                "          AND t.Status = 'Completed') AS TradeCount, " +
                "       (SELECT COUNT(*) FROM dbo.MarketOrders o WHERE o.CreatorUserId = u.UserId) AS AdCount, " +
                "       (SELECT COUNT(*) FROM dbo.MarketOrders o WHERE o.CreatorUserId = u.UserId AND o.Status <> 'Cancelled') AS KeptCount " +
                "FROM dbo.Users u;");

            Dictionary<int, AdvertiserStats> stats = new Dictionary<int, AdvertiserStats>();
            foreach (DataRow row in table.Rows)
            {
                int ads = DbHelper.GetInt(row, "AdCount");
                int kept = DbHelper.GetInt(row, "KeptCount");
                AdvertiserStats s = new AdvertiserStats();
                s.UserId = DbHelper.GetInt(row, "UserId");
                s.FullName = DbHelper.GetString(row, "FullName");
                s.Username = DbHelper.GetString(row, "Username");
                s.TradeCount = DbHelper.GetInt(row, "TradeCount");
                s.CompletionPct = ads == 0 ? 100m : Math.Round(kept * 100m / ads, 1);
                stats[s.UserId] = s;
            }
            return stats;
        }

        // ---------------------------------------------------------------
        // Target watchers (price alerts)
        // ---------------------------------------------------------------

        public int CreateTargetWatcher(int userId, string baseCurrency, string quoteCurrency, string direction,
                                       decimal targetRate, decimal amount)
        {
            string baseCode = Validator.NormalizeCurrencyCode(baseCurrency);
            string quoteCode = Validator.NormalizeCurrencyCode(quoteCurrency);
            if (baseCode == quoteCode)
            {
                throw new ArgumentException("Base and quote currency must differ.");
            }
            if (direction != DirectionBuyBelow && direction != DirectionSellAbove)
            {
                throw new ArgumentException("Direction must be BuyBelow or SellAbove.", "direction");
            }
            if (targetRate <= 0m || amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("targetRate", "Target rate and amount must be greater than zero.");
            }

            return Convert.ToInt32(DbHelper.ExecuteScalar(
                "INSERT INTO dbo.TargetWatchers (UserId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount, Status) " +
                "VALUES (@UserId, @Base, @Quote, @Direction, @Rate, @Amount, 'Watching'); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Base", baseCode),
                DbHelper.Param("@Quote", quoteCode),
                DbHelper.Param("@Direction", direction),
                DbHelper.RateParam("@Rate", Math.Round(targetRate, 6)),
                DbHelper.AmountParam("@Amount", Math.Round(amount, 4))));
        }

        /// <summary>User's watchers with the current benchmark rate for each pair.</summary>
        public DataTable GetTargetWatchers(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT t.WatcherId, t.BaseCurrency, t.QuoteCurrency, t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, " +
                "       t.Direction, t.TargetRate, t.Amount, t.Status, t.CreatedAt, " +
                "       CAST(b.LastApiRateToBdt / q.LastApiRateToBdt AS DECIMAL(18,6)) AS CurrentRate " +
                "FROM dbo.TargetWatchers t " +
                "INNER JOIN dbo.Currencies b ON b.CurrencyCode = t.BaseCurrency " +
                "INNER JOIN dbo.Currencies q ON q.CurrencyCode = t.QuoteCurrency " +
                "WHERE t.UserId = @UserId ORDER BY t.CreatedAt DESC;",
                DbHelper.Param("@UserId", userId));
        }

        public void CancelTargetWatcher(int watcherId, int userId)
        {
            int rows = DbHelper.ExecuteNonQuery(
                "UPDATE dbo.TargetWatchers SET Status = 'Cancelled' " +
                "WHERE WatcherId = @WatcherId AND UserId = @UserId AND Status = 'Watching';",
                DbHelper.Param("@WatcherId", watcherId),
                DbHelper.Param("@UserId", userId));
            if (rows == 0)
            {
                throw new InvalidOperationException("Watcher #" + watcherId + " is not active or does not belong to you.");
            }
        }

        /// <summary>
        /// Marks the user's watchers whose target has been reached (by the cached live rate)
        /// as Triggered and returns them.
        /// </summary>
        public DataTable CheckTargetWatchers(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "UPDATE t SET t.Status = 'Triggered' " +
                "OUTPUT inserted.WatcherId, inserted.BaseCurrency, inserted.QuoteCurrency, inserted.Direction, " +
                "       inserted.TargetRate, inserted.Amount, CAST(b.LastApiRateToBdt / q.LastApiRateToBdt AS DECIMAL(18,6)) AS CurrentRate " +
                "FROM dbo.TargetWatchers t " +
                "INNER JOIN dbo.Currencies b ON b.CurrencyCode = t.BaseCurrency " +
                "INNER JOIN dbo.Currencies q ON q.CurrencyCode = t.QuoteCurrency " +
                "WHERE t.UserId = @UserId AND t.Status = 'Watching' " +
                "  AND ((t.Direction = 'BuyBelow'  AND b.LastApiRateToBdt / q.LastApiRateToBdt <= t.TargetRate) " +
                "    OR (t.Direction = 'SellAbove' AND b.LastApiRateToBdt / q.LastApiRateToBdt >= t.TargetRate));",
                DbHelper.Param("@UserId", userId));
        }

        /// <summary>
        /// Checks the user's 'Watching' rows against in-memory live rates (BDT per unit).
        /// Each watcher whose live cross rate (BaseRateToBdt / QuoteRateToBdt) has hit its
        /// BuyBelow / SellAbove target is marked 'Triggered' and returned.
        /// Columns: WatcherId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount, CurrentRate.
        /// </summary>
        public DataTable CheckTargetWatchers(int userId, IDictionary<string, decimal> liveRatesToBdt)
        {
            DataTable triggered = new DataTable("TriggeredWatchers");
            triggered.Columns.Add("WatcherId", typeof(int));
            triggered.Columns.Add("BaseCurrency", typeof(string));
            triggered.Columns.Add("QuoteCurrency", typeof(string));
            triggered.Columns.Add("Direction", typeof(string));
            triggered.Columns.Add("TargetRate", typeof(decimal));
            triggered.Columns.Add("Amount", typeof(decimal));
            triggered.Columns.Add("CurrentRate", typeof(decimal));

            if (liveRatesToBdt == null || liveRatesToBdt.Count == 0)
            {
                return triggered;
            }

            DataTable watching = DbHelper.ExecuteDataTable(
                "SELECT WatcherId, BaseCurrency, QuoteCurrency, Direction, TargetRate, Amount " +
                "FROM dbo.TargetWatchers WHERE UserId = @UserId AND Status = 'Watching';",
                DbHelper.Param("@UserId", userId));

            foreach (DataRow row in watching.Rows)
            {
                string baseCode = DbHelper.GetString(row, "BaseCurrency");
                string quoteCode = DbHelper.GetString(row, "QuoteCurrency");
                decimal current;
                try
                {
                    current = CurrencyConverter.GetCrossRate(baseCode, quoteCode, liveRatesToBdt);
                }
                catch (KeyNotFoundException)
                {
                    continue;
                }

                string direction = DbHelper.GetString(row, "Direction");
                decimal target = DbHelper.GetDecimal(row, "TargetRate");
                bool hit = (direction == DirectionBuyBelow && current <= target)
                           || (direction == DirectionSellAbove && current >= target);
                if (!hit)
                {
                    continue;
                }

                int watcherId = DbHelper.GetInt(row, "WatcherId");
                int rows = DbHelper.ExecuteNonQuery(
                    "UPDATE dbo.TargetWatchers SET Status = 'Triggered' WHERE WatcherId = @WatcherId AND Status = 'Watching';",
                    DbHelper.Param("@WatcherId", watcherId));
                if (rows == 1)
                {
                    triggered.Rows.Add(watcherId, baseCode, quoteCode, direction, target,
                        DbHelper.GetDecimal(row, "Amount"), current);
                }
            }
            return triggered;
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        private static MarketOrder LoadOrderForUpdate(SqlConnection conn, SqlTransaction tx, int orderId)
        {
            DataRow row = DbHelper.ExecuteDataRow(conn, tx,
                "SELECT " + OrderColumns + " FROM dbo.MarketOrders o WITH (UPDLOCK, ROWLOCK) WHERE o.OrderId = @OrderId;",
                DbHelper.Param("@OrderId", orderId));
            if (row == null)
            {
                throw new InvalidOperationException("Order #" + orderId + " was not found.");
            }
            return MapOrder(row);
        }

        internal static decimal GetBenchmarkRate(SqlConnection conn, SqlTransaction tx, string baseCurrency, string quoteCurrency)
        {
            return CurrencyConverter.CrossRate(
                GetRateToBdt(conn, tx, baseCurrency),
                GetRateToBdt(conn, tx, quoteCurrency));
        }

        internal static decimal GetRateToBdt(SqlConnection conn, SqlTransaction tx, string currencyCode)
        {
            object value = DbHelper.ExecuteScalar(conn, tx,
                "SELECT LastApiRateToBdt FROM dbo.Currencies WHERE CurrencyCode = @Code;",
                DbHelper.Param("@Code", currencyCode));
            if (value == null)
            {
                throw new InvalidOperationException("No exchange rate is available for " + currencyCode + ".");
            }
            return Convert.ToDecimal(value);
        }

        internal static void LoadSettings(SqlConnection conn, SqlTransaction tx, out decimal maxPriceBandPct, out decimal platformFeePct)
        {
            DataRow row = DbHelper.ExecuteDataRow(conn, tx,
                "SELECT MaxPriceBandPct, PlatformFeePct FROM dbo.PlatformSettings WHERE SettingId = 1;");
            if (row == null)
            {
                throw new InvalidOperationException("Platform settings are missing. Run setup.sql.");
            }
            maxPriceBandPct = DbHelper.GetDecimal(row, "MaxPriceBandPct");
            platformFeePct = DbHelper.GetDecimal(row, "PlatformFeePct");
        }

        private static void RequireActiveUser(SqlConnection conn, SqlTransaction tx, int userId)
        {
            string status = Convert.ToString(DbHelper.ExecuteScalar(conn, tx,
                "SELECT Status FROM dbo.Users WHERE UserId = @UserId;",
                DbHelper.Param("@UserId", userId)));
            if (status != User.StatusActive)
            {
                throw new UnauthorizedAccessException("Your account is not active and cannot trade.");
            }
        }

        private static void RequireActiveCurrency(SqlConnection conn, SqlTransaction tx, string currencyCode)
        {
            if (DbHelper.ExecuteScalar(conn, tx,
                    "SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1;",
                    DbHelper.Param("@Code", currencyCode)) == null)
            {
                throw new InvalidOperationException("Currency " + currencyCode + " is not available for trading.");
            }
        }

        private static void RequireViewer(User viewer)
        {
            if (viewer == null)
            {
                throw new ArgumentNullException("viewer");
            }
        }

        private static List<MarketOrder> MapOrders(DataTable table)
        {
            List<MarketOrder> orders = new List<MarketOrder>(table.Rows.Count);
            foreach (DataRow row in table.Rows)
            {
                orders.Add(MapOrder(row));
            }
            return orders;
        }

        internal static MarketOrder MapOrder(DataRow row)
        {
            string creatorUsername = row.Table.Columns.Contains("CreatorUsername")
                ? DbHelper.GetString(row, "CreatorUsername")
                : null;

            return MarketOrder.Create(
                DbHelper.GetString(row, "OrderSide"),
                DbHelper.GetInt(row, "OrderId"),
                DbHelper.GetInt(row, "CreatorUserId"),
                creatorUsername,
                DbHelper.GetString(row, "BaseCurrency"),
                DbHelper.GetString(row, "QuoteCurrency"),
                DbHelper.GetDecimal(row, "TotalQuantity"),
                DbHelper.GetDecimal(row, "RemainingQuantity"),
                DbHelper.GetDecimal(row, "MinOrderLimit"),
                DbHelper.GetDecimal(row, "MaxOrderLimit"),
                DbHelper.GetDecimal(row, "OfferedRate"),
                DbHelper.GetDecimal(row, "EscrowLockedAmount"),
                DbHelper.GetString(row, "Status"),
                DbHelper.GetDateTime(row, "CreatedAt"));
        }
    }
}
