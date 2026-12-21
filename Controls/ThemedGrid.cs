using System;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Utils;

namespace EdgeTrade.Controls
{
    /// <summary>
    /// A normal DataGridView that also grows its row height, header height and cell padding
    /// on 125% / 150% screens. (Windows scales the grid itself, but not these three values,
    /// so without this the rows look squashed on high-DPI laptops.)
    /// Its scroll bars also use the dark Windows theme.
    /// Use it from the Toolbox exactly like a DataGridView.
    /// </summary>
    public class ThemedGrid : DataGridView
    {
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
        {
            base.ScaleControl(factor, specified);
            if (factor.Height == 1f)
            {
                return;
            }

            RowTemplate.Height = (int)Math.Round(RowTemplate.Height * factor.Height);
            ColumnHeadersHeight = (int)Math.Round(ColumnHeadersHeight * factor.Height);
            DefaultCellStyle.Padding = Scale(DefaultCellStyle.Padding, factor);
            ColumnHeadersDefaultCellStyle.Padding = Scale(ColumnHeadersDefaultCellStyle.Padding, factor);
        }

        /// <summary>Gives the grid's own scroll bars the dark Windows theme.</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            foreach (Control child in Controls)
            {
                if (child is ScrollBar)
                {
                    DarkScrollBars.Apply(child);
                }
            }
        }

        private static Padding Scale(Padding padding, SizeF factor)
        {
            return new Padding((int)(padding.Left * factor.Width), (int)(padding.Top * factor.Height),
                               (int)(padding.Right * factor.Width), (int)(padding.Bottom * factor.Height));
        }
    }
}
