using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    public enum ToastKind
    {
        Success,
        Error,
        Info,
        Warning
    }

    /// <summary>In-app toast notifications stacked at the bottom-left of a window.</summary>
    public static class Toaster
    {
        private static readonly Dictionary<Form, List<Toast>> Active = new Dictionary<Form, List<Toast>>();

        /// <summary>Bottom offset (e.g. status bar height) per window.</summary>
        private static readonly Dictionary<Form, int> BottomOffsets = new Dictionary<Form, int>();

        public static void SetBottomOffset(Form form, int offset)
        {
            BottomOffsets[form] = offset;
        }

        public static void Show(Control anyControlOnForm, string message, ToastKind kind)
        {
            Form form = anyControlOnForm as Form ?? (anyControlOnForm == null ? null : anyControlOnForm.FindForm());
            if (form == null || form.IsDisposed)
            {
                return;
            }
            // Dialogs show toasts on their owner so the message survives the dialog closing.
            while (form.Owner != null && form.Modal && !form.Visible)
            {
                form = form.Owner;
            }

            Toast toast = new Toast(message, kind);
            List<Toast> list;
            if (!Active.TryGetValue(form, out list))
            {
                list = new List<Toast>();
                Active[form] = list;
                form.Resize += delegate { Reflow(form); };
                form.FormClosed += delegate { Active.Remove(form); BottomOffsets.Remove(form); };
            }
            list.Add(toast);
            form.Controls.Add(toast);
            toast.BringToFront();
            Reflow(form);

            Timer timer = new Timer();
            timer.Interval = kind == ToastKind.Error ? 6000 : 4000;
            timer.Tick += delegate
            {
                timer.Stop();
                timer.Dispose();
                Dismiss(form, toast);
            };
            toast.Click += delegate { Dismiss(form, toast); };
            timer.Start();
        }

        private static void Dismiss(Form form, Toast toast)
        {
            List<Toast> list;
            if (Active.TryGetValue(form, out list))
            {
                list.Remove(toast);
            }
            if (!toast.IsDisposed)
            {
                form.Controls.Remove(toast);
                toast.Dispose();
            }
            if (!form.IsDisposed)
            {
                Reflow(form);
            }
        }

        private static void Reflow(Form form)
        {
            List<Toast> list;
            if (!Active.TryGetValue(form, out list))
            {
                return;
            }
            int offset;
            BottomOffsets.TryGetValue(form, out offset);
            int y = form.ClientSize.Height - offset - Theme.S(16);
            for (int i = list.Count - 1; i >= 0; i--)
            {
                Toast t = list[i];
                t.Width = Math.Min(Theme.S(440), form.ClientSize.Width - Theme.S(32));
                t.Height = t.GetDesiredHeight(t.Width);
                y -= t.Height;
                t.Location = new Point(Theme.S(16), y);
                y -= Theme.S(10);
            }
        }

        private sealed class Toast : PaintedControl
        {
            private readonly ToastKind _kind;

            public Toast(string message, ToastKind kind)
            {
                Text = message;
                _kind = kind;
                Cursor = Cursors.Hand;
                Font = Theme.Ui(9.5f);
                BackColor = Theme.Elevated;
            }

            private Color AccentColor
            {
                get
                {
                    switch (_kind)
                    {
                        case ToastKind.Success: return Theme.Buy;
                        case ToastKind.Error: return Theme.Sell;
                        case ToastKind.Warning: return Theme.Gold;
                        default: return Theme.Violet;
                    }
                }
            }

            private string GlyphText
            {
                get
                {
                    switch (_kind)
                    {
                        case ToastKind.Success: return Theme.Glyph.Check;
                        case ToastKind.Error: return Theme.Glyph.Error;
                        case ToastKind.Warning: return Theme.Glyph.Warning;
                        default: return Theme.Glyph.Info;
                    }
                }
            }

            public int GetDesiredHeight(int width)
            {
                Size size = TextRenderer.MeasureText(Text, Font, new Size(width - Theme.S(64), int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                return Math.Max(Theme.S(52), size.Height + Theme.S(28));
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                e.Graphics.Clear(LayoutUtil.SurfaceColor(Parent));
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                Theme.PrepareGraphics(g);
                RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                Theme.FillRounded(g, rect, Theme.S(12f), Theme.Elevated);
                Theme.DrawRounded(g, rect, Theme.S(12f), Theme.Blend(Theme.Elevated, AccentColor, 0.55), 1f);
                Rectangle icon = new Rectangle(Theme.S(14), (Height - Theme.S(28)) / 2, Theme.S(28), Theme.S(28));
                using (SolidBrush brush = new SolidBrush(Theme.Blend(Theme.Elevated, AccentColor, 0.25)))
                {
                    g.FillEllipse(brush, icon);
                }
                Theme.DrawText(g, GlyphText, Theme.Icon(9.5f), icon, AccentColor, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                Rectangle text = new Rectangle(Theme.S(52), Theme.S(12), Width - Theme.S(64), Height - Theme.S(24));
                Theme.DrawText(g, Text, Font, text, Theme.Text, TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
