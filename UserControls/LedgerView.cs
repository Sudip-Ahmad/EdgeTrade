using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.UserControls
{
    /// <summary>Searchable history of every P2P trade, deposit and withdrawal, with receipts.</summary>
    public partial class LedgerView : ViewBase
    {
        private readonly TradeRepository _trades = new TradeRepository();
        private readonly ThemedTextBox _search;
        private readonly ThemedDropDown _type;
        private readonly ThemedGrid _grid;
        private readonly TextBlock _summary;
        private DataTable _data = new DataTable();

        public LedgerView()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Title = "Trade ledger";

            _search = new ThemedTextBox();
            _search.Glyph = Theme.Glyph.Search;
            _search.Placeholder = "Search ID, pair, counterparty…";
            _search.Width = Theme.S(300);
            _search.TextChanged += delegate { Render(); };
            _type = new ThemedDropDown();
            _type.Searchable = false;
            _type.Width = Theme.S(170);
            _type.SetItems(new List<DropItem>
            {
                new DropItem("ALL", "All types", null),
                new DropItem("P2P BUY", "P2P buys", null),
                new DropItem("P2P SELL", "P2P sells", null),
                new DropItem("DEPOSIT", "Deposits", null),
                new DropItem("WITHDRAW", "Withdrawals", null)
            }, "ALL");
            _type.SelectionChanged += delegate { Render(); };

            RoundedPanel header = Ui.HeaderCard("Trade ledger",
                "Complete, immutable record of your P2P fills, platform fees, deposits and withdrawals.",
                null, _search, _type);

            _summary = new TextBlock(string.Empty, Theme.Ui(9f), Theme.Muted);
            _summary.SingleLine = true;

            _grid = new ThemedGrid();
            _grid.RowTemplate.Height = Theme.S(50);
            _grid.MaxVisibleRows = 14;
            _grid.MinVisibleRows = 5;
            _grid.EmptyText = "No matching records.";
            _grid.AddColumn("ref", "ID", 9, CellKind.Mono, false);
            _grid.AddColumn("date", "Date & time", 14, CellKind.Muted, false);
            _grid.AddColumn("pair", "Pair", 9, CellKind.Text, false);
            _grid.AddColumn("type", "Type", 11, CellKind.Badge, false);
            _grid.AddColumn("rate", "Rate", 12, CellKind.Mono, true);
            _grid.AddColumn("amount", "Amount", 16, CellKind.TwoLine, true);
            _grid.AddColumn("fee", "Fee", 11, CellKind.Mono, true);
            _grid.AddColumn("status", "Status", 10, CellKind.Badge, false);
            _grid.AddColumn("receipt", string.Empty, 10, CellKind.Button, true);
            _grid.ButtonClick += Grid_ButtonClick;

            Page.AddRange(header, Ui.GridCard("Records", _summary, _grid));
            _summary.Width = Theme.S(420);
            _summary.TextAlign = ContentAlignment.MiddleRight;
        }

        protected override void LoadData()
        {
            _data = _trades.GetLedger(CurrentUser.UserId);
            Render();
        }

        private void Render()
        {
            string filter = _search.Text.Trim();
            string type = _type.SelectedValue as string ?? "ALL";
            int count = 0;
            int trades = 0;
            _grid.SuspendLayout();
            _grid.Rows.Clear();
            foreach (DataRow row in _data.Rows)
            {
                string rowType = DbHelper.GetString(row, "Type");
                string reference = DbHelper.GetString(row, "Ref");
                string pair = DbHelper.GetString(row, "Pair");
                string counterparty = DbHelper.GetString(row, "Counterparty") ?? string.Empty;
                if (type != "ALL" && rowType != type)
                {
                    continue;
                }
                if (filter.Length > 0
                    && reference.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0
                    && pair.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0
                    && counterparty.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }

                bool isTrade = DbHelper.GetString(row, "Kind") == "Trade";
                bool positive = rowType == "P2P BUY" || rowType == "DEPOSIT";
                Color typeColor = positive ? Theme.Buy : Theme.Sell;
                string currency = DbHelper.GetString(row, "Currency");
                decimal amount = DbHelper.GetDecimal(row, "Amount");
                string status = DbHelper.GetString(row, "Status");
                decimal fee = DbHelper.GetDecimal(row, "Fee");

                int index = _grid.AddRow(row,
                    reference,
                    DbHelper.GetDateTime(row, "At").ToString("dd MMM yyyy, HH:mm", CultureInfo.InvariantCulture),
                    pair,
                    new GridBadge(rowType, typeColor),
                    isTrade ? Ui.Rate(DbHelper.GetDecimal(row, "Rate")) : "—",
                    new GridTwoLine((positive ? "+" : "−") + Ui.Money(amount, currency),
                        isTrade ? (positive ? "paid " : "received ") + Ui.Money(DbHelper.GetDecimal(row, "QuoteTotal"), DbHelper.GetString(row, "QuoteCurrency"))
                                : counterparty,
                        typeColor),
                    fee > 0m ? Ui.Money(fee, DbHelper.GetString(row, "FeeCurrency")) : "—",
                    new GridBadge(status, Ui.StatusColor(status)),
                    new GridButton("Receipt", ButtonVariant.Soft, "receipt"));
                _grid.Rows[index].Cells["fee"].Style.ForeColor = fee > 0m ? Theme.Gold : Theme.Faint;
                _grid.Rows[index].Cells["pair"].Style.ForeColor = Theme.Lavender;
                count++;
                if (isTrade)
                {
                    trades++;
                }
            }
            _grid.ResumeLayout();
            _summary.Text = count + " records · " + trades + " trades";
            Page.PerformLayout();
            ScrollHost.LayoutContent();
        }

        private void Grid_ButtonClick(object sender, GridButtonEventArgs e)
        {
            DataRow row = e.RowTag as DataRow;
            if (row == null)
            {
                return;
            }
            using (ReceiptModal modal = ReceiptModal.ForLedgerRow(row, CurrentUser.UserId))
            {
                if (modal != null)
                {
                    modal.ShowModal(FindForm());
                }
            }
        }
    }
}
