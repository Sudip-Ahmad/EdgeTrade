using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    /// <summary>Factory helpers so every screen is built from the same pieces.</summary>
    public static class Ui
    {
        /// <summary>Invisible 1px spacer that takes the free width in a RowPanel.</summary>
        public static Control Flex()
        {
            Panel spacer = new Panel();
            spacer.BackColor = Color.Transparent;
            spacer.Width = 1;
            spacer.Height = 1;
            return spacer;
        }

        /// <summary>Compact rate for dense tables (5 significant digits).</summary>
        public static string ShortRate(decimal rate)
        {
            decimal abs = Math.Abs(rate);
            string format = abs >= 1000m ? "#,##0" : abs >= 100m ? "0.0" : abs >= 10m ? "0.00" : abs >= 1m ? "0.000" : "0.0000##";
            return rate.ToString(format, CultureInfo.InvariantCulture);
        }

        public static TextBlock Text(string text, Font font, Color color)
        {
            return new TextBlock(text, font, color);
        }

        public static TextBlock Title(string text)
        {
            return new TextBlock(text, Theme.Display(14f), Theme.Text);
        }

        public static TextBlock Subtitle(string text)
        {
            return new TextBlock(text, Theme.Ui(9.25f), Theme.Muted);
        }

        public static TextBlock Caption(string text)
        {
            TextBlock block = new TextBlock(text.ToUpperInvariant(), Theme.UiSemibold(8f), Theme.Muted);
            block.SingleLine = true;
            return block;
        }

        public static FlatButton Button(string text, ButtonVariant variant, string glyph, EventHandler onClick)
        {
            FlatButton button = new FlatButton(text, variant, glyph);
            button.Width = button.GetPreferredSize(Size.Empty).Width;
            if (onClick != null)
            {
                button.Click += onClick;
            }
            return button;
        }

        /// <summary>Card whose height follows a vertical stack of children.</summary>
        public static RoundedPanel Card(params Control[] children)
        {
            RoundedPanel card = new RoundedPanel();
            card.AutoHeight = true;
            StackPanel stack = new StackPanel();
            stack.AddRange(children);
            card.Controls.Add(stack);
            return card;
        }

        public static StackPanel CardStack(RoundedPanel card)
        {
            return (StackPanel)card.Controls[0];
        }

        /// <summary>Card with a fixed height that hosts a single docked control (grids, charts).</summary>
        public static RoundedPanel FixedCard(Control content, int height)
        {
            RoundedPanel card = new RoundedPanel();
            card.Height = height;
            card.Padding = Theme.S(1, 1, 1, 8);
            content.Dock = DockStyle.Fill;
            card.Controls.Add(content);
            return card;
        }

        /// <summary>
        /// Card with a header row (title + right-side controls) above a grid.
        /// The card sizes itself to the grid's desired height.
        /// </summary>
        public static RoundedPanel GridCard(string title, Control headerRight, ThemedGrid grid)
        {
            RoundedPanel card = new RoundedPanel();
            card.AutoHeight = true;
            card.Padding = Theme.S(1, 1, 1, 6);

            StackPanel stack = new StackPanel();
            stack.Gap = 0;

            RowPanel header = new RowPanel();
            header.Padding = Theme.S(18, 12, 14, 12);
            header.CenterVertically = true;
            TextBlock titleBlock = new TextBlock(title, Theme.UiSemibold(10.5f), Theme.Text);
            titleBlock.SingleLine = true;
            header.Add(titleBlock, 1f);
            if (headerRight != null)
            {
                header.AddFixed(headerRight);
            }
            header.RowHeight = Math.Max(Theme.S(28), headerRight == null ? 0 : headerRight.Height);
            stack.AddRange(header, grid);
            card.Controls.Add(stack);
            return card;
        }

        /// <summary>Page header: title, subtitle, optional badge, actions on the right.</summary>
        public static RoundedPanel HeaderCard(string title, string subtitle, Control badge, params Control[] actions)
        {
            RoundedPanel card = new RoundedPanel();
            card.AutoHeight = true;
            card.FillColor = Theme.Panel;
            card.GradientEnd = Theme.Blend(Theme.Panel, Theme.DeepPurple, 0.6);
            card.Padding = Theme.S(22, 18, 18, 18);

            RowPanel row = new RowPanel();
            row.CenterVertically = true;

            StackPanel left = new StackPanel();
            left.Gap = Theme.S(4);
            RowPanel titleRow = new RowPanel();
            titleRow.CenterVertically = true;
            titleRow.Gap = Theme.S(12);
            TextBlock titleBlock = Title(title);
            titleBlock.SingleLine = true;
            titleBlock.Width = titleBlock.GetPreferredSize(Size.Empty).Width + Theme.S(4);
            titleRow.AddFixed(titleBlock);
            if (badge != null)
            {
                titleRow.AddFixed(badge);
            }
            titleRow.Add(Ui.Flex(), 1f);
            left.AddRange(titleRow, Subtitle(subtitle));
            row.Add(left, 1f);

            if (actions != null && actions.Length > 0)
            {
                FlowLayoutPanel flow = new FlowLayoutPanel();
                flow.BackColor = Color.Transparent;
                flow.WrapContents = false;
                flow.FlowDirection = FlowDirection.LeftToRight;
                flow.AutoSize = true;
                flow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                foreach (Control action in actions)
                {
                    action.Margin = new Padding(Theme.S(8), 0, 0, 0);
                    flow.Controls.Add(action);
                }
                row.AddFixed(flow);
            }
            card.Controls.Add(row);
            return card;
        }

        /// <summary>Label above an input, with an optional right-aligned hint control.</summary>
        public static StackPanel Field(string label, Control input, Control hint)
        {
            return Field(new TextBlock(label, Theme.UiSemibold(8.75f), Theme.Muted), input, hint);
        }

        /// <summary>Field whose caption text can change later.</summary>
        public static StackPanel Field(TextBlock caption, Control input, Control hint)
        {
            StackPanel stack = new StackPanel();
            stack.Gap = Theme.S(6);
            RowPanel top = new RowPanel();
            top.CenterVertically = true;
            caption.SingleLine = true;
            top.Add(caption, 1f);
            if (hint != null)
            {
                top.AddFixed(hint);
            }
            stack.AddRange(top, input);
            return stack;
        }

        /// <summary>Read-only value box styled like an input.</summary>
        public static RoundedPanel ValueBox(TextBlock value)
        {
            RoundedPanel box = new RoundedPanel();
            box.FillColor = Theme.Blend(Theme.Input, Theme.Panel, 0.5);
            box.BorderColor = Theme.BorderSoft;
            box.Radius = 10;
            box.Height = Theme.S(40);
            box.Padding = Theme.S(12, 0, 12, 0);
            value.SingleLine = true;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.Dock = DockStyle.Fill;
            box.Controls.Add(value);
            return box;
        }

        /// <summary>Soft callout box (info / warning / error).</summary>
        public static RoundedPanel Callout(string text, Color color, out TextBlock textBlock)
        {
            RoundedPanel box = new RoundedPanel();
            box.AutoHeight = true;
            box.FillColor = Theme.Blend(Theme.Panel, color, 0.12);
            box.BorderColor = Theme.Blend(Theme.Panel, color, 0.4);
            box.Radius = 10;
            box.Padding = Theme.S(14, 10, 14, 10);
            textBlock = new TextBlock(text, Theme.Ui(9f), Theme.Blend(color, Color.White, 0.25));
            box.Controls.Add(textBlock);
            return box;
        }

        /// <summary>Key/value summary rows inside a soft box (fees, totals, receipts).</summary>
        public static RoundedPanel SummaryBox(out StackPanel rows)
        {
            RoundedPanel box = new RoundedPanel();
            box.AutoHeight = true;
            box.FillColor = Theme.Blend(Theme.Input, Theme.Panel, 0.35);
            box.BorderColor = Theme.BorderSoft;
            box.Radius = 10;
            box.Padding = Theme.S(14, 12, 14, 12);
            rows = new StackPanel();
            rows.Gap = Theme.S(8);
            box.Controls.Add(rows);
            return box;
        }

        public static RowPanel SummaryRow(string label, out TextBlock value, Color valueColor, bool bold)
        {
            RowPanel row = new RowPanel();
            row.CenterVertically = true;
            TextBlock left = new TextBlock(label, Theme.Ui(9.25f), Theme.Muted);
            left.SingleLine = true;
            value = new TextBlock("—", bold ? Theme.MonoSemibold(10f) : Theme.Mono(9.5f), valueColor);
            value.SingleLine = true;
            value.TextAlign = ContentAlignment.MiddleRight;
            row.Add(left, 1f);
            row.Add(value, 1.8f);
            return row;
        }

        public static Control Divider()
        {
            Panel line = new Panel();
            line.Height = 1;
            line.BackColor = Theme.BorderSoft;
            return line;
        }

        public static Control Spacer(int height)
        {
            Panel spacer = new Panel();
            spacer.BackColor = Color.Transparent;
            spacer.Height = height;
            return spacer;
        }

        /// <summary>KPI tile: caption, big value, optional sub text and link.</summary>
        public static RoundedPanel Kpi(string caption, string glyph, Color accent, out TextBlock value, out TextBlock sub)
        {
            RoundedPanel card = new RoundedPanel();
            card.AutoHeight = true;
            card.Padding = Theme.S(18, 16, 18, 16);
            StackPanel stack = new StackPanel();
            stack.Gap = Theme.S(6);

            RowPanel top = new RowPanel();
            top.CenterVertically = true;
            TextBlock cap = Caption(caption);
            top.Add(cap, 1f);
            TextBlock icon = new TextBlock(glyph, Theme.Icon(12f), accent);
            icon.Width = Theme.S(22);
            icon.SingleLine = true;
            top.AddFixed(icon);

            value = new TextBlock("—", Theme.Display(16f), accent);
            value.SingleLine = true;
            sub = new TextBlock(string.Empty, Theme.Ui(8.75f), Theme.Muted);
            sub.SingleLine = true;
            stack.AddRange(top, value, sub);
            card.Controls.Add(stack);
            return card;
        }

        /// <summary>Currency choices for dropdowns (code + name), optionally excluding one code.</summary>
        public static List<DropItem> CurrencyItems(IEnumerable<string> codes, IDictionary<string, string> names, string exclude)
        {
            List<DropItem> items = new List<DropItem>();
            foreach (string code in codes)
            {
                if (code == exclude)
                {
                    continue;
                }
                string name;
                names.TryGetValue(code, out name);
                items.Add(new DropItem(code, code, name));
            }
            return items;
        }

        // ---------------------------------------------------------------
        // Formatting
        // ---------------------------------------------------------------

        public static string Money(decimal amount, string code)
        {
            return amount.ToString(AmountFormat(amount), CultureInfo.InvariantCulture) + " " + code;
        }

        public static string Amount(decimal amount)
        {
            return amount.ToString(AmountFormat(amount), CultureInfo.InvariantCulture);
        }

        private static string AmountFormat(decimal amount)
        {
            decimal abs = Math.Abs(amount);
            return abs != 0m && abs < 1m ? "#,##0.00####" : "#,##0.00";
        }

        /// <summary>Rate with sensible precision for its magnitude.</summary>
        public static string Rate(decimal rate)
        {
            decimal abs = Math.Abs(rate);
            string format = abs >= 1000m ? "#,##0.00" : abs >= 10m ? "#,##0.00##" : abs >= 1m ? "0.0000" : "0.000000";
            return rate.ToString(format, CultureInfo.InvariantCulture);
        }

        public static string Pct(decimal pct)
        {
            return pct.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture) + "%";
        }

        public static string TimeAgo(DateTime when)
        {
            TimeSpan span = DateTime.Now - when;
            if (span.TotalSeconds < 60) { return "just now"; }
            if (span.TotalMinutes < 60) { return (int)span.TotalMinutes + "m ago"; }
            if (span.TotalHours < 24) { return (int)span.TotalHours + "h ago"; }
            if (span.TotalDays < 7) { return (int)span.TotalDays + "d ago"; }
            return when.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        }

        public static Color StatusColor(string status)
        {
            switch (status)
            {
                case "Approved":
                case "Completed":
                case "Settled":
                case "Active":
                case "Filled":
                case "Triggered":
                    return Theme.Buy;
                case "Rejected":
                case "Failed":
                case "Suspended":
                case "Cancelled":
                    return Theme.Sell;
                case "Pending":
                case "PartiallyFilled":
                case "AwaitingSeller":
                case "AwaitingAdmin":
                case "Awaiting seller":
                case "Awaiting admin":
                    return Theme.Gold;
                default:
                    return Theme.Violet;
            }
        }

        /// <summary>Live-rate status text for pills.</summary>
        public static string RateStatus()
        {
            return LiveRateStore.IsLiveApiConnected
                ? "LIVE · " + LiveRateStore.LastUpdated.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
                : "OFFLINE CACHE";
        }
    }
}
