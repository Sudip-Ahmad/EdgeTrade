using System.Windows.Forms;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Shows a status like "AwaitingSeller" as "Awaiting seller" in a colour
    /// (gold = on hold, mint = done, coral = stopped). Called from a grid's CellFormatting event.
    /// </summary>
    public static class StatusStyle
    {
        public static void Apply(DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null)
            {
                return;
            }

            string status = e.Value.ToString();
            switch (status)
            {
                case "AwaitingSeller":
                    e.Value = "Awaiting seller";
                    break;
                case "AwaitingAdmin":
                    e.Value = "Awaiting admin";
                    break;
            }

            if (status.StartsWith("Awaiting") || status == "Pending" || status == "Open")
            {
                e.CellStyle.ForeColor = AppColors.Escrow;
            }
            else if (status == "Completed" || status == "Approved" || status == "Active" || status == "Filled")
            {
                e.CellStyle.ForeColor = AppColors.Buy;
            }
            else if (status == "Rejected" || status == "Cancelled" || status == "Frozen")
            {
                e.CellStyle.ForeColor = AppColors.Sell;
            }
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
            e.FormattingApplied = true;
        }
    }
}
