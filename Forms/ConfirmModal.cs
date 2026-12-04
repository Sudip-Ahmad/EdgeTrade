using System;
using System.Drawing;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>Themed yes/no confirmation dialog.</summary>
    public partial class ConfirmModal : ModalBase
    {
        public ConfirmModal()
            : this("Confirm", "Are you sure?", "Confirm", ButtonVariant.Primary)
        {
        }

        public ConfirmModal(string title, string message, string confirmText, ButtonVariant confirmVariant)
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            Width = Theme.S(460);
            Color accent = confirmVariant == ButtonVariant.Danger || confirmVariant == ButtonVariant.Sell ? Theme.Sell : Theme.Violet;
            SetTitle(title, confirmVariant == ButtonVariant.Danger ? Theme.Glyph.Warning : Theme.Glyph.Info, accent);
            Body.AddRange(new TextBlock(message, Theme.Ui(10f), Theme.TextSoft));

            AddFooterButton(confirmText, confirmVariant, btnConfirm_Click);
            AddFooterButton("Cancel", ButtonVariant.Secondary, btnCancel_Click);
        }

        public static bool Ask(IWin32Window owner, string title, string message, string confirmText, ButtonVariant variant)
        {
            using (ConfirmModal modal = new ConfirmModal(title, message, confirmText, variant))
            {
                return modal.ShowModal(owner) == DialogResult.OK;
            }
        }

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
