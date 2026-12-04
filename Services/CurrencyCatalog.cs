using System;
using System.Collections.Generic;
using System.Data;
using EdgeTrade.Data;

namespace EdgeTrade.Services
{
    /// <summary>
    /// Cached view of dbo.Currencies (names, symbols, active flag) for the UI.
    /// Call <see cref="Reload"/> after an admin adds or toggles a currency.
    /// </summary>
    public static class CurrencyCatalog
    {
        /// <summary>Currencies shown first in pickers and marketplace tabs.</summary>
        public static readonly string[] Popular = { "USD", "EUR", "GBP", "SAR", "AED", "INR", "MYR", "SGD", "CAD", "AUD" };

        private static readonly object Sync = new object();
        private static Dictionary<string, string> _names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static Dictionary<string, string> _symbols = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private static List<string> _active = new List<string>();
        private static bool _loaded;

        public static void Reload()
        {
            Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> symbols = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            List<string> active = new List<string>();
            try
            {
                DataTable table = DbHelper.ExecuteDataTable(
                    "SELECT CurrencyCode, CurrencyName, Symbol, IsActive FROM dbo.Currencies ORDER BY CurrencyCode;");
                foreach (DataRow row in table.Rows)
                {
                    string code = DbHelper.GetString(row, "CurrencyCode");
                    names[code] = DbHelper.GetString(row, "CurrencyName");
                    symbols[code] = DbHelper.GetString(row, "Symbol");
                    if (DbHelper.GetBool(row, "IsActive"))
                    {
                        active.Add(code);
                    }
                }
            }
            catch (Exception)
            {
                foreach (string code in new[] { "BDT", "USD", "EUR", "GBP", "SAR" })
                {
                    active.Add(code);
                }
            }

            lock (Sync)
            {
                _names = names;
                _symbols = symbols;
                _active = active;
                _loaded = true;
            }
        }

        private static void EnsureLoaded()
        {
            if (!_loaded)
            {
                Reload();
            }
        }

        public static Dictionary<string, string> Names
        {
            get { EnsureLoaded(); lock (Sync) { return new Dictionary<string, string>(_names, StringComparer.OrdinalIgnoreCase); } }
        }

        /// <summary>Active currency codes, popular ones first, then alphabetical.</summary>
        public static List<string> ActiveCodes
        {
            get
            {
                EnsureLoaded();
                List<string> active;
                lock (Sync)
                {
                    active = new List<string>(_active);
                }
                List<string> ordered = new List<string>();
                if (active.Contains("BDT"))
                {
                    ordered.Add("BDT");
                }
                foreach (string code in Popular)
                {
                    if (active.Contains(code) && !ordered.Contains(code))
                    {
                        ordered.Add(code);
                    }
                }
                foreach (string code in active)
                {
                    if (!ordered.Contains(code))
                    {
                        ordered.Add(code);
                    }
                }
                return ordered;
            }
        }

        public static string NameOf(string code)
        {
            EnsureLoaded();
            string name;
            lock (Sync)
            {
                return _names.TryGetValue(code ?? string.Empty, out name) ? name : code;
            }
        }

        public static string SymbolOf(string code)
        {
            EnsureLoaded();
            string symbol;
            lock (Sync)
            {
                return _symbols.TryGetValue(code ?? string.Empty, out symbol) && !string.IsNullOrEmpty(symbol) ? symbol : code;
            }
        }

        public static bool IsKnown(string code)
        {
            EnsureLoaded();
            lock (Sync)
            {
                return _names.ContainsKey(code ?? string.Empty);
            }
        }
    }
}
