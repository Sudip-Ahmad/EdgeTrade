using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Data
{
    public class WalletRepository
    {
        private const string WalletColumns =
            "w.WalletId, w.UserId, w.CurrencyCode, w.AvailableBalance, w.EscrowLockedBalance, w.UpdatedAt";

        // ---------------------------------------------------------------
        // Queries
        // ---------------------------------------------------------------

        /// <summary>All wallets of a user, the user's BaseCurrency first.</summary>
        public List<CurrencyWallet> GetWallets(int userId)
        {
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT " + WalletColumns + " FROM dbo.Wallets w " +
                "INNER JOIN dbo.Users u ON u.UserId = w.UserId " +
                "WHERE w.UserId = @UserId " +
                "ORDER BY CASE WHEN w.CurrencyCode = u.BaseCurrency THEN 0 ELSE 1 END, w.CurrencyCode;",
                DbHelper.Param("@UserId", userId));

            List<CurrencyWallet> wallets = new List<CurrencyWallet>(table.Rows.Count);
            foreach (DataRow row in table.Rows)
            {
                wallets.Add(MapWallet(row));
            }
            return wallets;
        }

        public CurrencyWallet GetWallet(int userId, string currencyCode)
        {
            DataRow row = DbHelper.ExecuteDataRow(
                "SELECT " + WalletColumns + " FROM dbo.Wallets w WHERE w.UserId = @UserId AND w.CurrencyCode = @Code;",
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", Validator.NormalizeCurrencyCode(currencyCode)));
            return row == null ? null : MapWallet(row);
        }

        /// <summary>
        /// Grid-friendly wallet list with currency details and the value of each
        /// wallet in BDT (based on the last cached API rate).
        /// </summary>
        public DataTable GetWalletSummary(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT w.CurrencyCode, c.CurrencyName, c.Symbol, w.AvailableBalance, w.EscrowLockedBalance, " +
                "       w.AvailableBalance + w.EscrowLockedBalance AS TotalBalance, c.LastApiRateToBdt, " +
                "       CAST((w.AvailableBalance + w.EscrowLockedBalance) * c.LastApiRateToBdt AS DECIMAL(18,4)) AS ValueBdt, " +
                "       w.UpdatedAt " +
                "FROM dbo.Wallets w " +
                "INNER JOIN dbo.Currencies c ON c.CurrencyCode = w.CurrencyCode " +
                "INNER JOIN dbo.Users u ON u.UserId = w.UserId " +
                "WHERE w.UserId = @UserId " +
                "ORDER BY CASE WHEN w.CurrencyCode = u.BaseCurrency THEN 0 ELSE 1 END, w.CurrencyCode;",
                DbHelper.Param("@UserId", userId));
        }

        public DataTable GetActiveCurrencies()
        {
            return DbHelper.ExecuteDataTable(
                "SELECT CurrencyCode, CurrencyName, Symbol, LastApiRateToBdt, UpdatedAt " +
                "FROM dbo.Currencies WHERE IsActive = 1 ORDER BY CurrencyCode;");
        }

        public List<string> GetActiveCurrencyCodes()
        {
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT CurrencyCode FROM dbo.Currencies WHERE IsActive = 1 ORDER BY CurrencyCode;");
            List<string> codes = new List<string>(table.Rows.Count);
            foreach (DataRow row in table.Rows)
            {
                codes.Add(DbHelper.GetString(row, "CurrencyCode"));
            }
            return codes;
        }

        /// <summary>Last cached API rates (BDT per unit) for every active currency.</summary>
        public Dictionary<string, decimal> GetCachedRatesToBdt()
        {
            DataTable table = DbHelper.ExecuteDataTable(
                "SELECT CurrencyCode, LastApiRateToBdt FROM dbo.Currencies WHERE IsActive = 1;");
            Dictionary<string, decimal> rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in table.Rows)
            {
                rates[DbHelper.GetString(row, "CurrencyCode")] = DbHelper.GetDecimal(row, "LastApiRateToBdt");
            }
            return rates;
        }

        // ---------------------------------------------------------------
        // Deposits & withdrawals
        // ---------------------------------------------------------------

        /// <summary>Submits a deposit for admin approval. Funds are credited only when approved.</summary>
        public int SubmitDepositRequest(int userId, string currencyCode, decimal amount, string paymentMethod, string referenceNo)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "Deposit amount must be greater than zero.");
            }
            if (!Validator.IsRequired(paymentMethod))
            {
                throw new ArgumentException("Payment method is required.", "paymentMethod");
            }
            if (!Validator.IsRequired(referenceNo))
            {
                throw new ArgumentException("Payment reference number is required.", "referenceNo");
            }

            string code = Validator.NormalizeCurrencyCode(currencyCode);
            decimal rounded = Math.Round(amount, 4);
            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                int requestId = Convert.ToInt32(DbHelper.ExecuteScalar(conn, tx,
                    "IF NOT EXISTS (SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1) " +
                    "    THROW 50001, 'Currency is not active.', 1; " +
                    "INSERT INTO dbo.DepositRequests (UserId, CurrencyCode, Amount, PaymentMethod, ReferenceNo, Status) " +
                    "VALUES (@UserId, @Code, @Amount, @Method, @Ref, 'Pending'); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@UserId", userId),
                    DbHelper.Param("@Code", code),
                    DbHelper.AmountParam("@Amount", rounded),
                    DbHelper.Param("@Method", paymentMethod.Trim()),
                    DbHelper.Param("@Ref", referenceNo.Trim())));

                AuditRepository.Log(conn, tx,
                    "Requested a deposit of " + CurrencyConverter.FormatAmount(rounded, code) + " via " + paymentMethod.Trim(),
                    AuditRepository.LevelWarning);
                return requestId;
            });
        }

        /// <summary>
        /// Deposit requests and withdrawals of a user, newest first.
        /// Columns: Ref, Type (Deposit/Withdrawal), CurrencyCode, Amount, Method, Status, CreatedAt, Note.
        /// </summary>
        public DataTable GetWalletRequests(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT 'D-' + RIGHT('00000' + CAST(d.RequestId AS VARCHAR(10)), 5) AS Ref, 'Deposit' AS Type, d.CurrencyCode, d.Amount, " +
                "       d.PaymentMethod + ' · ' + d.ReferenceNo AS Method, d.Status, d.RequestedAt AS CreatedAt, d.AdminNote AS Note " +
                "FROM dbo.DepositRequests d WHERE d.UserId = @UserId " +
                "UNION ALL " +
                "SELECT 'W-' + RIGHT('00000' + CAST(w.WithdrawalId AS VARCHAR(10)), 5), 'Withdrawal', w.CurrencyCode, w.Amount, " +
                "       w.Destination, w.Status, w.CreatedAt, NULL " +
                "FROM dbo.Withdrawals w WHERE w.UserId = @UserId " +
                "ORDER BY CreatedAt DESC;",
                DbHelper.Param("@UserId", userId));
        }

        public DataTable GetDepositRequests(int userId)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT d.RequestId, d.CurrencyCode, d.Amount, d.PaymentMethod, d.ReferenceNo, d.Status, " +
                "       d.AdminNote, d.RequestedAt, d.ReviewedAt, a.Username AS ReviewedBy " +
                "FROM dbo.DepositRequests d " +
                "LEFT JOIN dbo.Users a ON a.UserId = d.ReviewedByAdminId " +
                "WHERE d.UserId = @UserId ORDER BY d.RequestedAt DESC;",
                DbHelper.Param("@UserId", userId));
        }

        /// <summary>Withdraws from the available (non-escrowed) balance. Returns the new available balance.</summary>
        public decimal Withdraw(int userId, string currencyCode, decimal amount)
        {
            return Withdraw(userId, currencyCode, amount, "Bank account on file");
        }

        /// <summary>
        /// Withdraws from the available (non-escrowed) balance to <paramref name="destination"/>,
        /// records it in dbo.Withdrawals and returns the new available balance.
        /// </summary>
        public decimal Withdraw(int userId, string currencyCode, decimal amount, string destination)
        {
            if (amount <= 0m)
            {
                throw new ArgumentOutOfRangeException("amount", "Withdrawal amount must be greater than zero.");
            }
            if (!Validator.IsRequired(destination))
            {
                throw new ArgumentException("Destination account is required.", "destination");
            }

            string code = Validator.NormalizeCurrencyCode(currencyCode);
            decimal rounded = Math.Round(amount, 4);
            string target = destination.Trim().Length > 100 ? destination.Trim().Substring(0, 100) : destination.Trim();
            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                DebitAvailable(conn, tx, userId, code, rounded);
                DbHelper.ExecuteNonQuery(conn, tx,
                    "INSERT INTO dbo.Withdrawals (UserId, CurrencyCode, Amount, Destination, Status) " +
                    "VALUES (@UserId, @Code, @Amount, @Destination, 'Completed');",
                    DbHelper.Param("@UserId", userId),
                    DbHelper.Param("@Code", code),
                    DbHelper.AmountParam("@Amount", rounded),
                    DbHelper.Param("@Destination", target));
                AuditRepository.Log(conn, tx,
                    "Withdrew " + CurrencyConverter.FormatAmount(rounded, code) + " to " + target, AuditRepository.LevelInfo);
                return GetAvailableBalance(conn, tx, userId, code);
            });
        }

        // ---------------------------------------------------------------
        // Transactional building blocks (shared with other repositories)
        // ---------------------------------------------------------------

        internal static void EnsureWallet(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode)
        {
            DbHelper.ExecuteNonQuery(conn, tx,
                "IF NOT EXISTS (SELECT 1 FROM dbo.Wallets WITH (UPDLOCK, HOLDLOCK) WHERE UserId = @UserId AND CurrencyCode = @Code) " +
                "    INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance) VALUES (@UserId, @Code, 0, 0);",
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
        }

        internal static decimal GetAvailableBalance(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode)
        {
            object value = DbHelper.ExecuteScalar(conn, tx,
                "SELECT AvailableBalance FROM dbo.Wallets WHERE UserId = @UserId AND CurrencyCode = @Code;",
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
            return value == null ? 0m : Convert.ToDecimal(value);
        }

        internal static void CreditAvailable(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode, decimal amount)
        {
            if (amount <= 0m)
            {
                return;
            }

            EnsureWallet(conn, tx, userId, currencyCode);
            DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance + @Amount, UpdatedAt = GETDATE() " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code;",
                DbHelper.AmountParam("@Amount", amount),
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
        }

        /// <summary>Atomically debits the available balance or throws <see cref="InsufficientAvailableFundsException"/>.</summary>
        internal static void DebitAvailable(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode, decimal amount)
        {
            if (amount <= 0m)
            {
                return;
            }

            int rows = DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount, UpdatedAt = GETDATE() " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount;",
                DbHelper.AmountParam("@Amount", amount),
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
            if (rows == 0)
            {
                throw new InsufficientAvailableFundsException(currencyCode, amount, GetAvailableBalance(conn, tx, userId, currencyCode));
            }
        }

        /// <summary>Moves funds from Available to EscrowLocked or throws <see cref="InsufficientAvailableFundsException"/>.</summary>
        internal static void LockEscrow(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode, decimal amount)
        {
            if (amount <= 0m)
            {
                return;
            }

            int rows = DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount, " +
                "       EscrowLockedBalance = EscrowLockedBalance + @Amount, UpdatedAt = GETDATE() " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount;",
                DbHelper.AmountParam("@Amount", amount),
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
            if (rows == 0)
            {
                throw new InsufficientAvailableFundsException(currencyCode, amount, GetAvailableBalance(conn, tx, userId, currencyCode));
            }
        }

        /// <summary>Returns escrowed funds to the owner's available balance.</summary>
        internal static void ReleaseEscrow(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode, decimal amount)
        {
            if (amount <= 0m)
            {
                return;
            }

            int rows = DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.Wallets SET EscrowLockedBalance = EscrowLockedBalance - @Amount, " +
                "       AvailableBalance = AvailableBalance + @Amount, UpdatedAt = GETDATE() " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code AND EscrowLockedBalance >= @Amount;",
                DbHelper.AmountParam("@Amount", amount),
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
            if (rows == 0)
            {
                throw new InvalidOperationException("Escrow balance for " + currencyCode + " is lower than the amount to release.");
            }
        }

        /// <summary>Removes escrowed funds that are being paid to a counterparty.</summary>
        internal static void ConsumeEscrow(SqlConnection conn, SqlTransaction tx, int userId, string currencyCode, decimal amount)
        {
            if (amount <= 0m)
            {
                return;
            }

            int rows = DbHelper.ExecuteNonQuery(conn, tx,
                "UPDATE dbo.Wallets SET EscrowLockedBalance = EscrowLockedBalance - @Amount, UpdatedAt = GETDATE() " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code AND EscrowLockedBalance >= @Amount;",
                DbHelper.AmountParam("@Amount", amount),
                DbHelper.Param("@UserId", userId),
                DbHelper.Param("@Code", currencyCode));
            if (rows == 0)
            {
                throw new InvalidOperationException("Escrow balance for " + currencyCode + " is lower than the amount to settle.");
            }
        }

        internal static CurrencyWallet MapWallet(DataRow row)
        {
            return new CurrencyWallet(
                DbHelper.GetInt(row, "WalletId"),
                DbHelper.GetInt(row, "UserId"),
                DbHelper.GetString(row, "CurrencyCode"),
                DbHelper.GetDecimal(row, "AvailableBalance"),
                DbHelper.GetDecimal(row, "EscrowLockedBalance"),
                DbHelper.GetDateTime(row, "UpdatedAt"));
        }
    }
}
