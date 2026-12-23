using System;
using System.Data;
using System.Data.SqlClient;

namespace EdgeTrade.Data
{
    /// <summary>Everything the admin screens need.</summary>
    public class AdminRepository
    {
        // -----------------------------------------------------------------
        // Dashboard
        // -----------------------------------------------------------------

        /// <summary>One row with all the dashboard numbers. Money is converted to BDT.</summary>
        public DataRow GetStats()
        {
            return Db.Query(
                "SELECT " +
                " (SELECT COUNT(*) FROM dbo.Users WHERE Role = 'Trader') AS Traders, " +
                " (SELECT COUNT(*) FROM dbo.Users WHERE Status = 'Frozen') AS Frozen, " +
                " (SELECT COUNT(*) FROM dbo.Orders WHERE Status = 'Open') AS OpenAds, " +
                " (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'Completed') AS CompletedTrades, " +
                " (SELECT ISNULL(SUM(t.Total * c.RateToBdt), 0) FROM dbo.Trades t " +
                "    JOIN dbo.Currencies c ON c.CurrencyCode = t.PriceCurrency WHERE t.Status = 'Completed') AS VolumeBdt, " +
                " (SELECT ISNULL(SUM(w.EscrowBalance * c.RateToBdt), 0) FROM dbo.Wallets w " +
                "    JOIN dbo.Currencies c ON c.CurrencyCode = w.CurrencyCode) AS EscrowBdt, " +
                " (SELECT FeesEarnedBdt FROM dbo.Settings WHERE SettingId = 1) AS FeesBdt, " +
                " (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'AwaitingAdmin') AS TradesToApprove, " +
                " (SELECT COUNT(*) FROM dbo.Trades WHERE Status = 'AwaitingSeller') AS TradesWaitingSeller, " +
                " (SELECT COUNT(*) FROM dbo.Transfers WHERE Type = 'Deposit' AND Status = 'Pending') AS DepositsToApprove").Rows[0];
        }

        public DataTable GetRecentTrades()
        {
            return Db.Query(
                "SELECT TOP 15 t.TradeId, b.Username AS Buyer, s.Username AS Seller, t.Currency, t.Quantity, " +
                "       t.Total, t.PriceCurrency, t.Status, t.CreatedAt " +
                "FROM dbo.Trades t JOIN dbo.Users b ON b.UserId = t.BuyerId JOIN dbo.Users s ON s.UserId = t.SellerId " +
                "ORDER BY t.CreatedAt DESC");
        }

        // -----------------------------------------------------------------
        // Held trades
        // -----------------------------------------------------------------

        /// <summary>Trades that are still on hold. The ones the seller already confirmed come first.</summary>
        public DataTable GetHeldTrades()
        {
            return Db.Query(
                "SELECT t.TradeId, b.Username AS Buyer, s.Username AS Seller, t.Currency, t.Quantity, t.Price, " +
                "       t.Total, t.PriceCurrency, t.Fee, t.Status, t.CreatedAt, " +
                "       t.PaymentMethod, ISNULL(t.BkashTrxId, 'Wallet') AS Payment " +
                "FROM dbo.Trades t JOIN dbo.Users b ON b.UserId = t.BuyerId JOIN dbo.Users s ON s.UserId = t.SellerId " +
                "WHERE t.Status IN ('AwaitingSeller', 'AwaitingAdmin') " +
                "ORDER BY CASE WHEN t.Status = 'AwaitingAdmin' THEN 0 ELSE 1 END, t.CreatedAt");
        }

        /// <summary>
        /// Releases a held trade (only after the seller confirmed):
        /// the buyer gets the currency, the seller gets the money minus the fee, EdgeTrade keeps the fee.
        /// On a bKash trade the seller already has the money, so only the held fee is taken from them.
        /// </summary>
        public void ApproveTrade(int tradeId)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                DataRow t = LoadTrade(conn, tx, tradeId);
                if ((string)t["Status"] != "AwaitingAdmin")
                {
                    throw new InvalidOperationException("Only trades the seller has confirmed can be approved.");
                }

                int buyer = (int)t["BuyerId"], seller = (int)t["SellerId"];
                string currency = (string)t["Currency"], priceCurrency = (string)t["PriceCurrency"];
                decimal quantity = (decimal)t["Quantity"], total = (decimal)t["Total"], fee = (decimal)t["Fee"];

                // Take the held money out of escrow and give each side what they bought.
                WalletRepository.PayFromEscrow(conn, tx, seller, currency, quantity);
                WalletRepository.Credit(conn, tx, buyer, currency, quantity);
                if ((string)t["PaymentMethod"] == "bKash")
                {
                    WalletRepository.PayFromEscrow(conn, tx, seller, priceCurrency, fee);
                }
                else
                {
                    WalletRepository.PayFromEscrow(conn, tx, buyer, priceCurrency, total);
                    WalletRepository.Credit(conn, tx, seller, priceCurrency, total - fee);
                }

                // The fee goes to the platform (stored in BDT).
                Db.Execute(conn, tx,
                    "UPDATE dbo.Settings SET FeesEarnedBdt = FeesEarnedBdt + @Fee * " +
                    "(SELECT RateToBdt FROM dbo.Currencies WHERE CurrencyCode = @Code) WHERE SettingId = 1",
                    Db.P("@Fee", fee), Db.P("@Code", priceCurrency));

