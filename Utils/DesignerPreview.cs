using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EdgeTrade.Utils
{
    /// <summary>
    /// Every form and page has a static preview layout in its .Designer.cs (controls named
    /// "designer…") so the Visual Studio designer shows the full screen. At runtime the
    /// preview is removed and the real, DPI-scaled, data-driven UI is built in code.
    /// Call <c>if (DesignerPreview.Begin(this)) return;</c> right after InitializeComponent().
    /// </summary>
    public static class DesignerPreview
    {
        public const string Prefix = "designer";

        /// <summary>Forces design mode (used to render the previews outside Visual Studio).</summary>
        public static bool ForceDesignMode { get; set; }

        public static bool IsDesignTime
        {
            get { return ForceDesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime; }
        }

        /// <summary>
        /// In the designer: keeps the preview and returns true (skip the runtime build).
        /// At runtime: removes the preview controls, scales a form's preview size to the
        /// current DPI and returns false (continue building the real UI).
        /// </summary>
        public static bool Begin(Control root)
        {
            if (IsDesignTime)
            {
                return true;
            }

            // The preview asks the designer to scale it to the monitor's DPI; the real UI
            // sizes itself with Theme.S(), so automatic scaling is switched off here.
            ContainerControl container = root as ContainerControl;
            if (container != null)
            {
                container.AutoScaleMode = AutoScaleMode.None;
            }

            for (int i = root.Controls.Count - 1; i >= 0; i--)
            {
                Control child = root.Controls[i];
                if (child.Name != null && child.Name.StartsWith(Prefix, StringComparison.Ordinal))
                {
                    root.Controls.RemoveAt(i);
                    child.Dispose();
                }
            }

            Form form = root as Form;
            if (form != null)
            {
                Rectangle work = Screen.PrimaryScreen.WorkingArea;
                form.ClientSize = new Size(
                    Math.Min(Theme.S(form.ClientSize.Width), work.Width - Theme.S(40)),
                    Math.Min(Theme.S(form.ClientSize.Height), work.Height - Theme.S(60)));
            }
            return false;
        }
    }
}
