using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using EdgeTrade.Controls;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Base for every EdgeTrade dialog: borderless rounded window with drop shadow,
    /// draggable header with title and close button, auto-sizing body, right-aligned
    /// footer buttons, a shared error callout and a dimmed backdrop over the owner.
    /// </summary>
    public partial class ModalBase : Form
    {
        private readonly Panel _header;
        private readonly TextBlock _title;
        private readonly TextBlock _titleGlyph;
        private readonly Panel _bodyHost;
        private readonly FlowLayoutPanel _footer;
        private RoundedPanel _errorBox;
        private TextBlock _errorText;

        public ModalBase()
        {
            InitializeComponent();
            if (DesignerPreview.Begin(this))
            {
                return;
            }
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Font = Theme.BodyFont;
            BackColor = Theme.Panel;
            ForeColor = Theme.Text;
            KeyPreview = true;
            Width = Theme.S(520);
            Theme.ApplyWindowChrome(this);

            _header = new Panel();
            _header.BackColor = Theme.Chrome;
            _header.Height = Theme.S(56);
            _header.Dock = DockStyle.Top;
            _header.MouseDown += Header_MouseDown;

            _titleGlyph = new TextBlock(string.Empty, Theme.Icon(12f), Theme.Violet);
            _titleGlyph.SingleLine = true;
            _titleGlyph.TextAlign = ContentAlignment.MiddleCenter;
            _titleGlyph.SetBounds(Theme.S(18), 0, Theme.S(24), _header.Height);
            _titleGlyph.MouseDown += Header_MouseDown;

            _title = new TextBlock(string.Empty, Theme.Display(11.5f), Theme.Text);
            _title.SingleLine = true;
            _title.TextAlign = ContentAlignment.MiddleLeft;
            _title.MouseDown += Header_MouseDown;

            FlatButton close = new FlatButton(string.Empty, ButtonVariant.Ghost, Theme.Glyph.Close);
            close.Compact = true;
            close.Size = new Size(Theme.S(36), Theme.S(32));
            close.TabStop = false;
            close.Click += Close_Click;
            _header.Resize += delegate
            {
                close.Location = new Point(_header.Width - close.Width - Theme.S(12), (_header.Height - close.Height) / 2);
                _title.SetBounds(Theme.S(48), 0, _header.Width - Theme.S(110), _header.Height);
            };
            _header.Controls.Add(close);
            _header.Controls.Add(_title);
            _header.Controls.Add(_titleGlyph);

            _footer = new FlowLayoutPanel();
            _footer.FlowDirection = FlowDirection.RightToLeft;
            _footer.WrapContents = false;
            _footer.BackColor = Theme.Chrome;
            _footer.Padding = Theme.S(16, 14, 16, 14);
            _footer.Height = Theme.S(68);
            _footer.Dock = DockStyle.Bottom;

            _bodyHost = new Panel();
            _bodyHost.BackColor = Theme.Panel;
            _bodyHost.Dock = DockStyle.Fill;
            _bodyHost.Padding = Theme.S(24, 20, 24, 20);

            Body = new StackPanel();
            Body.Gap = Theme.S(16);
            Body.SizeChanged += delegate { FitToContent(); };
            _bodyHost.Controls.Add(Body);
            _bodyHost.Resize += delegate { LayoutBody(); };

            Controls.Add(_bodyHost);
            Controls.Add(_footer);
            Controls.Add(_header);
        }

        /// <summary>Vertical content area of the dialog.</summary>
        protected StackPanel Body { get; private set; }

        protected void SetTitle(string text, string glyph, Color accent)
        {
            _title.Text = text;
            _titleGlyph.Text = glyph ?? string.Empty;
            _titleGlyph.ForeColor = accent;
            Text = text;
        }

        /// <summary>Adds a footer button; the first added sits at the far right.</summary>
        protected FlatButton AddFooterButton(string text, ButtonVariant variant, EventHandler onClick)
        {
            FlatButton button = Ui.Button(text, variant, null, onClick);
            button.Width = Math.Max(button.Width, Theme.S(110));
            button.Margin = new Padding(Theme.S(10), 0, 0, 0);
            _footer.Controls.Add(button);
            return button;
        }

        /// <summary>Error callout to place in the body (hidden until <see cref="ShowError"/>).</summary>
        protected RoundedPanel ErrorBox
        {
            get
            {
                if (_errorBox == null)
                {
                    _errorBox = Ui.Callout(string.Empty, Theme.Sell, out _errorText);
                    _errorBox.Visible = false;
                }
                return _errorBox;
            }
        }

        protected void ShowError(string message)
        {
            RoundedPanel box = ErrorBox;
            _errorText.Text = message;
            box.Visible = !string.IsNullOrEmpty(message);
            Body.PerformLayout();
            FitToContent();
        }

        protected void ClearError()
        {
            ShowError(null);
        }

        private void LayoutBody()
        {
            int width = _bodyHost.ClientSize.Width - _bodyHost.Padding.Horizontal;
            Body.SetBounds(_bodyHost.Padding.Left, _bodyHost.Padding.Top, Math.Max(10, width),
                Body.GetDesiredHeight(Math.Max(10, width)));
        }

        /// <summary>Resizes the window to fit header + body + footer (capped to the screen).</summary>
        protected void FitToContent()
        {
            if (Body == null)
            {
                return;
            }
            int width = ClientSize.Width - _bodyHost.Padding.Horizontal;
            int bodyHeight = Body.GetDesiredHeight(Math.Max(10, width)) + _bodyHost.Padding.Vertical;
            int desired = _header.Height + bodyHeight + _footer.Height;
            int max = Screen.FromControl(this).WorkingArea.Height - Theme.S(40);
            int newHeight = Math.Min(desired, max);
            if (ClientSize.Height != newHeight)
            {
                int dy = newHeight - ClientSize.Height;
                ClientSize = new Size(ClientSize.Width, newHeight);
                if (Visible)
                {
                    Top = Math.Max(0, Top - dy / 2);
                }
            }
            LayoutBody();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FitToContent();
            if (Owner != null)
            {
                Rectangle o = Owner.Bounds;
                Location = new Point(o.Left + (o.Width - Width) / 2, o.Top + (o.Height - Height) / 2);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }

        /// <summary>Shows the dialog over a dimmed copy of the owner window.</summary>
        public DialogResult ShowModal(IWin32Window owner)
        {
            Form ownerForm = owner as Form;
            if (ownerForm == null)
            {
                Control control = owner as Control;
                ownerForm = control == null ? null : control.FindForm();
            }
            if (ownerForm == null || !ownerForm.Visible)
            {
                return ShowDialog(owner);
            }

            using (Form backdrop = new Form())
            {
                backdrop.FormBorderStyle = FormBorderStyle.None;
                backdrop.BackColor = Theme.Black;
                backdrop.Opacity = 0.55;
                backdrop.ShowInTaskbar = false;
                backdrop.StartPosition = FormStartPosition.Manual;
                backdrop.Bounds = ownerForm.RectangleToScreen(ownerForm.ClientRectangle);
                backdrop.Show(ownerForm);
                try
                {
                    Owner = null;
                    return ShowDialog(backdrop);
                }
                finally
                {
                    backdrop.Close();
                    ownerForm.Activate();
                }
            }
        }

        private void Header_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        // ---------------------------------------------------------------
        // Button click handlers (also wired to the designer preview buttons)
        // ---------------------------------------------------------------

        /// <summary>Closes the dialog as cancelled.</summary>
        protected void CancelDialog()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            CancelDialog();
        }
    }
}