                SetTradeStatus(conn, tx, tradeId, "Completed");
            });
        }

        /// <summary>Cancels a held trade and gives everyone their money back.</summary>
        public void RejectTrade(int tradeId)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                DataRow t = LoadTrade(conn, tx, tradeId);
                string status = (string)t["Status"];
                if (status != "AwaitingSeller" && status != "AwaitingAdmin")
                {
                    throw new InvalidOperationException("This trade is already " + status + ".");
                }

                if ((string)t["PaymentMethod"] == "Wallet")
                {
                    WalletRepository.Release(conn, tx, (int)t["BuyerId"], (string)t["PriceCurrency"], (decimal)t["Total"]);
                }
                else if (status == "AwaitingAdmin")
                {
                    // bKash: the buyer has nothing held here, but the seller's fee was held when they confirmed.
                    WalletRepository.Release(conn, tx, (int)t["SellerId"], (string)t["PriceCurrency"], (decimal)t["Fee"]);
                }
                WalletRepository.Release(conn, tx, (int)t["SellerId"], (string)t["Currency"], (decimal)t["Quantity"]);
                SetTradeStatus(conn, tx, tradeId, "Rejected");
            });
        }

        private static DataRow LoadTrade(SqlConnection conn, SqlTransaction tx, int tradeId)
        {
            DataTable table = Db.Query(conn, tx, "SELECT * FROM dbo.Trades WITH (UPDLOCK) WHERE TradeId = @TradeId",
                                       Db.P("@TradeId", tradeId));
            if (table.Rows.Count == 0)
            {
                throw new InvalidOperationException("Trade not found.");
            }
            return table.Rows[0];
        }

        private static void SetTradeStatus(SqlConnection conn, SqlTransaction tx, int tradeId, string status)
        {
            Db.Execute(conn, tx, "UPDATE dbo.Trades SET Status = @Status, ReviewedAt = GETDATE() WHERE TradeId = @TradeId",
                       Db.P("@Status", status), Db.P("@TradeId", tradeId));
        }

        // -----------------------------------------------------------------
        // Deposits
        // -----------------------------------------------------------------

        public DataTable GetPendingDeposits()
        {
            return Db.Query(
                "SELECT x.TransferId, u.Username, x.Amount, x.CurrencyCode, x.Method, x.Reference, x.CreatedAt " +
                "FROM dbo.Transfers x JOIN dbo.Users u ON u.UserId = x.UserId " +
                "WHERE x.Type = 'Deposit' AND x.Status = 'Pending' ORDER BY x.CreatedAt");
        }

        /// <summary>Approves a deposit and credits the wallet, in one transaction.</summary>
        public void ApproveDeposit(int transferId)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                DataTable table = Db.Query(conn, tx,
                    "SELECT * FROM dbo.Transfers WITH (UPDLOCK) WHERE TransferId = @Id AND Status = 'Pending'",
                    Db.P("@Id", transferId));
                if (table.Rows.Count == 0)
                {
                    throw new InvalidOperationException("This deposit was already reviewed.");
                }

                DataRow d = table.Rows[0];
                WalletRepository.Credit(conn, tx, (int)d["UserId"], (string)d["CurrencyCode"], (decimal)d["Amount"]);
                Db.Execute(conn, tx, "UPDATE dbo.Transfers SET Status = 'Approved' WHERE TransferId = @Id", Db.P("@Id", transferId));
            });
        }

        public void RejectDeposit(int transferId)
        {
            int rows = Db.Execute("UPDATE dbo.Transfers SET Status = 'Rejected' WHERE TransferId = @Id AND Status = 'Pending'",
                                  Db.P("@Id", transferId));
            if (rows == 0)
            {
                throw new InvalidOperationException("This deposit was already reviewed.");
            }
        }

        // -----------------------------------------------------------------
        // Users
        // -----------------------------------------------------------------

        public DataTable GetUsers()
        {
            return Db.Query(
                "SELECT u.UserId, u.FullName, u.Username, u.Email, u.Role, u.Status, u.BaseCurrency, " +
                "       (SELECT COUNT(*) FROM dbo.Orders o WHERE o.UserId = u.UserId AND o.Status = 'Open') AS OpenAds, " +
                "       u.CreatedAt " +
                "FROM dbo.Users u ORDER BY u.Role, u.Username");
        }

        /// <summary>Freezes or unfreezes a trader. Frozen traders cannot sign in and their ads are hidden.</summary>
        public void SetUserStatus(int userId, string status)
        {
            Db.Execute("UPDATE dbo.Users SET Status = @Status WHERE UserId = @UserId AND Role = 'Trader'",
                       Db.P("@Status", status), Db.P("@UserId", userId));
        }

        // -----------------------------------------------------------------
        // Platform settings
        // -----------------------------------------------------------------

        public static void GetSettings(SqlConnection conn, SqlTransaction tx, out decimal priceBandPct, out decimal feePct)
        {
            DataRow row = Db.Query(conn, tx, "SELECT PriceBandPct, FeePct FROM dbo.Settings WHERE SettingId = 1").Rows[0];
            priceBandPct = (decimal)row["PriceBandPct"];
            feePct = (decimal)row["FeePct"];
        }

        public DataRow GetSettings()
        {
            return Db.Query("SELECT PriceBandPct, FeePct, FeesEarnedBdt FROM dbo.Settings WHERE SettingId = 1").Rows[0];
        }

        public void SaveSettings(decimal priceBandPct, decimal feePct)
        {
            Db.Execute("UPDATE dbo.Settings SET PriceBandPct = @Band, FeePct = @Fee WHERE SettingId = 1",
                       Db.P("@Band", priceBandPct), Db.P("@Fee", feePct));
        }
    }
}
