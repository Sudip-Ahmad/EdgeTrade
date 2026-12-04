using System;
using System.Data;
using System.Data.SqlClient;
using EdgeTrade.Utils;

namespace EdgeTrade.Data
{
    /// <summary>
    /// Writes and reads the system activity feed (dbo.AuditLogs) shown on the admin dashboard.
    /// Audit writes never break the business operation that triggered them.
    /// </summary>
    public class AuditRepository
    {
        public const string LevelInfo = "info";
        public const string LevelSuccess = "success";
        public const string LevelWarning = "warning";
        public const string LevelError = "error";

        /// <summary>Username of the signed-in user, or "system".</summary>
        public static string CurrentActor
        {
            get { return Session.CurrentUser != null ? Session.CurrentUser.Username : "system"; }
        }

        /// <summary>Logs inside an existing transaction (rolled back together with it).</summary>
        internal static void Log(SqlConnection conn, SqlTransaction tx, string action, string level)
        {
            DbHelper.ExecuteNonQuery(conn, tx,
                "INSERT INTO dbo.AuditLogs (Actor, Action, Level) VALUES (@Actor, @Action, @Level);",
                DbHelper.Param("@Actor", Truncate(CurrentActor, 30)),
                DbHelper.Param("@Action", Truncate(action, 300)),
                DbHelper.Param("@Level", NormalizeLevel(level)));
        }

        /// <summary>Logs on its own connection; failures are swallowed.</summary>
        public static void Log(string action, string level)
        {
            try
            {
                using (SqlConnection conn = DbHelper.OpenConnection())
                {
                    Log(conn, null, action, level);
                }
            }
            catch (Exception)
            {
                // The activity feed is informational; never fail the caller because of it.
            }
        }

        public DataTable GetRecent(int top)
        {
            return DbHelper.ExecuteDataTable(
                "SELECT TOP (@Top) LogId, Actor, Action, Level, CreatedAt FROM dbo.AuditLogs ORDER BY CreatedAt DESC, LogId DESC;",
                DbHelper.Param("@Top", Math.Max(1, top)));
        }

        private static string NormalizeLevel(string level)
        {
            if (level == LevelSuccess || level == LevelWarning || level == LevelError)
            {
                return level;
            }
            return LevelInfo;
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "-";
            }
            return value.Length <= max ? value : value.Substring(0, max);
        }
    }
}
