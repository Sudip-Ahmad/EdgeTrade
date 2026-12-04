using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using EdgeTrade.Services;
using EdgeTrade.Utils;

namespace EdgeTrade.Forms
{
    /// <summary>
    /// Borderless splash with a spinning 3D gold coin. While it animates, the
    /// live FX rates are preloaded into <see cref="LiveRateStore"/> so they are
    /// ready before LoginForm opens.
    /// </summary>
    public partial class SplashForm : Form
    {
        private static readonly TimeSpan MinimumDisplay = TimeSpan.FromMilliseconds(2200);
        private static readonly TimeSpan MaximumDisplay = TimeSpan.FromSeconds(12);

        private readonly Stopwatch _clock = new Stopwatch();
        private Task _ratesTask;
        private float _angle;

        public SplashForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _clock.Start();
            lblStatus.Text = "Connecting to open.er-api.com …";
            _ratesTask = LiveRateStore.RefreshAsync();
            tmrAnimation.Start();
        }

        private void tmrAnimation_Tick(object sender, EventArgs e)
        {
            _angle += 0.09f;
            if (_angle > (float)(Math.PI * 2))
            {
                _angle -= (float)(Math.PI * 2);
            }
            Invalidate(CoinBounds());
            Invalidate(new Rectangle(0, ClientSize.Height - 32, ClientSize.Width, 12));

            bool ratesReady = _ratesTask != null && _ratesTask.IsCompleted;
            if (ratesReady && lblStatus.Tag == null)
            {
                lblStatus.Tag = "done";
                bool live = LiveRateStore.IsLiveApiConnected;
                lblStatus.Text = live
                    ? "Live rates loaded • 1 USD = " + CurrencyConverter.FormatRate(LiveRateStore.GetCrossRate("USD", "BDT")) + " BDT"
                    : "Offline – using cached rates";
                lblStatus.ForeColor = live ? Theme.AskGreen : Theme.Amber;
            }

            if ((ratesReady && _clock.Elapsed >= MinimumDisplay) || _clock.Elapsed >= MaximumDisplay)
            {
                tmrAnimation.Stop();
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private Rectangle CoinBounds()
        {
            const int size = 120;
            return new Rectangle((ClientSize.Width - size) / 2 - 12, 48, size + 24, size + 8);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            using (Pen border = new Pen(Theme.Border))
            {
                g.DrawRectangle(border, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }

            DrawCoin(g);
            DrawProgress(g);
        }

        private void DrawCoin(Graphics g)
        {
            const float diameter = 120f;
            float centerX = ClientSize.Width / 2f;
            const float top = 52f;

            float cos = (float)Math.Cos(_angle);
            float width = Math.Max(4f, Math.Abs(cos) * diameter);
            float left = centerX - width / 2f;

            // Rim: stacked darker ellipses give the coin thickness while it turns.
            float rimDepth = (1f - Math.Abs(cos)) * 10f + 2f;
            float direction = cos >= 0 ? 1f : -1f;
            using (SolidBrush rim = new SolidBrush(Color.FromArgb(160, 120, 20)))
            {
                for (float i = rimDepth; i > 0; i -= 1f)
                {
                    g.FillEllipse(rim, left + direction * i, top, width, diameter);
                }
            }

            RectangleF face = new RectangleF(left, top, width, diameter);
            using (LinearGradientBrush gold = new LinearGradientBrush(face,
                       Color.FromArgb(255, 236, 120), Color.FromArgb(214, 158, 10), 45f))
            {
                g.FillEllipse(gold, face);
            }
            using (Pen ring = new Pen(Color.FromArgb(180, 130, 10), 3f))
            {
                RectangleF inner = RectangleF.Inflate(face, -width * 0.09f, -diameter * 0.09f);
                if (inner.Width > 2f)
                {
                    g.DrawEllipse(ring, inner);
                }
            }

            // Face symbol squashed with the coin: Taka on the front, Dollar on the back.
            if (width > 18f)
            {
                string symbol = cos >= 0 ? "৳" : "$";
                using (Font font = new Font("Segoe UI", 40f, FontStyle.Bold))
                using (SolidBrush ink = new SolidBrush(Color.FromArgb(150, 100, 0)))
                {
                    SizeF size = g.MeasureString(symbol, font);
                    GraphicsState state = g.Save();
                    g.TranslateTransform(centerX, top + diameter / 2f);
                    g.ScaleTransform(Math.Max(0.05f, Math.Abs(cos)), 1f);
                    g.DrawString(symbol, font, ink, -size.Width / 2f, -size.Height / 2f);
                    g.Restore(state);
                }
            }
        }

        private void DrawProgress(Graphics g)
        {
            Rectangle track = new Rectangle(60, ClientSize.Height - 28, ClientSize.Width - 120, 4);
            using (SolidBrush trackBrush = new SolidBrush(Theme.Border))
            {
                g.FillRectangle(trackBrush, track);
            }

            double ratio = Math.Min(1.0, _clock.Elapsed.TotalMilliseconds / MinimumDisplay.TotalMilliseconds);
            if (_ratesTask != null && !_ratesTask.IsCompleted)
            {
                ratio = Math.Min(ratio, 0.85);
            }
            using (SolidBrush fill = new SolidBrush(Theme.Gold))
            {
                g.FillRectangle(fill, track.X, track.Y, (int)(track.Width * ratio), track.Height);
            }
        }
    }
}
