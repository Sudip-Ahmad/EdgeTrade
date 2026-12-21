using System.Data;
using System.Data.SqlClient;
using EdgeTrade.Models;

namespace EdgeTrade.Data
{
    /// <summary>
    /// Wallet balances, deposits, withdrawals and history.
    /// Every wallet has two balances:
    ///   Available = money you can spend.
    ///   Escrow    = money locked by your ads and open trades (held by EdgeTrade).
    /// </summary>
    public class WalletRepository
    {
        /// <summary>My wallets, with their value converted into my pricing currency.</summary>
        public DataTable GetWallets(int userId, string baseCurrency)
        {
            return Db.Query(
                "SELECT w.CurrencyCode, c.CurrencyName, w.AvailableBalance, w.EscrowBalance, " +
                "       w.AvailableBalance + w.EscrowBalance AS Total, " +
                "       (w.AvailableBalance + w.EscrowBalance) * c.RateToBdt / b.RateToBdt AS ValueInBase " +
                "FROM dbo.Wallets w " +
                "JOIN dbo.Currencies c ON c.CurrencyCode = w.CurrencyCode " +
                "JOIN dbo.Currencies b ON b.CurrencyCode = @Base " +
                "WHERE w.UserId = @UserId " +
                "ORDER BY ValueInBase DESC, w.CurrencyCode",
                Db.P("@UserId", userId), Db.P("@Base", baseCurrency));
        }

        /// <summary>How much of one currency I can spend right now.</summary>
        public decimal GetAvailable(int userId, string currency)
        {
            object value = Db.Scalar(
                "SELECT AvailableBalance FROM dbo.Wallets WHERE UserId = @UserId AND CurrencyCode = @Code",
                Db.P("@UserId", userId), Db.P("@Code", currency));
            return value == null ? 0 : (decimal)value;
        }

        /// <summary>A deposit waits for an admin. The wallet is credited only when it is approved.</summary>
        public void RequestDeposit(int userId, string currency, decimal amount, string method, string reference)
        {
            Db.Execute(
                "INSERT INTO dbo.Transfers (UserId, Type, CurrencyCode, Amount, Method, Reference, Status) " +
                "VALUES (@UserId, 'Deposit', @Code, @Amount, @Method, @Reference, 'Pending')",
                Db.P("@UserId", userId), Db.P("@Code", currency), Db.P("@Amount", amount),
                Db.P("@Method", method), Db.P("@Reference", reference));
        }

