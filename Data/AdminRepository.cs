using System;
using System.Data;
using System.Data.SqlClient;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Data
{
    /// <summary>Admin-only operations: dashboard stats, deposit approvals, market config, moderation.</summary>
    public class AdminRepository
    {
        // ---------------------------------------------------------------
        // Dashboard
        // ---------------------------------------------------------------

        public DataRow GetDashboardStats()
        {
            return DbHelper.ExecuteDataRow(
                "SELECT " +
                "  (SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Trader') AS TotalTraders, " +
                "  (SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Trader' AND Status = 'Active') AS ActiveTraders, " +
                "  (SELECT COUNT(*) FROM dbo.Users WHERE Status = 'Suspended') AS SuspendedUsers, " +
                "  (SELECT COUNT(*) FROM dbo.MarketOrders WHERE Status IN ('Open', 'PartiallyFilled')) AS OpenOrders, " +
                "  (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'Completed') AS TotalTrades, " +
                "  (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'Completed' AND ExecutedAt >= CAST(GETDATE() AS DATE)) AS TradesToday, " +
                "  (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'AwaitingAdmin') AS TradesAwaitingAdmin, " +
                "  (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'AwaitingSeller') AS TradesAwaitingSeller, " +
                "  (SELECT COUNT(*) FROM dbo.DepositRequests WHERE Status = 'Pending') AS PendingDeposits, " +
                "  (SELECT CAST(ISNULL(SUM(t.QuoteTotalAmount * c.LastApiRateToBdt), 0) AS DECIMAL(18,4)) " +
                "     FROM dbo.Trades t INNER JOIN dbo.Currencies c ON c.CurrencyCode = t.QuoteCurrency WHERE t.Status = 'Completed') AS TotalVolumeBdt, " +
                "  (SELECT CAST(ISNULL(SUM(w.EscrowLockedBalance * c.LastApiRateToBdt), 0) AS DECIMAL(18,4)) " +
                "     FROM dbo.Wallets w INNER JOIN dbo.Currencies c ON c.CurrencyCode = w.CurrencyCode) AS EscrowValueBdt, " +
                "  (SELECT TotalEarnedFeesBdt FROM dbo.PlatformSettings WHERE SettingId = 1) AS TotalEarnedFeesBdt;");
        }

        /// <summary>Most traded corridors: Pair, Trades, VolumeBdt, LastTrade.</summary>
        public DataTable GetTopCorridors(int top)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT TOP (@Top) t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, COUNT(*) AS Trades, " +
                "       CAST(SUM(t.QuoteTotalAmount * q.LastApiRateToBdt) AS DECIMAL(18,2)) AS VolumeBdt, MAX(t.ExecutedAt) AS LastTrade " +
                "FROM dbo.Trades t INNER JOIN dbo.Currencies q ON q.CurrencyCode = t.QuoteCurrency " +
                "WHERE t.Status = 'Completed' " +
                "GROUP BY t.BaseCurrency, t.QuoteCurrency ORDER BY VolumeBdt DESC;",
                DbHelper.Param("@Top", Math.Max(1, top)));
        }

        // ---------------------------------------------------------------
        // Deposit approvals
        // ---------------------------------------------------------------

        public DataTable GetPendingDepositRequests()
        {
            return GetDepositRequests("Pending");
        }

        /// <summary>Deposit requests filtered by status (null = all).</summary>
        public DataTable GetDepositRequests(string status)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT d.RequestId, d.UserId, u.Username, u.FullName, d.CurrencyCode, d.Amount, d.PaymentMethod, " +
                "       d.ReferenceNo, d.Status, d.RequestedAt, d.ReviewedAt, a.Username AS ReviewedBy, d.AdminNote " +
                "FROM dbo.DepositRequests d " +
                "INNER JOIN dbo.Users u ON u.UserId = d.UserId " +
                "LEFT JOIN dbo.Users a ON a.UserId = d.ReviewedByAdminId " +
                "WHERE (@Status IS NULL OR d.Status = @Status) " +
                "ORDER BY d.RequestedAt ASC;",
                new SqlParameter("@Status", SqlDbType.NVarChar, 10)
                {
                    Value = string.IsNullOrWhiteSpace(status) ? (object)DBNull.Value : status
                });
        }

        /// <summary>Approves a pending deposit and credits the user's available balance atomically.</summary>
        public void ApproveDepositRequest(int requestId, int adminUserId, string adminNote)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                DataRow request = LoadPendingRequest(conn, tx, requestId);
                MarkReviewed(conn, tx, requestId, "Approved", adminUserId, adminNote);
                WalletRepository.CreditAvailable(conn, tx,
                    DbHelper.GetInt(request, "UserId"),
                    DbHelper.GetString(request, "CurrencyCode"),
                    DbHelper.GetDecimal(request, "Amount"));
                AuditRepository.Log(conn, tx,
                    "Approved deposit " + DbHelper.GetString(request, "ReferenceNo") + ": credited "
                    + CurrencyConverter.FormatAmount(DbHelper.GetDecimal(request, "Amount"), DbHelper.GetString(request, "CurrencyCode"))
                    + " to " + DbHelper.GetString(request, "Username"),
                    AuditRepository.LevelSuccess);
            });
        }

        public void RejectDepositRequest(int requestId, int adminUserId, string adminNote)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                DataRow request = LoadPendingRequest(conn, tx, requestId);
                MarkReviewed(conn, tx, requestId, "Rejected", adminUserId, adminNote);
                AuditRepository.Log(conn, tx,
                    "Rejected deposit " + DbHelper.GetString(request, "ReferenceNo") + " for " + DbHelper.GetString(request, "Username")
                    + (string.IsNullOrWhiteSpace(adminNote) ? string.Empty : " (" + adminNote.Trim() + ")"),
                    AuditRepository.LevelError);
            });
        }

        private static DataRow LoadPendingRequest(SqlConnection conn, SqlTransaction tx, int requestId)
        {
            DataRow request = DbHelper.ExecuteDataRow(conn, tx,
                "SELECT d.RequestId, d.UserId, d.CurrencyCode, d.Amount, d.Status, d.ReferenceNo, u.Username " +
                "FROM dbo.DepositRequests d WITH (UPDLOCK, ROWLOCK) INNER JOIN dbo.Users u ON u.UserId = d.UserId " +
                "WHERE d.RequestId = @RequestId;",
                DbHelper.Param("@RequestId", requestId));
            if (request == null)
            {
                throw new InvalidOperationException("Deposit request #" + requestId + " was not found.");
            }
            if (DbHelper.GetString(request, "Status") != "Pending")
            {
                throw new InvalidOperationException("Deposit request #" + requestId + " has already been reviewed.");
            }
            return request;
        }

        private static void MarkReviewed(SqlConnection conn, SqlTransaction tx, int requestId, string status,
                                         int adminUserId, string adminNote)
        {
            DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.DepositRequests SET Status = @Status, ReviewedByAdminId = @AdminId, " +
                "       AdminNote = @Note, ReviewedAt = GETDATE() WHERE RequestId = @RequestId;",
                DbHelper.Param("@Status", status),
                DbHelper.Param("@AdminId", adminUserId),
                DbHelper.Param("@Note", string.IsNullOrWhiteSpace(adminNote) ? null : adminNote.Trim()),
                DbHelper.Param("@RequestId", requestId));
        }

        // ---------------------------------------------------------------
        // P2P trade approvals (held trades)
        // ---------------------------------------------------------------

        /// <summary>
        /// Held trades for the approvals queue, oldest first. With <paramref name="pendingOnly"/> only trades whose
        /// funds are still held (AwaitingSeller, AwaitingAdmin); otherwise every trade that went through review.
        /// </summary>
        public DataTable GetTradeApprovals(bool pendingOnly)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT t.TradeId, t.OrderId, t.BaseCurrency, t.QuoteCurrency, t.BaseCurrency + '/' + t.QuoteCurrency AS Pair, " +
                "       t.TradedQuantity, t.AgreedRate, t.QuoteTotalAmount, t.PlatformFeeAmount, t.Status, t.ExecutedAt, " +
                "       t.SellerConfirmedAt, t.ReviewedAt, t.AdminNote, a.Username AS ReviewedBy, " +
                "       b.Username AS BuyerUsername, b.FullName AS BuyerFullName, s.Username AS SellerUsername, s.FullName AS SellerFullName " +
                "FROM dbo.Trades t " +
                "INNER JOIN dbo.Users b ON b.UserId = t.BuyerUserId " +
                "INNER JOIN dbo.Users s ON s.UserId = t.SellerUserId " +
                "LEFT JOIN dbo.Users a ON a.UserId = t.ReviewedByAdminId " +
                "WHERE (@PendingOnly = 1 AND t.Status IN ('AwaitingSeller', 'AwaitingAdmin')) " +
                "   OR (@PendingOnly = 0 AND (t.Status IN ('AwaitingSeller', 'AwaitingAdmin') OR t.ReviewedAt IS NOT NULL)) " +
                "ORDER BY CASE t.Status WHEN 'AwaitingAdmin' THEN 0 WHEN 'AwaitingSeller' THEN 1 ELSE 2 END, t.ExecutedAt ASC;",
                DbHelper.Param("@PendingOnly", pendingOnly));
        }

        /// <summary>Releases a seller-confirmed trade's held funds (see MarketOrderRepository.ApproveTradeCore).</summary>
        public void ApproveTrade(int tradeId, int adminUserId, string adminNote)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                MarketOrderRepository.ApproveTradeCore(conn, tx, tradeId, adminUserId, adminNote);
            });
        }

        /// <summary>Rejects a held trade and refunds both sides (see MarketOrderRepository.RejectTradeCore).</summary>
        public void RejectTrade(int tradeId, int adminUserId, string adminNote)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                MarketOrderRepository.RejectTradeCore(conn, tx, tradeId, adminUserId, adminNote);
            });
        }

        // ---------------------------------------------------------------
        // Market configuration
        // ---------------------------------------------------------------

        public DataRow GetPlatformSettings()
        {
            return DbHelper.ExecuteDataRow(
                "SELECT SettingId, MaxPriceBandPct, PlatformFeePct, DailyLimitBdt, TotalEarnedFeesBdt, UpdatedAt " +
                "FROM dbo.PlatformSettings WHERE SettingId = 1;");
        }

        public void UpdatePlatformSettings(decimal maxPriceBandPct, decimal platformFeePct, decimal dailyLimitBdt)
        {
            if (maxPriceBandPct <= 0m || maxPriceBandPct > 50m)
            {
                throw new ArgumentOutOfRangeException("maxPriceBandPct", "Price band must be between 0 and 50%.");
            }
            if (platformFeePct < 0m || platformFeePct > 10m)
            {
                throw new ArgumentOutOfRangeException("platformFeePct", "Platform fee must be between 0 and 10%.");
            }
            if (dailyLimitBdt <= 0m)
            {
                throw new ArgumentOutOfRangeException("dailyLimitBdt", "Daily limit must be greater than zero.");
            }

            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.PlatformSettings SET MaxPriceBandPct = @Band, PlatformFeePct = @Fee, " +
                "       DailyLimitBdt = @Limit, UpdatedAt = GETDATE() WHERE SettingId = 1;",
                DbHelper.DecimalParam("@Band", Math.Round(maxPriceBandPct, 2), 5, 2),
                DbHelper.DecimalParam("@Fee", Math.Round(platformFeePct, 2), 5, 2),
                DbHelper.DecimalParam("@Limit", Math.Round(dailyLimitBdt, 2), 18, 2));
            AuditRepository.Log(
                "Updated market config: price band ±" + maxPriceBandPct.ToString("0.0#") + "%, platform fee "
                + platformFeePct.ToString("0.00") + "%", AuditRepository.LevelWarning);
        }

        public DataTable GetAllCurrencies()
        {
            return DbHelper.ExecuteDataTable(
                "SELECT CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, IsActive, UpdatedAt " +
                "FROM dbo.Currencies ORDER BY CurrencyCode;");
        }

        /// <summary>Adds a tradable currency and a zero-balance wallet for every existing user.</summary>
        public void AddCurrency(string currencyCode, string currencyName, string symbol, decimal rateToBdt)
        {
            string code = Validator.NormalizeCurrencyCode(currencyCode);
            if (!Validator.IsRequired(currencyName))
            {
                throw new ArgumentException("Currency name is required.", "currencyName");
            }
            if (!Validator.IsRequired(symbol))
            {
                throw new ArgumentException("Currency symbol is required.", "symbol");
            }
            if (rateToBdt <= 0m)
            {
                throw new ArgumentOutOfRangeException("rateToBdt", "Rate must be greater than zero.");
            }

            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                if (DbHelper.ExecuteScalar(conn, tx,
                        "SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code;",
                        DbHelper.Param("@Code", code)) != null)
                {
                    throw new InvalidOperationException("Currency " + code + " already exists.");
                }

                DbHelper.ExecuteNonQuery(conn, tx,
                    "INSERT INTO dbo.Currencies (CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, IsActive) " +
                    "VALUES (@Code, @Name, @Symbol, @Rate, 1);",
                    DbHelper.Param("@Code", code),
                    DbHelper.Param("@Name", currencyName.Trim()),
                    DbHelper.Param("@Symbol", symbol.Trim()),
                    DbHelper.RateParam("@Rate", Math.Round(rateToBdt, 6)));

                DbHelper.ExecuteNonQuery(conn, tx,
                    "INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance) " +
                    "SELECT u.UserId, @Code, 0, 0 FROM dbo.Users u " +
                    "WHERE NOT EXISTS (SELECT 1 FROM dbo.Wallets w WHERE w.UserId = u.UserId AND w.CurrencyCode = @Code);",
                    DbHelper.Param("@Code", code));

                DbHelper.ExecuteNonQuery(conn, tx,
                    "INSERT INTO dbo.CurrencyRateHistory (CurrencyCode, RateDate, RateToBdt) VALUES (@Code, CAST(GETDATE() AS DATE), @Rate);",
                    DbHelper.Param("@Code", code),
                    DbHelper.RateParam("@Rate", Math.Round(rateToBdt, 6)));

                AuditRepository.Log(conn, tx,
                    "Added currency corridor " + code + " (" + currencyName.Trim() + ") @ " + CurrencyConverter.FormatRate(rateToBdt) + " BDT",
                    AuditRepository.LevelSuccess);
            });
        }

        public void SetCurrencyActive(string currencyCode, bool isActive)
        {
            string code = Validator.NormalizeCurrencyCode(currencyCode);
            if (code == User.DefaultBaseCurrency && !isActive)
            {
                throw new InvalidOperationException("BDT is the settlement currency and cannot be deactivated.");
            }

            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                if (!isActive)
                {
                    object inUse = DbHelper.ExecuteScalar(conn, tx,
                        "SELECT TOP 1 1 FROM dbo.Users WHERE BaseCurrency = @Code " +
                        "UNION ALL SELECT TOP 1 1 FROM dbo.MarketOrders " +
                        "WHERE (BaseCurrency = @Code OR QuoteCurrency = @Code) AND Status IN ('Open', 'PartiallyFilled');",
                        DbHelper.Param("@Code", code));
                    if (inUse != null)
                    {
                        throw new InvalidOperationException(
                            code + " is used as a pricing currency or by open orders and cannot be deactivated.");
                    }
                }

                int rows = DbHelper.ExecuteNonQuery(conn, tx,
                    "UPDATE dbo.Currencies SET IsActive = @Active, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code;",
                    DbHelper.Param("@Active", isActive),
                    DbHelper.Param("@Code", code));
                if (rows == 0)
                {
                    throw new InvalidOperationException("Currency " + code + " was not found.");
                }

                if (isActive)
                {
                    // Re-enabled currencies need a wallet for users who registered while it was off.
                    DbHelper.ExecuteNonQuery(conn, tx,
                        "INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance) " +
                        "SELECT u.UserId, @Code, 0, 0 FROM dbo.Users u " +
                        "WHERE NOT EXISTS (SELECT 1 FROM dbo.Wallets w WHERE w.UserId = u.UserId AND w.CurrencyCode = @Code);",
                        DbHelper.Param("@Code", code));
                }

                AuditRepository.Log(conn, tx, (isActive ? "Enabled " : "Disabled ") + code + " for trading",
                    isActive ? AuditRepository.LevelSuccess : AuditRepository.LevelWarning);
            });
        }

        /// <summary>Manual override of a cached benchmark rate (BDT per unit).</summary>
        public void UpdateCurrencyRate(string currencyCode, decimal rateToBdt)
        {
            if (rateToBdt <= 0m)
            {
                throw new ArgumentOutOfRangeException("rateToBdt", "Rate must be greater than zero.");
            }
            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.Currencies SET LastApiRateToBdt = @Rate, UpdatedAt = GETDATE() WHERE CurrencyCode = @Code;",
                DbHelper.RateParam("@Rate", Math.Round(rateToBdt, 6)),
                DbHelper.Param("@Code", Validator.NormalizeCurrencyCode(currencyCode)));
        }

        // ---------------------------------------------------------------
        // Moderation
        // ---------------------------------------------------------------

        public DataTable GetAllUsers()
        {
            return DbHelper.ExecuteDataTable(
                "SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone, u.Role, u.Status, u.BaseCurrency, u.CreatedAt, " +
                "       (SELECT COUNT(*) FROM dbo.MarketOrders o WHERE o.CreatorUserId = u.UserId " +
                "          AND o.Status IN ('Open', 'PartiallyFilled')) AS OpenOrders, " +
                "       (SELECT COUNT(*) FROM dbo.Trades t WHERE (t.BuyerUserId = u.UserId OR t.SellerUserId = u.UserId) " +
                "          AND t.Status = 'Completed') AS TradeCount, " +
                "       (SELECT CAST(ISNULL(SUM((w.AvailableBalance + w.EscrowLockedBalance) * c.LastApiRateToBdt), 0) AS DECIMAL(18,2)) " +
                "          FROM dbo.Wallets w INNER JOIN dbo.Currencies c ON c.CurrencyCode = w.CurrencyCode " +
                "          WHERE w.UserId = u.UserId) AS PortfolioBdt " +
                "FROM dbo.Users u ORDER BY u.Role, u.Username;");
        }

        /// <summary>Activates, suspends or sets a trader to pending. Admin accounts cannot be moderated here.</summary>
        public void SetUserStatus(int userId, string status, int adminUserId)
        {
            if (status != User.StatusActive && status != User.StatusPending && status != User.StatusSuspended)
            {
                throw new ArgumentException("Unknown status: " + status, "status");
            }
            if (userId == adminUserId)
            {
                throw new InvalidOperationException("You cannot change your own account status.");
            }

            int rows = DbHelper.ExecuteNonQuery(
                "UPDATE dbo.Users SET Status = @Status WHERE UserId = @UserId AND Role = 'Trader';",
                DbHelper.Param("@Status", status),
                DbHelper.Param("@UserId", userId));
            if (rows == 0)
            {
                throw new InvalidOperationException("Trader #" + userId + " was not found.");
            }

            string username = Convert.ToString(DbHelper.ExecuteScalar(
                "SELECT Username FROM dbo.Users WHERE UserId = @UserId;", DbHelper.Param("@UserId", userId)));
            AuditRepository.Log(
                (status == User.StatusSuspended ? "Froze account @" : status == User.StatusActive ? "Reactivated account @" : "Set account to pending: @")
                + username, status == User.StatusSuspended ? AuditRepository.LevelError : AuditRepository.LevelSuccess);
        }

        public DataTable GetAllActiveOrders()
        {
            return DbHelper.ExecuteDataTable(
                "SELECT o.OrderId, u.Username AS Creator, u.FullName AS CreatorName, o.OrderSide, o.BaseCurrency, o.QuoteCurrency, " +
                "       o.BaseCurrency + '/' + o.QuoteCurrency AS Pair, " +
                "       CASE WHEN o.OrderSide = 'SellOffer' THEN o.BaseCurrency ELSE o.QuoteCurrency END AS EscrowCurrency, " +
                "       o.TotalQuantity, o.RemainingQuantity, o.OfferedRate, " +
                "       CAST(b.LastApiRateToBdt / q.LastApiRateToBdt AS DECIMAL(18,6)) AS BenchmarkRate, " +
                "       o.EscrowLockedAmount, o.Status, o.CreatedAt " +
                "FROM dbo.MarketOrders o " +
                "INNER JOIN dbo.Users u ON u.UserId = o.CreatorUserId " +
                "INNER JOIN dbo.Currencies b ON b.CurrencyCode = o.BaseCurrency " +
                "INNER JOIN dbo.Currencies q ON q.CurrencyCode = o.QuoteCurrency " +
                "WHERE o.Status IN ('Open', 'PartiallyFilled') " +
                "ORDER BY o.CreatedAt DESC;");
        }

        /// <summary>Cancels any open order and returns its escrow to the creator.</summary>
        public void ForceCancelOrder(int orderId)
        {
            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                MarketOrderRepository.CancelOrderInternal(conn, tx, orderId);
            });
        }
    }
}
