using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EdgeTrade.Data
{
    /// <summary>
    /// Thin ADO.NET helper over the "EdgeTradeDB" connection string.
    /// Every query is parameterised; overloads taking a connection and
    /// transaction let repositories compose atomic operations.
    /// </summary>
    public static class DbHelper
    {
        public const string ConnectionName = "EdgeTradeDB";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new ConfigurationErrorsException(
                        "Connection string '" + ConnectionName + "' is missing from App.config.");
                }
                return settings.ConnectionString;
            }
        }

        public static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection connection = OpenConnection())
                {
                    errorMessage = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // ---------------------------------------------------------------
        // Parameters
        // ---------------------------------------------------------------

        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter DecimalParam(string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
            return parameter;
        }

        public static SqlParameter AmountParam(string name, decimal value)
        {
            return DecimalParam(name, value, 18, 4);
        }

        public static SqlParameter RateParam(string name, decimal value)
        {
            return DecimalParam(name, value, 18, 6);
        }

        // ---------------------------------------------------------------
        // Commands (own connection)
        // ---------------------------------------------------------------

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = OpenConnection())
            {
                return ExecuteNonQuery(connection, null, sql, parameters);
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = OpenConnection())
            {
                return ExecuteScalar(connection, null, sql, parameters);
            }
        }

        public static DataTable ExecuteDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = OpenConnection())
            {
                return ExecuteDataTable(connection, null, sql, parameters);
            }
        }

        /// <summary>Returns the first row, or null when the query returns no rows.</summary>
        public static DataRow ExecuteDataRow(string sql, params SqlParameter[] parameters)
        {
            DataTable table = ExecuteDataTable(sql, parameters);
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        // ---------------------------------------------------------------
        // Commands (shared connection / transaction)
        // ---------------------------------------------------------------

        public static SqlCommand CreateCommand(SqlConnection connection, SqlTransaction transaction,
                                               string sql, params SqlParameter[] parameters)
        {
            SqlCommand command = new SqlCommand(sql, connection, transaction);
            command.CommandType = CommandType.Text;
            if (parameters != null)
            {
                foreach (SqlParameter parameter in parameters)
                {
                    if (parameter != null)
                    {
                        command.Parameters.Add(parameter);
                    }
                }
            }
            return command;
        }

        public static int ExecuteNonQuery(SqlConnection connection, SqlTransaction transaction,
                                          string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(SqlConnection connection, SqlTransaction transaction,
                                           string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
            {
                object result = command.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        public static DataTable ExecuteDataTable(SqlConnection connection, SqlTransaction transaction,
                                                 string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static DataRow ExecuteDataRow(SqlConnection connection, SqlTransaction transaction,
                                             string sql, params SqlParameter[] parameters)
        {
            DataTable table = ExecuteDataTable(connection, transaction, sql, parameters);
            return table.Rows.Count > 0 ? table.Rows[0] : null;
        }

        // ---------------------------------------------------------------
        // Transactions
        // ---------------------------------------------------------------

        /// <summary>
        /// Runs <paramref name="work"/> inside a single SqlTransaction. Commits on
        /// success; rolls back and rethrows the original exception on failure.
        /// </summary>
        public static T ExecuteInTransaction<T>(Func<SqlConnection, SqlTransaction, T> work)
        {
            if (work == null)
            {
                throw new ArgumentNullException("work");
            }

            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    T result = work(connection, transaction);
                    transaction.Commit();
                    return result;
                }
                catch
                {
                    SafeRollback(transaction);
                    throw;
                }
            }
        }

        public static void RunInTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            if (work == null)
            {
                throw new ArgumentNullException("work");
            }

            ExecuteInTransaction<bool>(delegate (SqlConnection connection, SqlTransaction transaction)
            {
                work(connection, transaction);
                return true;
            });
        }

        private static void SafeRollback(SqlTransaction transaction)
        {
            try
            {
                if (transaction.Connection != null)
                {
                    transaction.Rollback();
                }
            }
            catch (InvalidOperationException)
            {
                // Transaction already completed or connection broken; the original error is rethrown.
            }
            catch (SqlException)
            {
                // Server already rolled back (e.g. after a severe error).
            }
        }

        // ---------------------------------------------------------------
        // DataRow readers
        // ---------------------------------------------------------------

        public static string GetString(DataRow row, string column)
        {
            object value = row[column];
            return value == DBNull.Value ? null : Convert.ToString(value).Trim();
        }

        public static int GetInt(DataRow row, string column)
        {
            return Convert.ToInt32(row[column]);
        }

        public static decimal GetDecimal(DataRow row, string column)
        {
            object value = row[column];
            return value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }

        public static DateTime GetDateTime(DataRow row, string column)
        {
            object value = row[column];
            return value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(value);
        }

        public static bool GetBool(DataRow row, string column)
        {
            object value = row[column];
            return value != DBNull.Value && Convert.ToBoolean(value);
        }
    }
}