        /// <summary>Takes money out of the Available balance straight away.</summary>
        public void Withdraw(int userId, string currency, decimal amount, string method, string destination)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                Debit(conn, tx, userId, currency, amount);
                Db.Execute(conn, tx,
                    "INSERT INTO dbo.Transfers (UserId, Type, CurrencyCode, Amount, Method, Reference, Status) " +
                    "VALUES (@UserId, 'Withdraw', @Code, @Amount, @Method, @Reference, 'Completed')",
                    Db.P("@UserId", userId), Db.P("@Code", currency), Db.P("@Amount", amount),
                    Db.P("@Method", method), Db.P("@Reference", destination));
            });
        }

        /// <summary>Everything that happened to my money: trades, deposits and withdrawals.</summary>
        public DataTable GetHistory(int userId)
        {
            return Db.Query(
                "SELECT t.CreatedAt AS Date, " +
                "       CASE WHEN t.BuyerId = @UserId THEN 'Bought ' ELSE 'Sold ' END + t.Currency AS Type, " +
                "       CONVERT(NVARCHAR(30), CAST(t.Quantity AS MONEY), 1) + ' ' + t.Currency + ' @ ' + " +
                "       CONVERT(NVARCHAR(30), CAST(t.Price AS DECIMAL(18,4))) + ' ' + t.PriceCurrency AS Details, " +
                "       t.Total AS Amount, t.PriceCurrency AS Currency, " +
                "       CASE t.Status WHEN 'AwaitingSeller' THEN 'Awaiting seller' " +
                "                     WHEN 'AwaitingAdmin' THEN 'Awaiting admin' ELSE t.Status END AS Status " +
                "FROM dbo.Trades t WHERE t.BuyerId = @UserId OR t.SellerId = @UserId " +
                "UNION ALL " +
                "SELECT x.CreatedAt, x.Type, x.Method + ' - ' + x.Reference, x.Amount, x.CurrencyCode, x.Status " +
                "FROM dbo.Transfers x WHERE x.UserId = @UserId " +
                "ORDER BY Date DESC",
                Db.P("@UserId", userId));
        }

        // -----------------------------------------------------------------
        // Small money moves, always used INSIDE a transaction.
        // -----------------------------------------------------------------

        public static decimal GetAvailable(SqlConnection conn, SqlTransaction tx, int userId, string currency)
        {
            object value = Db.Scalar(conn, tx,
                "SELECT AvailableBalance FROM dbo.Wallets WHERE UserId = @UserId AND CurrencyCode = @Code",
                Db.P("@UserId", userId), Db.P("@Code", currency));
            return value == null ? 0 : (decimal)value;
        }

        /// <summary>Available -> Escrow. Throws InsufficientFundsException if there is not enough.</summary>
        public static void Lock(SqlConnection conn, SqlTransaction tx, int userId, string currency, decimal amount)
        {
            // The "AvailableBalance >= @Amount" check and the update happen in ONE statement,
            // so two clicks at the same moment can never spend the same money twice.
            int rows = Db.Execute(conn, tx,
                "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount, EscrowBalance = EscrowBalance + @Amount " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount",
                Db.P("@Amount", amount), Db.P("@UserId", userId), Db.P("@Code", currency));
            if (rows == 0)
            {
                throw new InsufficientFundsException(currency, amount, GetAvailable(conn, tx, userId, currency));
            }
        }

        /// <summary>Escrow -> Available (money goes back to its owner).</summary>
        public static void Release(SqlConnection conn, SqlTransaction tx, int userId, string currency, decimal amount)
        {
            Db.Execute(conn, tx,
                "UPDATE dbo.Wallets SET EscrowBalance = EscrowBalance - @Amount, AvailableBalance = AvailableBalance + @Amount " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code",
                Db.P("@Amount", amount), Db.P("@UserId", userId), Db.P("@Code", currency));
        }

        /// <summary>Removes money from Escrow because it is being paid to someone else.</summary>
        public static void PayFromEscrow(SqlConnection conn, SqlTransaction tx, int userId, string currency, decimal amount)
        {
            Db.Execute(conn, tx,
                "UPDATE dbo.Wallets SET EscrowBalance = EscrowBalance - @Amount WHERE UserId = @UserId AND CurrencyCode = @Code",
                Db.P("@Amount", amount), Db.P("@UserId", userId), Db.P("@Code", currency));
        }

        /// <summary>Adds money to the Available balance.</summary>
        public static void Credit(SqlConnection conn, SqlTransaction tx, int userId, string currency, decimal amount)
        {
            Db.Execute(conn, tx,
                "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance + @Amount WHERE UserId = @UserId AND CurrencyCode = @Code",
                Db.P("@Amount", amount), Db.P("@UserId", userId), Db.P("@Code", currency));
        }

        /// <summary>Removes money from the Available balance. Throws if there is not enough.</summary>
        public static void Debit(SqlConnection conn, SqlTransaction tx, int userId, string currency, decimal amount)
        {
            int rows = Db.Execute(conn, tx,
                "UPDATE dbo.Wallets SET AvailableBalance = AvailableBalance - @Amount " +
                "WHERE UserId = @UserId AND CurrencyCode = @Code AND AvailableBalance >= @Amount",
                Db.P("@Amount", amount), Db.P("@UserId", userId), Db.P("@Code", currency));
            if (rows == 0)
            {
                throw new InsufficientFundsException(currency, amount, GetAvailable(conn, tx, userId, currency));
            }
        }
    }
}
