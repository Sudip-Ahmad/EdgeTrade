using System;
using System.Data;
using System.Data.SqlClient;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Data
{
    public class UserRepository
    {
        private const string UserColumns =
            "UserId, FullName, Username, Email, Phone, Role, Status, BaseCurrency, CreatedAt";

        /// <summary>
        /// Verifies credentials. Returns the user (any status) or null when the
        /// username/password pair is wrong. Callers must check <see cref="User.IsActive"/>.
        /// </summary>
        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            DataRow row = DbHelper.ExecuteDataRow(
                "SELECT " + UserColumns + ", PasswordHash FROM dbo.Users WHERE Username = @Username;",
                DbHelper.Param("@Username", username.Trim()));

            if (row == null || !PasswordHasher.Verify(password, DbHelper.GetString(row, "PasswordHash")))
            {
                return null;
            }
            return MapUser(row);
        }

        /// <summary>
        /// Creates a Trader account priced in <paramref name="baseCurrency"/> and a
        /// zero-balance wallet for every active currency, atomically.
        /// </summary>
        public int Register(string fullName, string username, string password, string email,
                            string phone, string baseCurrency)
        {
            if (!Validator.IsValidFullName(fullName))
            {
                throw new ArgumentException("Full name is required (max 100 characters).", "fullName");
            }
            if (!Validator.IsValidUsername(username))
            {
                throw new ArgumentException("Username must be 3–30 letters, digits, '_' or '.'.", "username");
            }
            if (!Validator.IsValidPassword(password))
            {
                throw new ArgumentException("Password must be at least " + Validator.MinPasswordLength + " characters.", "password");
            }
            if (!Validator.IsValidEmail(email))
            {
                throw new ArgumentException("Email address is not valid.", "email");
            }
            if (!Validator.IsValidPhone(phone))
            {
                throw new ArgumentException("Phone number is not valid.", "phone");
            }

            string currency = string.IsNullOrWhiteSpace(baseCurrency)
                ? User.DefaultBaseCurrency
                : Validator.NormalizeCurrencyCode(baseCurrency);
            string cleanUsername = username.Trim();
            string cleanEmail = email.Trim();

            return DbHelper.ExecuteInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                if (UsernameExists(conn, tx, cleanUsername))
                {
                    throw new InvalidOperationException("Username '" + cleanUsername + "' is already taken.");
                }
                if (EmailExists(conn, tx, cleanEmail, 0))
                {
                    throw new InvalidOperationException("Email '" + cleanEmail + "' is already registered.");
                }
                RequireActiveCurrency(conn, tx, currency);

                int userId = Convert.ToInt32(DbHelper.ExecuteScalar(conn, tx,
                    "INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status, BaseCurrency) " +
                    "VALUES (@FullName, @Username, @PasswordHash, @Email, @Phone, @Role, @Status, @BaseCurrency); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@FullName", fullName.Trim()),
                    DbHelper.Param("@Username", cleanUsername),
                    DbHelper.Param("@PasswordHash", PasswordHasher.Hash(password)),
                    DbHelper.Param("@Email", cleanEmail),
                    DbHelper.Param("@Phone", string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()),
                    DbHelper.Param("@Role", User.RoleTrader),
                    DbHelper.Param("@Status", User.StatusActive),
                    DbHelper.Param("@BaseCurrency", currency)));

                DbHelper.ExecuteNonQuery(conn, tx,
                    "INSERT INTO dbo.Wallets (UserId, CurrencyCode, AvailableBalance, EscrowLockedBalance) " +
                    "SELECT @UserId, CurrencyCode, 0, 0 FROM dbo.Currencies WHERE IsActive = 1;",
                    DbHelper.Param("@UserId", userId));

                AuditRepository.Log(conn, tx, "New trader registered: @" + cleanUsername + " (pricing in " + currency + ")",
                    AuditRepository.LevelSuccess);
                return userId;
            });
        }

        /// <summary>
        /// Updates profile details and the marketplace pricing currency. If the
        /// user is the signed-in user, <see cref="Session.CurrentUser"/> is updated too.
        /// </summary>
        public void UpdateUserPreferences(int userId, string fullName, string email, string phone, string baseCurrency)
        {
            if (!Validator.IsValidFullName(fullName))
            {
                throw new ArgumentException("Full name is required (max 100 characters).", "fullName");
            }
            if (!Validator.IsValidEmail(email))
            {
                throw new ArgumentException("Email address is not valid.", "email");
            }
            if (!Validator.IsValidPhone(phone))
            {
                throw new ArgumentException("Phone number is not valid.", "phone");
            }

            string currency = Validator.NormalizeCurrencyCode(baseCurrency);
            string cleanName = fullName.Trim();
            string cleanEmail = email.Trim();
            string cleanPhone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

            DbHelper.RunInTransaction(delegate (SqlConnection conn, SqlTransaction tx)
            {
                if (EmailExists(conn, tx, cleanEmail, userId))
                {
                    throw new InvalidOperationException("Email '" + cleanEmail + "' is already used by another account.");
                }
                RequireActiveCurrency(conn, tx, currency);

                int rows = DbHelper.ExecuteNonQuery(conn, tx,
                    "UPDATE dbo.Users SET FullName = @FullName, Email = @Email, Phone = @Phone, BaseCurrency = @BaseCurrency " +
                    "WHERE UserId = @UserId;",
                    DbHelper.Param("@FullName", cleanName),
                    DbHelper.Param("@Email", cleanEmail),
                    DbHelper.Param("@Phone", cleanPhone),
                    DbHelper.Param("@BaseCurrency", currency),
                    DbHelper.Param("@UserId", userId));
                if (rows == 0)
                {
                    throw new InvalidOperationException("User #" + userId + " was not found.");
                }

                // The pricing currency must have a wallet to settle trades into.
                WalletRepository.EnsureWallet(conn, tx, userId, currency);
            });

            if (Session.CurrentUser != null && Session.CurrentUser.UserId == userId)
            {
                Session.CurrentUser.UpdatePreferences(cleanName, cleanEmail, cleanPhone, currency);
            }
        }

        public void UpdateBaseCurrency(int userId, string baseCurrency)
        {
            User user = GetById(userId);
            if (user == null)
            {
                throw new InvalidOperationException("User #" + userId + " was not found.");
            }
            UpdateUserPreferences(userId, user.FullName, user.Email, user.Phone, baseCurrency);
        }

        public void ChangePassword(int userId, string currentPassword, string newPassword)
        {
            if (!Validator.IsValidPassword(newPassword))
            {
                throw new ArgumentException("Password must be at least " + Validator.MinPasswordLength + " characters.", "newPassword");
            }

            string storedHash = Convert.ToString(DbHelper.ExecuteScalar(
                "SELECT PasswordHash FROM dbo.Users WHERE UserId = @UserId;",
                DbHelper.Param("@UserId", userId)));
            if (!PasswordHasher.Verify(currentPassword, storedHash))
            {
                throw new UnauthorizedAccessException("Current password is incorrect.");
            }

            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserId = @UserId;",
                DbHelper.Param("@Hash", PasswordHasher.Hash(newPassword)),
                DbHelper.Param("@UserId", userId));
        }

        public User GetById(int userId)
        {
            DataRow row = DbHelper.ExecuteDataRow(
                "SELECT " + UserColumns + " FROM dbo.Users WHERE UserId = @UserId;",
                DbHelper.Param("@UserId", userId));
            return row == null ? null : MapUser(row);
        }

        public bool UsernameExists(string username)
        {
            using (SqlConnection conn = DbHelper.OpenConnection())
            {
                return UsernameExists(conn, null, username.Trim());
            }
        }

        public bool EmailExists(string email)
        {
            using (SqlConnection conn = DbHelper.OpenConnection())
            {
                return EmailExists(conn, null, email.Trim(), 0);
            }
        }

        internal static User MapUser(DataRow row)
        {
            return User.Create(
                DbHelper.GetInt(row, "UserId"),
                DbHelper.GetString(row, "FullName"),
                DbHelper.GetString(row, "Username"),
                DbHelper.GetString(row, "Email"),
                DbHelper.GetString(row, "Phone"),
                DbHelper.GetString(row, "Role"),
                DbHelper.GetString(row, "Status"),
                DbHelper.GetString(row, "BaseCurrency"),
                DbHelper.GetDateTime(row, "CreatedAt"));
        }

        private static bool UsernameExists(SqlConnection conn, SqlTransaction tx, string username)
        {
            return DbHelper.ExecuteScalar(conn, tx,
                "SELECT 1 FROM dbo.Users WHERE Username = @Username;",
                DbHelper.Param("@Username", username)) != null;
        }

        private static bool EmailExists(SqlConnection conn, SqlTransaction tx, string email, int excludeUserId)
        {
            return DbHelper.ExecuteScalar(conn, tx,
                "SELECT 1 FROM dbo.Users WHERE Email = @Email AND UserId <> @ExcludeUserId;",
                DbHelper.Param("@Email", email),
                DbHelper.Param("@ExcludeUserId", excludeUserId)) != null;
        }

        private static void RequireActiveCurrency(SqlConnection conn, SqlTransaction tx, string currency)
        {
            object active = DbHelper.ExecuteScalar(conn, tx,
                "SELECT 1 FROM dbo.Currencies WHERE CurrencyCode = @Code AND IsActive = 1;",
                DbHelper.Param("@Code", currency));
            if (active == null)
            {
                throw new InvalidOperationException("Currency " + currency + " is not available on EdgeTrade.");
            }
        }
    }
}
