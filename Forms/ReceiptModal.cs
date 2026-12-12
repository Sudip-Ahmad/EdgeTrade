using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Data;
using EdgeTrade.Models;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Settlement receipt for a trade, deposit or withdrawal, with copy-to-clipboard.</summary>
    public partial class ReceiptModal : ModalBase
    {
        private readonly List<KeyValuePair<string, string>> _lines = new List<KeyValuePair<string, string>>();
        private readonly string _heading;
        private readonly string _reference;

        public ReceiptModal()
            : this("Receipt", "—", "—", Theme.Violet)
        {
        }

        public ReceiptModal(string heading, string reference, string headline, Color headlineColor)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            _heading = heading;
            _reference = reference;
            Width = Theme.S(500);
            SetTitle("Receipt " + reference, Theme.Glyph.Receipt, Theme.Buy);

            RowPanel brand = new RowPanel();
            brand.CenterVertically = true;
            brand.Gap = Theme.S(14);
            LogoBox logo = new LogoBox();
            logo.Size = new Size(Theme.S(52), Theme.S(52));
            brand.AddFixed(logo);
            StackPanel titles = new StackPanel();
            titles.Gap = Theme.S(2);
            titles.AddRange(
                new TextBlock(heading.ToUpperInvariant(), Theme.UiSemibold(10f), Theme.Lavender),
                new TextBlock("EdgeTrade escrow settlement · " + reference, Theme.Ui(8.75f), Theme.Muted));
            brand.Add(titles, 1f);

            TextBlock amount = new TextBlock(headline, Theme.MonoSemibold(18f), headlineColor);
            amount.TextAlign = ContentAlignment.MiddleCenter;
            amount.SingleLine = true;

            Body.AddRange(brand, Ui.Divider(), amount);
        }

        /// <summary>Adds a line to the receipt (call before showing).</summary>
        public void AddLine(string label, string value, Color color)
        {
            if (_lines.Count == 0)
            {
                StackPanel rows;
                RoundedPanel box = Ui.SummaryBox(out rows);
                box.Name = "lines";
                Body.AddRange(box);
                AddFooterButton("Done", ButtonVariant.Primary, btnDone_Click);
                AddFooterButton("Copy receipt", ButtonVariant.Secondary, btnCopyReceipt_Click);
            }
            _lines.Add(new KeyValuePair<string, string>(label, value));
            StackPanel stack = (StackPanel)((RoundedPanel)Body.Controls["lines"]).Controls[0];
            TextBlock valueBlock;
            stack.AddRange(Ui.SummaryRow(label, out valueBlock, color.IsEmpty ? Theme.Text : color, false));
            valueBlock.Text = value;
        }

        private void CopyToClipboard()
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("EDGETRADE — " + _heading.ToUpperInvariant());
            text.AppendLine("Reference: " + _reference);
            foreach (KeyValuePair<string, string> line in _lines)
            {
                text.AppendLine(line.Key + ": " + line.Value);
            }
            try
            {
                Clipboard.SetText(text.ToString());
                Toaster.Show(this, "Receipt copied to the clipboard.", ToastKind.Success);
            }
            catch (Exception)
            {
                Toaster.Show(this, "Could not access the clipboard.", ToastKind.Error);
            }
        }

        /// <summary>Receipt for a trade, from the point of view of <paramref name="viewerId"/>.</summary>
        public static ReceiptModal ForTrade(int tradeId, int viewerId)
        {
            DataRow row = new TradeRepository().GetTradeReceipt(tradeId);
            if (row == null)
            {
                return null;
            }
            string baseCcy = DbHelper.GetString(row, "BaseCurrency");
            string quoteCcy = DbHelper.GetString(row, "QuoteCurrency");
            decimal qty = DbHelper.GetDecimal(row, "TradedQuantity");
            decimal rate = DbHelper.GetDecimal(row, "AgreedRate");
            decimal total = DbHelper.GetDecimal(row, "QuoteTotalAmount");
            decimal fee = DbHelper.GetDecimal(row, "PlatformFeeAmount");
            bool buyer = DbHelper.GetInt(row, "BuyerUserId") == viewerId;
            string reference = "T-" + tradeId.ToString("00000", CultureInfo.InvariantCulture);
            string status = DbHelper.GetString(row, "Status");
            bool held = TradeStatus.IsPending(status);
            bool rejected = status == TradeStatus.Rejected;

            string heading = held ? "P2P trade on hold" : rejected ? "P2P trade rejected" : buyer ? "P2P purchase receipt" : "P2P sale receipt";
            Color headlineColor = held ? Theme.Gold : rejected ? Theme.Muted : buyer ? Theme.Buy : Theme.Sell;
            ReceiptModal modal = new ReceiptModal(heading, reference, (buyer ? "+" : "−") + Ui.Money(qty, baseCcy), headlineColor);
            modal.AddLine("Status", TradeStatus.Label(status), Ui.StatusColor(status));
            modal.AddLine("Opened", DbHelper.GetDateTime(row, "ExecutedAt").ToString("dd MMM yyyy, HH:mm:ss", CultureInfo.InvariantCulture), Color.Empty);
            if (row["SellerConfirmedAt"] != DBNull.Value)
            {
                modal.AddLine("Seller confirmed payment", DbHelper.GetDateTime(row, "SellerConfirmedAt").ToString("dd MMM yyyy, HH:mm:ss", CultureInfo.InvariantCulture), Color.Empty);
            }
            if (row["ReviewedAt"] != DBNull.Value)
            {
                modal.AddLine(rejected ? "Rejected by admin" : "Approved by admin",
                    DbHelper.GetDateTime(row, "ReviewedAt").ToString("dd MMM yyyy, HH:mm:ss", CultureInfo.InvariantCulture), Color.Empty);
            }
            modal.AddLine("Pair", DbHelper.GetString(row, "Pair"), Theme.Lavender);
            modal.AddLine("Operation", buyer ? "P2P BUY" : "P2P SELL", buyer ? Theme.Buy : Theme.Sell);
            modal.AddLine("Buyer", DbHelper.GetString(row, "BuyerFullName") + " (@" + DbHelper.GetString(row, "BuyerUsername") + ")", Color.Empty);
            modal.AddLine("Seller", DbHelper.GetString(row, "SellerFullName") + " (@" + DbHelper.GetString(row, "SellerUsername") + ")", Color.Empty);
            modal.AddLine("Agreed rate", "1 " + baseCcy + " = " + Ui.Rate(rate) + " " + quoteCcy, Color.Empty);
            modal.AddLine("Quantity", Ui.Money(qty, baseCcy), Theme.Buy);
            modal.AddLine("Gross value", Ui.Money(total, quoteCcy), Color.Empty);
            modal.AddLine("Platform fee (paid by seller)", Ui.Money(fee, quoteCcy), Theme.Gold);
            if (held)
            {
                modal.AddLine(buyer ? "Held from you (payment)" : "Held from you (" + baseCcy + ")",
                    buyer ? Ui.Money(total, quoteCcy) : Ui.Money(qty, baseCcy), Theme.Gold);
                modal.AddLine("Next step", status == TradeStatus.AwaitingSeller ? "Seller confirms the payment arrived" : "Admin approves the release", Theme.Lavender);
            }
            else if (rejected)
            {
                modal.AddLine("Refunded", "All held funds were returned", Theme.Muted);
            }
            else
            {
                modal.AddLine(buyer ? "You paid" : "You received", Ui.Money(buyer ? total : total - fee, quoteCcy), buyer ? Theme.Sell : Theme.Buy);
            }
            return modal;
        }

        /// <summary>Receipt for a ledger row (deposit / withdrawal / trade).</summary>
        public static ReceiptModal ForLedgerRow(DataRow row, int viewerId)
        {
            string kind = DbHelper.GetString(row, "Kind");
            if (kind == "Trade")
            {
                return ForTrade(DbHelper.GetInt(row, "RefId"), viewerId);
            }
            bool deposit = kind == "Deposit";
            string currency = DbHelper.GetString(row, "Currency");
            decimal amount = DbHelper.GetDecimal(row, "Amount");
            ReceiptModal modal = new ReceiptModal(deposit ? "Deposit request" : "Withdrawal receipt", DbHelper.GetString(row, "Ref"),
                (deposit ? "+" : "−") + Ui.Money(amount, currency), deposit ? Theme.Buy : Theme.Sell);
            modal.AddLine("Date", DbHelper.GetDateTime(row, "At").ToString("dd MMM yyyy, HH:mm:ss", CultureInfo.InvariantCulture), Color.Empty);
            modal.AddLine("Type", deposit ? "DEPOSIT" : "WITHDRAW", deposit ? Theme.Buy : Theme.Sell);
            modal.AddLine("Currency", currency + " · " + Services.CurrencyCatalog.NameOf(currency), Theme.Lavender);
            modal.AddLine("Amount", Ui.Money(amount, currency), Color.Empty);
            modal.AddLine(deposit ? "Channel / reference" : "Destination", DbHelper.GetString(row, "Counterparty"), Color.Empty);
            string status = DbHelper.GetString(row, "Status");
            modal.AddLine("Status", status, Ui.StatusColor(status));
            return modal;
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnDone_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCopyReceipt_Click(object sender, EventArgs e)
        {
            CopyToClipboard();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
