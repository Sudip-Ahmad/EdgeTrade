using System.Data;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Data
{
    /// <summary>Sign in, register and account settings.</summary>
    public class UserRepository
    {
        /// <summary>
        /// Returns the user if the username and password are correct, otherwise null.
        /// The password is NOT part of the SQL: we look up the username, then compare hashes in C#.
        /// </summary>
        public User Login(string username, string password)
        {
            DataTable table = Db.Query(
                "SELECT UserId, FullName, Username, Email, PasswordHash, Role, Status, BaseCurrency " +
                "FROM dbo.Users WHERE Username = @Username",
                Db.P("@Username", username));

            if (table.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = table.Rows[0];
            if (!PasswordHasher.Verify(password, (string)row["PasswordHash"]))
            {
                return null;
            }
            return User.FromRow(row);
        }

        public bool UsernameExists(string username)
        {
            return (int)Db.Scalar("SELECT COUNT(*) FROM dbo.Users WHERE Username = @Username",
                                  Db.P("@Username", username)) > 0;
        }

        public bool EmailExists(string email)
        {
            return (int)Db.Scalar("SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email",
                                  Db.P("@Email", email)) > 0;
        }

        /// <summary>Creates a trader and an empty wallet in every currency, in one transaction.</summary>
        public void Register(string fullName, string username, string email, string password, string baseCurrency)
        {
            Db.RunInTransaction((conn, tx) =>
            {
                int userId = (int)Db.Scalar(conn, tx,
                    "INSERT INTO dbo.Users (FullName, Username, Email, PasswordHash, Role, BaseCurrency) " +
                    "VALUES (@FullName, @Username, @Email, @Hash, 'Trader', @Base); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@FullName", fullName),
                    Db.P("@Username", username),
                    Db.P("@Email", email),
                    Db.P("@Hash", PasswordHasher.Hash(password)),
                    Db.P("@Base", baseCurrency));

                Db.Execute(conn, tx,
                    "INSERT INTO dbo.Wallets (UserId, CurrencyCode) SELECT @UserId, CurrencyCode FROM dbo.Currencies",
                    Db.P("@UserId", userId));
            });
        }

        public void ChangeBaseCurrency(int userId, string currency)
        {
            Db.Execute("UPDATE dbo.Users SET BaseCurrency = @Base WHERE UserId = @UserId",
                       Db.P("@Base", currency), Db.P("@UserId", userId));
        }

        /// <summary>Returns false if the current password is wrong.</summary>
        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            string storedHash = (string)Db.Scalar("SELECT PasswordHash FROM dbo.Users WHERE UserId = @UserId",
                                                  Db.P("@UserId", userId));
            if (!PasswordHasher.Verify(currentPassword, storedHash))
            {
                return false;
            }

            Db.Execute("UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserId = @UserId",
                       Db.P("@Hash", PasswordHasher.Hash(newPassword)), Db.P("@UserId", userId));
            return true;
        }

        /// <summary>The number buyers send bKash payments to, or "" if the user has not saved one.</summary>
        public string GetBkashNumber(int userId)
        {
            return (string)Db.Scalar("SELECT ISNULL(BkashNumber, '') FROM dbo.Users WHERE UserId = @UserId",
                                     Db.P("@UserId", userId));
        }

        /// <summary>Saves the bKash number. An empty number removes it.</summary>
        public void ChangeBkashNumber(int userId, string number)
        {
            Db.Execute("UPDATE dbo.Users SET BkashNumber = NULLIF(@Number, '') WHERE UserId = @UserId",
                       Db.P("@Number", number), Db.P("@UserId", userId));
        }
    }
}
